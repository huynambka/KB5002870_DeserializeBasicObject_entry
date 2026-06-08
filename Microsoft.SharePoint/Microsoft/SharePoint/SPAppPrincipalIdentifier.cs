using System;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;

namespace Microsoft.SharePoint
{
	// Token: 0x0200126C RID: 4716
	internal class SPAppPrincipalIdentifier
	{
		// Token: 0x0600BABD RID: 47805 RVA: 0x004BCB81 File Offset: 0x004BAD81
		private SPAppPrincipalIdentifier()
		{
		}

		// Token: 0x170037D0 RID: 14288
		// (get) Token: 0x0600BABE RID: 47806 RVA: 0x004BCB89 File Offset: 0x004BAD89
		public string EncodedNameIdentifier
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_EncodedNameIdentifier))
				{
					this.m_EncodedNameIdentifier = this.BuildEncodedNameIdentifier();
				}
				return this.m_EncodedNameIdentifier;
			}
		}

		// Token: 0x170037D1 RID: 14289
		// (get) Token: 0x0600BABF RID: 47807 RVA: 0x004BCBAA File Offset: 0x004BADAA
		public SPAppPrincipalIdentityProvider IdentityProvider
		{
			get
			{
				if (this.m_IdentityProvider == null)
				{
					this.m_IdentityProvider = this.BuildIdentityProvider();
				}
				return this.m_IdentityProvider;
			}
		}

		// Token: 0x170037D2 RID: 14290
		// (get) Token: 0x0600BAC0 RID: 47808 RVA: 0x004BCBC6 File Offset: 0x004BADC6
		public string NameIdentifier
		{
			get
			{
				if (this.m_NameIdentifier == null)
				{
					this.m_NameIdentifier = this.BuildNameIdentifier();
				}
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170037D3 RID: 14291
		// (get) Token: 0x0600BAC1 RID: 47809 RVA: 0x004BCBE2 File Offset: 0x004BADE2
		public string ClientId
		{
			get
			{
				if (this.m_AppPrincipalId == null)
				{
					this.m_AppPrincipalId = this.BuildAppPrincipalId();
				}
				return this.m_AppPrincipalId;
			}
		}

		// Token: 0x0600BAC2 RID: 47810 RVA: 0x004BCC00 File Offset: 0x004BAE00
		private string BuildAppPrincipalId()
		{
			string text = null;
			switch (this.m_AppPrincipalIdentifierType)
			{
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.NameIdentifier:
				text = this.ExtractClientId(this.m_NameIdentifier);
				break;
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.AppPrincipalId:
				text = this.m_AppPrincipalId;
				break;
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.EncodedNameIdentifier:
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(this.m_EncodedNameIdentifier);
				text = this.ExtractClientId(spclaim.Value);
				break;
			}
			}
			return text;
		}

		// Token: 0x0600BAC3 RID: 47811 RVA: 0x004BCC5C File Offset: 0x004BAE5C
		private string ExtractClientId(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (!nameIdentifier.Contains('@'))
			{
				throw new NotSupportedException();
			}
			string text = string.Empty;
			int num = nameIdentifier.IndexOf('@');
			if (-1 != num)
			{
				text = nameIdentifier.Substring(0, num);
			}
			return text;
		}

		// Token: 0x0600BAC4 RID: 47812 RVA: 0x004BCCAC File Offset: 0x004BAEAC
		private string BuildNameIdentifier()
		{
			string text = null;
			switch (this.m_AppPrincipalIdentifierType)
			{
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.NameIdentifier:
				text = this.m_NameIdentifier;
				break;
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.AppPrincipalId:
			{
				string text2 = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(this.m_ServiceContext);
				text = SPApplicationPrincipalName.CreateFromComponents(this.m_AppPrincipalId, null, text2).ToString(SPApplicationPrincipalNameType.ApplicationRealm);
				break;
			}
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.EncodedNameIdentifier:
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(this.m_EncodedNameIdentifier);
				text = spclaim.Value;
				break;
			}
			}
			return text;
		}

		// Token: 0x0600BAC5 RID: 47813 RVA: 0x004BCD18 File Offset: 0x004BAF18
		private SPAppPrincipalIdentityProvider BuildIdentityProvider()
		{
			SPAppPrincipalIdentityProvider spappPrincipalIdentityProvider = null;
			switch (this.m_AppPrincipalIdentifierType)
			{
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.NameIdentifier:
				spappPrincipalIdentityProvider = this.m_IdentityProvider;
				break;
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.AppPrincipalId:
				spappPrincipalIdentityProvider = this.m_IdentityProvider;
				break;
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.EncodedNameIdentifier:
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(this.m_EncodedNameIdentifier);
				spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.GetAppPrincipalIdentityProviderForOriginalIssuer(spclaim.OriginalIssuer);
				break;
			}
			}
			return spappPrincipalIdentityProvider;
		}

		// Token: 0x0600BAC6 RID: 47814 RVA: 0x004BCD70 File Offset: 0x004BAF70
		private string BuildEncodedNameIdentifier()
		{
			string text = string.Empty;
			switch (this.m_AppPrincipalIdentifierType)
			{
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.NameIdentifier:
				text = this.m_IdentityProvider.BuildEncodedClaimValue(this.m_NameIdentifier);
				break;
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.AppPrincipalId:
			{
				SPAppPrincipalName spappPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(this.m_AppPrincipalId);
				string principalNameIdentifier = spappPrincipalName.GetPrincipalNameIdentifier(this.m_ServiceContext);
				text = this.m_IdentityProvider.BuildEncodedClaimValue(principalNameIdentifier);
				break;
			}
			case SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.EncodedNameIdentifier:
				text = this.m_EncodedNameIdentifier;
				break;
			}
			return text;
		}

		// Token: 0x0600BAC7 RID: 47815 RVA: 0x004BCDE4 File Offset: 0x004BAFE4
		public static SPAppPrincipalIdentifier CreateFromNameIdentifier(string nameId, SPAppPrincipalIdentityProvider identityProvider)
		{
			if (string.IsNullOrEmpty(nameId))
			{
				throw new ArgumentNullException("nameId");
			}
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			if (SPClaimEncodingManager.IsEncodedClaim(nameId))
			{
				throw new ArgumentException(null, "nameId");
			}
			if (!nameId.Contains('@'))
			{
				throw new ArgumentException(null, "nameId");
			}
			return new SPAppPrincipalIdentifier
			{
				m_NameIdentifier = nameId,
				m_IdentityProvider = identityProvider,
				m_AppPrincipalIdentifierType = SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.NameIdentifier
			};
		}

		// Token: 0x0600BAC8 RID: 47816 RVA: 0x004BCE58 File Offset: 0x004BB058
		public static SPAppPrincipalIdentifier CreateFromClientId(string clientId, SPAppPrincipalIdentityProvider identityProvider, SPServiceContext serviceContext)
		{
			if (string.IsNullOrEmpty(clientId))
			{
				throw new ArgumentNullException("clientId");
			}
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			if (SPClaimEncodingManager.IsEncodedClaim(clientId))
			{
				throw new ArgumentException(null, "clientId");
			}
			if (clientId.Contains('@'))
			{
				throw new ArgumentException(null, "clientId");
			}
			return new SPAppPrincipalIdentifier
			{
				m_AppPrincipalIdentifierType = SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.AppPrincipalId,
				m_AppPrincipalId = clientId,
				m_ServiceContext = serviceContext,
				m_IdentityProvider = identityProvider
			};
		}

		// Token: 0x0600BAC9 RID: 47817 RVA: 0x004BCEE8 File Offset: 0x004BB0E8
		public static SPAppPrincipalIdentifier CreateFromEncodedNameId(string encodedNameId)
		{
			if (string.IsNullOrEmpty(encodedNameId))
			{
				throw new ArgumentNullException("encodedNameId");
			}
			if (!SPClaimEncodingManager.IsEncodedClaim(encodedNameId))
			{
				throw new ArgumentException(null, "encodedNameId");
			}
			if (!encodedNameId.Contains('@'))
			{
				throw new ArgumentException(null, "encodedNameId");
			}
			return new SPAppPrincipalIdentifier
			{
				m_AppPrincipalIdentifierType = SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.EncodedNameIdentifier,
				m_EncodedNameIdentifier = encodedNameId
			};
		}

		// Token: 0x0600BACA RID: 47818 RVA: 0x004BCF48 File Offset: 0x004BB148
		public static SPAppPrincipalIdentifier Create(string appId, SPAppPrincipalIdentityProvider fallbackIdentityProvider, SPServiceContext fallbackServiceContext)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			SPAppPrincipalIdentifier spappPrincipalIdentifier;
			if (SPClaimEncodingManager.IsEncodedClaim(appId))
			{
				if (!appId.Contains('@'))
				{
					throw new ArgumentException(null, "appId");
				}
				spappPrincipalIdentifier = new SPAppPrincipalIdentifier
				{
					m_AppPrincipalIdentifierType = SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.EncodedNameIdentifier,
					m_EncodedNameIdentifier = appId
				};
			}
			else if (appId.Contains('@'))
			{
				spappPrincipalIdentifier = new SPAppPrincipalIdentifier
				{
					m_AppPrincipalIdentifierType = SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.NameIdentifier,
					m_NameIdentifier = appId,
					m_IdentityProvider = fallbackIdentityProvider
				};
			}
			else
			{
				spappPrincipalIdentifier = new SPAppPrincipalIdentifier
				{
					m_AppPrincipalIdentifierType = SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType.AppPrincipalId,
					m_AppPrincipalId = appId,
					m_ServiceContext = fallbackServiceContext,
					m_IdentityProvider = fallbackIdentityProvider
				};
			}
			return spappPrincipalIdentifier;
		}

		// Token: 0x0600BACB RID: 47819 RVA: 0x004BCFEC File Offset: 0x004BB1EC
		public override string ToString()
		{
			return this.EncodedNameIdentifier;
		}

		// Token: 0x04006E0B RID: 28171
		internal const char RealmSeparator = '@';

		// Token: 0x04006E0C RID: 28172
		private SPAppPrincipalIdentifier.SPAppPrincipalIdentifierType m_AppPrincipalIdentifierType;

		// Token: 0x04006E0D RID: 28173
		private string m_NameIdentifier;

		// Token: 0x04006E0E RID: 28174
		private string m_AppPrincipalId;

		// Token: 0x04006E0F RID: 28175
		private string m_EncodedNameIdentifier;

		// Token: 0x04006E10 RID: 28176
		private SPServiceContext m_ServiceContext;

		// Token: 0x04006E11 RID: 28177
		private SPAppPrincipalIdentityProvider m_IdentityProvider;

		// Token: 0x0200126D RID: 4717
		private enum SPAppPrincipalIdentifierType
		{
			// Token: 0x04006E13 RID: 28179
			NameIdentifier,
			// Token: 0x04006E14 RID: 28180
			AppPrincipalId,
			// Token: 0x04006E15 RID: 28181
			EncodedNameIdentifier
		}
	}
}
