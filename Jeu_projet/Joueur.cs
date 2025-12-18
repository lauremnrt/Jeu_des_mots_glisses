using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Jeu_Projet
{
    public class Joueur
    {
        string nom;
        List<string> motTrouve;
        int score;

        public Joueur(string n)
        {
            nom = n;
            motTrouve =  new List<string>();
            score = 0;
        }
        public string Nom
        {
            get { return nom; } set { nom = value; }
        }
        public int Score
        { get { return score; } set { score = value; }  }
        public List<string> MotTrouve
        {
            get { return motTrouve; }
        }
        public void AddScore(int n)
        {
            score += n;
        }
        public void Add_Mot(string mot)
        {
            motTrouve.Add(mot);
        }
        public override string ToString()
        {
            string description = $"{nom} {score} ";
            foreach (string mot in motTrouve)
            {
                description += $"{mot} ";
            }
            //description += "\n";
            return description;
        }

        public bool Contient(string mot) //verifie si le mot n'est pas déjà trouvé
        {
            //if (motTrouve == null) return false;
            int a = motTrouve.Count - 1;
            return RechercheDichotomique(mot, 0, a);
        }
        public bool RechercheDichotomique(string mot, int debut, int fin)           // J'ai réutilisé ma méthode écrite précédemment dans la classe dictionnaire. 
        {
            if (debut > fin) return false;
            int milieu = (debut + fin) / 2;
            int comparaison = string.Compare(motTrouve[milieu], mot.ToUpper()); //création d'un int qui situe le mot par rapport à un mot de la liste. négatif si il est avant = si on y est positif si on est après.
            if (comparaison == 0) return true;
            else if (comparaison < 0) return RechercheDichotomique(mot, milieu + 1, fin);
            else return RechercheDichotomique(mot, debut, milieu - 1);
        }
    }
}
