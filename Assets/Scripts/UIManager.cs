using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Scripts")]
    CombatManager cm;
    CharacterStatsManager stats;
    AudioManager am;

    [Header("Menus")]
    public GameObject battleMenu;
    public GameObject gameOverMenu;
    public GameObject attackMenu;
    public GameObject magicMenu;
    public GameObject limitMenu;
    public Image gameOverImage;
    public Image winImage;

    public GameObject attackButtonArrow;
    public GameObject magicButtonArrow;
    public GameObject limitButtonArrow;
    public GameObject exit;
    public GameObject win;
    public Button attackButton;
    public Button magicButton;
    public Button limitButton;
    public TMP_Text HP;
    public TMP_Text MP;
    public TMP_Text Limit;
    public Image cloudHealthBar;
    public Image cloudManaBar;
    public Image cloudLimitBar;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) && cm.isCloudTurn == true)
        {
            attackMenu.SetActive(false);
            magicMenu.SetActive(false);
            limitMenu.SetActive(false);
            attackButtonArrow.SetActive(false);
            magicButtonArrow.SetActive(false);
            limitButtonArrow.SetActive(false);
            attackButton.GetComponent<EventTrigger>().enabled = true;
            magicButton.GetComponent<EventTrigger>().enabled = true;
            limitButton.GetComponent<EventTrigger>().enabled = true;
            attackButton.interactable = true;
            magicButton.interactable = true;
            limitButton.interactable = true;

        }

        // minimum HP to 0
        if (stats.cloudHP >= 0)
        {
            HP.text = stats.cloudHP.ToString();

            // fillAmount uses a 0 to 1 scale, so divide current HP by max HP
            if (cloudHealthBar != null)
            {
                cloudHealthBar.fillAmount = (float)stats.cloudHP / stats.maxCloudHP;
            }
        }
        else
        {
            HP.text = "0";
            if (cloudHealthBar != null)
            {
                cloudHealthBar.fillAmount = 0f;
            }
        }
        // No HP overcapping
        if (stats.cloudHP > stats.maxCloudHP)
        {
            stats.cloudHP = stats.maxCloudHP;
        }

        // Minimum MP to 0
        if (stats.cloudMP >= 0)
        {
            MP.text = stats.cloudMP.ToString();
            if (cloudManaBar != null)
            {
                cloudManaBar.fillAmount = (float)stats.cloudMP / stats.maxCloudMP;
            }
        }
        else
        {
            MP.text = "0";
            if (cloudManaBar != null)
            {
                cloudManaBar.fillAmount = 0f;
            }
        }

        //No Limit Overcapping
        stats.cloudLimit = (int)(((float)stats.cloudDamageTaken / stats.limitRequirement) * 100);

        if (stats.cloudLimit < 100)
        {
            Limit.text = stats.cloudLimit.ToString() + "%";
            if (cloudLimitBar != null)
            {
                cloudLimitBar.fillAmount = (float)stats.cloudLimit / 100f;
            }
            am.limitFillPlayed = false;
        }
        else
        {
            Limit.text = "100%";
            if (am.limitFillPlayed == false)
            {
                if (cloudLimitBar != null)
                {
                    cloudLimitBar.fillAmount = 100f;
                }
                am.PlaySFX(am.limitFill, 0.5f);
                am.PlaySFX(am.limitFill2, 1f);
                am.limitFillPlayed = true;
            }
        }
    }
    public void BattleMenu(bool battle)
    {
        battleMenu.SetActive(battle);
    }

    public void GameOverMenu(bool gameover)
    {
        gameOverMenu.SetActive(gameover);
    }
    public void CloudAttack()
    {
        attackMenu.SetActive(true);
        magicMenu.SetActive(false);
        limitMenu.SetActive(false);
        attackButton.interactable = false;
        magicButton.interactable = false;
        limitButton.interactable = false;
        attackButton.GetComponent<EventTrigger>().enabled = false;
        magicButton.GetComponent<EventTrigger>().enabled = false;
        limitButton.GetComponent<EventTrigger>().enabled = false;

    }

    public void CloudMagic()
    {
        magicMenu.SetActive(true);
        attackMenu.SetActive(false);
        limitMenu.SetActive(false);
        attackButton.interactable = false;
        magicButton.interactable = false;
        limitButton.interactable = false;
        attackButton.GetComponent<EventTrigger>().enabled = false;
        magicButton.GetComponent<EventTrigger>().enabled = false;
        limitButton.GetComponent<EventTrigger>().enabled = false;
    }

    public void CloudLimit()
    {
        limitMenu.SetActive(true);
        attackMenu.SetActive(false);
        magicMenu.SetActive(false);
        attackButton.interactable = false;
        magicButton.interactable = false;
        limitButton.interactable = false;
        attackButton.GetComponent<EventTrigger>().enabled = false;
        magicButton.GetComponent<EventTrigger>().enabled = false;
        limitButton.GetComponent<EventTrigger>().enabled = false;
    }
    public void LockMenuForAction()
    {
        // Close all sub-menus
        attackMenu.SetActive(false);
        magicMenu.SetActive(false);
        limitMenu.SetActive(false);

        // Force pointers to turn off

        // Disable main buttons and triggers completely
        attackButton.interactable = false;
        magicButton.interactable = false;
        limitButton.interactable = false;

        attackButton.GetComponent<EventTrigger>().enabled = false;
        magicButton.GetComponent<EventTrigger>().enabled = false;
        limitButton.GetComponent<EventTrigger>().enabled = false;
    }

    public void CloudTurn()
    {
        attackButton.interactable = true;
        magicButton.interactable = true;
        limitButton.interactable = true;
        attackButton.GetComponent<EventTrigger>().enabled = true;
        magicButton.GetComponent<EventTrigger>().enabled = true;
        limitButton.GetComponent<EventTrigger>().enabled = true;
    }

    public void SephirothTurn()
    {
        attackButton.interactable = false;
        magicButton.interactable = false;
        limitButton.interactable = false;
        attackButton.GetComponent<EventTrigger>().enabled = false;
        magicButton.GetComponent<EventTrigger>().enabled = false;
        limitButton.GetComponent<EventTrigger>().enabled = false;
    }
}
