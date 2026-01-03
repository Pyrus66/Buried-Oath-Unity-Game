using System.Collections.Generic;
using UnityEngine;

public class Weapon : Item
{
    [Header("Weapon stats")]

    [SerializeField] string weaponType;

    [SerializeField] float weaponBaseDamage;

    [SerializeField] float weaponDamage;
    public float WeaponDamage
    {
        get
        {
            return weaponDamage;
        }
        set
        {
            if (value >= 0)
            {
                weaponDamage = value;
            }
        }
    }
    [SerializeField] float weaponLength;

    [SerializeField] float weaponMaxDurability;

    [SerializeField] float weaponDurability;
    public float WeaponDurability
    {
        get
        {
            return weaponDurability;
        }
        set
        {
            weaponDurability = Mathf.Clamp(value, 0, weaponMaxDurability);
        }

    }

    [SerializeField]
    float weaponAttackCost = 5f;
    public float WeaponAttackCost
    {
        get
        {
            return weaponAttackCost;
        }
    }

    Equipment equipment;
    PlayerStats playerStats;
    Rigidbody body;
    [SerializeField] GameObject owner;
    public GameObject Owner
    {
        get
        {
            return owner;
        }
        set
        {
            if (value != null)
            {
                owner = value;
            }
        }
    }
    [SerializeField] int attack;
    public int Attack
    {
        get
        {
            return attack;
        }
        set
        {
            attack = Mathf.Clamp(value, 0, 3);
        }
    }

    public List<GameObject> hasDealtDamage;
    public float bonusDamage;

    private void Awake()
    {
        hasDealtDamage = new List<GameObject>();
    }
    private void Start()
    {
        
        body = GetComponent<Rigidbody>();
        if (Owner != null)
        {
            equipment = Owner.GetComponent<Equipment>();
        }
        else
        {
            Debug.LogWarning("Owner isn't assign to weapon: " + gameObject.name);
        }

        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (Attack == 1 && !other.gameObject.CompareTag(Owner.tag))
        {
            if (!hasDealtDamage.Contains(other.gameObject))
            {
                hasDealtDamage.Add(other.gameObject);
                if (other.gameObject.TryGetComponent<MobStats>(out MobStats mobStats))
                {
                    mobStats.GetDamage(WeaponDamage + WeaponDamage * bonusDamage);
                }
                else
                {
                    //Debug.LogWarning("Obiekt " + other.gameObject.name + " nie ma skryptu Mob!");
                }
            }
        }
    }

    public void StartDealDamage()
    {
        hasDealtDamage.Clear();
    }
}

