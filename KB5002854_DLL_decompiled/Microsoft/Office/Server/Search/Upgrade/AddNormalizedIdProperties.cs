using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.160.0")]
internal class AddNormalizedIdProperties : SearchAdminDatabaseAction
{
	private Guid sharePointDiscoverableQueryableCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[] normalizeIdManagedProperties = new string[4] { "NormSiteID", "NormWebID", "NormUniqueID", "NormListID" };

	public override string Description => "Adds normalized id managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(0u, string.Format(CultureInfo.InvariantCulture, "Create normalized id managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[] array = normalizeIdManagedProperties;
		foreach (string text in array)
		{
			((SPAction)this).Log.DebugTag(0u, string.Format(CultureInfo.InvariantCulture, "Adding normalized id managed property '{0}'.", new object[1] { text }));
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(text);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(text);
		}
	}
}
