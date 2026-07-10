using UnityEngine;

public class PlayerBattle : MonoBehaviour 
{
    public EntityHealth health;
    public EntityStat stat;
    [System.Serializable]

    public struct AttackRange
    {
        public Vector2 offset, size;
        public bool drawGizmos;
    }
    public AttackRange defaultAttack;
    [SerializeField] LayerMask enemeMask;
    void Start()
    {
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();
    }

    public void Attack()
    {
        var col = Physics2D.OverlapBoxAll((Vector2)transform.position + defaultAttack.offset, defaultAttack.size, 0, enemeMask);

        foreach (var target in col)
        {
            EntityHealth hp = target.GetComponent<EntityHealth>();
            if (hp != null)
            {
                hp.GetDamage(stat.GetResultValue("attackDamage"), health);
            }
        }
    }
    void Draw(AttackRange range)
    {
        if (!range.drawGizmos)
            return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube((Vector2)transform.position + range.offset, range.size);
    }

    private void OnDrawGizmos()
    {
        Draw(defaultAttack);
    }
}
