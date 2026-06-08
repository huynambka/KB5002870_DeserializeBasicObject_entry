using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

public class SPFormsClaimMigrationConfiguration : SPClaimsMigrationConfiguration
{
	private string m_MembershipProviderName;

	private string m_RoleProviderName;

	public virtual string MembershipProviderName => m_MembershipProviderName;

	public virtual string RoleProviderName => m_RoleProviderName;

	public SPFormsClaimMigrationConfiguration(string membershipProviderName, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		: base(farmIdMappings, sourceEntitiesToSkip, entityMappingData)
	{
		if (string.IsNullOrEmpty(membershipProviderName))
		{
			throw new ArgumentNullException("membershipProviderName");
		}
		m_MembershipProviderName = membershipProviderName;
	}

	public SPFormsClaimMigrationConfiguration(string membershipProviderName, string roleProviderName, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		: this(membershipProviderName, farmIdMappings, sourceEntitiesToSkip, entityMappingData)
	{
		if (string.IsNullOrEmpty(roleProviderName))
		{
			throw new ArgumentNullException("roleProviderName");
		}
		m_RoleProviderName = roleProviderName;
	}

	public virtual bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			ULS.SendTraceTag(6943839u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
			throw new ArgumentNullException("webApplication");
		}
		bool flag = false;
		bool flag2 = string.IsNullOrEmpty(m_RoleProviderName);
		foreach (KeyValuePair<SPUrlZone, SPIisSettings> iisSetting in webApplication.IisSettings)
		{
			if (!iisSetting.Value.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(5325971u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not in claims mode. SPWebApplicaiton: '{0}'.", webApplication.Id);
				flag = false;
				break;
			}
			if (!iisSetting.Value.UseFormsClaimsAuthenticationProvider)
			{
				continue;
			}
			if (!string.Equals(m_MembershipProviderName, iisSetting.Value.FormsClaimsAuthenticationProvider.MembershipProvider, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5325972u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with membership provider that doesn't match configuration. SPWebApplicaiton: '{0}', Zone: '{1}'.", webApplication.Id, iisSetting.Key);
				flag = false;
				break;
			}
			if (flag2 != string.IsNullOrEmpty(iisSetting.Value.FormsClaimsAuthenticationProvider.RoleProvider))
			{
				if (!flag2)
				{
					ULS.SendTraceTag(5325973u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with role provider configured but migration isn't configured for role migraiton. SPWebApplicaiton: '{0}', Zone: '{1}'.", webApplication.Id, iisSetting.Key);
				}
				else
				{
					ULS.SendTraceTag(5325974u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with no role provider configured but migration is configured for role migraiton. SPWebApplicaiton: '{0}', Zone: '{1}'.", webApplication.Id, iisSetting.Key);
				}
				flag = false;
				break;
			}
			if (!string.Equals(m_RoleProviderName, iisSetting.Value.FormsClaimsAuthenticationProvider.RoleProvider, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5325975u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has zone with role provider that doesn't match configuration. SPWebApplicaiton: '{0}', Zone: '{1}'.", webApplication.Id, iisSetting.Key);
				flag = false;
				break;
			}
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(5895387u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully intialized for web application. SPWebApplicaiton: '{0}'.", webApplication.Id);
		}
		return flag;
	}
}
