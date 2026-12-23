using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
namespace CSharpPracticeRPG
{
    public class NPC //Catch-all class for Inheritance
    {
        public string Name { get; private set; } //Pascal case for Encapsulated vars. Use Ctrl+ H to find and replace
        public int AtkPower { get; private set; }
        public int MaxHP { get; private set; }
        private int _hp; //WE MANUALLY ENCAP HP BECAUSE IT HAS RULES FOR CLAMPING
        public int Hp
        {
            get { return _hp; }
            set { _hp = Math.Clamp(value, 0, MaxHP);  }
        }
        public int Defense { get; private set; }

        public NPC(string Name, int AtkPower, int Hp, int Defense, int MaxHP)
        {
            this.MaxHP = MaxHP; //You initialize this first because the get-setter is depe
            this.Name = Name;
            this.AtkPower = AtkPower;
            this.Hp = Hp;
            this.Defense = Defense;
        }
        public virtual void TakeDamage(int dmgAmount) => this.Hp -=dmgAmount;
        public virtual void HealHp(int healAmount, int MaxHP) => this.Hp +=healAmount;
        public virtual int CalculateDamage(NPC target)
        {
            return this.AtkPower - target.Defense;
        }
        public virtual void Attack(NPC target)
        {
            int damageDealt = CalculateDamage(target);
            target.Hp -= damageDealt;
        }
    }
    public class Playable : NPC
    {
        public Playable(string Name, int AtkPower, int Hp, int Defense, int MaxHP) : base(Name, AtkPower, Hp, Defense, MaxHP) //This is a CONSTRUCTOR that inherits from parent constructor!
        { //The innards of this constructor is inherited from Parent
        }
        public override int CalculateDamage(NPC target) //Change the calc 
        {
            return Math.Max(0, this.AtkPower - target.Defense/2);
        }

    } 
    public class Enemy :NPC
    {
        public Enemy(string Name, int AtkPower, int Hp, int Defense, int MaxHP) : base(Name, AtkPower, Hp, Defense,MaxHP)
        {
        }
    }
    public class Slime : Enemy
    {
        public Slime (string Name, int MaxHP, int AtkPower, int Defense) :base (Name, AtkPower,MaxHP,Defense,MaxHP) //You let the Hp field be MaxHP, and hide the Hp field when you make a slime
        {
        }
    }
    public class Construct: Enemy
    {
        public Construct (string Name, int MaxHP, int AtkPower) : base(Name, AtkPower, MaxHP, 30,MaxHP) //30 is Magic number
        {

        }
    }
    public class Invincibles : Enemy
    {
        public Invincibles(string Name) : base(Name, 9999999, 9999999, 9999999, 9999999)
        {

        }
    }
    public class Item
    {
        public string Name;
        public int amount;

        public Item(string Name, int amount)
        {
            this.Name = Name;
            this.amount = amount;
        }


    }
    /*public class ListInventory //Because Inventory manages stuffs and is important
    {
        public List<Item> inventory;
        public int MaxCapacity;
        
        public ListInventory(int capacity) //Inventory already exists in the Class and should not be edited, so dont put it as Para
        {
            this.MaxCapacity = capacity;
            this.inventory = new List<Item>(); //TODO: continue the exercise
        }

        public void AddItem (Item item,  int amount)
        {
            for(int i = 0; i < amount; i++)
            {
                inventory.Add(item);    
            }
        }
        public Item findItem(string itemName)
        {
            Item foundObject = null;
            foreach(Item item in inventory)
            {
                if(itemName == item.Name)
                {
                    foundObject = item;
                }
            }
            return foundObject;
        }
        public void RemoveItem(string itemName) //Search by item Name!
        {
            Item foundObject = findItem(itemName);
            inventory.Remove(foundObject);
        }
        public void ReadList()
        {
            foreach(Item i in inventory)
            {
                Console.WriteLine(i.Name);
            }
        }
    }*/
    public class Inventory
    {
        public Dictionary<string, int> inventory = new(); //Dict key should be primitive so it can be easier to compare and do logical stuffs with it, not a custom obj

        public void AddItem(string item, int amount)
        {
            bool isInInventory = inventory.TryGetValue(item, out int amountItem); //This is to out the amount
            if(isInInventory)
            {
                inventory[item] = inventory[item] + amount;
            }
            else
            {
                inventory.Add(item, amount);
            }
        }
        public void PrintItem()
        {
            foreach(KeyValuePair<string, int> item in inventory)
            {
                Console.WriteLine($"{item.Key}: x{item.Value}");
            }
        }
    }
    public class StatSheet
    {
        public Dictionary<string, int> stats = new Dictionary<string, int>();
        //We dont need Constructor because we already declared that dictionary. 

