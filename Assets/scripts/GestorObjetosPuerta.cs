using System.Collections.Generic;
using UnityEngine;
using TMPro; // Opcional si quieres mostrar un texto en pantalla

public class GestorObjetosPuerta : MonoBehaviour
{
    [Header("Configuración")]
    public int objetosNecesarios = 3;
    public GameObject puerta;
    public bool destruirPuertaAlAbrir = false;
    public Vector3 desplazamientoApertura = new Vector3(0f, 2.5f, 0f);

    [Header("Opcional: Texto UI")]
    public TextMeshProUGUI textoContador;

    private List<string> objetosRecogidos = new List<string>();
    private bool puertaDesbloqueada = false;

    void Start()
    {
        ActualizarTexto();
    }

    public void RegistrarObjeto(string nombreObjeto)
    {
        if (puertaDesbloqueada) return;

        // Evita contar dos veces el mismo objeto si lo sueltas y vuelves a coger
        if (!objetosRecogidos.Contains(nombreObjeto))
        {
            objetosRecogidos.Add(nombreObjeto);
            ActualizarTexto();
            Debug.Log("Objeto recogido: " + nombreObjeto + " (" + objetosRecogidos.Count + "/" + objetosNecesarios + ")");

            if (objetosRecogidos.Count >= objetosNecesarios)
            {
                DesbloquearPuerta();
            }
        }
    }

    void DesbloquearPuerta()
    {
        puertaDesbloqueada = true;
        Debug.Log("¡Puerta desbloqueada!");

        if (puerta != null)
        {
            if (destruirPuertaAlAbrir)
                puerta.SetActive(false);
            else
                puerta.transform.position += desplazamientoApertura;
        }
    }

    void ActualizarTexto()
    {
        if (textoContador != null)
        {
            textoContador.text = "Objetos: " + objetosRecogidos.Count + " / " + objetosNecesarios;
        }
    }
}