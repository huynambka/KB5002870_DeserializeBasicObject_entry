using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint
{
	// Token: 0x0200303B RID: 12347
	internal sealed class UpgradeAssemblyManifest : IAssemblyManifest
	{
		// Token: 0x170099BA RID: 39354
		// (get) Token: 0x0601DE71 RID: 122481 RVA: 0x00A52006 File Offset: 0x00A50206
		public IList<Type> Delegates
		{
			get
			{
				return UpgradeAssemblyManifest.s_rgTypes;
			}
		}

		// Token: 0x04019028 RID: 102440
		internal static readonly Type[] s_rgTypes = new Type[]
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
