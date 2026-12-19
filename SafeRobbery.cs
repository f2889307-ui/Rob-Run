using System.Collections;
using UnityEngine;

public class SafeRobbery : MonoBehaviour
{
    public enum InteractionType { Safe, LaunderingTable, WeaponShop, ArmorShop }

    public InteractionType interactionType = InteractionType.Safe;
    public int reward = 500;
    public float robberyDuration = 3f;

    private bool busy;
    private bool robbed;
    private Renderer cachedRenderer;
    private Color originalColor;

    private void Awake()
    {
        cachedRenderer = GetComponent<Renderer>();
        if (cachedRenderer != null) originalColor = cachedRenderer.material.color;
    }

    public void Interact()
    {
        if (GameManager.Instance == null || busy) return;

        switch (interactionType)
        {
            case InteractionType.Safe:
                if (robbed || GameManager.Instance.Player == null ||
                    !GameManager.Instance.Player.WearingMask) return;
                StartCoroutine(RobberyRoutine());
                break;
            case InteractionType.LaunderingTable:
                GameManager.Instance.LaunderMoney();
                break;
            case InteractionType.WeaponShop:
                GameManager.Instance.BuyWeapon();
                break;
            case InteractionType.ArmorShop:
                GameManager.Instance.BuyArmor();
                break;
        }
    }

    private IEnumerator RobberyRoutine()
    {
        busy = true;
        GameManager.Instance.StartAlarm();
        SetColor(Color.yellow);

        float elapsed = 0f;
        while (elapsed < robberyDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        GameManager.Instance.AddDirtyMoney(reward);
        robbed = true;
        SetColor(Color.gray);
        busy = false;
    }

    private void SetColor(Color color)
    {
        if (cachedRenderer != null) cachedRenderer.material.color = color;
    }
}
