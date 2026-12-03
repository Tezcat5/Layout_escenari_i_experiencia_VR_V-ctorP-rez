using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class ObjetoColeccionable : MonoBehaviour
{
    public GestorObjetosPuerta gestor;
    public bool desaparecerAlCoger = false;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(AlCogerObjeto);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(AlCogerObjeto);
    }

    private void AlCogerObjeto(SelectEnterEventArgs args)
    {
        if (gestor != null)
        {
            gestor.RegistrarObjeto(gameObject.name);
        }

        if (desaparecerAlCoger)
        {
            gameObject.SetActive(false);
        }
    }
}