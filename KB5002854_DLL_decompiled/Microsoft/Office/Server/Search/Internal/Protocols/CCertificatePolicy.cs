using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Internal.Protocols;

internal class CCertificatePolicy : ICertificatePolicy
{
	private const uint CertCN_NO_MATCH = 2148204815u;

	public bool CheckValidationResult(ServicePoint sp, X509Certificate cert, WebRequest request, int problem)
	{
		if (problem == 0 || problem == -2146762481)
		{
			return true;
		}
		return false;
	}
}
