using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishedLine : MonoBehaviour
{
    [SerializeField] float magicNumber = 1f;
    [SerializeField] ParticleSystem finishedLine;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            finishedLine.Play();
            GetComponent<AudioSource>().Play();
            Invoke("ReloadScene", magicNumber);
        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
