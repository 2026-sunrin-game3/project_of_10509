using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EntityHealth health;
    public EntityStat stat;
    public Rigidbody2D rigid;
    public float direction;
    
    [SerializeField] LayerMask groundMask_;
    [SerializeField] float groundDist_ = 0.5f;
    public float atkCool;
    [SerializeField] LayerMask enemeyMask;
    [SerializeField] DamageIndicator indicator;
    private void Start()
    {
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();
        rigid = GetComponent<Rigidbody2D>();
        health.OnDamage(OnHurt);
    }

    void Update()
    {
        MobUpdate();
        if (atkCool > 0)
            atkCool -= Time.deltaTime * (1 + stat.GetResultValue("atkSpeed") / 100);
    }

    protected virtual void MobUpdate()
    {

    }

    public void Chase(Transform target)
    {
        if (target.position.x > transform.position.x)
        {
            Move(Vector2.right);
        }
        else if (target.position.x < transform.position.x)
        {
            Move(Vector2.left);
        }
    }

    public bool OnGround()
    {
        Vector2 center = transform.position + Vector3.down * groundDist_ * 0.5f;
        Vector2 size = new Vector3(0.3f, groundDist_);
        Collider2D[] cast = Physics2D.OverlapBoxAll(center, size, 0f, groundMask_);

        return cast.Length > 0;
    }

    public void Draw(AttackRange range)
    {
        if (!range.drawGizmos)
            return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube((Vector2)transform.position + range.offset, range.size);
    }

    protected void OnDrawGizmos()
    {
        DrawGizmos();
        Gizmos.color = Color.red;
        Gizmos.DrawCube(transform.position + Vector3.down * groundDist_ * 0.5f, new Vector3(0.3f, groundDist_));
    }

    public void Attack(float cool, AttackRange range, Vector2 center)
    {
        if (atkCool > 0)
            return;
        atkCool = cool;
        var col = Physics2D.OverlapBoxAll(center + range.offset, range.size, 0, enemeyMask);

        foreach (var target in col)
        {
            EntityHealth hp = target.GetComponent<EntityHealth>();
            if (hp != null)
            {
                hp.GetDamage(stat.GetResultValue("attackDamage"), health);
            }
        }
    }
    public void Move(Vector2 axis)
    {
        float moveSpeed = stat.GetResultValue("moveSpeed");
        transform.Translate(axis.normalized * moveSpeed * Time.deltaTime);
    }

    public void SetVelocity(Vector2 dir)
    {
        rigid.linearVelocity = dir;
    }
    protected virtual void DrawGizmos()
    {

    }

    void Ondeath(EntityHealth.Context ctx)
    {
        Destroy(gameObject);
    }

    void OnHurt(EntityHealth.Context ctx)
    {
        indicator.IndicateDamage(ctx.damage, transform.position + new Vector3(Random.Range(-0.3f, 0.3f), 1), Color.orange);
    }


}
