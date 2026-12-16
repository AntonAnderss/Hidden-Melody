/* Author: Anton Andersson */
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Instrument", menuName = "Music Objects/Instrument", order = 0)]
public class Instrument : ScriptableObject
{
    [Header("Instrument Info")]
    public string instrumentName;
    public Sprite icon;
    public bool Collected = false;

    [Header("Combination")]
    public Note[] Combination;
    public int CombinationLength { get { return 3; } }
    public int CombinationIndex = 0;

    [Header("Abilities")]
    public List<Ability> abilities;

    [Header("Sound")]
    public AudioSource audioSource;

    public bool TryPlayCombination(Note n)
    {
        AddNoteToCombination(n);
        return CompletedCombination();
    }

    void AddNoteToCombination(Note n) 
    {
        if (CombinationIndex >= Combination.Length)
            return;
        Combination[CombinationIndex++] = n; 
    }
    bool CompletedCombination()
    {
        if (CombinationIndex == Combination.Length)
        {
            foreach (Ability ability in abilities)
                if (ability.Combination.SequenceEqual(Combination))
                    if (ability.Unlocked)
                    {
                        ability.Perform();
                        audioSource = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<AudioSource>();
                        PlaySound();
                    }
                        

            return true;
        }

        return false;
    }
    public void PlaySound()
    {
        Debug.Log("Try play instrument Sound");
        if (SoundBank.Instance == null)
            return;

        AudioClip sound = SoundBank.Instance.GetNoteSound(instrumentName);
        if (sound == null)
        {
            Debug.Log("No Sound");
            return;
        }
        audioSource.PlayOneShot(sound);
    }
    /* Helper */
    public void ClearCombination() { Combination = new Note[CombinationLength]; CombinationIndex = 0; }
}
