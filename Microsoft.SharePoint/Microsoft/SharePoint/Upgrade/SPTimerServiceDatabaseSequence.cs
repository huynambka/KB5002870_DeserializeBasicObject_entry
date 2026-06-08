using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003357 RID: 13143
	[Phase(0)]
	[TargetSchemaVersion("16.0.1.1")]
	[BackwardsCompatibleSchemaVersion("16.0.0.0")]
	[ActionBaseType(typeof(SPTimerServiceDatabaseAction))]
	[TargetUpgradableObject(typeof(SPTimerServiceDatabase))]
	[Guid("9C13C017-E958-4EF4-AD63-96803B398D6C")]
	internal sealed class SPTimerServiceDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009F4A RID: 40778
		// (get) Token: 0x0601ED38 RID: 126264 RVA: 0x00A9D172 File Offset: 0x00A9B372
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPTimerServiceDBSqlSchema.SchemaBase.Copy();
			}
		}

		// Token: 0x17009F4B RID: 40779
		// (get) Token: 0x0601ED39 RID: 126265 RVA: 0x00A9D183 File Offset: 0x00A9B383
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPTimerServiceDBSqlSchema.SchemaLatest;
			}
		}

		// Token: 0x17009F4C RID: 40780
		// (get) Token: 0x0601ED3A RID: 126266 RVA: 0x00A9D18A File Offset: 0x00A9B38A
		private SPTimerServiceDatabase TimerServiceDatabase
		{
			get
			{
				return base.UpgradableObject as SPTimerServiceDatabase;
			}
		}

		// Token: 0x17009F4D RID: 40781
		// (get) Token: 0x0601ED3B RID: 126267 RVA: 0x00A9D197 File Offset: 0x00A9B397
		protected override string DatabaseConnectionString
		{
			get
			{
				return this.TimerServiceDatabase.DatabaseConnectionString;
			}
		}
	}
}
