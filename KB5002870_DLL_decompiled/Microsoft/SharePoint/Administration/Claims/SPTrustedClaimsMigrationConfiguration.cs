using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

public sealed class SPTrustedClaimsMigrationConfiguration : SPClaimsMigrationConfiguration
{
	private SPTrustedLoginProvider m_TrustedLoginProvider;

	public SPTrustedLoginProvider TrustedLoginProvider => m_TrustedLoginProvider;

	public string TrustedLoginProviderName => m_TrustedLoginProvider.Name;

	public string TrustedLoginProviderOriginalIssuer => SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, TrustedLoginProviderName);

	public SPTrustedClaimsMigrationConfiguration(string trustedLoginProviderName, Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		: base(farmIdMappings, sourceEntitiesToSkip, entityMappingData)
	{
		if (string.IsNullOrEmpty(trustedLoginProviderName))
		{
			throw new ArgumentNullException("trustedLoginProviderName");
		}
		if (null == (m_TrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[trustedLoginProviderName]))
		{
			throw new ArgumentException(null, "trustedLoginProviderName");
		}
	}

	public bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			ULS.SendTraceTag(6943888u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
			throw new ArgumentNullException("webApplication");
		}
		bool flag = false;
		HashSet<string> hashSet = new HashSet<string>();
		string text = null;
		foreach (SPIisSettings value in webApplication.IisSettings.Values)
		{
			hashSet.UnionWith(value.TrustedClaimsAuthenticationProviderNames);
		}
		if (hashSet.Count == 0)
		{
			ULS.SendTraceTag(5326021u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication has no trusted login providers. SPWebApplicaiton: '{0}'.", webApplication.Id);
		}
		else if (null == m_TrustedLoginProvider)
		{
			ULS.SendTraceTag(5326022u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Missing trusted login provider in migration. SPWebApplicaiton: '{0}'.", webApplication.Id);
		}
		else
		{
			text = m_TrustedLoginProvider.Name;
			foreach (string item in hashSet)
			{
				if (string.Equals(item, text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(5326023u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find trusted login provider. Name: '{0}'. SPWebApplicaiton: '{1}'.", text ?? string.Empty, webApplication.Id);
		}
		else
		{
			ULS.SendTraceTag(5326024u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Found trusted login provider. Name: '{0}'. SPWebApplicaiton: '{1}'.", text, webApplication.Id);
		}
		return flag;
	}
}
