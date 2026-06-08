using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.59.0")]
internal class AddSitePagesNewsPropertiesToSearchSettingsDB : SearchSettingsDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[][] properties = new string[2][]
	{
		new string[2] { "PromotedState", "ows_PromotedState" },
		new string[2] { "FirstPublishedDate", "ows_FirstPublishedDate" }
	};

	public override string Description => "Add managed properties PromotedState and FirstPublishedDate for SharePoint SitePages published as news articles.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19943756u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = properties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(19943757u, string.Format(CultureInfo.InvariantCulture, "Adding SitePages News Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(array2[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array2[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array2[0]);
		}
	}
}
