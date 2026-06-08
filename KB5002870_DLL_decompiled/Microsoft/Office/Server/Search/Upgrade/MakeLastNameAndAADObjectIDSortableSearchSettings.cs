using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.58.0")]
internal class MakeLastNameAndAADObjectIDSortableSearchSettings : SearchSettingsDatabaseAction
{
	private readonly List<string> managedPropertyNames = new List<string> { "LastName", "AADObjectID" };

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Upgrade {0} managed properties to be sortable.", new object[1] { string.Join(",", managedPropertyNames) });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19792414u, string.Format(CultureInfo.InvariantCulture, "Upgrade {0} managed properties to be sortable in the database '{1}'.", new object[2]
		{
			string.Join(",", managedPropertyNames),
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		OOTBSchemaDefinitionOSS schema = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		try
		{
			managedPropertyNames.ForEach(delegate(string prop)
			{
				schema.UpgradeManagedProperty(prop);
			});
		}
		finally
		{
			if (schema != null)
			{
				((IDisposable)schema).Dispose();
			}
		}
	}
}
