using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.206.0")]
internal class RemoveCommunityTitleProperties : SearchAdminDatabaseAction
{
	public override string Description => "Remove managed and crawled properties for community title.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2471507u, string.Format(CultureInfo.InvariantCulture, "Remove managed and crawled properties for community title in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(731);
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_CommunityTitle");
	}
}
