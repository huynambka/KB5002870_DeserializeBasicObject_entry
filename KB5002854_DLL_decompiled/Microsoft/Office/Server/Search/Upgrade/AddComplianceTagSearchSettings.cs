using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.47.0")]
internal class AddComplianceTagSearchSettings : SearchSettingsDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[][] complianceTagMappedManagedProperties = new string[2][]
	{
		new string[2] { "ComplianceTag", "ows__ComplianceTag" },
		new string[2] { "ComplianceTagWrittenTime", "ows__ComplianceTagWrittenTime" }
	};

	public override string Description => "Add managed properties ComplianceTag and ComplianceTagWrittenTime for Tag based policy.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18425741u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for ComplianceTag in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = complianceTagMappedManagedProperties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(18425742u, string.Format(CultureInfo.InvariantCulture, "Adding ComplianceTag Property '{0}' and mapping from '{1}'.", new object[2]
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
