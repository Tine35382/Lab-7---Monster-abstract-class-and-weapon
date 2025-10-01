using UnityEngine;

public class Weapons : MonoBehaviour
{
    public string WeaponName { get; private set; }

    public int BonusDamage { get; private set; }


    public void InitializeWeapon (string name , int danageValue)
    {
        WeaponName = name;
        BonusDamage = danageValue;
        
    }

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
}
