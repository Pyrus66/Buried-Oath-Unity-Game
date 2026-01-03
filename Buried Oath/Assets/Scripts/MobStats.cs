using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

public class MobStats : MonoBehaviour
{
    [Header("Character stats")]
    public string mobName;

    [SerializeField] bool immortale = false;
    [SerializeField] protected float maxHealthPoints = 50;
    public float MaxHealthPoints
    {
        get
        {
            return  maxHealthPoints;
        }
        set
        {
            maxHealthPoints = Mathf.Clamp(value, 0, 32768);
        }
    }
    [SerializeField] protected float healthPoints = 1;
    public float HealthPoints
    {
        get
        {
            return healthPoints;
        }

        set
        {
            healthPoints = Mathf.Clamp(value, 0, maxHealthPoints);
            if(healthPoints <= 0)
            {
                Die();
            }
        }
    }
    [SerializeField] bool alive = true;
    public bool Alive
    {
        get
        {
            return alive;
        }
    }
    [SerializeField] protected int rewardSouls = 0;
    public int RewardSouls
    {
        get
        {
            return rewardSouls;
        }
    }
    [SerializeField]
    int getDamageVar = 0;
    public int GetDamageVar
    {
        get
        {
            return getDamageVar;
        }
        set
        {
            getDamageVar = Mathf.Clamp(value, 0, 1);
        }
    }
    [SerializeField] int animationValue = 0;
    public int AnimationValue
    {
        get
        {
            return animationValue;
        }
        set
        {
            animationValue = value;
        }
    }

    public virtual void Start()
    {
        HealthPoints = MaxHealthPoints;

    }

    public virtual void Update()
    {
        
    }
    public void SetAnimationValue(int value)
    {
        AnimationValue = value;
    }
    public void SetGetDamageVar(int value)
    {
        GetDamageVar = value;
    }
    public virtual void GetDamage(float takeDamageValue)
    {
        if(immortale)
        {
            return;
        }

        HealthPoints -= takeDamageValue;

        if (Alive)
        {
            GetComponent<Animator>().SetTrigger("getHit");
        }

    }
    public void HealthRegen(float healthRegenValue)
    {
        HealthPoints += healthRegenValue;
    }
    public virtual void Die()
    {
        if(!alive)
        {
            return;
        }

        alive = false;
        GetComponent<Animator>().SetTrigger("die");
    }
    public virtual void Restore()
    {
        HealthPoints = MaxHealthPoints;
    }
    public virtual void Revive()
    {
        Restore();
        alive = true;
    }    
}
