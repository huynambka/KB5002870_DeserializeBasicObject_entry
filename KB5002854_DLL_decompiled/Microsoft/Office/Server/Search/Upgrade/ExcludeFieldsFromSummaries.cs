using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.195.0")]
internal class ExcludeFieldsFromSummaries : SearchAdminDatabaseAction
{
	public override string Description => "Update schema to map conversation fields to ContentExcludeFromSummaries instead of Contents";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457679u, string.Format(CultureInfo.InvariantCulture, "Update schema to map conversation fields to ContentExcludeFromSummaries instead of Contents in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_RefRoot");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_RefReply");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_Threading");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_ReplyNoGif");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_BodyAndMore");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_ParentItemEditor");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_MyEditor");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_PersonViewMinimal");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_LastReplyBy");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_MemberLookup");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_ContentData");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_RefRoot");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_RefReply");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_Threading");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_ReplyNoGif");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_BodyAndMore");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_ParentItemEditor");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_MyEditor");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_PersonViewMinimal");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_LastReplyBy");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_MemberLookup");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ContentExcludeFromSummaries");
	}
}
