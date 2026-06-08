using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.129.0")]
internal class SearchAlertsUpgrade : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade for Search Alerts function";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455767u, string.Format(CultureInfo.InvariantCulture, "Upgrade for Search Alerts on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SchemaSqlScripts.AddIncludeInAlertSignatureToMSSManagedProperties);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("body");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Title");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Author");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Description");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PreferredName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WorkPhone");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WorkEmail");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("OfficeNumber");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("JobTitle");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Department");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("MobilePhone");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Responsibilities");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Skills");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Interests");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocSubject");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocKeywords");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocComments");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("StartDate");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("EndDate");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Priority");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AssignedTo");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Keywords");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Purpose");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Status");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Location");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscoveredTime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentModifiedTime");
	}
}
