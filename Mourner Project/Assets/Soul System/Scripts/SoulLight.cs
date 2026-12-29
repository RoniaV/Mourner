using UnityEngine;

/// <summary>Turns the soul light on and off with the vision.</summary>
[RequireComponent(typeof(Animator))]
public class SoulLight : MonoBehaviour
{
    private Animator animator;


    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        VisionChanger.OnTurnOn += TurnOn;
        VisionChanger.OnTurnOff += TurnOff;
    }

    void OnDisable()
    {
        VisionChanger.OnTurnOn -= TurnOn;
        VisionChanger.OnTurnOff -= TurnOff;
    }

    private void TurnOn()
    {
        animator.SetBool("On", true);
    }

    private void TurnOff()
    {
        animator.SetBool("On", false);
    }
}
