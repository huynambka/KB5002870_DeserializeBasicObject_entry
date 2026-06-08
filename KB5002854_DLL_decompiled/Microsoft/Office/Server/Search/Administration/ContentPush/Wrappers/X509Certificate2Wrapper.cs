using System.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal class X509Certificate2Wrapper : ICertificateWrapper
{
	private readonly X509Certificate2 cert;

	public string Thumbprint => cert.Thumbprint;

	public string Subject => cert.Subject;

	public X509Certificate2 Certificate => cert;

	internal X509Certificate2Wrapper(X509Certificate2 certificate)
	{
		cert = certificate;
	}

	public byte[] Export(X509ContentType contentType, SecureString certificatePassword)
	{
		return cert.Export(contentType, certificatePassword);
	}
}
