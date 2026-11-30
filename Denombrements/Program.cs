using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Denombrements
{
    class Program
    {
        static void Main(string[] args) // point d'entrée du programme
        {
            int choix = 1;
            while (choix != 0) // boucle principale
            {
                // affichage du menu
                Console.WriteLine("Permutation ...................... 1");
                Console.WriteLine("Arrangement ...................... 2");
                Console.WriteLine("Combinaison ...................... 3");
                Console.WriteLine("Quitter .......................... 0");
                Console.Write("Choix :                            ");
                choix = int.Parse(Console.ReadLine()); // saisir le choix


                if (choix == 1 || choix == 2 || choix == 3)
                {
                    Console.Write("nombre total d'éléments à gérer = ");
                    int nbElements = int.Parse(Console.ReadLine());
                    try
                    {
                        if (choix == 1)
                        {
                            long r = 1;
                            for (int k = 1; k <= nbElements; k++)
                                r *= k;
                            Console.WriteLine(nbElements + "! = " + r);
                        }
                        else
                        {
                            Console.Write("nombre d'éléments dans le sous ensemble = ");
                            int nbSousEnsemble = int.Parse(Console.ReadLine());
                            if (choix == 2)
                            {
                                long r = 1;
                                for (int k = (nbElements - nbSousEnsemble + 1); k <= nbElements; k++)
                                    r *= k;
                                //Console.WriteLine("résultat = " + (r1 / r2));
                                Console.WriteLine("A(" + nbElements + "/" + nbSousEnsemble + ") = " + r);
                            }
                            else
                            {
                                if (choix == 3)
                                {
                                    long r1 = 1;
                                    for (int k = (nbElements - nbSousEnsemble + 1); k <= nbElements; k++)
                                        r1 *= k;
                                    // calcul de r2
                                    long r2 = 1;
                                    for (int k = 1; k <= nbSousEnsemble; k++)
                                        r2 *= k;
                                    // calcul de r3
                                    //Console.WriteLine("résultat = " + (r1 / r2));
                                    Console.WriteLine("C(" + nbElements + "/" + nbSousEnsemble + ") = " + (r1 / r2));
                                }
                            }
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Erreur");
                    }

                }
                if (choix == 0)
                {
                    Environment.Exit(0);
                }
                else
                {
                    Console.Write("Choix invalide, veuillez saisir un nombre valide.");
                }
                
                Console.ReadLine();
            }
        }
    }
}