using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.34.0")]
internal class AddDLPClassificationAliases : SearchAdminDatabaseAction
{
	public override string Description => "Update DLP managed properties ClassificationType, ClassificationConfidence, ClassificationCount and ClassificationLastScan";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5788420u, string.Format(CultureInfo.InvariantCulture, "Create DLP Supplemental properties in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		string[] array = new string[4] { "ClassificationType", "ClassificationConfidence", "ClassificationCount", "ClassificationLastScan" };
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[] array2 = array;
		foreach (string text in array2)
		{
			((SPAction)this).Log.DebugTag(5788421u, string.Format(CultureInfo.InvariantCulture, "Upgrading DLP Property '{0}'.", new object[1] { text }));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text);
		}
	}
}
