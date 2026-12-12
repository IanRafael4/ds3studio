
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ApagadorInteractivo : MonoBehaviour
{
    [Header("Referencias")]
    public Transform playerCamera;
    public Light luzCandelabro;
    public TMP_Text textoInteraccion;

    [Header("Configuracion")]
    public float distancia = 3f;

    private bool mirandoApagador;

    void Start()
    {
        if (textoInteraccion != null)
            textoInteraccion.gameObject.SetActive(false);

        if (luzCandelabro != null)
            luzCandelabro.enabled = false;
    }

    void Update()
    {
        if (playerCamera == null || Keyboard.current == null)
            return;

        Ray rayo = new Ray(
            playerCamera.position,
            playerCamera.forward
        );

        RaycastHit impacto;

        Debug.DrawRay(
            rayo.origin,
            rayo.direction * distancia,
            Color.red
        );

        mirandoApagador = false;

        if (Physics.Raycast(rayo, out impacto, distancia))
        {
            ApagadorInteractivo encontrado =
                impacto.collider.GetComponentInParent<ApagadorInteractivo>();

            if (encontrado == this)
                mirandoApagador = true;
        }

        if (textoInteraccion != null)
        {
            textoInteraccion.gameObject.SetActive(mirandoApagador);
        }

        bool presionoE = Keyboard.current.eKey.wasPressedThisFrame;

        if (mirandoApagador && (presionoE))
        {
            if (luzCandelabro != null)
            {
                luzCandelabro.enabled = !luzCandelabro.enabled;
            }
        }
    }
}
