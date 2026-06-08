using System.Security.Cryptography;

namespace Microsoft.Office.Web.Common;

public interface ISignatureCspProvider
{
	RSACryptoServiceProvider GetCspForSigningByCertificateName(string certificateSettingName);

	RSACryptoServiceProvider GetCspForSigningByCertificateThumbprint(string certificateThumbprint);
}
