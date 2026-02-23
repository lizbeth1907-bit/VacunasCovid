using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        HashSet<string> ciudadanos = new HashSet<string>();
        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add("Ciudadano " + i);
        }

        HashSet<string> pfizer = new HashSet<string>();
        for (int i = 1; i <= 75; i++)
        {
            pfizer.Add("Ciudadano " + i);
        }

        HashSet<string> astrazeneca = new HashSet<string>();
        for (int i = 76; i <= 150; i++)
        {
            astrazeneca.Add("Ciudadano " + i);
        }

        HashSet<string> ambasDosis = new HashSet<string>(pfizer);
        ambasDosis.IntersectWith(astrazeneca);

        HashSet<string> soloPfizer = new HashSet<string>(pfizer);
        soloPfizer.ExceptWith(astrazeneca);

        HashSet<string> soloAstra = new HashSet<string>(astrazeneca);
        soloAstra.ExceptWith(pfizer);

        HashSet<string> vacunados = new HashSet<string>(pfizer);
        vacunados.UnionWith(astrazeneca);

        HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
        noVacunados.ExceptWith(vacunados);

        Console.WriteLine("===== RESULTADOS CAMPAÑA COVID =====\n");

        MostrarLista("Ciudadanos NO vacunados", noVacunados);
        MostrarLista("Ciudadanos con ambas dosis", ambasDosis);
        MostrarLista("Ciudadanos solo Pfizer", soloPfizer);
        MostrarLista("Ciudadanos solo AstraZeneca", soloAstra);

        Console.ReadLine();
    }

    static void MostrarLista(string titulo, HashSet<string> lista)
    {
        Console.WriteLine(titulo + ": " + lista.Count);
        foreach (var c in lista)
        {
            Console.WriteLine(c);
        }
        Console.WriteLine("--------------------------------------\n");
    }
}