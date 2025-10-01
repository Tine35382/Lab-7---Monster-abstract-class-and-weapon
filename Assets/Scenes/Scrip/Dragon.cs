using UnityEngine;

public class Dragon : Monster
{
    public override int lootReward => 30;

    public void InitializeDragon(string name)
    {
        base.Init(name, 100, 20);
    }
    public override void Roar()
    {
        Debug.Log("Ahhhhhh");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} attack {target.Name} with fire breath for {AttackPower} Damge!!");
    }

}
