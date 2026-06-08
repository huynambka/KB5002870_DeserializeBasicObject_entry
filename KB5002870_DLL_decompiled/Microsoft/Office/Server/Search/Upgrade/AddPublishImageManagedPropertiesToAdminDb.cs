using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.137.0")]
internal class AddPublishImageManagedPropertiesToAdminDb : SearchAdminDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("FEA84DF6-A0FC-492C-9AA7-D28B8DCB08B3");

	private string[][] publishingImageMappedManagedProperties = new string[2][]
	{
		new string[2] { "PublishingRollupImageOWSIMGEX", "ows_r_IMGE_PublishingRollupImage" },
		new string[2] { "PublishingPageImageOWSIMGEX", "ows_r_IMGE_PublishingPageImage" }
	};

	public override string Description => "Add managed properties PublishingRollupImageOWSIMGEX and PublishingPageImageOWSIMGEX with aliases PublishingRollupImageOWSIMGE and PublishingPageImageOWSIMGE.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(24381585u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for PublishingImageOWSIMGE in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = publishingImageMappedManagedProperties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(24381586u, string.Format(CultureInfo.InvariantCulture, "Adding PublishingImage Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(array2[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array2[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array2[0]);
		}
	}
}
