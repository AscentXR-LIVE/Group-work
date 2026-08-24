using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class OutlineSelection : MonoBehaviour
{
    [SerializeField] private NearFarInteractor rightRayInteractor;

    private Transform highlight;
    private Transform selection;
    private bool wasSelectActive = false;

    void Update()
    {
        // Clear previous highlight
        if (highlight != null)
        {
            Outline outlineComp = highlight.gameObject.GetComponent<Outline>();
            if (outlineComp != null)
                outlineComp.enabled = false;
            highlight = null;
        }

        if (rightRayInteractor != null)
        {
            Transform hitTransform = null;

            // First try — check hovered interactables
            var hoveredInteractables = rightRayInteractor.interactablesHovered;
            if (hoveredInteractables != null && hoveredInteractables.Count > 0)
            {
                hitTransform = hoveredInteractables[0].transform;
            }
            else
            {
                // Second try — manual raycast from controller transform
                Ray ray = new Ray(
                    rightRayInteractor.transform.position,
                    rightRayInteractor.transform.forward
                );

                RaycastHit raycastHit;
                if (Physics.Raycast(ray, out raycastHit, 100f))
                {
                    hitTransform = raycastHit.transform;
                }
            }

            // Apply highlight if selectable
            if (hitTransform != null &&
                hitTransform.CompareTag("Selectable") &&
                hitTransform != selection)
            {
                highlight = hitTransform;

                Outline outline = highlight.gameObject.GetComponent<Outline>();
                if (outline == null)
                {
               // Debug.LogError("Problem object: " + highlight.gameObject.name,highlight.gameObject);
                outline = highlight.gameObject.AddComponent<Outline>();
                    outline.OutlineColor = Color.magenta;
                    outline.OutlineWidth = 7.0f;
                }
                outline.enabled = true;
            }
        }

        // Selection — trigger press once per press
        bool isSelectActive = rightRayInteractor != null && rightRayInteractor.isSelectActive;
        bool selectPressedThisFrame = isSelectActive && !wasSelectActive;
        wasSelectActive = isSelectActive;

        if (selectPressedThisFrame)
        {
            if (highlight != null)
            {
                // Deselect previous
                if (selection != null)
                {
                    Outline prevOutline = selection.gameObject.GetComponent<Outline>();
                    if (prevOutline != null)
                        prevOutline.enabled = false;
                }

                // Select new
                selection = highlight;
                Outline selOutline = selection.gameObject.GetComponent<Outline>();
                if (selOutline != null)
                    selOutline.enabled = true;

                highlight = null;
            }
            else
            {
                // Empty space — deselect
                if (selection != null)
                {
                    Outline selOutline = selection.gameObject.GetComponent<Outline>();
                    if (selOutline != null)
                        selOutline.enabled = false;
                    selection = null;
                }
            }
        }
    }
}