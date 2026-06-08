using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.44.0")]
internal class QLogClickedTextNotRetrievableSettingsDb : SearchSettingsDatabaseAction
{
	private const string ManagedPropertyName = "QLogClickedText";

	public override string Description => "Updates the OOTB schema to make the QLogClickedText managed property not retrievable.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(17917268u, string.Format(CultureInfo.InvariantCulture, "Update managed property '{0}' to become not retrievable.", new object[1] { "QLogClickedText" }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogClickedText");
	}
}
