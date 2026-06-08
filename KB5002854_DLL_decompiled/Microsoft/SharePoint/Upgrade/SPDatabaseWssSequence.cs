using System;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPDatabaseWssSequence : SPDatabaseSequence, IBuildVersioned
{
	public virtual Version TargetBuildVersion => SPUtility.CurrentBuildVersion;

	public virtual Version BuildVersion
	{
		get
		{
			return GetVersion(SPConstant.BuildVersionId, null);
		}
		set
		{
			SetVersion(SPConstant.BuildVersionId, value);
		}
	}

	public Version MinSupportedBuildVersion => SPConstant.MinSupportedBuildVersion;

	internal virtual int ExecuteSqlFileTimeOut => 0;

	protected override string DatabaseConnectionString
	{
		get
		{
			string databaseConnectionString = base.Database.DatabaseConnectionString;
			if (databaseConnectionString == null)
			{
				string text = "Could not detect any database connection string";
				base.Log.ErrorTag(2459606u, text);
				throw new SPUpgradeException(text);
			}
			return databaseConnectionString;
		}
	}

	public override void Upgrade()
	{
		base.Upgrade();
		if (base.CurrentSqlSchema != null && !base.CurrentSqlSchema.IsEqualSqlSchema(UpgradedSqlSchema))
		{
			throw new SPUpgradeException(SPResource.GetString("DatabaseSchemaNotFullyUpdated"));
		}
	}
}
