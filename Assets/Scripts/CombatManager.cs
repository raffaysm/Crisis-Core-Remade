using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class CombatManager : MonoBehaviour
{
    public static CombatManager cm;
    public static AudioManager am;
    public string scene;
    public bool limitFillPlayed = false;
    public GameObject mainCamera;
    public GameObject zackWinCamera;
    public GameObject sephiWinCamera;
    public GameObject battleMenu;
    public GameObject gameOverMenu;
    public GameObject attackMenu;
    public GameObject magicMenu;
    public GameObject limitMenu;
    public GameObject attackButtonArrow;
    public GameObject magicButtonArrow;
    public GameObject limitButtonArrow;
    public GameObject exit;
    public GameObject win;
    public Image gameOverImage;
    public Image winImage;
    public Button attackButton;
    public Button magicButton;
    public Button limitButton;
    public TMP_Text HP;
    public TMP_Text MP;
    public TMP_Text Limit;
    public CloudBattleMovement cloudBattle;
    public SephirothBattleMovement sephiBattle;
    public Animator cloudAnimator;
    public Animator sephiAnimator;
    private int maxCloudHP = 777;
    public int cloudHP = 777;
    public int maxCloudMP = 77;
    public int cloudMP = 77;
    public int limitRequirement = 1000;
    public int cloudLimit = 0;
    public int cloudDamageTaken = 0;
    public int sephiHP = 1000;
    public int sephiMaxHP = 1000;
    public int sephiMP = 100;
    public bool isCloudTurn = false;
    public Image cloudHealthBar;
    public Image cloudManaBar;
    public Image cloudLimitBar;
    public GameObject sephiDamageTextPrefab;
    public GameObject zackDamageTextPrefab;
    public GameObject cureTextPrefab;
    public Transform sephiTextSpawn; // Where the text appears on Sephiroth
    public Transform zackTextSpawn; // Where the text appears on Sephiroth
    public Transform cureTextSpawn; // Where the text appears on Sephiroth

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        cm = this;
        am.PlayBGM(true, true);
        cm.mainCamera.SetActive(true);
        cm.zackWinCamera.SetActive(false);
        cm.sephiWinCamera.SetActive(false);
    }
    void Start()
    {
        cloudBattle = FindAnyObjectByType<CloudBattleMovement>();
        Invoke("ActivatingCombatMode", 0.5f);
        Invoke("BattleMenu", 4.375f);
    }

    void BattleMenu()
    {
        battleMenu.SetActive(true);
        Combat(true, false);
    }
    void ActivatingCombatMode()
    {
        if(am.sounds != null)
        {
            am.sounds.PlayOneShot(am.start, 0.5f);
        }
    }

    public void Exit()
    {
        SceneManager.LoadScene(scene);
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) && isCloudTurn == true)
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
        if (cloudHP >= 0)
        {
            HP.text = cloudHP.ToString();

            // fillAmount uses a 0 to 1 scale, so divide current HP by max HP
            if (cloudHealthBar != null)
            {
                cloudHealthBar.fillAmount = (float)cloudHP / maxCloudHP;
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
        if (cloudHP > maxCloudHP)
        {
            cloudHP = maxCloudHP;
        }

        // Minimum MP to 0
        if (cloudMP >= 0)
        {
            MP.text = cloudMP.ToString();
            if (cloudManaBar != null)
            {
                cloudManaBar.fillAmount = (float)cloudMP / maxCloudMP;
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
        cloudLimit = (int)(((float)cloudDamageTaken / limitRequirement) * 100);

        if (cloudLimit < 100)
        {
            Limit.text = cloudLimit.ToString() + "%";
            if (cloudLimitBar != null)
            {
                cloudLimitBar.fillAmount = (float)cloudLimit / 100f;
            }
            limitFillPlayed = false;
        }
        else
        {
            Limit.text = "100%";
            if(limitFillPlayed == false)
            {
                if (cloudLimitBar != null)
                {
                    cloudLimitBar.fillAmount = 100f;
                }
                am.sounds.PlayOneShot(am.limitFill, 0.5f);
                am.sounds.PlayOneShot(am.limitFill2, 1f);
                limitFillPlayed = true;
            }
        }
    }

    public void close()
    {
        Application.Quit();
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
    public void Combat(bool cloud = true, bool sephi = false)
    {
        if (cloud)
        {
            isCloudTurn = true;
            attackButton.interactable = true;
            magicButton.interactable = true;
            limitButton.interactable = true;
            attackButton.GetComponent<EventTrigger>().enabled = true;
            magicButton.GetComponent<EventTrigger>().enabled = true;
            limitButton.GetComponent<EventTrigger>().enabled = true;
        }

        if (sephi)
        {
            isCloudTurn = false;
            attackButton.interactable = false;
            magicButton.interactable = false;
            limitButton.interactable = false;
            attackButton.GetComponent<EventTrigger>().enabled = false;
            magicButton.GetComponent<EventTrigger>().enabled = false;
            limitButton.GetComponent<EventTrigger>().enabled = false;
        }
    }

    public void CloudWins()
    {
        sephiAnimator.SetBool("Dead", true);
        am.sounds.PlayOneShot(am.end);
        am.sounds.PlayOneShot(am.metalPipe, 0.2f);
        Invoke("Win", 3.5f);
    }

    void Win()
    {
        am.bgmSource.Stop();
        am.bgmSource.loop = false;
        am.bgmSource.PlayOneShot(am.victory);
        mainCamera.SetActive(false);
        zackWinCamera.SetActive(true);

        cloudAnimator.SetBool("Win", true);
        am.sounds.PlayOneShot(am.gongaga, 2f);

        battleMenu.SetActive(false);
        StartCoroutine(WinImage());
    }

    public void SephirothWins()
    {
        cloudAnimator.SetBool("Dead", true);
        am.sounds.PlayOneShot(am.dead);
        Invoke("GameOver", 3.5f);
    }

    void GameOver()
    {
        am.bgmSource.Stop();
        am.bgmSource.loop = false;
        am.bgmSource.PlayOneShot(am.youLose);
        mainCamera.SetActive(false);
        sephiWinCamera.SetActive(true);

        sephiAnimator.SetBool("Win", true);
        am.sounds.PlayOneShot(am.wellx3, 2f);
        am.sounds.PlayOneShot(am.sephiWin, 2f);

        battleMenu.SetActive(false);
        gameOverMenu.SetActive(true);

        StartCoroutine(GameOverImage());
    }
    IEnumerator GameOverImage()
    {
        // 1. Wait 3 seconds for Sephiroth's animation to finish
        yield return new WaitForSeconds(3f);

        // 2. Slowly increase the image alpha (transparency) from 0 to 1
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * 0.5f; // Change 0.5f to make it fade faster or slower
            gameOverImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
        exit.SetActive(true);
    }
    IEnumerator WinImage()
    {
        // 1. Wait 3 seconds for Sephiroth's animation to finish
        yield return new WaitForSeconds(3f);

        // 2. Slowly increase the image alpha (transparency) from 0 to 1
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * 0.5f; // Change 0.5f to make it fade faster or slower
            winImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
        win.SetActive(true);
    }
    public void SpawnZackDamageText(int zackDamageAmount)
    {
        // Spawns the prefab directly inside your chosen Canvas point
        GameObject zackText = Instantiate(sephiDamageTextPrefab, sephiTextSpawn);

        // Changes the text to the damage number
        zackText.GetComponent<TMP_Text>().text = zackDamageAmount.ToString();
    }
    public void SpawnSephiDamageText(int sephiDamageAmount)
    {
        // Spawns the prefab directly inside your chosen Canvas point
        GameObject sephiText = Instantiate(zackDamageTextPrefab, zackTextSpawn);

        // Changes the text to the damage number
        sephiText.GetComponent<TMP_Text>().text = sephiDamageAmount.ToString();
    }
    public void SpawnZackHealText(int cureAmount)
    {
        // Spawns the prefab directly inside your chosen Canvas point
        GameObject healText = Instantiate(cureTextPrefab, cureTextSpawn);

        // Changes the text to the damage number
        healText.GetComponent<TMP_Text>().text = cureAmount.ToString();
    }
}
