using UnityEngine;

public class Goblin : Monster
{
    public override int lootReward => 5;

    public void InitializeGoblin(string name)
    {
        base.Init(name, 40, 8);
    }

    public override void Roar()
    {
        Debug.Log("Ahhhhhh");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} attack {target.Name} slash {AttackPower} Damge!!");


    }

}
