using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B25 RID: 6949
	public class SPFormsClaimMigrationConfiguration : SPClaimsMigrationConfiguration
	{
		// Token: 0x0601145A RID: 70746 RVA: 0x006B52A1 File Offset: 0x006B34A1
		public SPFormsClaimMigrationConfiguration(string membershipProviderName, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
			: base(farmIdMappings, sourceEntitiesToSkip, entityMappingData)
		{
			if (string.IsNullOrEmpty(membershipProviderName))
			{
				throw new ArgumentNullException("membershipProviderName");
			}
			this.m_MembershipProviderName = membershipProviderName;
		}

		// Token: 0x0601145B RID: 70747 RVA: 0x006B52C7 File Offset: 0x006B34C7
		public SPFormsClaimMigrationConfiguration(string membershipProviderName, string roleProviderName, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
			: this(membershipProviderName, farmIdMappings, sourceEntitiesToSkip, entityMappingData)
		{
			if (string.IsNullOrEmpty(roleProviderName))
			{
				throw new ArgumentNullException("roleProviderName");
			}
			this.m_RoleProviderName = roleProviderName;
		}

		// Token: 0x17005464 RID: 21604
		// (get) Token: 0x0601145C RID: 70748 RVA: 0x006B52EF File Offset: 0x006B34EF
		public virtual string MembershipProviderName
		{
			get
			{
				return this.m_MembershipProviderName;
			}
		}

		// Token: 0x17005465 RID: 21605
		// (get) Token: 0x0601145D RID: 70749 RVA: 0x006B52F7 File Offset: 0x006B34F7
		public virtual string RoleProviderName
		{
			get
			{
				return this.m_RoleProviderName;
			}
		}

		// Token: 0x0601145E RID: 70750 RVA: 0x006B5300 File Offset: 0x006B3500
		public virtual bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				ULS.SendTraceTag(6943839U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
				throw new ArgumentNullException("webApplication");
			}
			bool flag = false;
			bool flag2 = string.IsNullOrEmpty(this.m_RoleProviderName);
			foreach (KeyValuePair<SPUrlZone, SPIisSettings> keyValuePair in webApplication.IisSettings)
			{
				if (!keyValuePair.Value.UseClaimsAuthentication)
				{
					ULS.SendTraceTag(5325971U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not in claims mode. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
					flag = false;
					break;
				}
				if (keyValuePair.Value.UseFormsClaimsAuthenticationProvider)
				{
					if (!string.Equals(this.m_MembershipProviderName, keyValuePair.Value.FormsClaimsAuthenticationProvider.MembershipProvider, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(5325972U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with membership provider that doesn't match configuration. SPWebApplicaiton: '{0}', Zone: '{1}'.", new object[] { webApplication.Id, keyValuePair.Key });
						flag = false;
						break;
					}
					if (flag2 != string.IsNullOrEmpty(keyValuePair.Value.FormsClaimsAuthenticationProvider.RoleProvider))
					{
						if (!flag2)
						{
							ULS.SendTraceTag(5325973U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with role provider configured but migration isn't configured for role migraiton. SPWebApplicaiton: '{0}', Zone: '{1}'.", new object[] { webApplication.Id, keyValuePair.Key });
						}
						else
						{
							ULS.SendTraceTag(5325974U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with no role provider configured but migration is configured for role migraiton. SPWebApplicaiton: '{0}', Zone: '{1}'.", new object[] { webApplication.Id, keyValuePair.Key });
						}
						flag = false;
						break;
					}
					if (!string.Equals(this.m_RoleProviderName, keyValuePair.Value.FormsClaimsAuthenticationProvider.RoleProvider, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(5325975U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with role provider that doesn't match configuration. SPWebApplicaiton: '{0}', Zone: '{1}'.", new object[] { webApplication.Id, keyValuePair.Key });
						flag = false;
						break;
					}
					flag = true;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(5895387U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully intialized for web application. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
			}
			return flag;
		}

		// Token: 0x0400B6FF RID: 46847
		private string m_MembershipProviderName;

		// Token: 0x0400B700 RID: 46848
		private string m_RoleProviderName;
	}
}
