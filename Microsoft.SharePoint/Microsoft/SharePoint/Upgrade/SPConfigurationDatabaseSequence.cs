using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200333C RID: 13116
	[Phase(0)]
	[BackwardsCompatibleSchemaVersion("15.0.10.0")]
	[TargetSchemaVersion("16.0.10.0")]
	[ActionBaseType(typeof(SPConfigurationDatabaseAction))]
	[TargetUpgradableObject(typeof(SPConfigurationDatabase))]
	[Guid("60B1F2BE-5130-45AB-AF1D-EDD34E626B5D")]
	internal sealed class SPConfigurationDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009EF7 RID: 40695
		// (get) Token: 0x0601EC8A RID: 126090 RVA: 0x00A99586 File Offset: 0x00A97786
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPConfigDBSqlSchema.Schema.Copy();
			}
		}

		// Token: 0x17009EF8 RID: 40696
		// (get) Token: 0x0601EC8B RID: 126091 RVA: 0x00A99597 File Offset: 0x00A97797
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPConfigDBSqlSchema.SchemaLatest;
			}
		}

		// Token: 0x17009EF9 RID: 40697
		// (get) Token: 0x0601EC8C RID: 126092 RVA: 0x00A9959E File Offset: 0x00A9779E
		internal static SqlFile SqlFileProvisionUpgrade
		{
			get
			{
				return SqlFile.ConfigurationDatabaseUpgrade;
			}
		}

		// Token: 0x17009EFA RID: 40698
		// (get) Token: 0x0601EC8D RID: 126093 RVA: 0x00A995A1 File Offset: 0x00A977A1
		internal static SqlFile SqlFileProvision
		{
			get
			{
				return SqlFile.ConfigurationDatabase;
			}
		}

		// Token: 0x17009EFB RID: 40699
		// (get) Token: 0x0601EC8E RID: 126094 RVA: 0x00A995A4 File Offset: 0x00A977A4
		private SPConfigurationDatabase ConfigurationDatabase
		{
			get
			{
				return base.UpgradableObject as SPConfigurationDatabase;
			}
		}

		// Token: 0x17009EFC RID: 40700
		// (get) Token: 0x0601EC8F RID: 126095 RVA: 0x00A995B4 File Offset: 0x00A977B4
		protected override string DatabaseConnectionString
		{
			get
			{
				string text = this.ConfigurationDatabase.UpgradeContext["ConfigurationDatabase"];
				if (text == null && null != this.ConfigurationDatabase)
				{
					text = this.ConfigurationDatabase.DatabaseConnectionString;
				}
				if (text == null)
				{
					string text2 = "Could not detect any configuration database connection string";
					base.Log.ErrorTag(2459552U, text2);
					throw new SPUpgradeException(text2);
				}
				return text;
			}
		}

		// Token: 0x0601EC90 RID: 126096 RVA: 0x00A99618 File Offset: 0x00A97818
		public override void Upgrade()
		{
			TriState isBackwardsCompatible = this.IsBackwardsCompatible;
			if (isBackwardsCompatible == TriState.NA)
			{
				throw new InvalidOperationException(SPResource.GetString("UnSupportedContentDatabase", new object[0]));
			}
			base.Upgrade();
		}

		// Token: 0x0601EC91 RID: 126097 RVA: 0x00A9964C File Offset: 0x00A9784C
		public override void PostUpgrade()
		{
			base.PostUpgrade();
			this.ConfigurationDatabase.CreateContentSafeStoredProcedureRole();
		}

		// Token: 0x040193E6 RID: 103398
		internal const string ExtensionMapVersionColumn = "16.0.5.0";

		// Token: 0x040193E7 RID: 103399
		internal const string AddDependenciesDependantIdIndex = "16.0.6.0";

		// Token: 0x040193E8 RID: 103400
		internal const string AddDependenciesDependantIdTVF = "16.0.7.0";

		// Token: 0x040193E9 RID: 103401
		internal const string ConfigCollectionCache = "16.0.7.0";

		// Token: 0x040193EA RID: 103402
		internal const string AddIndexOnVersionColumnSiteMapTable = "16.0.8.0";

		// Token: 0x040193EB RID: 103403
		internal const string AddMovedSitesTable = "16.0.9.0";

		// Token: 0x040193EC RID: 103404
		internal const string GrantPermissionToMovedSitesSprocs = "16.0.10.0";
	}
}
