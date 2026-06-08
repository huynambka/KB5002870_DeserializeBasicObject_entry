using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.130.0")]
internal class AddLastModifiedTimeForRetentionAdminDb : SearchAdminDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[][] complianceTagMappedManagedProperties = new string[1][] { new string[2] { "LastModifiedTimeForRetention", "ows_Modified" } };

	public override string Description => "Add managed properties LastModifiedTimeForRetention for Tag based policy.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(23183955u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for LastModifiedTimeForRetention in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = complianceTagMappedManagedProperties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(23183956u, string.Format(CultureInfo.InvariantCulture, "Adding ComplianceTag Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(array2[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array2[1]);
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(array2[0]);
		}
	}
}
