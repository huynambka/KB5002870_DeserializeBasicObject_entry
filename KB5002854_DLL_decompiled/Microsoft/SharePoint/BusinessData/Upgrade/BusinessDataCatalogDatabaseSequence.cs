using System.Runtime.InteropServices;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[ActionBaseType(typeof(BusinessDataCatalogDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.3.0")]
[Guid("E34E3D5B-B8E9-4cde-B1E5-DDFD5645C611")]
[TargetSchemaVersion("15.0.3.0")]
[TargetUpgradableObject(typeof(BdcServiceDatabase))]
internal class BusinessDataCatalogDatabaseSequence : SPDatabaseWssSequence
{
	internal BdcServiceDatabase BdcDatabase => base.UpgradableObject as BdcServiceDatabase;

	protected override string DatabaseConnectionString => BdcDatabase.DatabaseConnectionString;
}
