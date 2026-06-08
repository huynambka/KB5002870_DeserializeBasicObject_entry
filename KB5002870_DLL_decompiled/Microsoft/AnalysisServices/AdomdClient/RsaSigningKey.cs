using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class RsaSigningKey : SigningKey
{
	internal RsaSigningKey(SafeCryptKeyHandle keyHandle, X509Certificate2 certificate)
		: base(keyHandle, certificate)
	{
	}

	public override byte[] Sign(byte[] data, SignatureHashAlgorithm hashAlgorithm)
	{
		HashAlgorithm hashAlgorithm2 = hashAlgorithm.CreateAlgorithm();
		byte[] array = hashAlgorithm2.ComputeHash(data);
		CngNative.BCRYPT_PKCS1_PADDING_INFO pPaddingInfo = new CngNative.BCRYPT_PKCS1_PADDING_INFO
		{
			pszAlgId = hashAlgorithm.Name
		};
		CngNative.ErrorCode status = CngNative.NCryptSignHashPkcs1(base.KeyHandle, ref pPaddingInfo, array, array.Length, null, 0, out var pcbResult, CngNative.AsymmetricPaddingMode.Pkcs1);
		CngNative.VerifyStatus(status);
		byte[] array2 = new byte[pcbResult];
		status = CngNative.NCryptSignHashPkcs1(base.KeyHandle, ref pPaddingInfo, array, array.Length, array2, array2.Length, out pcbResult, CngNative.AsymmetricPaddingMode.Pkcs1);
		CngNative.VerifyStatus(status);
		return array2;
	}
}
