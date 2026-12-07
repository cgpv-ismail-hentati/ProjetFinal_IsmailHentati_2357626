using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Affiche le panneau des commandes seulement pendant que le joueur tient la touche Tab.
/// </summary>
public class AideControles : MonoBehaviour
{
    [SerializeField, Tooltip("Controles de joueur")]
    private PlayerInput controles;

    [SerializeField, Tooltip("Panneau qui montre les commandes")]
    private GameObject panneauControles;

    [SerializeField, Tooltip("Texte affiché quand le panneau des commandes est cache")]
    private GameObject textAide;

    // gardee pour se desabonner dans OnDestroy
    private InputAction actionAide;

    /// <summary>
    /// Cache le panneau au depart et ecoute la touche Tab.
    /// </summary>
    private void Start()
    {
        panneauControles.SetActive(false);
        actionAide = controles.actions.FindAction("Player/Aide");
        actionAide.performed += AfficherAide;
        actionAide.canceled += CacherAide;
    }

    /// <summary>
    /// Arrete d'ecouter la touche Tab quand la scene se recharge.
    /// </summary>
    private void OnDestroy()
    {
        if (actionAide != null)
        {
            actionAide.performed -= AfficherAide;
            actionAide.canceled -= CacherAide;
        }
    }

    /// <summary>
    /// Tab enfoncee: montre le panneau et cache le texte d'aide.
    /// </summary>
    /// <param name="context">Informations de l'action Aide</param>
    private void AfficherAide(InputAction.CallbackContext context)
    {
        panneauControles.SetActive(true);
        textAide.SetActive(false);
    }

    /// <summary>
    /// Tab relachee: cache le panneau et remontre le texte d'aide.
    /// </summary>
    /// <param name="context">Informations de l'action Aide</param>
    private void CacherAide(InputAction.CallbackContext context)
    {
        panneauControles.SetActive(false);
        textAide.SetActive(true);
    }
}
