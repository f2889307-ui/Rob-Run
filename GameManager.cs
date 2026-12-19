using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController Player { get; private set; }
    public int DirtyMoney { get; private set; }
    public int BankMoney { get; private set; }
    public int WeaponLevel { get; private set; }
    public int ArmorLevel { get; private set; }
    public int MaxHealth { get; private set; }
    public int Health { get; private set; }
    public bool AlarmActive { get; private set; }

    private const string BankKey = "RRM_Bank";
    private const string WeaponKey = "RRM_Weapon";
    private const string ArmorKey = "RRM_Armor";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BankMoney = PlayerPrefs.GetInt(BankKey, 0);
        WeaponLevel = Mathf.Max(1, PlayerPrefs.GetInt(WeaponKey, 1));
        ArmorLevel = Mathf.Max(1, PlayerPrefs.GetInt(ArmorKey, 1));
        MaxHealth = 100 + (ArmorLevel - 1) * 40;
        Health = MaxHealth;
    }

    private void Start()
    {
        Player = FindObjectOfType<PlayerController>();
        RefreshUI();
    }

    public void RegisterPlayer(PlayerController player) { Player = player; }

    public void AddDirtyMoney(int amount)
    {
        DirtyMoney += Mathf.Max(0, amount);
        RefreshUI();
    }

    public void StartAlarm()
    {
        AlarmActive = true;
        RefreshUI();
    }

    public void LaunderMoney()
    {
        if (DirtyMoney <= 0) return;
        BankMoney += DirtyMoney;
        DirtyMoney = 0;
        SaveProgress();
        RefreshUI();
    }

    public void DamagePlayer(int amount)
    {
        if (Health <= 0) return;
        Health -= Mathf.Max(0, amount);
        if (Health <= 0) PlayerDied();
        RefreshUI();
    }

    public void HealPlayer(int amount)
    {
        Health = Mathf.Min(MaxHealth, Health + Mathf.Max(0, amount));
        RefreshUI();
    }

    private void PlayerDied()
    {
        DirtyMoney = 0;
        AlarmActive = false;
        Health = MaxHealth;
        if (Player != null)
        {
            Player.SetMask(false);
            Player.ResetToSpawn();
        }
        RefreshUI();
    }

    public void BuyWeapon()
    {
        int price = WeaponLevel * 500;
        if (BankMoney < price) return;
        BankMoney -= price;
        WeaponLevel++;
        SaveProgress();
        RefreshUI();
    }

    public void BuyArmor()
    {
        int price = ArmorLevel * 400;
        if (BankMoney < price) return;
        BankMoney -= price;
        ArmorLevel++;
        MaxHealth = 100 + (ArmorLevel - 1) * 40;
        Health = MaxHealth;
        SaveProgress();
        RefreshUI();
    }

    public int CurrentDamage()
    {
        return 25 + (WeaponLevel - 1) * 15;
    }

    public void Interact()
    {
        if (Player == null) return;

        SafeRobbery[] targets = FindObjectsOfType<SafeRobbery>();
        SafeRobbery nearest = null;
        float best = 3.2f;

        foreach (SafeRobbery target in targets)
        {
            float d = Vector3.Distance(Player.transform.position, target.transform.position);
            if (d <= best)
            {
                best = d;
                nearest = target;
            }
        }

        if (nearest != null) nearest.Interact();
    }

    public void RefreshUI()
    {
        if (UIManager.Instance != null) UIManager.Instance.Refresh();
    }

    private void SaveProgress()
    {
        PlayerPrefs.SetInt(BankKey, BankMoney);
        PlayerPrefs.SetInt(WeaponKey, WeaponLevel);
        PlayerPrefs.SetInt(ArmorKey, ArmorLevel);
        PlayerPrefs.Save();
    }
}
