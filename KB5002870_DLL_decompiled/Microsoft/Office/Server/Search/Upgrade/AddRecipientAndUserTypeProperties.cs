using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.42.0")]
internal class AddRecipientAndUserTypeProperties : SearchAdminDatabaseAction
{
	private static Guid peoplePropertyCategory = new Guid("00110329-0000-0110-C000-000000111146");

	private string[] properties = new string[3] { "SPS-RecipientTypeDetails", "SPS-HideFromAddressLists", "SPS-UserType" };

	private string crawlPropertyPrefix = "urn:schemas-microsoft-com:sharepoint:portal:profile:";

	public override string Description => "Create Properties for filtering on Exchange Recipent Type and User Type";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6113045u, string.Format(CultureInfo.InvariantCulture, "'{0}' and add to database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[] array = properties;
		foreach (string text in array)
		{
			((SPAction)this).Log.DebugTag(6113046u, string.Format(CultureInfo.InvariantCulture, "Upgrading User/Recipient Related Property '{0}'.", new object[1] { text }));
			string name = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { crawlPropertyPrefix, text });
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(peoplePropertyCategory, name);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(text);
		}
	}
}
