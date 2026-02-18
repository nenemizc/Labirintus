using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintus
{
    internal class LabSim
    {
        private List<string> Adatsorok;
        private char[,] Lab;

        public LabSim(string forras)
        {
            this.Adatsorok = new List<string>();
            BeolvasAdatsorok(forras);
            Lab = new char[SorokSzama, OszlopokSzama];
            FeltoltLab();
        }

        public bool KeresesKesz { get; private set; }
        public bool NincsMegoldas { get; private set; }
        public int SorokSzama => Adatsorok.Count;
        public int OszlopokSzama => Adatsorok[0].Length;
        public int KijaratOszlopIndex => OszlopokSzama - 1;
        public int KijaratSorIndex => SorokSzama - 2;

        private void BeolvasAdatsorok(string forras)
        {
            foreach (var sor in File.ReadAllLines(forras))
            {
                this.Adatsorok.Add(sor);
            }
        }

        private void FeltoltLab()
        {
            for (int sorIndex = 0; sorIndex < SorokSzama; sorIndex++)
            {
                for (int oszlopIndex = 0; oszlopIndex < OszlopokSzama; oszlopIndex++)
                {
                    Lab[sorIndex, oszlopIndex] = Adatsorok[sorIndex][oszlopIndex];
                }
            }
        }

        public void KiirLab()
        {
            for (int sorIndex = 0; sorIndex < SorokSzama; sorIndex++)
            {
                for (int oszlopIndex = 0; oszlopIndex < OszlopokSzama; oszlopIndex++)
                {
                    Console.Write(Lab[sorIndex, oszlopIndex]);
                }
                Console.WriteLine();
            }
        }

        public void Utkeres()
        {
            KeresesKesz = false;
            NincsMegoldas = false;
            int r = 1;
            int c = 0;
            while (!KeresesKesz && !NincsMegoldas)
            {
                Lab[r, c] = 'O';
                if (Lab[r, c + 1] == ' ')
                {
                    c++;
                }
                else if (Lab[r + 1, c] == ' ')
                {
                    r++;
                }
                else
                {
                    Lab[r, c] = '-';
                    if (Lab[r, c - 1] == 'O')
                    {
                        c--;
                    }
                    else
                    {
                        r--;
                    }
                }
                KeresesKesz = r == KijaratSorIndex && c == KijaratOszlopIndex;
                if (KeresesKesz) Lab[r, c] = 'O';
                NincsMegoldas = r == 1 && c == 0;
                KiirLab();
                if (KeresesKesz) Console.WriteLine("Útvonal megtalálva");
                else if (NincsMegoldas) Console.WriteLine("Nincs megoldás");
                Thread.Sleep(500);
                if (!KeresesKesz || !NincsMegoldas)
                {
                    Console.Clear();
                }
            }
        }
    }
}
