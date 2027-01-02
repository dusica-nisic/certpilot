using CertPilot.Core;

var root = RootCaGenerator.Create("CertPilot Root CA", 15);


Console.WriteLine("Root CA je napravljen:");
Console.WriteLine($"  Subject:        {root.Subject}");
Console.WriteLine($"  Issuer:         {root.Issuer}");
Console.WriteLine($"  Vazi od:        {root.NotBefore}");
Console.WriteLine($"  Vazi do:        {root.NotAfter}");
Console.WriteLine($"  Serijski broj:  {root.SerialNumber}");
Console.WriteLine($"  Ima privatni kljuc: {root.HasPrivateKey}");


Directory.CreateDirectory("secrets");

File.WriteAllText("secrets/root-ca.crt", root.ExportCertificatePem());

Console.WriteLine("Sertifikat sacuvan u secrets/root-ca.crt");