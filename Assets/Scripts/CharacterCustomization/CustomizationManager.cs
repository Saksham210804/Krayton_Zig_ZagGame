using UnityEngine;

public class CustomizationManager : MonoBehaviour
{
    public GameObject[] hairstyles;
    public GameObject[] clothes;
    public GameObject[] boots;
    public Material[] skinMaterials;
    public MeshRenderer characterMesh;

    private int currentHairIndex = 0;
    private int currentClothesIndex = 0;
    private int currentBootsIndex = 0;
    private int currentSkinIndex = 0;

    public void ChangeHair(int index)
    {
        hairstyles[currentHairIndex].SetActive(false);
        currentHairIndex = index;
        hairstyles[currentHairIndex].SetActive(true);
    }

    public void ChangeClothes(int index)
    {
        clothes[currentClothesIndex].SetActive(false);
        currentClothesIndex = index;
        clothes[currentClothesIndex].SetActive(true);
    }

    public void ChangeBoots(int index)
    {
        boots[currentBootsIndex].SetActive(false);
        currentBootsIndex = index;
        boots[currentBootsIndex].SetActive(true);
    }

    public void ChangeSkinColor(int index)
    {
        currentSkinIndex = index;
        characterMesh.material = skinMaterials[currentSkinIndex];
    }
}


