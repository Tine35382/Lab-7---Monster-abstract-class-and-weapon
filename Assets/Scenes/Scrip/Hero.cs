using UnityEngine;



public class Hero : Character
{
    private int gold;

    

    private int maxGold = 999;
    
    

    // Init to initialize Hero-specific properties
    public  void Init(string newName, int newHp, int newAttackPower)
    {
        base.Init(newName, newHp, newAttackPower);
        gold = 0;  // Set initial gold to 0
    }

    // Show Hero stats
    public override void ShowStat()
    {
        base.ShowStat();
        Debug.Log($"Hero Gold: {Gold}");
    }

    public override void Attack(Character target )
    {
        //base.Attack(target);
        target.TakeDamage(AttackPower );
        Debug.Log($"{Name} Raider kick {target.Name} for {AttackPower} Damge!!");
    }
    public override void Attack(Character target, int bonusDamage)
    {
        //base.Attack(target);
        target.TakeDamage(AttackPower + bonusDamage);
        Debug.Log($"{Name} Raider kick {target.Name} for {AttackPower} Damge!!");


    }

    public override void OnDefeated()
    {
        throw new System.NotImplementedException();
    }

    // Gold property
    public int Gold
    {
        get { return gold; }
        set { gold = Mathf.Clamp(value, 0, maxGold); }
    }

    public void Heal(int healAmount)
    {
        Health = Mathf.Clamp(Health + healAmount , 0 , maxHealth);
        Debug.Log($"{Name} take {healAmount} total {Health}");

    }


    // Method to earn gold

    public void EarnGold(int amount)
    {
        if (amount > 0)
        {
            Gold += amount;
            Gold = Mathf.Clamp(Gold + amount, 0, maxGold);
        }
    }
}
