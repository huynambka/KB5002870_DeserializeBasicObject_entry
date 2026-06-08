using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[ActionBaseType(typeof(TaxonomyDatabaseExtensionAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(TaxonomyDatabaseExtension))]
[Guid("8B03A57E-7F56-42F2-B296-D9FF28B22C1C")]
[Phase(101)]
[TargetSchemaVersion("16.0.10.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class TaxonomyDatabaseExtensionSequence : SPContentDatabaseExtensionUpgradeSequence
{
	protected override Type ExtensionType => typeof(TaxonomyDatabaseExtension);
}
