using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x02003339 RID: 13113
	[ActionBaseType(typeof(BdcDatabaseExtensionUpgradeAction))]
	[Guid("09C18861-F237-4389-A477-1331BAB06CB6")]
	[TargetSchemaVersion("16.0.3.0")]
	[ContentDatabaseExtension(typeof(BdcDatabaseExtension))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	public sealed class BdcDatabaseExtensionUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence
	{
		// Token: 0x17009EEF RID: 40687
		// (get) Token: 0x0601EC7D RID: 126077 RVA: 0x00A994DC File Offset: 0x00A976DC
		protected override Type ExtensionType
		{
			get
			{
				return typeof(BdcDatabaseExtension);
			}
		}
	}
}
