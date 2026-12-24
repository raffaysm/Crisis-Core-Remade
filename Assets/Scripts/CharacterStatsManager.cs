using UnityEngine;

public class CharacterStatsManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int maxZackHP = 777;
    public int zackHP = 777;
    public int maxZackMP = 77;
    public int zackMP = 77;
    public int limitRequirement = 1000;
    public int zackLimit = 0;
    public int zackDamageTaken = 0;
    public int sephiHP = 1000;
    public int sephiMaxHP = 1000;
    public int sephiMP = 100;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region Zack
    public void UpdateZackHP()
    {

    }
    public void UpdateZackMP()
    {
        
    }
    public void UpdateZackLimit()
    {

    }

    #endregion

    #region Sephiroth
    public void UpdateSephiHP()
    {

    }
    public void UpdateSephiMP()
    {

    }
    public void UpdateSephiLimit()
    {

    }

    #endregion
}
