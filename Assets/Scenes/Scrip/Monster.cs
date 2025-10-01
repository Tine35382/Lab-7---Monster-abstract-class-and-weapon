using UnityEngine;



public abstract class Monster : Character
{
    public abstract int lootReward { get; }

    public abstract void Roar();

    

    // Init method to initialize Monster-specific properties
    public void Init(string newName, int newHp, int newAttackPower, int newLootReward)
    {
        Name = newName;
        Health = newHp;
        AttackPower = newAttackPower;
        
    }



    // Show Monster stats
    public override void ShowStat()
    {
        base.ShowStat();
        Debug.Log($"Loot Reward: {lootReward}");
    }

    // Take damage method
    public void TakeDamage(int damageValue)
    {
        Health -= damageValue;
        if (Health < 0) Health = 0;  // Ensure health doesn't go below 0
        Debug.Log($"{Name} took {damageValue} damage. Remaining Health: {Health}");
    }

    // Monster attacks Hero
    public void Attack(Hero target)
    {
        Debug.Log($"{Name} attacks {target.Name} for {AttackPower} damage!");
        target.TakeDamage(AttackPower);
    }

    // Loot reward property
    /*private int LootReward
    {
        get { return lootReward; }
        set { lootReward = Mathf.Max(value, 0); }  
    }*/

    /*public void Init(MonsterType monsterType)
    {
        monsterType = monsterType;

        switch(monsterType)
        {
            case MonsterType.Dragon:
            base.Init("Dragon", 200, 15);
                lootReward = 100; 
                break;
            case MonsterType.Ore:
                base.Init("Ore",  180, 15 );
                lootReward = 100;
                break;
            case MonsterType.Goblin:
                base.Init("Goblin", 150, 10);
                lootReward = 100;
                break;
        }

        
    }*/


    public override void Attack(Character target )
    {
        //base.Attack(target);
        target.TakeDamage(AttackPower);
        //Debug.Log($"{Name} Punch {target.Name} for {AttackPower} Damge!!");
    }

    public override void Attack(Character target,int bonusDamage)
    {
        //base.Attack(target);
        target.TakeDamage((AttackPower*2 ) + (bonusDamage / 2));
        Debug.Log($"{Name} Punch {target.Name} for {AttackPower} Damge!!");

    }

    public override void OnDefeated()
    {
        throw new System.NotImplementedException();
    }

    // Drop loot reward
    public int DropLoot()
    {
        return lootReward;
    }

    // Is the Monster alive?
    public bool IsAlive()
    {
        return Health > 0;
    }
}
