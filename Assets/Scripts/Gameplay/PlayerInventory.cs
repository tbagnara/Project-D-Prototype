using UnityEngine;
using System;
using UnityEngine.UIElements;
using Unity.VisualScripting;
public class PlayerInventory : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Light flashlight1;
    [SerializeField] private GameObject rock;
    [SerializeField] private Transform playerCamera;
    public event Action OnFail;
    public event Action<int> SlotChanged;
    public event Action<int> StoneThrown;
    public event Action<float> LanternFuseChanged;

    [Header("Inventory Values")]
    private int slot = 1;
    private int numberOfStones = 20;
    public float batteryLife = 1000;

    void Start()
    {
        SlotChanged?.Invoke(slot);
        StoneThrown?.Invoke(numberOfStones);
        LanternFuseChanged?.Invoke(batteryLife);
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
                    OnOffFlashlight();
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

    void OnOffFlashlight()
    {
        if (batteryLife <= 0) return;
        if (!flashlight1.isActiveAndEnabled)
        {
            AudioManager.Instance.PlayerSoundEffect(AudioManager.Instance.lightLantern);
        }
        flashlight1.enabled = !flashlight1.isActiveAndEnabled;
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
        if (batteryLife < 0)
        {
            batteryLife = 0;
            return;
        }
        if (flashlight1.isActiveAndEnabled) 
        {
            batteryLife -= Time.deltaTime/4;
            LanternFuseChanged?.Invoke(batteryLife);
        }
        if (batteryLife <= 0)
        {
            flashlight1.enabled = false;
            OnFail?.Invoke();
        }
    }

    public bool flashLightOn()
    {
        return flashlight1.isActiveAndEnabled;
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
        return batteryLife;
    }

}
