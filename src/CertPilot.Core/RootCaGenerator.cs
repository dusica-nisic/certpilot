
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
namespace CertPilot.Core;

public static class RootCaGenerator
{

    public static X509Certificate2 Create(string name, int validYears)
    {
        using ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP384);

        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA384);
        request.CertificateExtensions.Add(
                   new X509BasicConstraintsExtension(
                       certificateAuthority: true,
                       hasPathLengthConstraint: true,
                       pathLengthConstraint: 1,
                       critical: true));

        request.CertificateExtensions.Add(
                   new X509KeyUsageExtension(
                       X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign,
                       critical: true));
        request.CertificateExtensions.Add(
            new X509SubjectKeyIdentifierExtension(request.PublicKey, critical: false));


         DateTimeOffset now = DateTimeOffset.UtcNow;
        return request.CreateSelfSigned(now, now.AddYears(validYears));
    }
}