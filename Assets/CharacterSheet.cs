using UnityEngine;

public class CharacterSheet : MonoBehaviour
{
    [SerializeField] public string characterName = "Player";
    [SerializeField] public int proficiencyBonus = 2;
    [SerializeField] public bool usingFinesseWeapon = false;
    [SerializeField] public int STR = 3;
    [SerializeField] public int DEX = 1;                            

    void Start()
    {
      
        int hitModifier = CalculateHitModifier();

        //Format the hit modifier to show + for positive numbers
        string modifierString = hitModifier >= 0 ? "+" + hitModifier.ToString() : hitModifier.ToString();

        //Display the hit modifier
        Debug.Log(characterName + "'s hit modifier is " + modifierString);

        
        int enemyAC = Random.Range(10, 21);

        
        int d20Roll = Random.Range(1, 21);

        
        int totalRoll = d20Roll + hitModifier;

        
        Debug.Log("Enemy AC is " + enemyAC);
        Debug.Log(characterName + " rolled a " + d20Roll);

        //Tells whether attack hits or misses
        if (totalRoll >= enemyAC)
        {
            Debug.Log(characterName + " hits the enemy!");
        }
        else
        {
            Debug.Log(characterName + " misses the enemy.");
        }
    }

    //Calculates the hit modifier
    int CalculateHitModifier()
    {
       
        int abilityModifier = usingFinesseWeapon ? Mathf.Max(STR, DEX) : STR;

        
        return abilityModifier + proficiencyBonus;
    }
}
