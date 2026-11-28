using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace PhotonBotSimulator.Patches
{
    public static class Safety
    {
        private static float _lastProtectionTime;

        private static readonly MethodInfo? ExecuteRpcMethod = typeof(PhotonNetwork).GetMethod(
            "ExecuteRpc",
            BindingFlags.Static | BindingFlags.NonPublic,
            null,
            new[] { typeof(Hashtable), typeof(Player) },
            null);

        private static readonly Type? GorillaNotType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a =>
            {
                try { return a.GetTypes(); }
                catch { return Array.Empty<Type>(); }
            })
            .FirstOrDefault(t => t.Name == "GorillaNot");

        private static readonly PropertyInfo? GorillaNotInstanceProp = GorillaNotType?.GetProperty(
            "instance",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly FieldInfo? GorillaNotInstanceField = GorillaNotType?.GetField(
            "instance",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        public static bool SendTimedRPC(PhotonView photonView, int timeOffset, string method, RaiseEventOptions options, params object[] parameters)
        {
            if (photonView == null || parameters == null || string.IsNullOrEmpty(method) || options == null)
                return false;

            Hashtable rpcData = new Hashtable
            {
                { 0, photonView.ViewID },
                { 2, PhotonNetwork.ServerTimestamp + timeOffset },
                { 3, method },
                { 4, parameters }
            };

            if (photonView.Prefix > 0)
                rpcData[1] = (short)photonView.Prefix;

            if (PhotonNetwork.PhotonServerSettings != null &&
                PhotonNetwork.PhotonServerSettings.RpcList != null &&
                PhotonNetwork.PhotonServerSettings.RpcList.Contains(method))
            {
                rpcData[5] = (byte)PhotonNetwork.PhotonServerSettings.RpcList.IndexOf(method);
            }

            int localActor = PhotonNetwork.LocalPlayer != null ? PhotonNetwork.LocalPlayer.ActorNumber : -1;

            if (options.Receivers == ReceiverGroup.All || (options.TargetActors != null && options.TargetActors.Contains(localActor)))
            {
                if (options.Receivers == ReceiverGroup.All)
                    options.Receivers = ReceiverGroup.Others;

                if (options.TargetActors != null && options.TargetActors.Contains(localActor))
                    options.TargetActors = options.TargetActors.Where(id => id != localActor).ToArray();

                if (ExecuteRpcMethod != null && PhotonNetwork.LocalPlayer != null)
                {
                    ExecuteRpcMethod.Invoke(null, new object[] { rpcData, PhotonNetwork.LocalPlayer });
                    return true;
                }
            }

            if (PhotonNetwork.NetworkingClient?.LoadBalancingPeer == null)
                return false;

            return PhotonNetwork.NetworkingClient.LoadBalancingPeer.OpRaiseEvent(
                PunEvent.RPC,
                rpcData,
                options,
                new SendOptions
                {
                    Reliability = true,
                    DeliveryMode = DeliveryMode.ReliableUnsequenced,
                    Encrypt = false
                });
        }

        public static void RPCProtection()
        {
            if (!PhotonNetwork.InRoom)
                return;

            if (Time.unscaledTime - _lastProtectionTime < 0.25f)
                return;

            _lastProtectionTime = Time.unscaledTime;

            try
            {
                object? notInstance = GorillaNotInstanceProp?.GetValue(null) ?? GorillaNotInstanceField?.GetValue(null);
                if (notInstance != null && GorillaNotType != null)
                {
                    SetIntMember(GorillaNotType, notInstance, "rpcErrorMax", int.MaxValue);
                    SetIntMember(GorillaNotType, notInstance, "rpcCallLimit", int.MaxValue);
                    SetIntMember(GorillaNotType, notInstance, "logErrorMax", int.MaxValue);

                    FieldInfo? rpcCallsField = GorillaNotType.GetField("userRPCCalls", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (rpcCallsField?.GetValue(notInstance) is IDictionary dict)
                        dict.Clear();
                }

                PhotonNetwork.MaxResendsBeforeDisconnect = int.MaxValue;
                PhotonNetwork.QuickResends = int.MaxValue;

                PhotonNetwork.SendAllOutgoingCommands();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PhotonBotSimulator] RPC protection failed: " + ex.Message);
            }
        }

        private static void SetIntMember(Type type, object instance, string name, int value)
        {
            FieldInfo? field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null && field.FieldType == typeof(int))
            {
                field.SetValue(instance, value);
                return;
            }

            PropertyInfo? prop = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop != null && prop.CanWrite && prop.PropertyType == typeof(int))
                prop.SetValue(instance, value);
        }

        public static string GetHttp(string url)
        {
            WebRequest request = WebRequest.Create(url);
            using WebResponse response = request.GetResponse();
            using Stream? data = response.GetResponseStream();
            if (data == null)
                return string.Empty;

            using StreamReader sr = new StreamReader(data);
            return sr.ReadToEnd();
        }

        public static string CurrentTimestamp()
        {
            return DateTime.UtcNow.ToString("o");
        }
    }
}