namespace Microsoft.Office.Web.Common;

public interface ISignatureHelper
{
	bool CreateSignature(string dataToSign, string certificateSettingName, out byte[] signature, out string certificateThumbprint, string salt = null);

	bool VerifySignatureByCertificateThumbprint(string dataToVerify, byte[] signature, string certificateThumbprint, string salt = null);

	bool VerifySignatureByCertificateName(string dataToVerify, byte[] signature, string certificateSettingName, string salt = null);

	bool VerifySignatureByCertificateNames(string dataToVerify, byte[] signature, string[] certificateSettingNames, string salt = null);
}
