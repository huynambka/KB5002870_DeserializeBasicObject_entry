using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.228.0")]
internal class AddAndChangeDocumentForensicProperties : SearchAdminDatabaseAction
{
	public override string Description => "Making managed properties DetectedLanguageRanking, FallbackLanguage and IsPartiallyProcessed retrievable. Adding encoding and languageHint as retrievable managed properties. Also making IsPartiallyProcessed explicit in OOTB Schema.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2762453u, string.Format(CultureInfo.InvariantCulture, "{0}. On database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DetectedLanguageRanking");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsPartiallyProcessed");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("FallbackLanguage");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("encoding");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("languageHint");
	}
}
