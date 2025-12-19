using System;
using UnityEngine;

public class DestroyAfterPlay : MonoBehaviour
{

    public ParticleSystem[] pss;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < pss.Length; i++)
        {
            pss[i].GetComponent<ParticleSystem>().Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < pss.Length; i++)
        {
            Boolean psi = pss[i].GetComponent<ParticleSystem>().isPlaying;
            if (psi == true)
            {
                break;
            }
            if ((psi == false) && (i == pss.Length - 1)) 
            {
                Destroy(gameObject);
            }
        }
    }
}
