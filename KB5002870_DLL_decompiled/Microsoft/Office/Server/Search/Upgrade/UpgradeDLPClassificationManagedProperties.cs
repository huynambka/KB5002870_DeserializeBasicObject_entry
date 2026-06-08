using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.22.0")]
internal class UpgradeDLPClassificationManagedProperties : SearchAdminDatabaseAction
{
	public override string Description => "Create DLP Classification managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4829911u, string.Format(CultureInfo.InvariantCulture, "Create DLP Classification properties in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		string[] array = new string[4] { "ClassificationConfidence", "ClassificationCount", "ClassificationLastScan", "ClassificationType" };
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[] array2 = array;
		foreach (string text in array2)
		{
			((SPAction)this).Log.DebugTag(4829912u, string.Format(CultureInfo.InvariantCulture, "Upgrading DLP Classification Property '{0}'.", new object[1] { text }));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text);
		}
	}
}
