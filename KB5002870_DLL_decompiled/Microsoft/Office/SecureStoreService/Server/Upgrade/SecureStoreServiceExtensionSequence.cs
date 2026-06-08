using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[ActionBaseType(typeof(SecureStoreServiceDatabaseExtensionUpgradeAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(SecureStoreServiceDatabaseExtension))]
[Guid("CA03DF36-6B6D-48F0-9644-577600FDB120")]
[TargetSchemaVersion("16.0.5.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
public sealed class SecureStoreServiceExtensionSequence : SPContentDatabaseExtensionUpgradeSequence
{
	protected override Type ExtensionType => typeof(SecureStoreServiceDatabaseExtension);

	public override void PostUpgrade()
	{
		((SPContentDatabaseExtensionUpgradeSequence)this).PostUpgrade();
	}
}
