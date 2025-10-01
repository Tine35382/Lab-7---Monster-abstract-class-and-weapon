using UnityEngine;

public abstract class Character : MonoBehaviour
{
    public string Name { get; protected set; }
    public int Health { get; protected set; }
    public int AttackPower { get; protected set; }

    public Weapons EquippedWeapon { get; protected set; }
    
    protected int maxHealth = 200;

    // Init method to initialize common properties for Hero and Monster
    public  void Init(string newName, int newHp, int newAttackPower)
    {
        Name = newName;
        Health = newHp;
        AttackPower = newAttackPower;
    }

    // Show stats for both Hero and Monster

    public virtual void ShowStat()
    {
        Debug.Log($"Name: {Name} | Health: {Health} | Attack Power: {AttackPower}");
    }

    public void EqipWeapon (Weapons weapon)
    {
        EquippedWeapon = weapon;
    }

    // Take damage method
    public void TakeDamage(int damageValue)
    {
        Health -= damageValue;

        Mathf.Clamp(Health, 0, maxHealth);

        Debug.Log($"{Name} take {damageValue} total {Health}");
    }

    public abstract void Attack(Character target);
    public abstract void Attack(Character target,int bonusDamage);

    public virtual void Attack(Character target , Weapons weapons)
    {
        if(weapons != null)
        {
            int danage = AttackPower + weapons.BonusDamage;
            target.TakeDamage(danage);
            Debug.Log($"{Name} use a {weapons.WeaponName} with Bonus {weapons.BonusDamage}" + 
                $"--> deals total {danage} damage! to {target.Name}");
        }
    }

    public abstract void OnDefeated();

    /*
    // Attack method (used by Hero to attack Monsters)
    public virtual void Attack(Character target)
    {
        //Debug.Log($"{Name} attacks {target.Name} for {AttackPower} damage!");
        target.TakeDamage(AttackPower);
    } */

    public bool IsAlive() {  return Health > 0; }

   
}
