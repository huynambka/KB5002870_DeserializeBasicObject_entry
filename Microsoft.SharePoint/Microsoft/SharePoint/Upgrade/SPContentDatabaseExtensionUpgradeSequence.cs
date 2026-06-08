using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003338 RID: 13112
	public abstract class SPContentDatabaseExtensionUpgradeSequence : SPDatabaseSequence
	{
		// Token: 0x17009EED RID: 40685
		// (get) Token: 0x0601EC78 RID: 126072
		protected abstract Type ExtensionType { get; }

		// Token: 0x17009EEE RID: 40686
		// (get) Token: 0x0601EC79 RID: 126073 RVA: 0x00A992DD File Offset: 0x00A974DD
		protected override string DatabaseConnectionString
		{
			get
			{
				return base.Database.DatabaseConnectionString;
			}
		}

		// Token: 0x0601EC7A RID: 126074 RVA: 0x00A99468 File Offset: 0x00A97668
		public override void PostUpgrade()
		{
			SPPersistedObject obj = base.Database;
			if (obj == null)
			{
				ULS.SendTraceTag(19981406U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Database is missing for SPContentDatabaseExtensionUpgradeSequence");
				return;
			}
			obj.RunWithConcurrencyRetries(delegate
			{
				SPContentDatabase spcontentDatabase = obj as SPContentDatabase;
				if (spcontentDatabase == null)
				{
					ULS.SendTraceTag(19981407U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected Database type ({0}) for SPContentDatabaseExtensionUpgradeSequence", new object[] { obj.GetType().ToString() });
					return;
				}
				SPContentDatabaseExtensionCollection databaseExtensions = spcontentDatabase.DatabaseExtensions;
				SPContentDatabaseExtension spcontentDatabaseExtension;
				bool flag = databaseExtensions.TryGetByType(this.ExtensionType, out spcontentDatabaseExtension);
				if (flag)
				{
					ULS.SendTraceTag(3731536U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Extension {0} already existed and will not be added in PostUpgrade", new object[] { this.ExtensionType.ToString() });
				}
				else
				{
					ULS.SendTraceTag(3731537U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Extension {0} did not already exist and will be added in PostUpgrade", new object[] { this.ExtensionType.ToString() });
					spcontentDatabaseExtension = (SPContentDatabaseExtension)Activator.CreateInstance(this.ExtensionType);
					databaseExtensions.Add(spcontentDatabaseExtension);
				}
				if (spcontentDatabaseExtension.Version != this.TargetSchemaVersion)
				{
					ULS.SendTraceTag(4317442U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Updating the Version for Extension {0} to '{1}'", new object[]
					{
						this.ExtensionType.ToString(),
						this.TargetSchemaVersion.ToString()
					});
					spcontentDatabaseExtension.Version = this.TargetSchemaVersion;
					spcontentDatabase.Update(true);
				}
			});
		}

		// Token: 0x0601EC7B RID: 126075 RVA: 0x00A994CA File Offset: 0x00A976CA
		internal void SetUpgradeVersion(Guid id, Version version)
		{
			base.SetVersion(id, version);
		}
	}
}
