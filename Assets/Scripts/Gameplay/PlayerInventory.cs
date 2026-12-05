using UnityEngine;
using System;
using UnityEngine.UIElements;
using Unity.VisualScripting;
public class PlayerInventory : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Light lantern;
    [SerializeField] private GameObject rock;
    [SerializeField] private Transform playerCamera;
    public event Action OnFail;
    public event Action<int> SlotChanged;
    public event Action<int> StoneThrown;
    public event Action<float, float> LanternFuseChanged;

    [Header("Inventory Values")]
    private int slot = 1;
    private int numberOfStones = 20;
    private float lanternLifeAmount = 1000;
    public float lanternLife;
    


    void Start()
    {
        lanternLife = lanternLifeAmount;
        SlotChanged?.Invoke(slot);
        StoneThrown?.Invoke(numberOfStones);
        LanternFuseChanged?.Invoke(lanternLife, lanternLifeAmount);
    }

    
    void Update()
    {
        if (Time.timeScale == 0) return;
        ChangeSlot();
        UseItem();
        BatteryDrain();
    }

    void ChangeSlot()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            slot = 1;
            SlotChanged?.Invoke(slot);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            slot = 2;
            SlotChanged?.Invoke(slot);
        }
        
    }

    void UseItem()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0)) 
        {
            switch ( slot ) 
            {
                case 1: // Flashlight
                    OnOffLantern();
                    break;
                case 2: // Stones
                    if (numberOfStones > 0)
                    {
                        ThrowStone();
                        StoneThrown?.Invoke(numberOfStones);
                    }
                    break;
            }
        }
    }

    void OnOffLantern()
    {
        if (lanternLife <= 0) return;
        if (!lantern.isActiveAndEnabled)
        {
            AudioManager.Instance.PlayerSoundEffect(AudioManager.Instance.lightLantern);
        }
        lantern.enabled = !lantern.isActiveAndEnabled;
    }

    void ThrowStone()
    {
        if (numberOfStones <= 0) return;
        AudioManager.Instance.PlayerSoundEffect(AudioManager.Instance.stoneThrown);
        numberOfStones--;

        Vector3 currentPosition = playerCamera.position;
        Quaternion currentRotation = playerCamera.rotation;
        GameObject spawnedRock = Instantiate(rock, currentPosition, currentRotation);
        Rigidbody rb = spawnedRock.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = playerCamera.forward * 3; 
        }

    }

    void BatteryDrain()
    {
        if (lanternLife < 0)
        {
            lanternLife = 0;
            return;
        }
        if (lantern.isActiveAndEnabled) 
        {
            lanternLife -= Time.deltaTime;
            LanternFuseChanged?.Invoke(lanternLife, lanternLifeAmount);
        }
        if (lanternLife <= 0)
        {
            lantern.enabled = false;
            OnFail?.Invoke();
        }
    }

    public bool lanternLightOn()
    {
        return lantern.isActiveAndEnabled;
    }

    public int getSlot()
    {
        return slot;
    }

    public int getNumberOfStones()
    {
        return numberOfStones;
    }
    public float getLanternAmount()
    {
        return lanternLife;
    }

}
