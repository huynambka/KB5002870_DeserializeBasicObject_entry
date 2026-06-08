using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[ActionBaseType(typeof(BdcDatabaseExtensionUpgradeAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(BdcDatabaseExtension))]
[Guid("09C18861-F237-4389-A477-1331BAB06CB6")]
[TargetSchemaVersion("16.0.3.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
public sealed class BdcDatabaseExtensionUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence
{
	protected override Type ExtensionType => typeof(BdcDatabaseExtension);
}
