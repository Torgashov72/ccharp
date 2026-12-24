using UnityEngine;

namespace TrainingTrack7
{
    [RequireComponent(typeof(Collider))]
    public sealed class Pickup : MonoBehaviour
    {
        [SerializeField] private int id = 1;
        [SerializeField] private LevelController level;
        private bool taken;
        public int Id { get { return id; } }

        private void OnTriggerEnter(Collider other)
        {
            if (taken || level == null) return;

            Rigidbody rb = other.attachedRigidbody;
            if (rb == null) return;

            PilotMotor motor = rb.GetComponent<PilotMotor>();
            if (motor == null || motor != level.Pilot) return;

            if (level.TryCollect(id))
            {
                taken = true;
                GetComponent<Collider>().enabled = false;
                gameObject.SetActive(false);
            }
        }
    }
}
