using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class CrashDetector : MonoBehaviour
{
    [SerializeField] float magicNumber = 0.3f;
    [SerializeField] ParticleSystem crashEffect;
    bool hasCrash = false;

    [SerializeField] AudioClip audioCrash;
    [SerializeField] PlayerController playerController;

    // PlayerController playerController = new PlayerController();
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Ground" && !hasCrash)
        {
            hasCrash = true;
            crashEffect.Play();
            GetComponent<AudioSource>().PlayOneShot(audioCrash);
            playerController.DisableControls();
            // FindObjectOfType<PlayerController>().DisableControls();
            Invoke("ReloadScene", magicNumber);

        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
