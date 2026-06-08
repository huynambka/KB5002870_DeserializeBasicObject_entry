using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000624 RID: 1572
	[Serializable]
	public abstract class SPContentDatabaseExtension : SPAutoSerializingObject
	{
		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x001FCF95 File Offset: 0x001FB195
		// (set) Token: 0x06003E55 RID: 15957 RVA: 0x001FCFB6 File Offset: 0x001FB1B6
		public Version Version
		{
			get
			{
				if (this.m_version == null)
				{
					this.m_version = new Version();
				}
				return this.m_version;
			}
			internal set
			{
				this.m_version = value;
			}
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06003E56 RID: 15958
		public abstract Type MainSequenceType { get; }

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06003E57 RID: 15959
		public abstract Version RestoredDatabaseVersion { get; }

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06003E58 RID: 15960
		public abstract IEnumerable<SqlSchema> SchemasForVersion { get; }

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06003E59 RID: 15961
		public abstract string SiteDeletionStoredProcedureName { get; }

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06003E5A RID: 15962 RVA: 0x001FCFBF File Offset: 0x001FB1BF
		public virtual string SiteSubscriptionDeletionStoredProcedureName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06003E5B RID: 15963 RVA: 0x001FCFC2 File Offset: 0x001FB1C2
		public virtual bool SupportLegacyDatabaseSplit
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003E5C RID: 15964
		public abstract IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log);

		// Token: 0x06003E5D RID: 15965
		public abstract void ProvisionLatestSchema(SPContentDatabase database);

		// Token: 0x06003E5E RID: 15966
		public abstract void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database);

		// Token: 0x06003E5F RID: 15967
		public abstract void PreDatabaseDelete(SPContentDatabase database);

		// Token: 0x06003E60 RID: 15968
		public abstract void PostDatabaseMount(SPContentDatabase database);

		// Token: 0x06003E61 RID: 15969
		public abstract void PostDatabaseCreate(SPContentDatabase database);

		// Token: 0x06003E62 RID: 15970
		public abstract void PostSiteRestore(SPSite site);

		// Token: 0x06003E63 RID: 15971
		public abstract void PreSiteCopy(Guid originalSiteId);

		// Token: 0x06003E64 RID: 15972
		public abstract void PostSiteCopy(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result);

		// Token: 0x06003E65 RID: 15973
		public abstract void PreSiteMove(Guid originalSiteId);

		// Token: 0x06003E66 RID: 15974
		public abstract void PostSiteMove(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result);

		// Token: 0x06003E67 RID: 15975
		public abstract void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration);

		// Token: 0x06003E68 RID: 15976
		public abstract void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions);

		// Token: 0x06003E69 RID: 15977
		public abstract void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId);

		// Token: 0x06003E6A RID: 15978 RVA: 0x001FCFC5 File Offset: 0x001FB1C5
		public virtual void PostDatabaseSplitOnTarget(SPContentDatabase database)
		{
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x001FCFC8 File Offset: 0x001FB1C8
		internal static Version GetVersionFromTypeAttribute(Type sequenceType)
		{
			object[] customAttributes = sequenceType.GetCustomAttributes(typeof(TargetSchemaVersionAttribute), false);
			if (customAttributes.Count<object>() != 1)
			{
				throw new SPUpgradeException(SPResource.GetString(CultureInfo.CurrentUICulture, "MultipleTargetSchemaVersionAttributes", new object[0]));
			}
			TargetSchemaVersionAttribute targetSchemaVersionAttribute = customAttributes[0] as TargetSchemaVersionAttribute;
			return targetSchemaVersionAttribute.TargetSchemaVersion;
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x001FD01C File Offset: 0x001FB21C
		internal Version GetLatestVersionKnownToFarm()
		{
			Type mainSequenceType = this.MainSequenceType;
			return SPContentDatabaseExtension.GetVersionFromTypeAttribute(mainSequenceType);
		}

		// Token: 0x040026FA RID: 9978
		[Persisted]
		private Version m_version;

		// Token: 0x02000625 RID: 1573
		public enum PostOperationResult
		{
			// Token: 0x040026FC RID: 9980
			Success,
			// Token: 0x040026FD RID: 9981
			Failure
		}
	}
}
