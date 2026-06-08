using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.32.0")]
internal class AddOneNotePropertiesToTheSearchSettingsDatabase : SearchSettingsDatabaseAction
{
	private string[] managedProperties = new string[23]
	{
		"PageID", "HtmlFileType", "ParentId", "PageAppId", "PageTags", "PageLevel", "PageAuthorInitials", "PageLastModifierInitials", "SectionColor", "IsInRecycleBin",
		"IsOneNotePage", "Title", "LinkingUrl", "ModifiedBy", "CreatedById", "ModifiedById", "WebUrl", "ClientUrl", "FileType", "ServerRedirectedURL",
		"Created", "LastModifiedTime", "UniqueID"
	};

	private Dictionary<Guid, List<string>> crawledProperties = new Dictionary<Guid, List<string>>
	{
		{
			new Guid("B725F130-47EF-101A-A5F1-02608C9EEBAC"),
			new List<string>
			{
				"Tags", "PageId", "PageLevel", "AuthorInitials", "LastModifierInitials", "SectionColor", "InRecycleBin", "LastModifier", "Title", "WebUrl",
				"ClientUrl", "AppId", "FullText", "CreatedTime", "LastModifiedTime"
			}
		},
		{
			new Guid("00130329-0000-0130-C000-000000131346"),
			new List<string> { "ows_IsOneNotePage", "ows_Html_x0020_File_x0020_Type", "ows_ParentUniqueId", "ows_InRecycleBin" }
		}
	};

	public override string Description => "Add crawled and managed properties and their mappings requested by OneNote";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8937739u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema with OneNoteProperties"));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		foreach (Guid key in crawledProperties.Keys)
		{
			foreach (string item in crawledProperties[key])
			{
				oOTBSchemaDefinitionOSS.InsertCrawledProperty(key, item);
			}
		}
		string[] array = managedProperties;
		foreach (string friendlyName in array)
		{
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(friendlyName);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(friendlyName);
		}
	}
}
