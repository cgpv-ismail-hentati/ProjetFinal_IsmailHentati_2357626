using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cible de la camera: suit le joueur et tourne avec la souris.
/// Inspire des notes de cours et de mon projet mini-putt.
/// </summary>
public class CibleCamera : MonoBehaviour
{
    [SerializeField, Tooltip("Le joueur a suivre")]
    private Transform joueur;

    [SerializeField, Tooltip("Le PlayerInput qui gere les actions")]
    private PlayerInput controles;

    [SerializeField, Tooltip("Sensibilite de la souris pour tourner la camera")]
    private float vitesseRotation = 0.05f;

    // gardee pour ne pas la chercher a chaque frame
    private InputAction actionRegarder; 

    /// <summary>
    /// Trouve l'action de la souris.
    /// </summary>
    private void Start()
    {
        actionRegarder = controles.actions.FindAction("Player/Regarder");
    }

    /// <summary>
    /// Suit le joueur et tourne avec la souris.
    /// LateUpdate: apres que le joueur a bouge dans Update (aide-memoire, section 4).
    /// </summary>
    private void LateUpdate()
    {
        transform.position = joueur.position;

        //tourner seulement quand la souris est bloquee
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            float souris = actionRegarder.ReadValue<Vector2>().x;
            transform.Rotate(new Vector3(0f, souris * vitesseRotation, 0f), Space.World);
        }
    }
}
