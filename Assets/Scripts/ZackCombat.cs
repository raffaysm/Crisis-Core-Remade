using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.VFX;

public class ZackCombat : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Scripts")]
    Animator zackAnimator;
    public Animator sephiAnimator;
    public SephirothBattleMovement sephiBattle;
    UIManager ui;
    CharacterStatsManager stats;
    public ZackAnimationMove anim;
    CombatManager cm;
    public ZackAudio sounds;

    public GameObject vfx;
    public GameObject cureVfx;
    public GameObject limitVfx;
    public Transform fakezack;
    public Vector3 vfxPositionOffset;
    public Vector3 vfxRotationOffset;
    public Transform busterSword;
    Rigidbody rb;
    public Button braver;
    public Button focused;
    public Button punisher;
    public Button cure;
    public Button ascension;
    public Transform enemy;
    public Transform zack;
    public float distance = 2f;
    private int damage = 100;
    private int heal = 300;
    private int limitDamage = 250;
    private int mpCost = 10;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        zackAnimator = GetComponentInChildren<Animator>();
        cm = CombatManager.cm;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RootMovement()
    {
        if (zackAnimator && rb)
        {
            Vector3 newPosition = rb.position + zackAnimator.deltaPosition;
            rb.MovePosition(newPosition);
        }
    }

    public void Braver()
    {
        cm.Combat(false, true);
        ui.LockMenuForAction();
        StartCoroutine(BraverHit());
    }

    IEnumerator BraverHit()
    {
        anim.attack = "braver";
        ui.attackMenu.SetActive(false);
        ui.attackButton.interactable = false;
        zackAnimator.SetTrigger("Braver");
        sounds.Play(sounds.braver);
        sounds.Braver();

        yield return new WaitForSeconds(0.9f);

        Vector3 direction = (enemy.position - zack.position).normalized;
        zack.position = enemy.position - direction * distance;
        stats.sephiHP = stats.sephiHP - damage;
        yield return new WaitForSeconds(0.3f);
        EnemyDamageTaken(true);
        yield return new WaitForSeconds(1.3f);
        CombatManager.cm.SpawnZackDamageText(damage);
        MoveBack();
    }

    public void Focused()
    {
        cm.Combat(false, true);
        ui.LockMenuForAction();
        StartCoroutine(FocusedHit());
    }

    IEnumerator FocusedHit()
    {
        anim.attack = "focused";
        ui.attackMenu.SetActive(false);
        ui.attackButton.interactable = false;
        zackAnimator.SetTrigger("Focused");
        sounds.Play(sounds.focused);
        sounds.Focused();

        yield return new WaitForSeconds(0.9f);
        EnemyDamageTaken(true);
        Vector3 direction = (enemy.position - zack.position).normalized;
        zack.position = enemy.position - direction * distance;
        stats.sephiHP = stats.sephiHP - damage;
        yield return new WaitForSeconds(1.3f);
        CombatManager.cm.SpawnZackDamageText(damage);
        MoveBack();
    }
    public void Punisher()
    {
        cm.Combat(false, true);
        ui.LockMenuForAction();
        StartCoroutine(PunisherHit());
    }

    IEnumerator PunisherHit()
    {
        anim.attack = "punisher";
        ui.attackMenu.SetActive(false);
        ui.attackButton.interactable = false;
        zackAnimator.SetTrigger("Punisher");
        sounds.Play(sounds.punisher);
        sounds.Punisher();
        yield return new WaitForSeconds(0.4583f);
        EnemyDamageTaken(true);
        Vector3 direction = (enemy.position - zack.position).normalized;
        zack.position = enemy.position - direction * distance;
        stats.sephiHP = stats.sephiHP - damage;
        yield return new WaitForSeconds(1.7f);
        CombatManager.cm.SpawnZackDamageText(damage);
        MoveBack();
    }
    public void Cure()
    {
        if (stats.zackMP >= mpCost)
        {
            ui.LockMenuForAction();
            cm.Combat(false, true);
            ui.magicMenu.SetActive(false);
            ui.magicButton.interactable = false;
            StartCoroutine(CureHit());
        }
    }
    IEnumerator CureHit()
    {
        zackAnimator.SetTrigger("Cure");
        sounds.Cure();
        stats.zackHP = stats.zackHP + heal;
        stats.zackMP = stats.zackMP - mpCost;

        yield return new WaitForSeconds(2f);
        CombatManager.cm.SpawnZackHealText(heal);
        StartCoroutine(Turn());
    }

    public void Ascension()
    {
        if (stats.zackDamageTaken >= 1000)
        {
            ui.LockMenuForAction();
            cm.Combat(false, true);
            ui.limitMenu.SetActive(false);
            ui.limitButton.interactable = false;
            StartCoroutine(AscensionHit());
        }
    }

    IEnumerator AscensionHit()
    {
        anim.attack = "ascension";
        ui.attackMenu.SetActive(false);
        ui.attackButton.interactable = false;
        zackAnimator.SetTrigger("Ascension");
        sounds.Play(sounds.ascension);
        sounds.Limit_Break();

        yield return new WaitForSeconds(2.5f);
        EnemyDamageTaken(true);
        Vector3 direction = (enemy.position - zack.position).normalized;
        zack.position = enemy.position - direction * distance;
        stats.sephiHP = stats.sephiHP - limitDamage;
        yield return new WaitForSeconds(3.833f);
        stats.zackDamageTaken = 0;
        CombatManager.cm.SpawnZackDamageText(limitDamage);
        MoveBack();
    }
    void MoveBack()
    {
        zack.localPosition = Vector3.zero;
        if (stats.sephiHP <= 0)
        {
            cm.ZackWins();
        }
        else
        {
            EnemyDamageTaken(false);
            StartCoroutine(Turn());
        }
    }

    void EnemyDamageTaken(bool stagger)
    {
        if (sephiBattle.phase2)
        {
            sephiAnimator.SetBool("Stagger 2", stagger);
        }

        if (sephiBattle.phase1)
        {
            sephiAnimator.SetBool("Stagger", stagger);
        }
    }

    public void PlayAttackVFX(string attack)
    {

        if (vfx != null && busterSword != null)
        {
            Vector3 pos = enemy.position + vfxPositionOffset;
            Quaternion rot = busterSword.rotation * Quaternion.Euler(vfxRotationOffset);
            GameObject spawned = Instantiate(vfx, pos, rot);
            Destroy(spawned, 2f);
        }
    }
    public void PlayCureVFX()
    {

        // Check for zack instead of the Buster Sword
        if (cureVfx != null && zack != null)
        {
            // Instantiate and immediately parent it to zack
            GameObject spawned = Instantiate(cureVfx, fakezack);

            // Apply position offset (e.g., Y = 0 for feet, Y = 1 for chest)
            spawned.transform.position = fakezack.position + vfxPositionOffset;

            // Apply rotation, staying aligned with zack
            spawned.transform.rotation = fakezack.rotation * Quaternion.Euler(vfxRotationOffset);

            Destroy(spawned, 2f);
        }
    }
    public void PlayLimitVFX()
    {

        // Check for zack instead of the Buster Sword
        if (limitVfx != null && zack != null)
        {
            // Instantiate and immediately parent it to zack
            GameObject spawned = Instantiate(limitVfx, fakezack);

            // Apply position offset (e.g., Y = 0 for feet, Y = 1 for chest)
            spawned.transform.position = fakezack.position + vfxPositionOffset;

            // Apply rotation, staying aligned with zack
            spawned.transform.rotation = fakezack.rotation * Quaternion.Euler(vfxRotationOffset);

            Destroy(spawned, 2f);
        }
    }

    IEnumerator Turn()
    {
        yield return new WaitForSeconds(2.5f);
        sephiBattle.SephiAttack();
    }
}
