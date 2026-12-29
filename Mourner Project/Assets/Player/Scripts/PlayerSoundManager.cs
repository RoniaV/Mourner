using System.Collections;
using UnityEngine;

public enum PlayerSounds
{
    Jump,
    Land
}

/// <summary>Plays the jump and landing sounds and footsteps with a cadence based on speed.</summary>
[RequireComponent(typeof(AudioSource))]
public class PlayerSoundManager : MonoBehaviour
{
    [SerializeField] AudioClip jumpSound;
    [SerializeField] AudioClip landSound;
    [Header("Footstep Settings")]
    [SerializeField] AudioClip[] footstepSounds;
    [SerializeField] float ratio = 0.25f;
    [SerializeField] float originalVel = 1.8f;

    AudioSource audioSource;

    private float normalizedRatio { get { return (ratio * 60) / 100; } }

    private bool footstepPlaying = false;
    private float actualRatio;
    private float actualVel;
    private float stepTimer;


    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(PlayerSounds soundType)
    {
        audioSource.PlayOneShot(soundType == PlayerSounds.Jump ? jumpSound : landSound);
    }

    // Several states call it on enter; the flag keeps a single footstep loop
    public void PlayFootstepSound()
    {
        if (!footstepPlaying)
            StartCoroutine(FootstepCoroutine());

        footstepPlaying = true;
    }

    public void StopFootstepSound()
    {
        StopAllCoroutines();
        footstepPlaying = false;
        stepTimer = 0;
    }

    public void SetActualVelocity(float actualVel)
    {
        this.actualVel = actualVel;
    }

    private IEnumerator FootstepCoroutine()
    {
        while (true)
        {
            int randomIndex = Random.Range(0, footstepSounds.Length);
            audioSource.PlayOneShot(footstepSounds[randomIndex]);

            do
            {
                stepTimer += Time.deltaTime;

                // Recalculated every frame so speed changes affect the current step
                actualRatio = (normalizedRatio * originalVel) / actualVel;

                yield return null;
            } while (stepTimer < actualRatio);

            stepTimer = 0;
        }
    }
}
