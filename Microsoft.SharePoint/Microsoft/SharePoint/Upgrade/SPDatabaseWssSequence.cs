using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003331 RID: 13105
	internal abstract class SPDatabaseWssSequence : SPDatabaseSequence, IBuildVersioned
	{
		// Token: 0x17009ED3 RID: 40659
		// (get) Token: 0x0601EC4C RID: 126028 RVA: 0x00A98BB4 File Offset: 0x00A96DB4
		public virtual Version TargetBuildVersion
		{
			get
			{
				return SPUtility.CurrentBuildVersion;
			}
		}

		// Token: 0x17009ED4 RID: 40660
		// (get) Token: 0x0601EC4D RID: 126029 RVA: 0x00A98BBB File Offset: 0x00A96DBB
		// (set) Token: 0x0601EC4E RID: 126030 RVA: 0x00A98BC9 File Offset: 0x00A96DC9
		public virtual Version BuildVersion
		{
			get
			{
				return base.GetVersion(SPConstant.BuildVersionId, null);
			}
			set
			{
				base.SetVersion(SPConstant.BuildVersionId, value);
			}
		}

		// Token: 0x17009ED5 RID: 40661
		// (get) Token: 0x0601EC4F RID: 126031 RVA: 0x00A98BD7 File Offset: 0x00A96DD7
		public Version MinSupportedBuildVersion
		{
			get
			{
				return SPConstant.MinSupportedBuildVersion;
			}
		}

		// Token: 0x17009ED6 RID: 40662
		// (get) Token: 0x0601EC50 RID: 126032 RVA: 0x00A98BDE File Offset: 0x00A96DDE
		internal virtual int ExecuteSqlFileTimeOut
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17009ED7 RID: 40663
		// (get) Token: 0x0601EC51 RID: 126033 RVA: 0x00A98BE4 File Offset: 0x00A96DE4
		protected override string DatabaseConnectionString
		{
			get
			{
				string databaseConnectionString = base.Database.DatabaseConnectionString;
				if (databaseConnectionString == null)
				{
					string text = "Could not detect any database connection string";
					base.Log.ErrorTag(2459606U, text);
					throw new SPUpgradeException(text);
				}
				return databaseConnectionString;
			}
		}

		// Token: 0x0601EC52 RID: 126034 RVA: 0x00A98C1F File Offset: 0x00A96E1F
		public override void Upgrade()
		{
			base.Upgrade();
			if (base.CurrentSqlSchema != null && !base.CurrentSqlSchema.IsEqualSqlSchema(this.UpgradedSqlSchema))
			{
				throw new SPUpgradeException(SPResource.GetString("DatabaseSchemaNotFullyUpdated", new object[0]));
			}
		}
	}
}
