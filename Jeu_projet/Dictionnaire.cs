using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Jeu_Projet
{
    public class Dictionnaire
    {
        List<string> ledico;

        public Dictionnaire(string chemin)
        {
            ledico = new List<string>();
            foreach (string ligne in File.ReadLines(chemin))
            {
                string[] chaqueligne = ligne.Split(' ',StringSplitOptions.RemoveEmptyEntries);
                foreach (string ele in chaqueligne)
                {
                    ledico.Add(ele);
                }
            }
            TriFusion(ledico, 0, ledico.Count - 1);
            //ledico.Sort(StringComparer.Ordinal); //Cette méthode prédéfinie permet de trier directemrnt par ordre alphabétique.
            //Pour un soucis de simplicité, je préfère utiliser cette méthode afin d'aléger le code, mais j'ai finalement écris le trifusion car c'était obligatoire
        }
        public List<string> Ledico
        {
            get { return ledico; }              //Uniquement en lecture car aucune nécéssité d'ajouter des mots au dictionnaire
        }
        //-----------------------------------------------------------
        //                  Méthodes
        //-----------------------------------------------------------
        public bool RechercheDichotomique(string mot, int debut, int fin)           // Utilisation de compare 
        {
            if (debut > fin) return false;
            int milieu = (debut + fin) / 2;
            int comparaison = string.Compare(Ledico[milieu], mot); //création d'un int qui situe le mot par rapport à un mot de la liste. négatif si il est avant = si on y est positif si on est après.
            if (comparaison == 0) return true;
            else if (comparaison < 0) return RechercheDichotomique(mot, milieu + 1, fin);
            else return RechercheDichotomique(mot, debut, milieu - 1);
        }
        public bool MotValide(string mot)
        {
            int a = ledico.Count - 1;
            return RechercheDichotomique(mot, 0, a);
        }
        // -----------------------------------------------------------
        //                      Tri Fusion
        // -----------------------------------------------------------
        public void TriFusion(List<string> liste, int debut, int fin) //Cette méthode ti tout le dictionnaire en ajoutrant la partie de gauche à la partie de droite à chaque fois.
        {
            if (debut < fin)
            {
                int milieu = (debut + fin) / 2;
                TriFusion(liste, debut, milieu);
                TriFusion(liste, milieu + 1, fin);
                Fusion(liste, debut, milieu, fin);
            }
        }
        public void Fusion(List<string> liste, int debut, int milieu, int fin)
        {
            List<string> temporaire = new List<string>();

            int i = debut;       
            int j = milieu + 1;  
            while (i <= milieu && j <= fin)
            {
                if (string.Compare(liste[i], liste[j], StringComparison.Ordinal) <= 0) //permet de comparer deux mots pour savoir si oui ou non ils sont dans l'ordre alphabetique
                {
                    temporaire.Add(liste[i]);
                    i++;
                }
                else
                {
                    temporaire.Add(liste[j]);
                    j++;
                }
            }
            while (i <= milieu)
            {
                temporaire.Add(liste[i]);
                i++;
            }
            while (j <= fin)
            {
                temporaire.Add(liste[j]);
                j++;
            }
            for (int k = 0; k < temporaire.Count; k++)
            {
                liste[debut + k] = temporaire[k];
            }
        }


    }
}
