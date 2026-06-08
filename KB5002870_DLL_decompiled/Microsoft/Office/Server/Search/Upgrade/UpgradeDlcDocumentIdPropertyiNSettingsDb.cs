using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.11.0")]
internal class UpgradeDlcDocumentIdPropertyiNSettingsDb : SearchSettingsDatabaseAction
{
	private const string ManagedPropertyDlcDocId = "DlcDocId";

	private const string ManagedPropertyDocId = "DocId";

	private const string CrawledPropertyDlcDocId = "ows__dlc_DocId";

	private readonly Guid DlcDocIdPropertyCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Updates the OOTB dlc docid mapping";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6919246u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(6919247u, string.Format(CultureInfo.InvariantCulture, "Add managed property '{0}' and fix mapping.", new object[1] { "DlcDocId" }));
		oOTBSchemaDefinitionOSS.DeleteMapping(DlcDocIdPropertyCategory, "ows__dlc_DocId", "DocId");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DlcDocId");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("DlcDocId");
	}
}
