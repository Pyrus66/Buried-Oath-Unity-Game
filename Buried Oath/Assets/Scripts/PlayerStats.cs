using System;
using System.Threading.Tasks;
using System.Collections;
using UnityEngine;

public class PlayerStats : MobStats
{
    [SerializeField] float maxStaminaPoints = 60;
    public float MaxStaminaPoints
    {
        get
        {
            return maxStaminaPoints;
        }
        set
        {
            maxStaminaPoints = Mathf.Clamp(value, 0, 32768);
        }
    }
    [SerializeField] float staminaPoints;
    public float StaminaPoints
    {
        get 
        { 
            return staminaPoints; 
        }   
        set
        {
            staminaPoints = Mathf.Clamp(value, 0, maxStaminaPoints);
        }
    }
    [SerializeField] bool canStaminaRegen = false;
    public bool CanStaminaRegen
    {
        get 
        { 
            return canStaminaRegen; 
        }
        set 
        { 
            canStaminaRegen = value; 
        }
    }
    [SerializeField] float staminaRegenPoints = 0.2f;
    [SerializeField] int roll;
    public int Roll
    {
        get
        {
            return roll;
        }
        set
        {
            roll = Mathf.Clamp(value, 0, 4);
        }
    }
    [SerializeField] float rollCost = 6f;
    public float RollCost
    {
        get 
        { 
            return rollCost; 
        }
    }
    [SerializeField] float sprintCost = 0.1f;
    public float SprintCost
    {
        get 
        { 
            return sprintCost; 
        }
    }
    
    [SerializeField]
    int souls = 0;
    public int Souls
    {
        get 
        { 
            return souls;
        }
        set
        {
            souls = Mathf.Clamp(value, 0, 999999);
        }
    }

    int level = 1;
    public int Level
    {
        get 
        { 
            return level; 
        }
        set
        {
            Mathf.Clamp(value, 0, 1000);
        }
    }

    [Header("Others")]

    Character character;
    Equipment equipment;

    public override void Start()
    {
        base.Start();

        staminaPoints = maxStaminaPoints;
        
        character = this.gameObject.GetComponent<Character>();
        equipment = character.equipment;

        roll = 0;
    }

    public void Heal(float healValue)
    {
        character.StartCoroutine(HealCourtine(healValue)); 
    }
    IEnumerator HealCourtine(float healValue)
    {
        while (AnimationValue == 0)
        {
            yield return null;
        }

        float elapsedTime = 0f;
        float duration = 10f;

        while (elapsedTime < duration)
        {
            if(!Alive)
            {
                HealthPoints = 0;
                break;
            }
            float increment = (healValue / duration) * Time.deltaTime;
            HealthPoints += increment;

            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }

    private void FixedUpdate()
    {
        StaminaRegeneration();
    }

    public void SwitchRoll(int rolling)
    {
        Roll = rolling;
    }

    private void StaminaRegeneration()
    {
        if(!canStaminaRegen || StaminaPoints >= MaxStaminaPoints)
        {
            return;
        }

        StaminaPoints += staminaRegenPoints;
    }

    public bool CanStaminaDrain(float staminaDrainValue)
    {
        if (StaminaPoints - staminaDrainValue >= 0)
        {
            return true;
        }
        return false;
    }

    public void StaminaDrain(float staminaDrainValue)
    {
        StaminaPoints -= staminaDrainValue;
    }

    public override void GetDamage(float takeDamageValue)
    {
        if(Roll == 1)
        {
            return;
        }
        base.GetDamage(takeDamageValue);
        if(Alive)
        {
            character.movementSM.ChangeState(character.gettingDamage);
        }
        
    }
    public override void Die()
    {
        if(!Alive)
        {
            return ;
        }

        base.Die();
        character.movementSM.ChangeState(character.dying);   
    }
    public override void Restore()
    {
        base.Restore();
        StaminaPoints = MaxStaminaPoints;
    }
    public override void Revive()
    {
        base.Revive();
        character.movementSM.ChangeState(character.standing);
    }
}
