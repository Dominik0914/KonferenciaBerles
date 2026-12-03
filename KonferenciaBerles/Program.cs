using KonferenciaBerles;
List<Teremberles> terem = new List<Teremberles>();
foreach (var sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    terem.Add(new Teremberles(sor));
}
Console.WriteLine("Rögzített terembérlések:");
foreach(var so in terem)
{
    Console.WriteLine(so);
}
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Konferenciaközpont teljes bevétele: {terem.Sum(a=>a.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb bérlés: {terem.Min(a=>a.BereltOrakSzama)} óra, leghosszabb bérlés: {terem.Max(a=>a.BereltOrakSzama)} óra");
Console.WriteLine($"Átlagos résztvevői létszám: {terem.Average(a=>a.ResztvevokSzama):f1} fő");
var leg = terem.MaxBy(a => a.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető cég: {leg.CegNev} ({leg.FizetendoOsszeg()} Ft)");
Console.WriteLine($"Kávészünetes bérlések száma: {terem.Count(a=>a.KaveSzunet)} db");
Console.WriteLine("\nNAGYTEREM bérlések:");
foreach (var sor in terem.Where(a=>a.TeremTipus=="NAGYTEREM"))
{
    Console.WriteLine($"{sor.CegNev} ({sor.ResztvevokSzama} fő)");
}
Console.WriteLine("\nEldöntés:");
Console.WriteLine($"Volt 300 000 Ft feletti bérlés: {(terem.Max(a=>a.FizetendoOsszeg()>300000) ? "igen" : "nem")}");
Console.WriteLine("\nTop 3 legnagyobb létszámú rendezvény:");
var top3 = terem.OrderByDescending(a=>a.ResztvevokSzama).Take(3);

int i = 0;
foreach (var sor in top3)
{   
    i++;
    Console.WriteLine($" {i}. {sor.CegNev} ({sor.ResztvevokSzama} fő)");
}
