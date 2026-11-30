using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TextMeshProUGUI batteryLifeText;
    [SerializeField] private TextMeshProUGUI numberOfStonesText;
    [SerializeField] private Slider sanitySlider;
    [SerializeField] private List<Image> icons;
    private Color selectedColor = new Color32(255,255,255,100);
    private Color unSelectedColor = new Color32(160,160,160,100);

    void OnEnable()
    {
        playerInventory.SlotChanged += UpdateSlotUI;   
        gameManager.SanityChanged += UpdateSanitySlider;
        playerInventory.StoneThrown += UpdateStonesAmount;
        playerInventory.LanternFuseChanged += UpdateLanternFuse;
    }
    void OnDisable()
    {
        playerInventory.SlotChanged -= UpdateSlotUI;   
        gameManager.SanityChanged -= UpdateSanitySlider;
        playerInventory.StoneThrown -= UpdateStonesAmount;
        playerInventory.LanternFuseChanged -= UpdateLanternFuse;
    }
    void Start()
    {
        
    }
    void UpdateSanitySlider(float value)    // Updates sanity slider value: listens for sanity values changed in GameManager
    {
        sanitySlider.value = value;
    }
    void UpdateSlotUI(int slot) // Updates slot color: listens for slot changes in PlayerInventory
    {
        foreach (Image img in icons)
        {
            if (img != null)
            {
                img.color = unSelectedColor;
                Debug.Log($"Changed color of {img.name} to {unSelectedColor}");
            }
        }
        string targetName = slot switch
        {
            1 => "LanternIcon",
            2 => "RocksIcon",
            _ => string.Empty
        };
        
        
        Image selectedImage = icons.Find(image => image != null && image.name == targetName);
        if (selectedImage != null)
        {
            selectedImage.color = selectedColor;
            Debug.Log($"Changed color of {selectedImage.name} to {selectedColor}");
        }
    }

    void UpdateStonesAmount(int stones) // Updates number of stones text: listens for chagnes in PlayerInventory
    {
        numberOfStonesText.text = "x" + stones;
    }
    void UpdateLanternFuse(float val)   // Updates lantern fuse size text: listens for changes in PlayerInventory
    {
        batteryLifeText.text = Mathf.Ceil(val/10) + "%";
    }

}
