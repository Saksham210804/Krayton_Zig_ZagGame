using UnityEngine;


public class CharacterModel : MonoBehaviour
{
    [Header("Gameobjects")]
    [SerializeField] private GameObject[] characterModels;


    [SerializeField]
    Vector3 pos;




    private void Awake()
    {
        if (CharacterSelectionSaveManager.instance.characterUnlocked[CharacterSelectionSaveManager.instance.currentCharacter] == true)
        {
            ChooseCharacter(CharacterSelectionSaveManager.instance.currentCharacter);
        }

        else
        {
            ChooseCharacter(0);
        }
       

    }
    private void ChooseCharacter(int _index)
    {
        if (_index == 19)
        {
             pos = new Vector3(0, -1.14f, 0);

        }
        else
        {
             pos = new Vector3(0, 2.25f, 0);

        }
        Instantiate(characterModels[_index], transform.position + pos, Quaternion.identity, transform);
       
    }
  
  

}
