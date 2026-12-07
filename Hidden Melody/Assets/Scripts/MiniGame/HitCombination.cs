using System.Collections.Generic;
using UnityEngine;


public class HitCombination 
{



    public List<HitZone> zones;
    public string combinationName;
    public Ability ability;

    // Blueprint for combinations
    public HitCombination(string name, List<HitZone> hitZones,Ability ability = null)
    {
        combinationName = name;    
        zones = hitZones;
        this.ability = ability;
        
    }
    
}
