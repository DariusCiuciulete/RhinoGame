using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);
    }

    public void PlayVFX(GameObject effectObject, Vector3 position)
    {
        // 1. Instantiate the VFX prefab at the given position
        GameObject newEffect = Instantiate(effectObject, position, Quaternion.identity);

        // 2. Find all particle systems (including children)
        ParticleSystem[] systems = newEffect.GetComponentsInChildren<ParticleSystem>();

        float maxLength = 0f;

        // 3. For each particle system, calculate its total lifetime
        foreach (ParticleSystem ps in systems)
        {
            float totalTime = ps.main.duration + ps.main.startLifetime.constantMax;
            if (totalTime > maxLength)
                maxLength = totalTime;
        }

        // 4. Destroy the VFX GameObject after the longest effect finishes
        Destroy(newEffect, maxLength);
    }
}
