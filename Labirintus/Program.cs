namespace Labirintus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LabSim l1 = new LabSim("Lab1.txt");
            Console.WriteLine("5. feladat: Labiritntus adatai");
            Console.WriteLine($"\tSorok száma: {l1.SorokSzama}");
            Console.WriteLine($"\tOszlopok száma: {l1.OszlopokSzama}");
            Console.WriteLine($"\tKijaratIndexe: sor: {l1.KijaratSorIndex} oszlop: {l1.KijaratOszlopIndex}");
            Console.WriteLine("6. feladat: A labirintus");
            l1.KiirLab();
            Console.ReadKey();
            Console.Clear();
            l1.Utkeres();
        }
    }
}
