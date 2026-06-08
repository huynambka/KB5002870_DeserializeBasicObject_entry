using System;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWssDatabaseSprocsSequence : SPDatabaseSprocsSequence
{
	public override Version TargetBuildVersion => SPUtility.CurrentBuildVersion;

	protected override string DatabaseConnectionString
	{
		get
		{
			string databaseConnectionString = base.Database.DatabaseConnectionString;
			if (databaseConnectionString == null)
			{
				string text = "Could not detect any database connection string";
				base.Log.ErrorTag(3465763u, text);
				throw new SPUpgradeException(text);
			}
			return databaseConnectionString;
		}
	}
}
