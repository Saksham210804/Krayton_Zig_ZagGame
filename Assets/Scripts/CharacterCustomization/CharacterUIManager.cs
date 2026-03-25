using UnityEngine;
using UnityEngine.UI;

public class CharacterUIManager : MonoBehaviour
{
    public CustomizationManager customizationManager;
    public Dropdown hairDropdown;
    public Dropdown clothesDropdown;
    public Dropdown bootsDropdown;
    public Dropdown skinDropdown;

    void Start()
    {
        hairDropdown.onValueChanged.AddListener(delegate { OnHairChange(); });
        clothesDropdown.onValueChanged.AddListener(delegate { OnClothesChange(); });
        bootsDropdown.onValueChanged.AddListener(delegate { OnBootsChange(); });
        skinDropdown.onValueChanged.AddListener(delegate { OnSkinChange(); });
    }

    void OnHairChange()
    {
        customizationManager.ChangeHair(hairDropdown.value);
    }

    void OnClothesChange()
    {
        customizationManager.ChangeClothes(clothesDropdown.value);
    }

    void OnBootsChange()
    {
        customizationManager.ChangeBoots(bootsDropdown.value);
    }

    void OnSkinChange()
    {
        customizationManager.ChangeSkinColor(skinDropdown.value);
    }
}