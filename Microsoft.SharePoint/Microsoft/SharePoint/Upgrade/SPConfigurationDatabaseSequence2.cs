using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200333E RID: 13118
	[TargetSchemaVersion("15.0.1.0")]
	[Guid("F4D348C4-A6E9-4ed5-BDB2-2358B74EF902")]
	[Phase(1)]
	[BackwardsCompatibleSchemaVersion("15.0.1.0")]
	[ActionBaseType(typeof(SPConfigurationDatabaseAction2))]
	[TargetUpgradableObject(typeof(SPConfigurationDatabase))]
	internal sealed class SPConfigurationDatabaseSequence2 : SPDatabaseWssSequence
	{
		// Token: 0x17009EFE RID: 40702
		// (get) Token: 0x0601EC95 RID: 126101 RVA: 0x00A9967D File Offset: 0x00A9787D
		private SPConfigurationDatabase ConfigurationDatabase
		{
			get
			{
				return base.UpgradableObject as SPConfigurationDatabase;
			}
		}

		// Token: 0x17009EFF RID: 40703
		// (get) Token: 0x0601EC96 RID: 126102 RVA: 0x00A9968C File Offset: 0x00A9788C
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
					base.Log.ErrorTag(2459584U, text2);
					throw new SPUpgradeException(text2);
				}
				return text;
			}
		}

		// Token: 0x17009F00 RID: 40704
		// (get) Token: 0x0601EC97 RID: 126103 RVA: 0x00A996F0 File Offset: 0x00A978F0
		public override bool IsApplicable
		{
			get
			{
				string text = this.ConfigurationDatabase.UpgradeContext["DatabaseSchemaOnly"];
				return text == null && base.IsApplicable;
			}
		}

		// Token: 0x0601EC98 RID: 126104 RVA: 0x00A9971E File Offset: 0x00A9791E
		public override void Upgrade()
		{
			this.ConfigurationDatabase.ResolveObjectAndClassVersions(base.Log);
			base.Upgrade();
		}

		// Token: 0x0601EC99 RID: 126105 RVA: 0x00A99738 File Offset: 0x00A97938
		public override void PostUpgrade()
		{
			SPFarm local = SPFarm.Local;
			if (null != local && local.ConfigurationDatabase != null)
			{
				local.ConfigurationDatabase.Invalidate();
			}
			base.PostUpgrade();
		}
	}
}
