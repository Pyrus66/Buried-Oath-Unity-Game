using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class EnemyStats : MobStats
{
    [Header("Character stats")]

    [Header("Others")]

    Enemy enemy;

    public override void Start()
    {
        base.Start();
        enemy = this.gameObject.GetComponent<Enemy>();
    }

    public override void Update()
    {
        base.Update();

    }
    public override void GetDamage(float takeDamageValue)
    {
        base.GetDamage(takeDamageValue);
        if (Alive)
        {
            enemy.movementSM.ChangeStateAi(enemy.gettingDamage);
        }
    }
    public override void Die()
    {
        if (!Alive)
        {
            return;
        }

        base.Die();
        GameObject.FindWithTag("Player").GetComponent<PlayerStats>().Souls += rewardSouls;
        enemy.movementSM.ChangeStateAi(enemy.dying);
    }
    public override void Revive()
    {
        base.Revive();
        enemy.movementSM.ChangeStateAi(enemy.standing);
    }
}
