using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B2B RID: 6955
	public sealed class SPTrustedClaimsMigrationConfiguration : SPClaimsMigrationConfiguration
	{
		// Token: 0x060114A3 RID: 70819 RVA: 0x006B8560 File Offset: 0x006B6760
		public SPTrustedClaimsMigrationConfiguration(string trustedLoginProviderName, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
			: base(farmIdMappings, sourceEntitiesToSkip, entityMappingData)
		{
			if (string.IsNullOrEmpty(trustedLoginProviderName))
			{
				throw new ArgumentNullException("trustedLoginProviderName");
			}
			if (null == (this.m_TrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[trustedLoginProviderName]))
			{
				throw new ArgumentException(null, "trustedLoginProviderName");
			}
		}

		// Token: 0x17005478 RID: 21624
		// (get) Token: 0x060114A4 RID: 70820 RVA: 0x006B85B8 File Offset: 0x006B67B8
		public SPTrustedLoginProvider TrustedLoginProvider
		{
			get
			{
				return this.m_TrustedLoginProvider;
			}
		}

		// Token: 0x17005479 RID: 21625
		// (get) Token: 0x060114A5 RID: 70821 RVA: 0x006B85D0 File Offset: 0x006B67D0
		public string TrustedLoginProviderName
		{
			get
			{
				return this.m_TrustedLoginProvider.Name;
			}
		}

		// Token: 0x1700547A RID: 21626
		// (get) Token: 0x060114A6 RID: 70822 RVA: 0x006B85EC File Offset: 0x006B67EC
		public string TrustedLoginProviderOriginalIssuer
		{
			get
			{
				return SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, this.TrustedLoginProviderName);
			}
		}

		// Token: 0x060114A7 RID: 70823 RVA: 0x006B8608 File Offset: 0x006B6808
		public bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				ULS.SendTraceTag(6943888U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
				throw new ArgumentNullException("webApplication");
			}
			bool flag = false;
			HashSet<string> hashSet = new HashSet<string>();
			string text = null;
			foreach (SPIisSettings spiisSettings in webApplication.IisSettings.Values)
			{
				hashSet.UnionWith(spiisSettings.TrustedClaimsAuthenticationProviderNames);
			}
			if (hashSet.Count == 0)
			{
				ULS.SendTraceTag(5326021U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has no trusted login providers. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
			}
			else if (null == this.m_TrustedLoginProvider)
			{
				ULS.SendTraceTag(5326022U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Missing trusted login provider in migration. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
			}
			else
			{
				text = this.m_TrustedLoginProvider.Name;
				foreach (string text2 in hashSet)
				{
					if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(5326023U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find trusted login provider. Name: '{0}'. SPWebApplicaiton: '{1}'.", new object[]
				{
					text ?? string.Empty,
					webApplication.Id
				});
			}
			else
			{
				ULS.SendTraceTag(5326024U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Found trusted login provider. Name: '{0}'. SPWebApplicaiton: '{1}'.", new object[] { text, webApplication.Id });
			}
			return flag;
		}

		// Token: 0x0400B712 RID: 46866
		private SPTrustedLoginProvider m_TrustedLoginProvider;
	}
}
