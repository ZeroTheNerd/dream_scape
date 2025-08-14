using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 3.0f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DestroySelf());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }

    public void increaseDamage(int amount)
    {
        damage += amount;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent<Player>(out Player player))
        {
            player.updateHP(-damage);
            Debug.Log("Ouch");
        }

        if(collision.gameObject.TryGetComponent<EnemyBehavior>(out EnemyBehavior enemy))
        {
            enemy.RemoveHealth(damage);
        }

        Destroy(this.gameObject);
    }

    private IEnumerator DestroySelf()
    {
        yield return new WaitForSeconds(lifeTime);
        Destroy(this.gameObject);
    }
}
