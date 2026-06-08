using System.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal interface ICertificateWrapper
{
	string Thumbprint { get; }

	string Subject { get; }

	X509Certificate2 Certificate { get; }

	byte[] Export(X509ContentType contentType, SecureString certificatePassword);
}
