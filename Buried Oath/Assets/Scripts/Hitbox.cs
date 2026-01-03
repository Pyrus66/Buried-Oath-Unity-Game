using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public MobStats mobstats;
    [SerializeField] GameObject mob;
    [SerializeField] float damageMultiplier = 1f;

    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Weapon"))
        {
            Weapon weapon = other.GetComponent<Weapon>();
            if(weapon.Owner != mob && weapon.Attack==1 && !weapon.hasDealtDamage.Contains(mobstats.gameObject))
            {
                weapon.hasDealtDamage.Add(mobstats.gameObject);
                Debug.Log(other.gameObject.name + " zosta³ zraniony");
                float finalDamage = weapon.WeaponDamage * damageMultiplier;
                mobstats.GetDamage(finalDamage);
                Debug.Log(gameObject.name + " zosta³ trafiony za " + finalDamage);

            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Terrain")) 
        {
            Debug.Log($"Kolizja z: {collision.gameObject.name}");
        }
    }
}
