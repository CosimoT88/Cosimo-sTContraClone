using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
  //Properties
   public int damage = 1;
   public bool destroySelfOnDamage = true;

   public bool destroySelfOnContact = false;

   public GameObject spawnOnDamage = null; // Prefab to spawn when a hit deals damage

   public GameObject spawnOnContact = null; // Prefab to spawn when hit but no damage


  //Functions
void DealDamageTo(GameObject objectToDamage)
{
    //Get Damagable
    Damagable hp = objectToDamage.GetComponent<Damagable>();
     if (hp != null)
     {
         hp.TakeDamage(damage);

         if(destroySelfOnDamage)
      {
         Destroy(gameObject);  
      }

      if(spawnOnDamage)
      {
        // Spawn prefab at our position
          Instantiate(spawnOnDamage, transform.position, Quaternion.identity);
      }
    } else
    {
      if(destroySelfOnContact)
      {
         Destroy(gameObject);  
      }

      if(spawnOnContact)
      {
        // Spawn prefab at our position
          Instantiate(spawnOnContact, transform.position, Quaternion.identity);
      }
    }
  }


  private void OnCollisionEnter2D(Collision2D collision)
  {
     DealDamageTo(collision.gameObject);
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    DealDamageTo(collider.gameObject);
  }
}
