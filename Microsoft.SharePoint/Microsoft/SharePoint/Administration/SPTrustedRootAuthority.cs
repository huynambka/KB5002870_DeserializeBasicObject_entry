using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A3A RID: 2618
	[Guid("4F1B7C41-242B-4375-9683-AC496E448B98")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPTrustedRootAuthority : SPPersistedObject
	{
		// Token: 0x17001EED RID: 7917
		// (get) Token: 0x06006D34 RID: 27956 RVA: 0x00333C6D File Offset: 0x00331E6D
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x06006D35 RID: 27957 RVA: 0x00333C81 File Offset: 0x00331E81
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedRootAuthority()
		{
		}

		// Token: 0x06006D36 RID: 27958 RVA: 0x00333CC0 File Offset: 0x00331EC0
		internal SPTrustedRootAuthority(string name, SPTrustedRootAuthorityManager parent, X509Certificate2 certificate)
			: base(name, parent)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (certificate.HasPrivateKey)
			{
				throw new ArgumentException(SPResource.GetString("Cert_CertificatePrivateKeyNotAllowed", new object[0]), "certificate");
			}
			this.m_CertificateRawData = certificate.RawData;
			this.Certificate = certificate;
			this.Status = SPObjectStatus.Online;
			this.m_IsUpdate = false;
		}

		// Token: 0x17001EEE RID: 7918
		// (get) Token: 0x06006D37 RID: 27959 RVA: 0x00333D56 File Offset: 0x00331F56
		// (set) Token: 0x06006D38 RID: 27960 RVA: 0x00333D60 File Offset: 0x00331F60
		public X509Certificate2 Certificate
		{
			get
			{
				return this.m_Certificate;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.HasPrivateKey)
				{
					throw new ArgumentException(SPResource.GetString("Cert_CertificatePrivateKeyNotAllowed", new object[0]), "value");
				}
				if (this.m_Certificate != value)
				{
					this.m_Certificate = value;
					this.Details["Issuer"] = value.Issuer;
					this.Details["Thumbprint"] = value.Thumbprint;
				}
			}
		}

		// Token: 0x06006D39 RID: 27961 RVA: 0x00333DDC File Offset: 0x00331FDC
		public override void Update()
		{
			if (this.m_Certificate != null)
			{
				this.m_CertificateRawData = this.m_Certificate.RawData;
			}
			base.Update();
			if (this.m_IsUpdate)
			{
				if (this.Details.Count != 0)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedRootAuthority.Edit", this.Name, this.Details);
					return;
				}
			}
			else
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedRootAuthority.New", this.Name, this.Details);
				this.m_IsUpdate = true;
			}
		}

		// Token: 0x06006D3A RID: 27962 RVA: 0x00333E51 File Offset: 0x00332051
		public override void Delete()
		{
			base.Delete();
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManageTrust.SPTrustedRootAuthority.Remove", this.Name, this.Details);
		}

		// Token: 0x06006D3B RID: 27963 RVA: 0x00333E6F File Offset: 0x0033206F
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			this.m_Certificate = new X509Certificate2(this.m_CertificateRawData);
		}

		// Token: 0x0400401A RID: 16410
		[Persisted]
		private byte[] m_CertificateRawData;

		// Token: 0x0400401B RID: 16411
		private X509Certificate2 m_Certificate;

		// Token: 0x0400401C RID: 16412
		private bool m_IsUpdate = true;

		// Token: 0x0400401D RID: 16413
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());
	}
}
