using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B5E RID: 7006
	[Guid("DCE22903-87CB-4179-AAFF-AF7C7B65B351")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPTrustedSecurityTokenService : SPLoginProviderBase
	{
		// Token: 0x060116A9 RID: 71337 RVA: 0x006C7BA5 File Offset: 0x006C5DA5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedSecurityTokenService()
		{
		}

		// Token: 0x060116AA RID: 71338 RVA: 0x006C7BB4 File Offset: 0x006C5DB4
		protected internal SPTrustedSecurityTokenService(SPPersistedObject parent, string name, string description, bool isLocalIssuer)
			: base(parent, name, description, isLocalIssuer)
		{
			this.Initialize();
		}

		// Token: 0x060116AB RID: 71339 RVA: 0x006C7BCE File Offset: 0x006C5DCE
		internal SPTrustedSecurityTokenService(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
			: base(parent, name, description, certificate)
		{
			this.Initialize();
		}

		// Token: 0x060116AC RID: 71340 RVA: 0x006C7BE8 File Offset: 0x006C5DE8
		internal SPTrustedSecurityTokenService(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
			: base(parent, name, description, metadataEndPoint)
		{
			this.Initialize();
		}

		// Token: 0x1700550F RID: 21775
		// (get) Token: 0x060116AD RID: 71341 RVA: 0x006C7C02 File Offset: 0x006C5E02
		// (set) Token: 0x060116AE RID: 71342 RVA: 0x006C7C0A File Offset: 0x006C5E0A
		public bool IsSelfIssuer
		{
			get
			{
				return this.m_IsSelfIssuer;
			}
			set
			{
				this.ValidateCanSelfIssue(value);
				this.m_IsSelfIssuer = value;
			}
		}

		// Token: 0x17005510 RID: 21776
		// (get) Token: 0x060116AF RID: 71343 RVA: 0x006C7C1A File Offset: 0x006C5E1A
		public string NameId
		{
			get
			{
				if (this.IsSelfIssuer)
				{
					return this.RegisteredIssuerName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17005511 RID: 21777
		// (get) Token: 0x060116B0 RID: 71344 RVA: 0x006C7C30 File Offset: 0x006C5E30
		// (set) Token: 0x060116B1 RID: 71345 RVA: 0x006C7C38 File Offset: 0x006C5E38
		public override string RegisteredIssuerName
		{
			get
			{
				return base.RegisteredIssuerName;
			}
			internal set
			{
				if (!string.Equals(this.RegisteredIssuerName, value, StringComparison.Ordinal))
				{
					SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
					if (null != localOrThrow.TrustedSecurityTokenServices.GetProviderBySigningCertificate(base.SigningCertificate, value))
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate", new object[0]));
					}
				}
				base.RegisteredIssuerName = value;
			}
		}

		// Token: 0x17005512 RID: 21778
		// (get) Token: 0x060116B2 RID: 71346 RVA: 0x006C7C96 File Offset: 0x006C5E96
		public Uri AuthorizationEndPointUri
		{
			get
			{
				return base.AuthorizationEndPoint;
			}
		}

		// Token: 0x17005513 RID: 21779
		// (get) Token: 0x060116B3 RID: 71347 RVA: 0x006C7C9E File Offset: 0x006C5E9E
		public Uri EndSessionEndPointUri
		{
			get
			{
				return base.EndSessionEndPoint;
			}
		}

		// Token: 0x17005514 RID: 21780
		// (get) Token: 0x060116B4 RID: 71348 RVA: 0x006C7CA6 File Offset: 0x006C5EA6
		public Uri TokenEndPointUri
		{
			get
			{
				return base.TokenEndPoint;
			}
		}

		// Token: 0x17005515 RID: 21781
		// (get) Token: 0x060116B5 RID: 71349 RVA: 0x006C7CAE File Offset: 0x006C5EAE
		// (set) Token: 0x060116B6 RID: 71350 RVA: 0x006C7CB6 File Offset: 0x006C5EB6
		public string DefaultClientIdentifier
		{
			get
			{
				return this.m_DefaultClientIdentifier;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_DefaultClientIdentifier = value;
			}
		}

		// Token: 0x17005516 RID: 21782
		// (get) Token: 0x060116B7 RID: 71351 RVA: 0x006C7CCD File Offset: 0x006C5ECD
		public Dictionary<Uri, string> ScopedClientIdentifier
		{
			get
			{
				return this.m_ScopedClientIdentifier;
			}
		}

		// Token: 0x060116B8 RID: 71352 RVA: 0x006C7CD8 File Offset: 0x006C5ED8
		private void Initialize()
		{
			this.m_ScopedClientIdentifier = new Dictionary<Uri, string>();
			ULS.SendTraceTag(1381280U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPLocalLoginProvider: Initializing and creating S2S Claim Mappings");
			string[] array = new string[] { "nameid" };
			SPTrustedClaimTypeInformation sptrustedClaimTypeInformation = new SPTrustedClaimTypeInformation("nameid", "nameid", SPServerToServerProtocolConstants.InternalNameIdClaimType);
			base.ClaimInformation = new SPTrustedClaimInformation(array, sptrustedClaimTypeInformation);
			sptrustedClaimTypeInformation.SetIdentityClaimStatus(true);
			ULS.SendTraceTag(1381281U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPLocalLoginProvider: Initialized S2S Claim Mappings.");
		}

		// Token: 0x060116B9 RID: 71353 RVA: 0x006C7D56 File Offset: 0x006C5F56
		private void ValidateCanSelfIssue(bool isSelfIssuer)
		{
			if (!isSelfIssuer)
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(this.RegisteredIssuerName))
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "RegisteredIssuerNameIsEmpty", new object[0]));
			}
		}

		// Token: 0x060116BA RID: 71354 RVA: 0x006C7D84 File Offset: 0x006C5F84
		public override void Update()
		{
			this.ValidateCanSelfIssue(this.IsSelfIssuer);
			base.Update();
		}

		// Token: 0x0400B78D RID: 46989
		[Persisted]
		private bool m_IsSelfIssuer = true;

		// Token: 0x0400B78E RID: 46990
		[Persisted]
		private string m_DefaultClientIdentifier;

		// Token: 0x0400B78F RID: 46991
		[Persisted]
		private Dictionary<Uri, string> m_ScopedClientIdentifier;
	}
}
