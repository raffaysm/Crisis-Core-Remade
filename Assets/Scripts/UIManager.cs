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
    public Image zackHealthBar;
    public Image zackManaBar;
    public Image zackLimitBar;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) && cm.isZackTurn == true)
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
        if (stats.zackHP >= 0)
        {
            HP.text = stats.zackHP.ToString();

            // fillAmount uses a 0 to 1 scale, so divide current HP by max HP
            if (zackHealthBar != null)
            {
                zackHealthBar.fillAmount = (float)stats.zackHP / stats.maxZackHP;
            }
        }
        else
        {
            HP.text = "0";
            if (zackHealthBar != null)
            {
                zackHealthBar.fillAmount = 0f;
            }
        }
        // No HP overcapping
        if (stats.zackHP > stats.maxZackHP)
        {
            stats.zackHP = stats.maxZackHP;
        }

        // Minimum MP to 0
        if (stats.zackMP >= 0)
        {
            MP.text = stats.zackMP.ToString();
            if (zackManaBar != null)
            {
                zackManaBar.fillAmount = (float)stats.zackMP / stats.maxZackMP;
            }
        }
        else
        {
            MP.text = "0";
            if (zackManaBar != null)
            {
                zackManaBar.fillAmount = 0f;
            }
        }

        //No Limit Overcapping
        stats.zackLimit = (int)(((float)stats.zackDamageTaken / stats.limitRequirement) * 100);

        if (stats.zackLimit < 100)
        {
            Limit.text = stats.zackLimit.ToString() + "%";
            if (zackLimitBar != null)
            {
                zackLimitBar.fillAmount = (float)stats.zackLimit / 100f;
            }
            am.limitFillPlayed = false;
        }
        else
        {
            Limit.text = "100%";
            if (am.limitFillPlayed == false)
            {
                if (zackLimitBar != null)
                {
                    zackLimitBar.fillAmount = 100f;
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
    public void zackAttack()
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

    public void zackMagic()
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

    public void zackLimit()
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

    public void ZackTurn()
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
