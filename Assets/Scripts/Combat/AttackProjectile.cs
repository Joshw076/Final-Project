using UnityEngine;

namespace Game.Combat
{
    public class AttackProjectile : MonoBehaviour
    {
        private CombatUnit owner;
        private CombatUnit target;
        private float damage;
        private float splashRadius;
        private float speed = 10f;
        private GameObject effectPrefab;

        private bool isTargeted;

        public void Initialize(CombatUnit target, CombatUnit owner, float damage, UnitData data)
        {
            this.target = target;
            this.owner = owner;
            this.damage = damage;
            this.splashRadius = data.splashRadius;
            this.effectPrefab = data.attackEffect;
            isTargeted = true;
        }

        private void Update()
        {
            if (!isTargeted || target == null) return;

            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, target.transform.position) < 0.1f)
                OnImpact();
        }

        private void OnImpact()
        {
            if (effectPrefab != null)
                Instantiate(effectPrefab, transform.position, Quaternion.identity);

            Collider[] hits = Physics.OverlapSphere(transform.position, splashRadius > 0f ? splashRadius : 0.5f);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out CombatUnit unit) && unit.IsEnemy(owner))
                {
                    unit.ApplyDamage(damage, owner);
                }
            }

            Destroy(gameObject);
        }
    }
}
