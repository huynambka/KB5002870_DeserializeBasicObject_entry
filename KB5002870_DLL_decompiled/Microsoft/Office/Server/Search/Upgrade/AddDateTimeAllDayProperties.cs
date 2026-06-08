using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.112.0")]
internal class AddDateTimeAllDayProperties : SearchAdminDatabaseAction
{
	private const string RefinableDateSingle = "RefinableDateSingle0";

	private const string RefinableDateInvariant = "RefinableDateInvariant0";

	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[][] properties = new string[1][] { new string[2] { "IsAllDayEvent", "ows_fAllDayEvent" } };

	public override string Description => "Add managed properties RefinableDateSingle1-5 and IsAllDayEvent for SharePoint Content Rollup webpart.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20489227u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		for (int i = 0; i < 5; i++)
		{
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RefinableDateSingle0" + i);
		}
		for (int j = 0; j < 2; j++)
		{
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RefinableDateInvariant0" + j);
		}
		string[][] array = properties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(20489228u, string.Format(CultureInfo.InvariantCulture, "Adding AllDayEvent Property '{0}' and mapping from '{1}'.", new object[2]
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
