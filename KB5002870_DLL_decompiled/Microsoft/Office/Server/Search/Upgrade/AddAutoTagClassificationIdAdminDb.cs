using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.131.0")]
internal class AddAutoTagClassificationIdAdminDb : SearchAdminDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("49EC1A98-1853-40AE-8B81-22FFB6046DF2");

	private string[][] autoTagClassificationMappedManagedProperties = new string[1][] { new string[2] { "AutoTagClassificationId", "ows_AutoTagClassificationId" } };

	public override string Description => "Add managed properties AutoTagClassificationId for AutoTag policy.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(23696215u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for AutoTagClassificationId in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = autoTagClassificationMappedManagedProperties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(23696216u, string.Format(CultureInfo.InvariantCulture, "Adding AutoTagClassification Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(array2[0]);
		}
	}
}
