using UnityEngine;
using UnityEngine.SceneManagement;

public class EntityDead : MonoBehaviour
{
    EntityHealth health;

    // 죽을 때 불러올 씬 이름. 비워두면 그냥 오브젝트만 제거한다.
    // 플레이어에만 "GameOver" 를 지정하면 플레이어 사망 시에만 게임오버 씬이 뜬다.
    [SerializeField] string gameOverScene;

    void Start()
    {
        health = GetComponent<EntityHealth>();
        health.OnDeath(OnDeath);
    }

    void OnDeath(EntityHealth.Context ctx)
    {
        if (!string.IsNullOrEmpty(gameOverScene))
            SceneManager.LoadScene(gameOverScene);
        else
            Destroy(gameObject);
    }

    public void Fall()
    {
        health.GetDamage(health.maxHealth + 100);
    }
}
