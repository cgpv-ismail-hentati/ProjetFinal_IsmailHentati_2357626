using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controle le joueur: A/D le tournent, W/S le font avancer ou reculer, Espace le fait sauter.
/// Code inspire de mon projet miniputt
/// aide par Claude pour quelques ameliorations et quelques suggestions
/// </summary>
[RequireComponent (typeof(Rigidbody))]
public class ControlerJoueur : MonoBehaviour
{
    [Header("Références")]
    [SerializeField, Tooltip("Controles de joueur")]
    private PlayerInput controles;

    [SerializeField, Tooltip("Son joue quand le joueur saute")]
    private AudioSource sonSaut;

    [SerializeField, Tooltip("Son joue quand le joueur prend un bonus")]
    private AudioSource sonBonus;

    [Header("Réglages")]
    [SerializeField, Tooltip("Vitesse de déplacement")]
    private float vitesseDeplacement = 5f;

    [SerializeField, Tooltip("Force de saut")]
    private float forceSaut = 5f;
    [SerializeField, Tooltip("Vitesse a laquelle A et D tournent le joueur (degres par seconde)")]
    private float vitesseRotation = 120f;

    private Vector2 deplacement;
    private bool estSol;
    private Rigidbody rb;
    private float multiplicateurVitesse = 1f;
    private float multiplicateurSaut = 1f;
    private Coroutine coroutineBonus;

    // gardees pour se desabonner dans OnDestroy, meme si Controles est deja detruit
    private InputAction actionDeplacement;
    private InputAction actionSauter;

    /// <summary>
    /// Recupere les composants du joueur.
    /// </summary>
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// S'abonne aux actions de deplacement et de saut.
    /// </summary>
    private void Start()
    {
        actionDeplacement = controles.actions.FindAction("Player/Deplacer");
        actionDeplacement.performed += CommencerDeplacement;
        actionDeplacement.canceled += ArreterDeplacement;

        actionSauter = controles.actions.FindAction("Player/Sauter");
        actionSauter.performed += CommencerSauter;
    }

    /// <summary>
    /// Se desabonne des actions pour eviter les erreurs apres la destruction.
    /// Ajoute avec l'aide de Claude pour corriger une erreur MissingReferenceException apres le rechargement de la scene,
    /// en gardant les actions dans des variables.
    /// </summary>
    private void OnDestroy()
    {
        if (actionDeplacement != null)
        {
            actionDeplacement.performed -= CommencerDeplacement;
            actionDeplacement.canceled -= ArreterDeplacement;
        }

        if (actionSauter != null)
        {
            actionSauter.performed -= CommencerSauter;
        }
    }

    /// <summary>
    /// Deplace le joueur a chaque frame.
    /// </summary>
    private void Update()
    {
        DeplacerJoueur();
    }

    /// <summary>
    /// Garde les touches appuyees : x = A/D (tourner), y = W/S (avancer ou reculer).
    /// </summary>
    /// <param name="contexte">Informations de l'action Deplacer</param>
    private void CommencerDeplacement(InputAction.CallbackContext contexte)
    {
        deplacement = contexte.ReadValue<Vector2>();
    }

    /// <summary>
    /// Arrete le deplacement quand les touches sont relachees.
    /// </summary>
    /// <param name="contexte">Informations de l'action Deplacer</param>
    private void ArreterDeplacement(InputAction.CallbackContext contexte)
    {
        deplacement = Vector2.zero;
    }

    /// <summary>
    /// Tourne le joueur avec A et D, et le fait avancer ou reculer avec W et S.
    /// </summary>
    private void DeplacerJoueur()
    {
        if (deplacement.sqrMagnitude > 0)
        {
            // touches A et D : tourner le joueur sur lui-meme
            float angle = deplacement.x * vitesseRotation * Time.deltaTime;
            transform.Rotate(0f, angle, 0f);

            // touches W et S : avancer ou reculer dans la direction ou il regarde
            float distance = deplacement.y * vitesseDeplacement * multiplicateurVitesse * Time.deltaTime;
            transform.position = transform.position + transform.forward * distance;
        }
    }


    /// <summary>
    /// Fait sauter le joueur seulement s'il est au sol.
    /// </summary>
    /// <param name="contexte">Informations de l'action Sauter</param>
    private void CommencerSauter(InputAction.CallbackContext contexte)
    {
        // script desactive par la machine a etats : pas de saut
        if (enabled == false)
        {
            return;
        }

        if (estSol)
        {
            rb.AddForce(Vector3.up * forceSaut * multiplicateurSaut, ForceMode.Impulse);
            sonSaut.Play();
            estSol = false;
        }
    }

    /// <summary>
    /// Quand le joueur touche un plancher (Layer Sol), il peut sauter a nouveau.
    /// </summary>
    /// <param name="collision">Informations sur l'objet touche</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Sol"))
        {
            estSol = true;
        }
    }

    /// <summary>
    /// Le joueur recoit un bonus. S'il en avait deja un, le nouveau le remplace.
    /// Ajoute avec l'aide de Claude pour corriger un bug : un 2e bonus etait ignore si le 1er etait encore actif.
    /// </summary>
    /// <param name="bonus">Le type de bonus ramasse</param>
    public void RecevoirBonus(DonneesBonus bonus)
    {
        sonBonus.Play();
        // arreter l'ancien bonus s'il est encore actif
        if (coroutineBonus != null)
        {
            StopCoroutine(coroutineBonus);
        }
        coroutineBonus = StartCoroutine(AppliquerBonus(bonus));
    }

    /// <summary>
    /// Applique le bonus, attend sa duree, puis le retire.
    /// Inspire de l'exemple Bonus des notes de cours.
    /// </summary>
    /// <param name="bonus">Le type de bonus a appliquer</param>
    private IEnumerator AppliquerBonus(DonneesBonus bonus)
    {
        // appliquer l'effet
        multiplicateurVitesse = bonus.MultiplicateurVitesse;
        multiplicateurSaut = bonus.MultiplicateurSaut;

        // attendre la duree du bonus, une frame a la fois
        float tempsRestant = bonus.Duree;
        while (tempsRestant > 0f)
        {
            tempsRestant = tempsRestant - Time.deltaTime;
            yield return null;
        }

        // retirer l'effet
        multiplicateurVitesse = 1f;
        multiplicateurSaut = 1f;
    }
}
