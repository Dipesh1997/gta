using UnityEngine;

namespace GTASix.OpenWorld
{
    public class DestructibleProp : MonoBehaviour
    {
        public float hp = 40f;
        public bool explosive = true;
        public float explosionRadius = 8f;

        public void TakeDamage(float dmg)
        {
            hp -= dmg;
            if (hp <= 0f)
            {
                if (explosive)
                {
                    Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
                    foreach (var c in hits)
                    {
                        var rb = c.attachedRigidbody;
                        if (rb != null) rb.AddExplosionForce(800f, transform.position, explosionRadius);
                    }
                }
                Destroy(gameObject);
            }
        }
    }

    public class PoliceChaseAI : MonoBehaviour
    {
        public Transform player;
        public int wantedStars;
        public float fireDelayTimer;
        public float orbitRadius = 18f;

        public void TriggerCrime(int stars)
        {
            if (wantedStars == 0 && stars > 0) fireDelayTimer = 4.5f;
            wantedStars = Mathf.Clamp(Mathf.Max(wantedStars, stars), 0, 5);
        }

        void Update()
        {
            if (wantedStars <= 0 || player == null) return;
            if (fireDelayTimer > 0f) fireDelayTimer -= Time.deltaTime;

            float dist = Vector3.Distance(transform.position, player.position);
            if (dist > 65f)
            {
                wantedStars = 0; // Escaped far from police!
                return;
            }

            Vector3 toPlayer = (player.position - transform.position);
            toPlayer.y = 0f;
            Vector3 targetDir = dist < orbitRadius ? Vector3.Cross(Vector3.up, toPlayer.normalized) : toPlayer.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(targetDir), Time.deltaTime * 3f);
            transform.position += transform.forward * (9f * Time.deltaTime);
        }
    }
}
