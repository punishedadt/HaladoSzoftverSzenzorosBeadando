// See https://aka.ms/new-console-template for more information
using F1SensorSystem.Models;
using F1SensorSystem.Models.Enums;

Auto auto = new Auto("CAR_44", "Versenyzo_1", 44);

MeresiAdat meres = new MeresiAdat(
    "SEB_01",
    SzenzorTipus.Sebesseg,
    "S3",
    285.5,
    "km/h",
    auto.AutoId
);

Console.WriteLine("=== F1 SZENZOR TESZT ===");

Console.WriteLine($"Autó: {auto.AutoId}");
Console.WriteLine($"Rajtszám: {auto.Rajtszam}");

Console.WriteLine($"Szenzor: {meres.SzenzorId}");
Console.WriteLine($"Típus: {meres.SzenzorTipus}");
Console.WriteLine($"Pályaszakasz: {meres.Palyaszakasz}");
Console.WriteLine($"Mért érték: {meres.Ertek} {meres.Mertekegyseg}");
Console.WriteLine($"Időpont: {meres.Idopont}");
Console.WriteLine($"Autóazonosító: {meres.AutoId}");
