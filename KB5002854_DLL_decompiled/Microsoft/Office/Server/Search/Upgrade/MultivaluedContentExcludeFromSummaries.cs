using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal class MultivaluedContentExcludeFromSummaries : SearchAdminDatabaseAction
{
	public override string Description => "Make managed property ContentExcludeFromSummaries multi-valued.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4323170u, string.Format(CultureInfo.InvariantCulture, "Make managed property ContentExcludeFromSummaries multi-valued in database {0}.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentExcludeFromSummaries");
	}
}
