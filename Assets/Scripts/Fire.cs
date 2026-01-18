using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Fire : MonoBehaviour
{
    public int burnPoints = 1;

    private PlayerController playerController;
    public GameObject particle;


    private bool startAudio = false;
    public AudioSource audioSource;


    private void Start()
    {
         playerController = FindObjectOfType<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("money"))
        {
            if (!startAudio)
            {
                audioSource.Play();
                audioSource.loop = true;
                startAudio = true;
            }

            if (playerController != null)
            {
                playerController.AddBurnedMoneyPoints(burnPoints);
            }
        }
        GameObject obj = Instantiate(particle.gameObject, collision.transform.position, Quaternion.identity);
        Destroy(collision.gameObject);
    }
}
