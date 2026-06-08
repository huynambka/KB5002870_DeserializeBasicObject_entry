using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.142.0")]
internal class UnhideRelevantProperties : SearchAdminDatabaseAction
{
	public override string Description => "Unhides properties used in ranking models.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455778u, string.Format(CultureInfo.InvariantCulture, "Unhides properties used in default ranking model in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IntersiteAnchorText");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("TAUCCLICK0");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("TAUCCLICK1");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("TAUCCLICK2");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("TAUCCLICK3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("TAUCCLICK4");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("TAUCURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogClickedText");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SocialTagId");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogClicks");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogSkips");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogLastClicks");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("anchortextcomplete");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogSiteClicks");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogSiteSkips");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("QLogSiteLastClicks");
	}
}
