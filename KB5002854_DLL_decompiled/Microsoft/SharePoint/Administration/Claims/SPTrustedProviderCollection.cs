using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("3587D565-D746-4207-B446-66206ADECAF3")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTrustedProviderCollection<T> : SPPersistedChildCollection<T> where T : SPTrustedProviderBase
{
	private static int CompareProviders(T x, T y)
	{
		return string.Compare(x.Name, y.Name, StringComparison.InvariantCultureIgnoreCase);
	}

	internal SPTrustedProviderCollection(SPSecurityTokenServiceManager parent)
		: base((SPPersistedObject)parent, (Comparison<T>)CompareProviders)
	{
	}

	public T GetProviderByName(string providerName)
	{
		T result = null;
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (string.Equals(current.Name, providerName, StringComparison.InvariantCultureIgnoreCase))
				{
					result = current;
					return result;
				}
			}
		}
		return result;
	}

	public T GetProviderBySigningCertificate(X509Certificate2 certificate, string providerIssuerName)
	{
		if (certificate == null)
		{
			return null;
		}
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (!SPTrustedProviderBase.IssuerNameMatches(providerIssuerName, current.RegisteredIssuerName))
				{
					continue;
				}
				if (certificate.Equals(current.SigningCertificate))
				{
					return current;
				}
				foreach (X509Certificate2 additionalSigningCertificate in current.AdditionalSigningCertificates)
				{
					if (certificate.Equals(additionalSigningCertificate))
					{
						return current;
					}
				}
			}
		}
		return null;
	}

	public T GetProviderBySigningCertificate(X509Certificate2 certificate)
	{
		return GetProviderBySigningCertificate(certificate, string.Empty);
	}

	internal IEnumerable<T> GetProvidersBySigningCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		using IEnumerator<T> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			T provider = enumerator.Current;
			T val = provider;
			if (certificate.Equals(val.SigningCertificate))
			{
				yield return provider;
			}
		}
	}

	public override T Add(T newObj)
	{
		if (newObj.Name.Length > 50)
		{
			throw new ArgumentException(SPResource.GetString("ClaimProviderMaxLength"));
		}
		if (null != GetProviderBySigningCertificate(newObj.SigningCertificate, newObj.RegisteredIssuerName))
		{
			throw new ArgumentException(SPResource.GetString("TrustedProviderCertificate"));
		}
		return base.Add(newObj);
	}
}
