using System;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class SignatureHelper : ISignatureHelper
{
	private const string HashingAlgorithm = "SHA256";

	private readonly ISignatureCspProvider signatureCspProvider;

	public SignatureHelper(ISignatureCspProvider signatureCspProvider)
	{
		this.signatureCspProvider = signatureCspProvider;
	}

	public bool CreateSignature(string dataToSign, string certificateSettingName, out byte[] signature, out string certificateThumbprint, string salt = null)
	{
		Log.TraceTag(24991754u, (LogCategory)385, Log.Level.Verbose, "SignatureHelper.CreateSignature: Beginning signature creation");
		signature = null;
		certificateThumbprint = string.Empty;
		using RSACryptoServiceProvider key = signatureCspProvider.GetCspForSigningByCertificateName(certificateSettingName);
		try
		{
			byte[] rgbHash = ComputeHashForData(SaltedData(dataToSign, salt));
			RSAPKCS1SignatureFormatter rSAPKCS1SignatureFormatter = new RSAPKCS1SignatureFormatter(key);
			rSAPKCS1SignatureFormatter.SetHashAlgorithm("SHA256");
			signature = rSAPKCS1SignatureFormatter.CreateSignature(rgbHash);
			return signature != null && signature.Length != 0 && Config.TryGetClusterSpecificValue<string>(GetFullCertificateSettingName(certificateSettingName), out certificateThumbprint);
		}
		catch (Exception arg)
		{
			Log.TraceTag(24991755u, (LogCategory)385, Log.Level.Info, $"SignatureHelper.CreateSignature: Failed to create signature. Exception: {arg}");
			return false;
		}
	}

	public bool VerifySignatureByCertificateThumbprint(string dataToVerify, byte[] signature, string certificateThumbprint, string salt = null)
	{
		if (string.IsNullOrEmpty(certificateThumbprint))
		{
			throw new ArgumentException("certificateThumbprint cannot be null");
		}
		byte[] dataHash = ComputeHashForData(SaltedData(dataToVerify, salt));
		using (RSACryptoServiceProvider rsa = signatureCspProvider.GetCspForSigningByCertificateThumbprint(certificateThumbprint))
		{
			if (VerifySignatureInternal(dataHash, signature, rsa))
			{
				return true;
			}
		}
		Log.TraceTag(24991756u, (LogCategory)385, Log.Level.Warning, "SignatureHelper.VerifySignatureByCertificateThumbprint: Signature is invalid");
		return false;
	}

	public bool VerifySignatureByCertificateName(string dataToVerify, byte[] signature, string certificateSettingName, string salt = null)
	{
		return VerifySignatureByCertificateNames(dataToVerify, signature, new string[1] { certificateSettingName }, salt);
	}

	public bool VerifySignatureByCertificateNames(string dataToVerify, byte[] signature, string[] certificateSettingNames, string salt = null)
	{
		if (certificateSettingNames == null)
		{
			throw new ArgumentException("certificateSettingNames cannot be null");
		}
		Log.TraceTag(24991757u, (LogCategory)385, Log.Level.Verbose, "SignatureHelper.VerifySignature: Beginning signature validation");
		byte[] dataHash = ComputeHashForData(SaltedData(dataToVerify, salt));
		foreach (string certificateSettingName in certificateSettingNames)
		{
			using RSACryptoServiceProvider rsa = signatureCspProvider.GetCspForSigningByCertificateName(certificateSettingName);
			if (VerifySignatureInternal(dataHash, signature, rsa))
			{
				return true;
			}
		}
		Log.TraceTag(24991758u, (LogCategory)385, Log.Level.Warning, "SignatureHelper.VerifySignatureByCertificateNames: Signature is invalid");
		return false;
	}

	private static byte[] ComputeHashForData(string data)
	{
		Log.TraceTag(24991759u, (LogCategory)385, Log.Level.Verbose, "SignatureHelper.ComputeHashForData: Computing hash");
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		return sHA256CryptoServiceProvider.ComputeHash(bytes);
	}

	private static string SaltedData(string data, string salt)
	{
		if (!string.IsNullOrEmpty(salt))
		{
			return $"{salt}_{data}";
		}
		return data;
	}

	private bool VerifySignatureInternal(byte[] dataHash, byte[] signature, RSACryptoServiceProvider rsa)
	{
		try
		{
			RSAPKCS1SignatureDeformatter rSAPKCS1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
			rSAPKCS1SignatureDeformatter.SetHashAlgorithm("SHA256");
			bool flag = rSAPKCS1SignatureDeformatter.VerifySignature(dataHash, signature);
			Log.TraceTag(24991760u, (LogCategory)385, Log.Level.Verbose, $"SignatureHelper.VerifySignatureInternal: Succeeded verifying signature. Result: {flag}");
			return flag;
		}
		catch (Exception arg)
		{
			Log.TraceTag(24991761u, (LogCategory)385, Log.Level.Info, $"SignatureHelper.VerifySignatureInternal: Failed to verify signature. Exception: {arg}");
			return false;
		}
	}

	private static string GetFullCertificateSettingName(string certificateSettingName)
	{
		return "Certificates." + certificateSettingName;
	}
}
