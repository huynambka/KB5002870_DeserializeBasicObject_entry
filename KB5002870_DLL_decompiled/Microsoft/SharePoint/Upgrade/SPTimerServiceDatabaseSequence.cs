using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPTimerServiceDatabaseAction))]
[BackwardsCompatibleSchemaVersion("16.0.0.0")]
[Guid("9C13C017-E958-4EF4-AD63-96803B398D6C")]
[Phase(0)]
[TargetSchemaVersion("16.0.1.1")]
[TargetUpgradableObject(typeof(SPTimerServiceDatabase))]
internal sealed class SPTimerServiceDatabaseSequence : SPDatabaseWssSequence
{
	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPTimerServiceDBSqlSchema.SchemaBase.Copy();

	internal override SqlSchema UpgradedSqlSchema => SPTimerServiceDBSqlSchema.SchemaLatest;

	private SPTimerServiceDatabase TimerServiceDatabase => base.UpgradableObject as SPTimerServiceDatabase;

	protected override string DatabaseConnectionString => TimerServiceDatabase.DatabaseConnectionString;
}
