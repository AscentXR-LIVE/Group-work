using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BoneAudioInteractable : MonoBehaviour
{
    [Header("Bone Audio")]
    public AudioClip boneDescriptionAudio;

    [Header("Settings")]
    public bool playAudioOnSelect = true;

    private XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
    }

    private void OnEnable()
    {
        if (interactable == null)
            return;

        interactable.selectEntered.AddListener(OnBoneSelected);
    }

    private void OnDisable()
    {
        if (interactable == null)
            return;

        interactable.selectEntered.RemoveListener(OnBoneSelected);
    }

    private void OnBoneSelected(SelectEnterEventArgs args)
    {
        if (!playAudioOnSelect)
            return;

        if (BoneNarrationManager.Instance != null)
        {
            BoneNarrationManager.Instance.PlayBoneAudio(boneDescriptionAudio);
        }
    }
}