using System;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003BA RID: 954
	internal sealed class SPBECWebServiceClientCertificate : SPAutoSerializingObject
	{
		// Token: 0x06002D8C RID: 11660 RVA: 0x001F43D3 File Offset: 0x001F25D3
		public SPBECWebServiceClientCertificate()
		{
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x001F43E6 File Offset: 0x001F25E6
		internal SPBECWebServiceClientCertificate(SPBECWebServiceApplicationProxy serviceApplicationProxy)
		{
			if (null == serviceApplicationProxy)
			{
				throw new ArgumentNullException("serviceApplicationProxy");
			}
			this.m_CachedServiceApplicationProxy = serviceApplicationProxy;
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x001F4414 File Offset: 0x001F2614
		public X509Certificate2 Certificate
		{
			get
			{
				if (this.m_CachedCertificate == null)
				{
					lock (this.m_CachedCertificateLock)
					{
						if (this.m_CachedCertificate == null)
						{
							this.m_CachedCertificate = this.GetCertificate();
						}
					}
				}
				return this.m_CachedCertificate;
			}
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x001F4470 File Offset: 0x001F2670
		public void SetCertificate(X509Certificate2 clientCertificate)
		{
			if (clientCertificate == null)
			{
				throw new ArgumentNullException("clientCertificate");
			}
			SecureString secureString = SPCertificateAuthority.ExportCertificateToSecureString(clientCertificate);
			this.m_EncryptedCertificateBlob = new SPEncryptedString(null, this.m_CachedServiceApplicationProxy);
			this.m_EncryptedCertificateBlob.UpdateSecureStringValue(secureString);
			this.m_CachedServiceApplicationProxy.Update();
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x001F44BC File Offset: 0x001F26BC
		public void SetCertificateReference(string certificateStoreName, string certificateThumbprint)
		{
			if (string.IsNullOrEmpty(certificateStoreName))
			{
				throw new ArgumentNullException("certificateStoreName");
			}
			if (string.IsNullOrEmpty(certificateThumbprint))
			{
				throw new ArgumentNullException("certificateThumbprint");
			}
			string text = HexStringConverter.FromByteArray(HexStringConverter.ToByteArray(certificateThumbprint));
			this.m_CertificateStoreName = certificateStoreName;
			this.m_CertificateThumbprint = text;
			this.m_CachedServiceApplicationProxy.Update();
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x001F4514 File Offset: 0x001F2714
		internal void SetServiceApplicationProxy(SPBECWebServiceApplicationProxy serviceApplicationProxy)
		{
			if (null == serviceApplicationProxy)
			{
				throw new ArgumentNullException("serviceApplicationProxy");
			}
			this.m_CachedServiceApplicationProxy = serviceApplicationProxy;
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x001F4534 File Offset: 0x001F2734
		private X509Certificate2 GetCertificate()
		{
			X509Certificate2 x509Certificate = null;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					if (null == this.m_EncryptedCertificateBlob)
					{
						x509Certificate = CertificateManager.GetCertificate(this.m_CertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, this.m_CertificateThumbprint);
					}
					else
					{
						SecureString secureStringValue = this.m_EncryptedCertificateBlob.GetSecureStringValue();
						string text = SPSecureString.ToString(secureStringValue);
						byte[] array = Convert.FromBase64String(text);
						x509Certificate = new X509Certificate2(array, null);
					}
				}
			}
			catch
			{
				throw;
			}
			return x509Certificate;
		}

		// Token: 0x040020DE RID: 8414
		[Persisted]
		private SPEncryptedString m_EncryptedCertificateBlob;

		// Token: 0x040020DF RID: 8415
		[Persisted]
		private string m_CertificateStoreName;

		// Token: 0x040020E0 RID: 8416
		[Persisted]
		private string m_CertificateThumbprint;

		// Token: 0x040020E1 RID: 8417
		private X509Certificate2 m_CachedCertificate;

		// Token: 0x040020E2 RID: 8418
		private SPBECWebServiceApplicationProxy m_CachedServiceApplicationProxy;

		// Token: 0x040020E3 RID: 8419
		private object m_CachedCertificateLock = new object();
	}
}
