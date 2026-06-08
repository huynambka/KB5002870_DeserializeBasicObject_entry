using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.96.0")]
internal class AddIsClassificationProcessingLimitExceededManagedProperty : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade IsClassificationProcessingLimitExceeded managed property";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18470865u, string.Format(CultureInfo.InvariantCulture, "Upgrade IsClassificationProcessingLimitExceeded managed property in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(18470866u, "Upgrading IsClassificationProcessingLimitExceeded managed property");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsClassificationProcessingLimitExceeded");
	}
}
