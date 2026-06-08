using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class SignatureCspProvider : ISignatureCspProvider
{
	private static readonly object KeysUpdateLock = new object();

	private const int CacheExpirationTimeInMinutes = 5;

	public virtual RSACryptoServiceProvider GetCspForSigningByCertificateName(string certificateSettingName)
	{
		CspParameters orSetCachedData = MemoryCacheHelper.GetOrSetCachedData("CertificateName." + certificateSettingName, KeysUpdateLock, 5, () => GetCspParamsOffCertificateByName(certificateSettingName));
		return GetCspForSigning(orSetCachedData);
	}

	public virtual RSACryptoServiceProvider GetCspForSigningByCertificateThumbprint(string certificateThumbprint)
	{
		CspParameters orSetCachedData = MemoryCacheHelper.GetOrSetCachedData("CertificateThumbprint." + certificateThumbprint, KeysUpdateLock, 5, () => GetCspParamsOffCertificateByThumbprint(certificateThumbprint));
		return GetCspForSigning(orSetCachedData);
	}

	private RSACryptoServiceProvider GetCspForSigning(CspParameters cspParams)
	{
		try
		{
			if (cspParams == null)
			{
				Log.TraceTag(24991750u, (LogCategory)385, Log.Level.Warning, "SignatureCspProvider.GetCspForSigning: Couldn't load csp params could not be found!");
				return null;
			}
			return new RSACryptoServiceProvider(cspParams);
		}
		catch (Exception arg)
		{
			Log.TraceTag(24991751u, (LogCategory)385, Log.Level.Warning, $"SignatureCspProvider.GetCspForSigning: CSP could not be aquired. Exception: {arg}");
			return null;
		}
	}

	private X509Certificate2 GetCertificateByThumbprint(string thumbprint)
	{
		X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
		x509Store.Open(OpenFlags.ReadOnly);
		X509Certificate2 result = null;
		try
		{
			X509Certificate2Enumerator enumerator = x509Store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, validOnly: false).GetEnumerator();
			while (enumerator.MoveNext())
			{
				X509Certificate2 current = enumerator.Current;
				if (current != null)
				{
					result = current;
					break;
				}
			}
		}
		finally
		{
			x509Store.Close();
		}
		return result;
	}

	private static CspParameters GetCspParamsOffCertificateByName(string certificateSettingName)
	{
		return GetCspParamsOffCertificate(CertificateManager.GetCertificate(certificateSettingName));
	}

	private CspParameters GetCspParamsOffCertificateByThumbprint(string certificateThumbprint)
	{
		return GetCspParamsOffCertificate(GetCertificateByThumbprint(certificateThumbprint));
	}

	private static CspParameters GetCspParamsOffCertificate(X509Certificate2 cert)
	{
		if (cert == null)
		{
			Log.TraceTag(24991752u, (LogCategory)385, Log.Level.Warning, "SignatureCspProvider.GetCspParamsOffCertificate: LocalMachine Personal Store on doesn't have a matching certificate");
			return null;
		}
		if (!(cert.PrivateKey is RSACryptoServiceProvider { CspKeyContainerInfo: var cspKeyContainerInfo }))
		{
			Log.TraceTag(24991753u, (LogCategory)385, Log.Level.Warning, "SignatureCspProvider.GetCspParamsOffCertificate: The certificate's PrivateKey {0}!", cert.HasPrivateKey ? "CSP is not an RSACryptoServiceProvider" : "is not accessible");
			return null;
		}
		CspParameters cspParameters = new CspParameters();
		cspParameters.ProviderType = 24;
		cspParameters.KeyContainerName = cspKeyContainerInfo.KeyContainerName;
		cspParameters.KeyNumber = (int)cspKeyContainerInfo.KeyNumber;
		if (cspKeyContainerInfo.MachineKeyStore)
		{
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		}
		return cspParameters;
	}
}
