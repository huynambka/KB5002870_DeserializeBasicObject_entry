using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPUsageDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.0.0")]
[Guid("04F20331-7F05-48cb-A033-4A516B55B5B9")]
[TargetSchemaVersion("16.0.1.1")]
[TargetUpgradableObject(typeof(SPUsageDatabase))]
internal sealed class SPUsageDatabaseSequence : SPDatabaseWssSequence
{
	private SPUsageDatabase UsageDatabase => base.UpgradableObject as SPUsageDatabase;

	protected override string DatabaseConnectionString => UsageDatabase.DatabaseConnectionString;

	internal static SqlFile SqlFileProvisionUpgrade => SqlFile.UsageDatabaseUpgrade;

	public override void Upgrade()
	{
		try
		{
			base.Upgrade();
			base.Log.DebugTag(2459668u, "Executing database upgrade script.");
			SPUtility.ExecuteSqlFile(base.SqlSession, SqlFileProvisionUpgrade, ExecuteSqlFileTimeOut);
		}
		catch
		{
			throw;
		}
	}
}
