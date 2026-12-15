using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.SceneManagement;

public class CombatManager : MonoBehaviour
{
    [Header("Scripts")]
    public CloudBattleMovement cloudBattle;
    public SephirothBattleMovement sephiBattle;
    public static CombatManager cm;
    public AudioManager am;
    public UIManager ui;
    CharacterStatsManager stats;

    [Header("GameObject")]
    public GameObject mainCamera;
    public GameObject zackWinCamera;
    public GameObject sephiWinCamera;


    public string scene;
    
    public Animator cloudAnimator;
    public Animator sephiAnimator;
    
    public bool isCloudTurn = false;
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
        cm.mainCamera.SetActive(true);
        cm.zackWinCamera.SetActive(false);
        cm.sephiWinCamera.SetActive(false);
    }
    void Start()
    {
        am.PlayBGM(true, true);
        cloudBattle = FindAnyObjectByType<CloudBattleMovement>();
        Invoke("ActivatingCombatMode", 0.5f);
        StartCoroutine(BattleMenu(4.375f));
    }

    private IEnumerator BattleMenu(float delay)
    {
        yield return new WaitForSeconds(delay);
        ui.BattleMenu(true);
        Combat(true, false);
    }
    void ActivatingCombatMode()
    {
        am.PlaySFX(am.start, 0.5f);
    }

    public void Exit()
    {
        SceneManager.LoadScene(scene);
    }

    // Update is called once per frame
    void Update()
    {
        

        
        

        
    }

    public void close()
    {
        Application.Quit();
    }

    
    public void Combat(bool cloud = true, bool sephi = false)
    {
        if (cloud)
        {
            isCloudTurn = true;
            ui.CloudTurn();
        }

        if (sephi)
        {
            isCloudTurn = false;
            ui.SephirothTurn();
        }
    }

    public void CloudWins()
    {
        sephiAnimator.SetBool("Dead", true);
        am.PlaySFX(am.end, 1f);
        am.PlaySFX(am.metalPipe, 0.2f);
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
        am.PlaySFX(am.gongaga, 2f);

        ui.BattleMenu(false);
        StartCoroutine(WinImage());
    }

    public void SephirothWins()
    {
        cloudAnimator.SetBool("Dead", true);
        am.PlaySFX(am.dead, 1f);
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
        am.PlaySFX(am.wellx3, 2f);
        am.PlaySFX(am.sephiWin, 2f);

        ui.BattleMenu(false);
        ui.GameOverMenu(true);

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
            ui.gameOverImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
        ui.exit.SetActive(true);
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
            ui.winImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
        ui.win.SetActive(true);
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
