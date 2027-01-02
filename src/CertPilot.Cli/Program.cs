using CertPilot.Core;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;


if (File.Exists("secrets/root-ca.crt"))
{
    Console.WriteLine("Root CA vec postoji (secrets/root-ca.crt). Novi se ne pravi.");
    Console.WriteLine("Ako zaista zelis novi Root CA, prvo rucno obrisi folder secrets.");
    return;
}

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

Console.Write("Lozinka za privatni kljuc Root CA: ");
string password = ReadPassword();

using ECDsa rootKey = root.GetECDsaPrivateKey()!;

var pbe = new PbeParameters(
    PbeEncryptionAlgorithm.Aes256Cbc,
    HashAlgorithmName.SHA256,
    iterationCount: 600_000);

string keyPem = rootKey.ExportEncryptedPkcs8PrivateKeyPem(password, pbe);
File.WriteAllText("secrets/root-ca.key", keyPem);
Console.WriteLine("Sifrovan privatni kljuc sacuvan u secrets/root-ca.key");
Console.WriteLine("Sifrovan privatni kljuc sacuvan u secrets/root-ca.key");
static string ReadPassword()
{
    var password = new StringBuilder();

    while (true)
    {
        ConsoleKeyInfo key = Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.Enter)
            break;

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
                password.Length--;
        }
        else if (!char.IsControl(key.KeyChar))
        {
            password.Append(key.KeyChar);
        }
    }

    Console.WriteLine();
    return password.ToString();
}