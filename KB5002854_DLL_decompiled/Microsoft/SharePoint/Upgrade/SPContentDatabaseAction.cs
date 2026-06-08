using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPContentDatabaseAction : SPDatabaseWssAction
{
	public SPWebApplication WebApplication
	{
		get
		{
			SPContentDatabase sPContentDatabase = base.UpgradableObject as SPContentDatabase;
			if (sPContentDatabase.WebApplication != null)
			{
				return sPContentDatabase.WebApplication;
			}
			return sPContentDatabase.UpgradeContext[typeof(SPWebApplication)] as SPWebApplication;
		}
	}

	internal bool IsSqlAzure
	{
		get
		{
			SPContentDatabase sPContentDatabase = base.UpgradableObject as SPContentDatabase;
			return sPContentDatabase.IsSqlAzure;
		}
	}

	internal override void DropColumn(string tableName, string columnName, string schemaName)
	{
		base.DropColumn(tableName, columnName, schemaName);
		base.Log.DebugTag(2453968u, string.Format(CultureInfo.InvariantCulture, "Dropping all FNs and TVFs due to dropping column " + schemaName + "." + tableName + "." + columnName));
		base.SPDatabaseSequence.DropAllFNs(schemaName);
		base.SPDatabaseSequence.DropAllTVFs(schemaName);
	}
}
