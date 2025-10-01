using UnityEngine;

public class Ore : Monster
{
    public override int lootReward => 10;

    public void InitializeOre(string name)
    {
        base.Init(name, 60, 12);
    }

    public override void Roar()
    {
        Debug.Log("Ahhhhhh");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} attack {target.Name} smash {AttackPower} Damge!!");
    }

}
