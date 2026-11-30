using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityTechnologies.ParticlePack
{
public class SpawnEffect : MonoBehaviour {

    public float spawnEffectTime = 2;
    public float pause = 1;
    public AnimationCurve fadeIn;

        ParticleSystem[] particleSystems;
        float timer = 0;
        private bool finished;
    Renderer _renderer;
    [SerializeField] private string shaderPropertyName = "_cutoff";

    private int shaderProperty;

        void Start()
        {
            shaderProperty = Shader.PropertyToID("_DissolveTest");

            _renderer = GetComponent<Renderer>();

            particleSystems = GetComponentsInChildren<ParticleSystem>(true);

            foreach (ParticleSystem ps in particleSystems)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

                var main = ps.main;
                main.duration = spawnEffectTime;

                ps.Play();
            }
        }

        void Update()
        {
            if (finished)
                return;

            timer += Time.deltaTime;

            float t = Mathf.InverseLerp(
                0,
                spawnEffectTime,
                timer);

            float value = fadeIn.Evaluate(t);

            // 1 -> 0
            value = 1f - value;

            _renderer.material.SetFloat(
                shaderProperty,
                value);

            if (timer >= spawnEffectTime)
            {
                finished = true;

                // Fully visible
                _renderer.material.SetFloat(
                    shaderProperty,
                    -0.1f);
            }
        }
    }
}
