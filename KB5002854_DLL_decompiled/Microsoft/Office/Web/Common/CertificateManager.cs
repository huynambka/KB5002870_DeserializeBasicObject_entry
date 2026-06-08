using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime;

namespace Microsoft.Office.Web.Common;

public static class CertificateManager
{
	public enum CertificateAuthority
	{
		Unspecified,
		Product,
		TestInProduction
	}

	private const LogCategory LogCategory = (LogCategory)410;

	private static readonly Dictionary<CertificateAuthority, X509Certificate2Collection> _caCertificates = new Dictionary<CertificateAuthority, X509Certificate2Collection>(10);

	public static X509Certificate2 GetCertificate(string certificateSettingName)
	{
		return GetCertificate(certificateSettingName, StoreName.My);
	}

	public static X509Certificate2 GetCertificate(string certificateSettingName, StoreName certificateStore)
	{
		X509Certificate2Collection certificates = GetCertificates(certificateSettingName, certificateStore);
		if (certificates == null || certificates.Count == 0)
		{
			return null;
		}
		if (certificates.Count == 1)
		{
			return certificates[0];
		}
		DateTime now = DateTime.UtcNow;
		List<X509Certificate2> list = new List<X509Certificate2>(from cert in certificates.OfType<X509Certificate2>()
			where cert.NotAfter >= now && cert.NotBefore <= now
			select cert);
		if (list.Count == 1)
		{
			return list[0];
		}
		if (list.Count > 1)
		{
			return (from cert in list
				orderby cert.NotAfter descending, cert.NotBefore descending
				select cert).First();
		}
		X509Certificate2 result = null;
		TimeSpan timeSpan = TimeSpan.MaxValue;
		X509Certificate2Enumerator enumerator = certificates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			X509Certificate2 current = enumerator.Current;
			TimeSpan timeSpan2 = ((!(current.NotAfter < now)) ? (current.NotBefore - now) : (now - current.NotAfter));
			if (timeSpan2 < timeSpan)
			{
				timeSpan = timeSpan2;
				result = current;
			}
		}
		return result;
	}

	public static X509Certificate2Collection GetCertificates(string certificateSettingName)
	{
		return GetCertificates(certificateSettingName, StoreName.My);
	}

	public static X509Certificate2Collection GetCertificates(string certificateSettingName, StoreName certificateStore)
	{
		if (!Config.TryGetClusterSpecificValue<string>(GetFullCertificateSettingName(certificateSettingName), out var value))
		{
			Log.TraceTag(5629089u, (LogCategory)389, Log.Level.Warning, "No deployment setting was found for certificate {0}", certificateSettingName);
			return null;
		}
		X509Store x509Store = new X509Store(certificateStore, StoreLocation.LocalMachine);
		x509Store.Open(OpenFlags.ReadOnly);
		X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
		try
		{
			X509Certificate2Enumerator enumerator = x509Store.Certificates.Find(X509FindType.FindByThumbprint, value, validOnly: false).GetEnumerator();
			while (enumerator.MoveNext())
			{
				X509Certificate2 current = enumerator.Current;
				if (current != null)
				{
					x509Certificate2Collection.Add(current);
				}
			}
			return x509Certificate2Collection;
		}
		finally
		{
			x509Store.Close();
		}
	}

	public static X509Certificate2Collection GetCertificateAuthorityCertificates(CertificateAuthority certificateAuthority)
	{
		if (certificateAuthority == CertificateAuthority.Unspecified)
		{
			throw new ArgumentOutOfRangeException("certificateAuthority", "CertificateAuthority value must be explicitly specified");
		}
		if (_caCertificates.TryGetValue(certificateAuthority, out var value))
		{
			return value;
		}
		value = new X509Certificate2Collection();
		X509Certificate2 certificate = GetCertificate(string.Concat(certificateAuthority, "CA"), StoreName.CertificateAuthority);
		if (certificate != null)
		{
			Log.TraceTag(5629090u, (LogCategory)410, Log.Level.Verbose, "Found primary CA cert for purpose {0}. CN={1}, Thumbprint={2}", certificateAuthority, certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false), certificate.Thumbprint);
			value.Add(certificate);
		}
		else
		{
			Log.TraceTag(5629091u, (LogCategory)410, Log.Level.Error, "Could not find primary CA cert for purpose {0}, things might not go so well...", certificateAuthority);
		}
		string certificateSettingName = string.Concat(certificateAuthority, "CA_Upgrade");
		if (!Config.TryGetClusterSpecificValue<string>(GetFullCertificateSettingName(certificateSettingName), out var _))
		{
			Log.TraceTag(5629120u, (LogCategory)410, Log.Level.Info, "No CA upgrade certificate for purpose {0} was specified in deployment", certificateAuthority);
		}
		else
		{
			X509Certificate2 certificate2 = GetCertificate(certificateSettingName, StoreName.CertificateAuthority);
			if (certificate2 != null)
			{
				if (certificate2.Equals(certificate))
				{
					Log.TraceTag(5629121u, (LogCategory)410, Log.Level.Info, "Upgrade certificate and primary certificate for purpose {0} are the same, ignoring upgrade certificate", certificateAuthority);
				}
				else
				{
					Log.TraceTag(5629122u, (LogCategory)410, Log.Level.Verbose, "Found upgrade CA cert for purpose {0}. CN={1}, Thumbprint={2}", certificateAuthority, certificate2.GetNameInfo(X509NameType.SimpleName, forIssuer: false), certificate2.Thumbprint);
					value.Add(certificate2);
				}
			}
			else
			{
				Log.TraceTag(5629123u, (LogCategory)410, Log.Level.Error, "Could not find upgrade CA cert for purpose {0}, but one was specified.", certificateAuthority);
			}
		}
		_caCertificates[certificateAuthority] = value;
		return value;
	}

	public static void RemoveCertificate(StoreName storeName, X509Certificate2 cert)
	{
		X509Store x509Store = new X509Store(storeName, StoreLocation.LocalMachine);
		x509Store.Open(OpenFlags.ReadWrite);
		x509Store.Remove(cert);
		x509Store.Close();
	}

	public static bool IsCertificateTrusted(HttpClientCertificate clientCertificate, CertificateAuthority certificateAuthority)
	{
		if (clientCertificate == null || !clientCertificate.IsPresent)
		{
			return false;
		}
		try
		{
			return IsCertificateTrusted(new X509Certificate2(clientCertificate.Certificate), certificateAuthority);
		}
		catch (CryptographicException)
		{
		}
		return false;
	}

	public static bool IsCertificateTrusted(X509Certificate2 cert, CertificateAuthority certificateAuthority)
	{
		if (cert == null)
		{
			return false;
		}
		if (certificateAuthority == CertificateAuthority.Unspecified)
		{
			throw new ArgumentOutOfRangeException("certificateAuthority", "CertificateAuthority value must be explicitly specified");
		}
		if (!CrlHelper.EnsureFreshCrl(cert))
		{
			Log.TraceTag(5629124u, (LogCategory)410, Log.Level.Warning, "Reporting certificate '{0}' as not trusted because the cached CRL from '{1}' is stale and could not be updated", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false), cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true));
			return false;
		}
		X509Chain x509Chain = new X509Chain(useMachineContext: false)
		{
			ChainPolicy = new X509ChainPolicy
			{
				RevocationMode = X509RevocationMode.Online,
				RevocationFlag = X509RevocationFlag.EndCertificateOnly,
				UrlRetrievalTimeout = RuntimeSettings.Instance.CrlHelperUrlFetchTimeout.CurrentValue,
				VerificationTime = DateTime.UtcNow
			}
		};
		if (!x509Chain.Build(cert))
		{
			if (x509Chain.ChainStatus == null || x509Chain.ChainStatus.Length == 0)
			{
				Log.TraceTag(5629125u, (LogCategory)410, Log.Level.Error, "X509Chain failed to build for certificate '{0}', but reported no reasons why", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false));
			}
			else
			{
				Log.TraceTag(5629126u, (LogCategory)410, Log.Level.Info, "Rejecting certificate '{0}' because of failed validation: {1}", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false), string.Join(", ", x509Chain.ChainStatus.Select((X509ChainStatus status) => status.StatusInformation.Trim())));
			}
			return false;
		}
		if (x509Chain.ChainElements == null || x509Chain.ChainElements.Count < 2)
		{
			Log.TraceTag(5629127u, (LogCategory)410, Log.Level.Info, "Rejecting certificate '{0}' because there aren't enough elements in the chain to be trusted", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false));
			return false;
		}
		X509Certificate2 certificate = x509Chain.ChainElements[1].Certificate;
		X509Certificate2Enumerator enumerator = GetCertificateAuthorityCertificates(certificateAuthority).GetEnumerator();
		while (enumerator.MoveNext())
		{
			X509Certificate2 current = enumerator.Current;
			if (current.Equals(certificate))
			{
				TimeSpan timeSpan = cert.NotAfter - DateTime.UtcNow;
				TimeSpan currentValue = RuntimeSettings.Instance.CertificateManagerExpiringCertTolerance.CurrentValue;
				if (timeSpan < currentValue)
				{
					Log.TraceTag(6877893u, (LogCategory)410, Log.Level.Warning, "Accepting certificate '{0}' that is expiring after {1}", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false), cert.NotAfter);
				}
				Log.TraceTag(5629128u, (LogCategory)410, Log.Level.Info, "Accepting certificate '{0}' issued by CA '{1}'", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false), current.GetNameInfo(X509NameType.SimpleName, forIssuer: false));
				return true;
			}
		}
		Log.TraceTag(5629129u, (LogCategory)410, Log.Level.Info, "Rejecting certificate '{0}' because its issuer '{1}' is not a CA for purpose {2}", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false), cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true), certificateAuthority);
		return false;
	}

	public static bool IsOsiS2SCertTrusted(X509Certificate2 certToValidate)
	{
		string text = "OsiS2SParent";
		if (!Config.TryGetClusterSpecificValue<string>(text, out var value) || string.IsNullOrWhiteSpace(value))
		{
			Log.TraceTag(20718232u, (LogCategory)410, Log.Level.Info, "The '{0}' setting was not found.  Rejecting certificate for OSI S2S validation.", text);
			return false;
		}
		X509Chain chain = new X509Chain
		{
			ChainPolicy = 
			{
				RevocationMode = X509RevocationMode.NoCheck,
				RevocationFlag = X509RevocationFlag.ExcludeRoot,
				VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority,
				VerificationTime = DateTime.Now
			}
		};
		string[] array = value.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			X509Certificate2 certificate = new X509Certificate2(Convert.FromBase64String(array[i]));
			chain.ChainPolicy.ExtraStore.Add(certificate);
		}
		bool flag = chain.Build(certToValidate);
		bool flag2 = chain.ChainElements.Cast<X509ChainElement>().Any((X509ChainElement c) => chain.ChainPolicy.ExtraStore.Contains(c.Certificate));
		Log.TraceTag(20718233u, (LogCategory)410, Log.Level.Info, "Chain built successfully: {0}; Chain has expected root: {1}.", flag, flag2);
		return flag && flag2;
	}

	private static string GetFullCertificateSettingName(string certificateSettingName)
	{
		return "Certificates." + certificateSettingName;
	}
}
