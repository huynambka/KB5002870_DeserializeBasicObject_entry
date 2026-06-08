using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B5F RID: 7007
	[Guid("050088CC-CE2A-4AE7-90D4-5E34A85F2EAC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLocalLoginProvider : SPTrustedSecurityTokenService
	{
		// Token: 0x060116BB RID: 71355 RVA: 0x006C7D98 File Offset: 0x006C5F98
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPLocalLoginProvider()
			: base(SPSecurityTokenServiceManager.LocalOrThrow, "SharePoint", "SharePoint", true)
		{
			base.IsSelfIssuer = true;
		}

		// Token: 0x17005517 RID: 21783
		// (get) Token: 0x060116BC RID: 71356 RVA: 0x006C7DB8 File Offset: 0x006C5FB8
		public string SigningCertificateStoreName
		{
			get
			{
				string text = null;
				SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
				if (null != local)
				{
					text = local.SigningCertificateStoreName;
				}
				return text;
			}
		}

		// Token: 0x17005518 RID: 21784
		// (get) Token: 0x060116BD RID: 71357 RVA: 0x006C7DE0 File Offset: 0x006C5FE0
		public string SigningCertificateThumbprint
		{
			get
			{
				string text = null;
				SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
				if (null != local)
				{
					text = local.SigningCertificateThumbprint;
				}
				return text;
			}
		}

		// Token: 0x17005519 RID: 21785
		// (get) Token: 0x060116BE RID: 71358 RVA: 0x006C7E08 File Offset: 0x006C6008
		public X509Certificate2 EncryptionCertificate
		{
			get
			{
				X509Certificate2 x509Certificate = null;
				SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
				if (null != local)
				{
					x509Certificate = local.EncryptionCertificate;
				}
				return x509Certificate;
			}
		}

		// Token: 0x1700551A RID: 21786
		// (get) Token: 0x060116BF RID: 71359 RVA: 0x006C7E30 File Offset: 0x006C6030
		// (set) Token: 0x060116C0 RID: 71360 RVA: 0x006C7E4C File Offset: 0x006C604C
		public override string RegisteredIssuerName
		{
			get
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				return localOrThrow.NameIdentifier;
			}
			internal set
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				localOrThrow.NameIdentifier = value;
			}
		}

		// Token: 0x1700551B RID: 21787
		// (get) Token: 0x060116C1 RID: 71361 RVA: 0x006C7E66 File Offset: 0x006C6066
		internal SPSecurityTokenServiceMetadataDocument GlobalMetadataDocument
		{
			get
			{
				if (this.m_GlobalMetadataDocument == null)
				{
					this.m_GlobalMetadataDocument = this.BuildGlobalMetadataDocument();
				}
				return this.m_GlobalMetadataDocument.Clone();
			}
		}

		// Token: 0x1700551C RID: 21788
		// (get) Token: 0x060116C2 RID: 71362 RVA: 0x006C7E87 File Offset: 0x006C6087
		internal SPSecurityTokenServiceMetadataDocument RootCertificateMetadataDocument
		{
			get
			{
				if (this.m_RootCertificateMetadataDocument == null)
				{
					this.m_RootCertificateMetadataDocument = this.BuildRootCertificateMetadataDocument();
				}
				return this.m_RootCertificateMetadataDocument;
			}
		}

		// Token: 0x060116C3 RID: 71363 RVA: 0x006C7EA4 File Offset: 0x006C60A4
		protected internal override X509Certificate2 GetSigningCertificate()
		{
			X509Certificate2 x509Certificate = null;
			SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
			if (null != local)
			{
				x509Certificate = local.SigningCertificate;
			}
			return x509Certificate;
		}

		// Token: 0x060116C4 RID: 71364 RVA: 0x006C7ECC File Offset: 0x006C60CC
		protected internal override SPX509Certificate2ReadOnlyCollection GetAdditionalSigningCertificates()
		{
			X509Certificate2 x509Certificate = null;
			SPSecurityTokenServiceApplication local = SPSecurityTokenServiceApplication.Local;
			if (null != local)
			{
				x509Certificate = local.NextSignginCertificate;
			}
			SPX509Certificate2ReadOnlyCollection spx509Certificate2ReadOnlyCollection;
			if (x509Certificate != null)
			{
				spx509Certificate2ReadOnlyCollection = new SPX509Certificate2ReadOnlyCollection(new X509Certificate2[] { x509Certificate });
			}
			else
			{
				spx509Certificate2ReadOnlyCollection = new SPX509Certificate2ReadOnlyCollection(new X509Certificate2[0]);
			}
			return spx509Certificate2ReadOnlyCollection;
		}

		// Token: 0x060116C5 RID: 71365 RVA: 0x006C7F18 File Offset: 0x006C6118
		private SPSecurityTokenServiceMetadataKey CreateKeyMetadata(X509Certificate2 certificate, SPSecurityTokenServiceMetadataKeyUsage usage)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (usage == SPSecurityTokenServiceMetadataKeyUsage.Signing && !certificate.HasPrivateKey)
			{
				ULS.SendTraceTag(1381266U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPLocalLoginProvider: Certficate supplied doesn't have a private key.");
				throw new ArgumentException(null, "certificate");
			}
			return new SPSecurityTokenServiceMetadataKey
			{
				Usage = usage.ToString(),
				KeyValue = new SPSecurityTokenServiceMetadataKeyValue
				{
					Type = "x509certificate",
					Value = Convert.ToBase64String(certificate.Export(X509ContentType.Cert))
				}
			};
		}

		// Token: 0x060116C6 RID: 71366 RVA: 0x006C7FA4 File Offset: 0x006C61A4
		public override void Update()
		{
			this.m_GlobalMetadataDocument = null;
			base.Update();
		}

		// Token: 0x060116C7 RID: 71367 RVA: 0x006C7FB4 File Offset: 0x006C61B4
		internal SPSecurityTokenServiceMetadataDocument BuildGlobalMetadataDocument()
		{
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = new SPSecurityTokenServiceMetadataDocument();
			spsecurityTokenServiceMetadataDocument.ServiceName = (spsecurityTokenServiceMetadataDocument.Name = SPApplicationPrincipalName.SharePointApplicationName);
			spsecurityTokenServiceMetadataDocument.Keys = new List<SPSecurityTokenServiceMetadataKey>();
			this.AddCertificiateToMetadata(spsecurityTokenServiceMetadataDocument, base.SigningCertificate);
			foreach (X509Certificate2 x509Certificate in base.AdditionalSigningCertificates)
			{
				this.AddCertificiateToMetadata(spsecurityTokenServiceMetadataDocument, x509Certificate);
			}
			return spsecurityTokenServiceMetadataDocument;
		}

		// Token: 0x060116C8 RID: 71368 RVA: 0x006C8038 File Offset: 0x006C6238
		private SPSecurityTokenServiceMetadataDocument BuildRootCertificateMetadataDocument()
		{
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = new SPSecurityTokenServiceMetadataDocument();
			spsecurityTokenServiceMetadataDocument.Name = "SharePoint";
			spsecurityTokenServiceMetadataDocument.Keys = new List<SPSecurityTokenServiceMetadataKey>();
			this.AddRootCertificateToMetadata(spsecurityTokenServiceMetadataDocument, base.SigningCertificate);
			foreach (X509Certificate2 x509Certificate in base.AdditionalSigningCertificates)
			{
				this.AddRootCertificateToMetadata(spsecurityTokenServiceMetadataDocument, x509Certificate);
			}
			return spsecurityTokenServiceMetadataDocument;
		}

		// Token: 0x060116C9 RID: 71369 RVA: 0x006C80B0 File Offset: 0x006C62B0
		private void AddRootCertificateToMetadata(SPSecurityTokenServiceMetadataDocument metadataDocument, X509Certificate2 certificate)
		{
			if (metadataDocument == null)
			{
				throw new ArgumentNullException("metadataDocument");
			}
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509Certificate2 x509Certificate = SPJsonMetadataUtilities.GetRootCertificate(certificate);
			if (x509Certificate == null)
			{
				x509Certificate = certificate;
			}
			metadataDocument.Keys.Add(this.CreateKeyMetadata(x509Certificate, SPSecurityTokenServiceMetadataKeyUsage.RootSigningCertificate));
		}

		// Token: 0x060116CA RID: 71370 RVA: 0x006C80F8 File Offset: 0x006C62F8
		private void AddCertificiateToMetadata(SPSecurityTokenServiceMetadataDocument metadataDocument, X509Certificate2 certificate)
		{
			if (metadataDocument == null)
			{
				throw new ArgumentNullException("metadataDocument");
			}
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			metadataDocument.Keys.Add(this.CreateKeyMetadata(certificate, SPSecurityTokenServiceMetadataKeyUsage.Signing));
		}

		// Token: 0x0400B790 RID: 46992
		internal const string Issuer = "SharePoint";

		// Token: 0x0400B791 RID: 46993
		private SPSecurityTokenServiceMetadataDocument m_GlobalMetadataDocument;

		// Token: 0x0400B792 RID: 46994
		private SPSecurityTokenServiceMetadataDocument m_RootCertificateMetadataDocument;
	}
}
