using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public abstract class SPContentDatabaseExtension : SPAutoSerializingObject
{
	public enum PostOperationResult
	{
		Success,
		Failure
	}

	[Persisted]
	private Version m_version;

	public Version Version
	{
		get
		{
			if (m_version == null)
			{
				m_version = new Version();
			}
			return m_version;
		}
		internal set
		{
			m_version = value;
		}
	}

	public abstract Type MainSequenceType { get; }

	public abstract Version RestoredDatabaseVersion { get; }

	public abstract IEnumerable<SqlSchema> SchemasForVersion { get; }

	public abstract string SiteDeletionStoredProcedureName { get; }

	public virtual string SiteSubscriptionDeletionStoredProcedureName => null;

	public virtual bool SupportLegacyDatabaseSplit => false;

	public abstract IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log);

	public abstract void ProvisionLatestSchema(SPContentDatabase database);

	public abstract void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database);

	public abstract void PreDatabaseDelete(SPContentDatabase database);

	public abstract void PostDatabaseMount(SPContentDatabase database);

	public abstract void PostDatabaseCreate(SPContentDatabase database);

	public abstract void PostSiteRestore(SPSite site);

	public abstract void PreSiteCopy(Guid originalSiteId);

	public abstract void PostSiteCopy(Guid originalSiteId, Guid newSiteId, PostOperationResult result);

	public abstract void PreSiteMove(Guid originalSiteId);

	public abstract void PostSiteMove(Guid originalSiteId, Guid newSiteId, PostOperationResult result);

	public abstract void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration);

	public abstract void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions);

	public abstract void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId);

	public virtual void PostDatabaseSplitOnTarget(SPContentDatabase database)
	{
	}

	internal static Version GetVersionFromTypeAttribute(Type sequenceType)
	{
		object[] customAttributes = sequenceType.GetCustomAttributes(typeof(TargetSchemaVersionAttribute), inherit: false);
		if (customAttributes.Count() != 1)
		{
			throw new SPUpgradeException(SPResource.GetString(CultureInfo.CurrentUICulture, "MultipleTargetSchemaVersionAttributes"));
		}
		TargetSchemaVersionAttribute targetSchemaVersionAttribute = customAttributes[0] as TargetSchemaVersionAttribute;
		return targetSchemaVersionAttribute.TargetSchemaVersion;
	}

	internal Version GetLatestVersionKnownToFarm()
	{
		Type mainSequenceType = MainSequenceType;
		return GetVersionFromTypeAttribute(mainSequenceType);
	}
}
