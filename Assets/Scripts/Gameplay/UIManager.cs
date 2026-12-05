using System;
using System.Collections.Generic;
using System.Data;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private GameManager gameManager;

    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI lanternLifeText;
    [SerializeField] private TextMeshProUGUI numberOfStonesText;
    [SerializeField] private Slider sanitySlider;

    [Header("List of inventory slots")]
    [SerializeField] private List<Image> icons;
    
    [Header("Colors")]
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
    void UpdateSanitySlider(float value)    // Updates sanity slider value: listens for sanity values changed in GameManager
    {
        sanitySlider.value = value;
    }
    void UpdateSlotUI(int slot) // Updates slot color: called when slot changes in PlayerInventory
    {
        foreach (Image img in icons)
        {
            if (img != null)
            {
                img.color = unSelectedColor;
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
        }
    }

    void UpdateStonesAmount(int stones) // Updates number of stones text: listens for chagnes in PlayerInventory
    {
        numberOfStonesText.text = "x" + stones;
    }
    void UpdateLanternFuse(float remaining, float fullAmount)   // Updates lantern fuse size text: listens for changes in PlayerInventory
    {
        lanternLifeText.text = Mathf.Ceil(remaining / fullAmount * 100) + "%";
    }

}
