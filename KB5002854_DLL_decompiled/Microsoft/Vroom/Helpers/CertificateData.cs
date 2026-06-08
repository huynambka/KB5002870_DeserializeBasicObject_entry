using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Vroom.Helpers;

public sealed class CertificateData
{
	public X509Certificate2 Certificate { get; set; }
}
