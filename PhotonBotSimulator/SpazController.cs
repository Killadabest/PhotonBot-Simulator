using GorillaLocomotion;
using PhotonBotSimulator.Patches;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PhotonBotSimulator
{
    public sealed class SpazController : MonoBehaviour
    {
        private const float HeadSpinAmount = 25f;

        private bool ghostException;
        public bool GhostException => ghostException;
        private bool _headEnabled;
        private bool _handsEnabled;

        private Quaternion _headRotation;

        private Vector3 _rigPosition;
        private Quaternion _rigRotation;
        private Vector3 _headTargetPosition;
        private Quaternion _headTargetRotation;
        private Vector3 _leftPosition;
        private Quaternion _leftRotation;
        private Vector3 _rightPosition;
        private Quaternion _rightRotation;

        private void LateUpdate()
        {
            if (_headEnabled)
                SpazHead();
        }

        private void FixedUpdate()
        {
            if (_handsEnabled)
                SpazHands();
        }

        public void EnableSpazHead()
        {
            VRRig rig = LocalRig;
            if (rig == null || rig.head.rigTarget == null)
                return;

            Safety.RPCProtection();
            ghostException = true;
            _headEnabled = true;
            _headRotation = rig.head.rigTarget.transform.rotation;
        }

        public void SpazHead()
        {
            VRRig rig = LocalRig;
            if (rig == null || rig.head.rigTarget == null)
                return;

            Safety.RPCProtection();
            ghostException = true;
            Transform headTarget = rig.head.rigTarget.transform;
            headTarget.rotation *= Quaternion.Euler(
                Random.Range(-HeadSpinAmount, HeadSpinAmount),
                Random.Range(-HeadSpinAmount, HeadSpinAmount),
                Random.Range(-HeadSpinAmount, HeadSpinAmount));
        }

        public void DisableSpazHead()
        {
            VRRig rig = LocalRig;
            if (rig == null || rig.head.rigTarget == null)
                return;

            ghostException = false;
            _headEnabled = false;
            rig.head.rigTarget.transform.rotation = _headRotation;
        }

        public void EnableSpazHands()
        {
            VRRig rig = LocalRig;
            if (rig == null || GTPlayer.Instance == null)
                return;

            Safety.RPCProtection();
            Transform headTarget = rig.head.rigTarget.transform;
            Transform leftTarget = rig.leftHand.rigTarget.transform;
            Transform rightTarget = rig.rightHand.rigTarget.transform;

            _rigPosition = rig.transform.position;
            _rigRotation = rig.transform.rotation;
            _headTargetPosition = headTarget.position;
            _headTargetRotation = headTarget.rotation;
            _leftPosition = leftTarget.position;
            _leftRotation = leftTarget.rotation;
            _rightPosition = rightTarget.position;
            _rightRotation = rightTarget.rotation;
            _handsEnabled = true;
        }

        public void SpazHands()
        {
            VRRig rig = LocalRig;
            if (rig == null || GTPlayer.Instance == null)
                return;

            Safety.RPCProtection();
            Transform body = GTPlayer.Instance.bodyCollider.transform;
            Transform head = GTPlayer.Instance.headCollider.transform;
            Transform left = GTPlayer.Instance.GetControllerTransform(true);
            Transform right = GTPlayer.Instance.GetControllerTransform(false);

            rig.enabled = false;
            rig.transform.position = body.position + new Vector3(0f, 0.15f, 0f);
            rig.transform.rotation = body.rotation;

            Transform headTarget = rig.head.rigTarget.transform;
            headTarget.rotation = head.rotation;

            Transform leftTarget = rig.leftHand.rigTarget.transform;
            Transform rightTarget = rig.rightHand.rigTarget.transform;
            leftTarget.rotation = RandomQuaternion();
            rightTarget.rotation = RandomQuaternion();
            leftTarget.position = left.position + leftTarget.forward * 3f;
            rightTarget.position = right.position + rightTarget.forward * 3f;
        }

        public void DisableSpazHands()
        {
            VRRig rig = LocalRig;
            if (rig == null)
                return;

            rig.head.rigTarget.transform.position = _headTargetPosition;
            rig.head.rigTarget.transform.rotation = _headTargetRotation;
            rig.leftHand.rigTarget.transform.position = _leftPosition;
            rig.leftHand.rigTarget.transform.rotation = _leftRotation;
            rig.rightHand.rigTarget.transform.position = _rightPosition;
            rig.rightHand.rigTarget.transform.rotation = _rightRotation;
            rig.transform.position = _rigPosition;
            rig.transform.rotation = _rigRotation;
            rig.enabled = true;
            _handsEnabled = false;
        }

        private static VRRig LocalRig
        {
            get
            {
                if (GorillaTagger.Instance == null)
                    return null!;
                return GorillaTagger.Instance.offlineVRRig;
            }
        }

        private static Quaternion RandomQuaternion()
        {
            return Random.rotation;
        }
    }
}
