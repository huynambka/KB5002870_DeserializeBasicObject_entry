using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint;

internal sealed class UpgradeAssemblyManifest : IAssemblyManifest
{
	internal static readonly Type[] s_rgTypes;

	public IList<Type> Delegates => s_rgTypes;

	static UpgradeAssemblyManifest()
	{
		s_rgTypes = new Type[42]
		{
			typeof(AppManagementServiceApplicationSequence),
			typeof(AppManagementServiceDatabaseSprocsSequence),
			typeof(AppManagementServiceDatabaseSequence),
			typeof(BdcServiceApplicationSequence),
			typeof(BusinessDataCatalogDatabaseSequence),
			typeof(BdcDatabaseExtensionUpgradeSequence),
			typeof(SPConfigurationDatabaseSequence),
			typeof(SPConfigurationDatabaseSprocsSequence),
			typeof(SPConfigurationDatabaseSequence2),
			typeof(SPContentDatabaseSequence),
			typeof(SPContentDatabaseSprocsSequence),
			typeof(SPContentDatabaseSequence2),
			typeof(SPPrejoinedFarmSequence),
			typeof(SPFarmSequence),
			typeof(SPFarmSequence2),
			typeof(SPAppManagementExtensionUpgradeSequence),
			typeof(SPAppManagementExtensionSprocsSequence),
			typeof(SPGlobalExtensionUpgradeSequence),
			typeof(SPIisWebSiteWssSequence),
			typeof(SPServerSequence),
			typeof(SPServiceSequence),
			typeof(SPServiceInstanceSequence),
			typeof(SPWebTemplateSequenceForSite),
			typeof(SPSiteMapDatabaseSequence),
			typeof(SPSiteMapDatabaseSprocsSequence),
			typeof(SPSiteWssSequence),
			typeof(SPSiteWssSequence2),
			typeof(SPWebTemplateSequenceForWeb),
			typeof(SPWebWssSequence),
			typeof(SPWebWssSequence2),
			typeof(SPSubscriptionSettingsServiceApplicationSequence),
			typeof(SPSubscriptionSettingsDatabaseSequence),
			typeof(SPSubscriptionSettingsDatabaseSprocsSequence),
			typeof(SPUsageApplicationSequence),
			typeof(SPUsageDatabaseSequence),
			typeof(SPWebApplicationSequence),
			typeof(SPWebServerSequence),
			typeof(SPWebServiceSequence),
			typeof(SPWssWebApplicationSequence),
			typeof(SPWssWebApplicationSequence2),
			typeof(SPSearchDatabaseSequence),
			typeof(SPSearchDatabaseSprocsSequence)
		};
	}
}
