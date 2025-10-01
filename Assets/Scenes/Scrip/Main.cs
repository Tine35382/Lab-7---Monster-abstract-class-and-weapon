using System.Collections.Generic;
using UnityEngine;

public enum MonsterType
{
    Dragon = 0,
    Ore = 1,
    Goblin = 2
}


public class Main : MonoBehaviour
{
    public Hero hero;
    public List<Monster> monsterPrefabs;
    public List<Monster> monsters = new List<Monster>();
    private Monster currentMonster;

    public List <Weapons> WeaponsPrefabs;

    void Start()
    {
        Weapons club = Instantiate(WeaponsPrefabs[0],new  Vector3(-3,-1,0),Quaternion.identity );
        Weapons gun = Instantiate(WeaponsPrefabs[1], new Vector3(-1, -1, 0), Quaternion.identity);
        Weapons knife = Instantiate(WeaponsPrefabs[2], new Vector3(1, -1, 0), Quaternion.identity);
        Weapons sword = Instantiate(WeaponsPrefabs[3], new Vector3(3, -1, 0), Quaternion.identity);

        club.InitializeWeapon("club", 3);
        gun.InitializeWeapon("gun", 30);
        knife.InitializeWeapon("knife", 10);
        sword.InitializeWeapon("sword", 20);


        // Initialize Hero
        hero.Init("Knight", 100, 20);
        hero.ShowStat();

        

        /*SpawnMonster(MonsterType.Dragon);
        SpawnMonster(MonsterType.Ore);
        SpawnMonster(MonsterType.Goblin);*/

        Monster dragonObj = Instantiate(monsterPrefabs[0]);
        Dragon dragon1 = dragonObj.GetComponent<Dragon>();
        if (dragon1 != null) 
        {
            dragon1.InitializeDragon("Golden Dragon");
        }
        monsters.Add(dragon1);

        Monster OreObj = Instantiate(monsterPrefabs[1]);
        Ore Ore1 = OreObj.GetComponent<Ore>();
        if (Ore1 != null)
        {
            Ore1.InitializeOre("Red Ore");
        }
        monsters.Add(Ore1);

        Monster GoblinObj = Instantiate(monsterPrefabs[2]);
        Goblin Goblin1 = GoblinObj.GetComponent<Goblin>();
        if (Goblin1 != null)
        {
            Goblin1.InitializeGoblin("Green Goblin");
        }
        monsters.Add(Goblin1);


        /*
         * 
       
        // Instantiate Monsters
        currentMonster = Instantiate(monsterPrefabs[0]);
        currentMonster.Init("Monster-1", 150, 10, 50);
        monsters.Add(currentMonster);

        currentMonster = Instantiate(monsterPrefabs[1]);
        currentMonster.Init("Monster-2", 180, 15, 70);
        monsters.Add(currentMonster);

        currentMonster = Instantiate(monsterPrefabs[2]);
        currentMonster.Init("Monster-3", 200, 20, 100);
        monsters.Add(currentMonster);

        */

        // Show stats for all monsters
        foreach (var monster in monsters)
        {
            monster.ShowStat();
            monster.Roar();
        }



        // Battle example
        Debug.Log("------------------Battle begins!-----------------------");

        // Hero attacks the first monster
        currentMonster = monsters[0];
        hero.Attack(currentMonster, 10);
        currentMonster.ShowStat();

        // Monster attacks Hero
        currentMonster.Attack(hero);
        hero.ShowStat();


        Debug.Log("------------------Battle begins!-----------------------");
        hero.EqipWeapon(sword);
        dragon1.EqipWeapon(gun);
        Goblin1.EqipWeapon(knife);
        Ore1.EqipWeapon(club);

        hero.Attack(dragon1, hero.EquippedWeapon);

        foreach (Monster mon in monsters)
        {
            mon.Attack(hero , mon.EquippedWeapon); 
        }

    }

    public void SpawnMonster(MonsterType monsterType)
    {
        Monster monsterPrefab = monsterPrefabs[(int)monsterType];

        Monster monsterObj = Instantiate(monsterPrefab);

        monsterObj.Init(monsterType.ToString(), 100, 10, 50); 
        monsters.Add(monsterObj);
    }

}
