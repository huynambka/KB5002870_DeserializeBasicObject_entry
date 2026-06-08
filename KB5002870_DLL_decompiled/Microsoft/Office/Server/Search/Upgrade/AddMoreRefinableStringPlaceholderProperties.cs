using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.36.0")]
internal class AddMoreRefinableStringPlaceholderProperties : SearchSettingsDatabaseAction
{
	public override string Description => "Add 100 new refinable string OOTB managed properties";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS schema = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		UpdateGenericProperties(schema, 100, "RefinableString", 100);
	}

	internal static void UpdateGenericProperties(OOTBSchemaDefinition schema, int num, string name, int startIndex)
	{
		for (int i = 0; i < num; i++)
		{
			schema.UpgradeManagedProperty(name + (startIndex + i).ToString("D2"));
		}
	}
}
