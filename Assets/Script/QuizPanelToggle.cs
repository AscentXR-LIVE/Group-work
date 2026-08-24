using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class QuizPanelToggle : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject quizCanvas;

    [Header("Optional Sound")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    private XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
    }

    private void OnEnable()
    {
        if (interactable != null)
            interactable.selectEntered.AddListener(ToggleCanvas);
    }

    private void OnDisable()
    {
        if (interactable != null)
            interactable.selectEntered.RemoveListener(ToggleCanvas);
    }

    private void ToggleCanvas(SelectEnterEventArgs args)
    {
        if (quizCanvas == null)
            return;

        bool currentState = quizCanvas.activeSelf;

        quizCanvas.SetActive(!currentState);

        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}