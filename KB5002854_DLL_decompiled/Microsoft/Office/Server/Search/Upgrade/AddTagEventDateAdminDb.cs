using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.135.0")]
internal class AddTagEventDateAdminDb : SearchAdminDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[][] TagEventDateMappedManagedProperties = new string[1][] { new string[2] { "TagEventDate", "ows_TagEventDate" } };

	public override string Description => "Add managed properties TagEventDate for event-based retention.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(24155352u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for TagEventDate in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] tagEventDateMappedManagedProperties = TagEventDateMappedManagedProperties;
		foreach (string[] array in tagEventDateMappedManagedProperties)
		{
			((SPAction)this).Log.DebugTag(24155353u, string.Format(CultureInfo.InvariantCulture, "Adding TagEventDate Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array[0],
				array[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(array[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array[0]);
		}
	}
}
