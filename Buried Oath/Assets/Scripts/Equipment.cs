using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Equipment : MonoBehaviour
{
    [SerializeField] GameObject modelHealPotion;
    [SerializeField] GameObject modelItemLeft;
    [SerializeField] GameObject modelItemRight;
    GameObject leftHand;
    public GameObject LeftHand
    {
        get
        {
            return leftHand;
        }
    }
    GameObject rightHand;
    public GameObject RightHand
    {
        get
        {
            return rightHand;
        }
    }
    [SerializeField] GameObject leftHandSlot;
    [SerializeField] GameObject rightHandSlot;

    [SerializeField] List<Item> items = new();

    public Character character;
    public PlayerStats playerStats;
    public Enemy enemy;
    public EnemyStats enemyStats;

    public int countPotions;
    public int maxCountPotions = 3;

    void Start()
    {
        PutOnWeapon();

        if(character == null)
        {
            return;
        }
        RestorConsumableItem();
    }

    void Update()
    {
        
    }
    public void SwitchAttackLeftHand(int attack)
    {
        if(LeftHand == null)
        {
            return;
        }

        LeftHand.GetComponent<Weapon>().Attack = attack;

        if (attack == 0)
        {
            LeftHand.GetComponent<Weapon>().StartDealDamage();
        }
    }
    public void SwitchAttackRightHand(int attack)
    {
        if (RightHand == null)
        {
            return;
        }

        RightHand.GetComponent<Weapon>().Attack = attack;

        if (attack == 0)
        {
            RightHand.GetComponent<Weapon>().StartDealDamage();
        }
    }
    public void SwitchAttack(int attack)
    {
        SwitchAttackLeftHand(attack);
        SwitchAttackRightHand(attack);
    }
    public void UsePotion()
    {
        leftHand = Instantiate(modelHealPotion, leftHandSlot.transform);
    }
    public void PutOnWeapon()
    {
        if (modelItemLeft != null)
        {
            leftHand = Instantiate(modelItemLeft, leftHandSlot.transform);
            leftHand.GetComponent<Weapon>().Owner = gameObject;
        }

        if (modelItemRight != null)
        {
            rightHand = Instantiate(modelItemRight, rightHandSlot.transform);
            rightHand.GetComponent<Weapon>().Owner = gameObject;
        }

    }
    public void TakeOffWeapon()
    {
        if (LeftHand != null)
        {
            Destroy(LeftHand);
        }

        if (RightHand != null)
        {
            Destroy(RightHand);
        }
        
    }
    public void RestorConsumableItem()
    {
        countPotions = maxCountPotions;
        StartCoroutine(DelayToFind());
    }
    IEnumerator DelayToFind()
    {
        GameObject usePotions = null;
        int maxTries = 100;
        int tries = 0;

        while (usePotions == null && tries < maxTries)
        {
            usePotions = GameObject.Find("UI/ScreenCanvas/Layout/UsePotions");
            if (usePotions != null) break;

            tries++;
            yield return new WaitForSeconds(0.1f);
        }

        if (usePotions == null)
        {
            Debug.LogError("Nie znaleziono obiektu UsePotions w hierarchii!");
            yield break;
        }

        if (!usePotions.TryGetComponent<UsePotion>(out UsePotion up))
        {
            Debug.LogError("Znaleziono UsePotions, ale brakuje komponentu UsePotion!");
            yield break;
        }

        tries = 0;
        while ((character == null || character.equipment == null) && tries < maxTries)
        {
            tries++;
            yield return new WaitForSeconds(0.1f);
        }

        if (character == null || character.equipment == null)
        {
            Debug.LogError("Nie uda³o siê znaleŸæ postaci lub ekwipunku!");
            yield break;
        }

        up.UpdateCount(character.equipment.countPotions);
    }
}
