using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B96 RID: 7062
	[Guid("3587D565-D746-4207-B446-66206ADECAF3")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPTrustedProviderCollection<T> : SPPersistedChildCollection<T> where T : SPTrustedProviderBase
	{
		// Token: 0x0601193C RID: 71996 RVA: 0x006D17A0 File Offset: 0x006CF9A0
		private static int CompareProviders(T x, T y)
		{
			return string.Compare(x.Name, y.Name, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0601193D RID: 71997 RVA: 0x006D17C2 File Offset: 0x006CF9C2
		internal SPTrustedProviderCollection(SPSecurityTokenServiceManager parent)
			: base(parent, new Comparison<T>(SPTrustedProviderCollection<T>.CompareProviders))
		{
		}

		// Token: 0x0601193E RID: 71998 RVA: 0x006D17D8 File Offset: 0x006CF9D8
		public T GetProviderByName(string providerName)
		{
			T t = default(T);
			foreach (T t2 in this)
			{
				if (string.Equals(t2.Name, providerName, StringComparison.InvariantCultureIgnoreCase))
				{
					t = t2;
					break;
				}
			}
			return t;
		}

		// Token: 0x0601193F RID: 71999 RVA: 0x006D183C File Offset: 0x006CFA3C
		public T GetProviderBySigningCertificate(X509Certificate2 certificate, string providerIssuerName)
		{
			if (certificate == null)
			{
				return default(T);
			}
			foreach (T t in this)
			{
				bool flag = SPTrustedProviderBase.IssuerNameMatches(providerIssuerName, t.RegisteredIssuerName);
				if (flag)
				{
					if (certificate.Equals(t.SigningCertificate))
					{
						return t;
					}
					foreach (X509Certificate2 x509Certificate in t.AdditionalSigningCertificates)
					{
						if (certificate.Equals(x509Certificate))
						{
							return t;
						}
					}
				}
			}
			return default(T);
		}

		// Token: 0x06011940 RID: 72000 RVA: 0x006D1920 File Offset: 0x006CFB20
		public T GetProviderBySigningCertificate(X509Certificate2 certificate)
		{
			return this.GetProviderBySigningCertificate(certificate, string.Empty);
		}

		// Token: 0x06011941 RID: 72001 RVA: 0x006D1AFC File Offset: 0x006CFCFC
		internal IEnumerable<T> GetProvidersBySigningCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			foreach (T provider in this)
			{
				T t = provider;
				if (certificate.Equals(t.SigningCertificate))
				{
					yield return provider;
				}
			}
			yield break;
		}

		// Token: 0x06011942 RID: 72002 RVA: 0x006D1B20 File Offset: 0x006CFD20
		public override T Add(T newObj)
		{
			if (newObj.Name.Length > 50)
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderMaxLength", new object[0]));
			}
			if (null != this.GetProviderBySigningCertificate(newObj.SigningCertificate, newObj.RegisteredIssuerName))
			{
				throw new ArgumentException(SPResource.GetString("TrustedProviderCertificate", new object[0]));
			}
			return base.Add(newObj);
		}
	}
}
