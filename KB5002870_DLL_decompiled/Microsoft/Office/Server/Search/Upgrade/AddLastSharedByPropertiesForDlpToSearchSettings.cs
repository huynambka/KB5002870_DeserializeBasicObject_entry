using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.24.0")]
internal class AddLastSharedByPropertiesForDlpToSearchSettings : SearchSettingsDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[][] dlpMappedManagedProperties = new string[2][]
	{
		new string[2] { "LastSharedByUser", "ows_LastSharedByUser" },
		new string[2] { "LastSharedByTime", "ows_LastSharedByTime" }
	};

	public override string Description => "Add managed properties LastSharedByUser and LastSharedByTime for Dlp.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8721558u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for Dlp in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = dlpMappedManagedProperties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(8721559u, string.Format(CultureInfo.InvariantCulture, "Adding DLP Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(array2[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array2[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array2[0]);
		}
	}
}