        public void AddStatField(string statName, int value) => stats.Add(statName, value);
        public void PrintStat() //Remember, methods in Class can view everything including that dict, so no need for passing a para
        {
            foreach(KeyValuePair<string, int> stat in stats)
            {
                Console.WriteLine($"{stat.Key}: {stat.Value}"); //Remember accesing the element, not the whole dict
            }
        }
        public void UpdateStat(string statName, int value)
        {
            stats[statName] = value;
            Console.WriteLine($"Updated {statName} to {value}");
        }
        public int StatLookup(string statName)
        {
            int value;
            bool isInStatSheet = stats.TryGetValue(statName, out value);
            if(isInStatSheet)
            {
                Console.WriteLine($"{statName} exists with value {value}");
                return value;
            }
            else
            {
                Console.WriteLine($"Stat \"{statName}\" not found");
                return -1; //This is bad if the stat can go beyond -1!
            }
   
        }

    }
    internal class Program
    {
        private static Random dice = new Random(); //For randomness.
        public static int ReadStat(string prompt)
        {
            bool isValidStat = false;
            int stat = 0; //Initialize the stat
            while (isValidStat == false)
            {
                Console.Write(prompt);
                isValidStat = int.TryParse(Console.ReadLine(), out stat);
                //remember: stat exists only in the scope of the While loop. There's no Update to help you here
                if(isValidStat == false)
                {
                    Console.WriteLine("Format error. Please try again: "); //Error log
                }
            }
            return stat; //Scope!
        }
        public static bool isCritCheck(int critChance)
        {
            bool isCrit = false;
            if (dice.Next(1, 101) < critChance)
            {
                isCrit = true;
            }
            return isCrit;
        }
        public static int Attack (int Defense, int attackPower, int critChance) //Damage dealt
        {
            int attack;
            attack = attackPower - Defense;
            if (attack < 0)
            {
                attack = 1;
            }
            if(isCritCheck(critChance)) //20% rate
            {
                attack = attack * 2;
                Console.WriteLine("CRIT!");
            }
            return attack;
        }
        public static int RemainingHealth(int health, int damageTaken)
        {
            int remainingHealth = Math.Max(0, health-damageTaken); //Shortcut for If check
            return remainingHealth;
        }
        public static bool IsValidAction(string choice)
        {
            if (choice == "a" || choice == "h")
            {
                return true; //Fuck my uni's """"flag"""" method. 
            }
            return false; //I LOVE RETURN I LOVE RETURN 
        }
        public static void RunBattle(Playable player, Enemy enemy)
        {
            int roundCount = 1;
            while(player.Hp > 0 && enemy.Hp >0)
            {
                Console.WriteLine($"Round {roundCount}");
                Console.WriteLine("Choose your action, h= heal, a = attack:  ");
                string choice = Console.ReadLine().ToLower(); //This is a flawed decision, but enough for a beginner
                if (!IsValidAction(choice))
                {
                    continue; //Go back to the start of the loop.
                }
                if(choice == "h")
                {
                    player.HealHp(250, 500);
                    Console.WriteLine($"You healed 250HP, your current Hp is {player.Hp}");
                }
                if(choice == "a")
                {
                    player.Attack(enemy);
                    Console.WriteLine($"You attacked for {player.CalculateDamage(enemy)} DMG. The enemy's Hp is currently {enemy.Hp} Hp");
                    if (enemy.Hp <= 0)
                    {
                        Console.WriteLine("You won!");
                        break;
                    }

                }
                enemy.Attack(player);
                Console.WriteLine($"The enemy attacked for {enemy.CalculateDamage(player)} DMG. Your Hp is currently {player.Hp}");
                if (player.Hp <= 0)
                {
                    Console.WriteLine("You lose!");
                    break;
                }
                roundCount++;

            }
        }

        static void Main(string[] args) 
        {
            /*Playable player = new Playable("Lorem Ipsum", 150, 500, 20);
            Enemy slime = new Enemy("Suspicious Slime", 90, 1000, 15);
            //RunBattle(player, slime);
            Inventory playerInventory = new Inventory(60); //Magic capacity number to test
            Item sword = new Item("Sword", 1);
            Item potion = new Item("Potion", 2);
            playerInventory.AddItem(sword, 1);
            playerInventory.AddItem(potion, 2);
            playerInventory.ReadList();
            playerInventory.RemoveItem("Potion");
            playerInventory.ReadList();*/

            StatSheet statSheet = new StatSheet();
            Invincibles dungeonGuardian = new Invincibles("dungeonGuardian");
            statSheet.AddStatField("Hp", 400);
            statSheet.AddStatField("Defense", 190);
            statSheet.AddStatField("Aggro", 0);
            statSheet.PrintStat();
            statSheet.UpdateStat("Hp", 600);
            statSheet.StatLookup("DR");

        }
    }
}
