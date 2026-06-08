using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.110.0")]
internal class BodySetNoDelete : SearchAdminDatabaseAction
{
	public override string Description => "Change body OOTB from ReadOnly to NoDelete";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455748u, string.Format(CultureInfo.InvariantCulture, "Change body OOTB from ReadOnly to NoDelete in database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("body");
	}
}
