using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.144.0")]
internal class AddMoreRefinableStringPlaceholderPropertiesToAdminDbRerun : SearchAdminDatabaseAction
{
	public override string Description => "Rerun, add 100 new refinable string OOTB managed properties";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS schema = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		AddMoreRefinableStringPlaceholderProperties.UpdateGenericProperties(schema, 100, "RefinableString", 100);
	}
}
