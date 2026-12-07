/// <summary>
/// Classe de base pour definir un etat du jeu.
/// Inspire de la machine a etats des notes de cours (EtatArbre)
/// </summary>
public abstract class EtatJeu
{
    /// <summary>
    /// S'execute dans la premiere frame ou le jeu est dans cet etat.
    /// </summary>
    /// <param name="jeu">Le jeu qui entre dans cet etat</param>
    public virtual void OnEntrer(Jeu jeu)
    {

    }

    /// <summary>
    /// S'execute a chaque frame ou le jeu est dans cet etat.
    /// </summary>
    /// <param name="jeu">Le jeu qui est dans cet etat</param>
    /// <returns>L'etat du jeu a la prochaine frame</returns>
    public virtual EtatJeu OnExecuter(Jeu jeu)
    {
        return this;
    }

    /// <summary>
    /// S'execute dans la derniere frame ou le jeu est dans cet etat.
    /// </summary>
    /// <param name="jeu">Le jeu qui sort de cet etat</param>
    public virtual void OnSortir(Jeu jeu)
    {
    }
}
