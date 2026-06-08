using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.155.0")]
internal class AddOneNotePagesPathToPathAndOriginalPathToAdminDbRerun : SearchAdminDatabaseAction
{
	private readonly string[] pathProperties = new string[2] { "Path", "OriginalPath" };

	public override string Description => "Add mapping of the OneNote page url to the Path and OriginalPath managed properties";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[] array = pathProperties;
		foreach (string friendlyName in array)
		{
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(friendlyName);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(friendlyName);
		}
	}
}
