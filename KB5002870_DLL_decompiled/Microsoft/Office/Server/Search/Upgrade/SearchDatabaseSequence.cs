using System;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class SearchDatabaseSequence : SPDatabaseSequence, IBuildVersioned, ICompatibleSearchDatabaseSchemaVersioned
{
	private SearchServiceApplication searchApplication;

	private Version adminComponentBackwardsCompatSchemaVer;

	private Version crawlComponentBackwardsCompatSchemaVer;

	private Version queryComponentBackwardsCompatSchemaVer;

	protected virtual Guid BuildVersionGuid => Guid.Empty;

	protected override string DatabaseConnectionString => ((SPDatabase)SearchDatabase).DatabaseConnectionString;

	internal static int ExecuteSqlFileTimeOut => 0;

	internal abstract DatabaseManager DatabaseManager { get; }

	internal abstract string SearchDatabaseVersionIdString { get; }

	internal SearchDatabase SearchDatabase => (SearchDatabase)((SPSequence)this).UpgradableObject;

	internal SqlSession SqlSession => SearchDatabase.SqlSession;

	internal static string ServerName
	{
		get
		{
			SPServer local = SPServer.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
			}
			return ((SPPersistedObject)local).Name;
		}
	}

	public SearchServiceApplication SearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				searchApplication = GetSearchApp();
			}
			return searchApplication;
		}
	}

	public override bool NeedsUpgrade
	{
		get
		{
			return ((SPSequence)this).NeedsUpgrade;
		}
		set
		{
			((SPSequence)this).NeedsUpgrade = value;
			SearchAdminUtils.SetStringProperty(SqlSession, SearchDatabaseVersionIdString, ((SPSequence)this).Id.ToString());
		}
	}

	Version IBuildVersioned.BuildVersion
	{
		get
		{
			Version version = ((SPDatabaseSequence)this).GetVersion(BuildVersionGuid, Constant.OSearch2010RTMVersion);
			((SPDelegate)this).Log.DebugTag(2474517u, string.Format(CultureInfo.InvariantCulture, "Search SearchDatabaseSequence returns BuildVersion '{0}'", new object[1] { (version == null) ? "(null)" : version.ToString() }));
			return version;
		}
		set
		{
			((SPDelegate)this).Log.DebugTag(2474518u, string.Format(CultureInfo.InvariantCulture, "Setting Search SearchDatabaseSequence version (guid '{0}') to BuildVersion '{1}'", new object[2]
			{
				BuildVersionGuid.ToString(),
				(value == null) ? "(null)" : value.ToString()
			}));
			((SPDatabaseSequence)this).SetVersion(BuildVersionGuid, value);
		}
	}

	Version IBuildVersioned.TargetBuildVersion
	{
		get
		{
			((SPDelegate)this).Log.DebugTag(2474519u, string.Format(CultureInfo.InvariantCulture, "Search SearchDatabaseSequence returns TargetBuildVersion '{0}'", new object[1] { SearchAdminUtils.CurrentBuildVersion.ToString() }));
			return SearchAdminUtils.CurrentBuildVersion;
		}
	}

	Version IBuildVersioned.MinSupportedBuildVersion => Constant.OSearch2010RTMVersion;

	Version ICompatibleSearchDatabaseSchemaVersioned.BackwardsCompatibleSchemaVersionForAdminComponent
	{
		get
		{
			if (adminComponentBackwardsCompatSchemaVer == null)
			{
				adminComponentBackwardsCompatSchemaVer = (SearchAdminUtils.GetAttribute(((object)this).GetType(), typeof(BackwardsCompatibleAdminComponentSchemaVersionAttribute)) as BackwardsCompatibleAdminComponentSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
				if (adminComponentBackwardsCompatSchemaVer == null)
				{
					adminComponentBackwardsCompatSchemaVer = ((ISchemaVersioned)this).TargetSchemaVersion;
				}
			}
			((SPDelegate)this).Log.DebugTag(2474520u, string.Format(CultureInfo.InvariantCulture, "Search SearchDatabaseSequence returns BackwardsCompatibleSchemaVersionForAdminComponent '{0}'", new object[1] { (adminComponentBackwardsCompatSchemaVer != null) ? adminComponentBackwardsCompatSchemaVer.ToString() : " null " }));
			return adminComponentBackwardsCompatSchemaVer;
		}
	}

	Version ICompatibleSearchDatabaseSchemaVersioned.BackwardsCompatibleSchemaVersionForCrawlComponent
	{
		get
		{
			if (crawlComponentBackwardsCompatSchemaVer == null)
			{
				crawlComponentBackwardsCompatSchemaVer = (SearchAdminUtils.GetAttribute(((object)this).GetType(), typeof(BackwardsCompatibleCrawlComponentSchemaVersionAttribute)) as BackwardsCompatibleCrawlComponentSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
				if (crawlComponentBackwardsCompatSchemaVer == null)
				{
					crawlComponentBackwardsCompatSchemaVer = ((ISchemaVersioned)this).TargetSchemaVersion;
				}
			}
			((SPDelegate)this).Log.DebugTag(2474521u, string.Format(CultureInfo.InvariantCulture, "Search SearchDatabaseSequence returns BackwardsCompatibleSchemaVersionForCrawlComponent '{0}'", new object[1] { (crawlComponentBackwardsCompatSchemaVer != null) ? crawlComponentBackwardsCompatSchemaVer.ToString() : " null " }));
			return crawlComponentBackwardsCompatSchemaVer;
		}
	}

	Version ICompatibleSearchDatabaseSchemaVersioned.BackwardsCompatibleSchemaVersionForQueryComponent
	{
		get
		{
			if (queryComponentBackwardsCompatSchemaVer == null)
			{
				queryComponentBackwardsCompatSchemaVer = (SearchAdminUtils.GetAttribute(((object)this).GetType(), typeof(BackwardsCompatibleQueryComponentSchemaVersionAttribute)) as BackwardsCompatibleQueryComponentSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
				if (queryComponentBackwardsCompatSchemaVer == null)
				{
					queryComponentBackwardsCompatSchemaVer = ((ISchemaVersioned)this).TargetSchemaVersion;
				}
			}
			((SPDelegate)this).Log.DebugTag(2474522u, string.Format(CultureInfo.InvariantCulture, "Search SearchDatabaseSequence returns BackwardsCompatibleSchemaVersionForQueryComponent '{0}'", new object[1] { (queryComponentBackwardsCompatSchemaVer != null) ? queryComponentBackwardsCompatSchemaVer.ToString() : " null " }));
			return queryComponentBackwardsCompatSchemaVer;
		}
	}

	public override TriState IsBackwardsCompatible
	{
		get
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Invalid comparison between Unknown and I4
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			SearchServiceInstance instance = SearchServiceInstance.GetInstance(ServerName);
			object obj = (((SPPersistedObject)(object)instance != (SPPersistedObject)null) ? instance.BackwardsCompatibilityCheckForComponent : null);
			if (obj == null)
			{
				((SPDelegate)this).Log.DebugTag(2474526u, "SearchDatabaseSequence::IsBackwardsCompatible check was not invoked by a search component");
				TriState val = IsApplicationBackwardsCompatible(obj);
				if ((int)val == 1)
				{
					return ((SPDatabaseSequence)this).IsBackwardsCompatible;
				}
				return val;
			}
			return IsApplicationBackwardsCompatible(obj);
		}
	}

	private TriState IsApplicationBackwardsCompatible(object component)
	{
		Version version = ((ISchemaVersioned)this).SchemaVersion;
		if (version == null)
		{
			version = SPDatabaseSequence.MinSupportedSchemaVersion;
		}
		if (!(version > ((ISchemaVersioned)this).TargetSchemaVersion))
		{
			if (component == null)
			{
				Version backwardsCompatibleSchemaVersionForAdminComponent = ((ICompatibleSearchDatabaseSchemaVersioned)this).BackwardsCompatibleSchemaVersionForAdminComponent;
				Version backwardsCompatibleSchemaVersionForCrawlComponent = ((ICompatibleSearchDatabaseSchemaVersioned)this).BackwardsCompatibleSchemaVersionForCrawlComponent;
				Version backwardsCompatibleSchemaVersionForQueryComponent = ((ICompatibleSearchDatabaseSchemaVersioned)this).BackwardsCompatibleSchemaVersionForQueryComponent;
				if (version >= backwardsCompatibleSchemaVersionForAdminComponent && version >= backwardsCompatibleSchemaVersionForCrawlComponent && version >= backwardsCompatibleSchemaVersionForQueryComponent)
				{
					return (TriState)1;
				}
				return (TriState)0;
			}
			SearchComponent searchComponent = (SearchComponent)component;
			ComponentRole componentRole = searchComponent.ComponentRole;
			((SPDelegate)this).Log.DebugTag(2474523u, string.Format(CultureInfo.InvariantCulture, "SearchDatabaseSequence::IsApplicationBackwardsCompatible was invoked by the '{0}' component", new object[1] { searchComponent.Name }));
			Version version2;
			switch (componentRole)
			{
			case ComponentRole.Admin:
				version2 = ((ICompatibleSearchDatabaseSchemaVersioned)this).BackwardsCompatibleSchemaVersionForAdminComponent;
				break;
			case ComponentRole.Crawl:
				version2 = ((ICompatibleSearchDatabaseSchemaVersioned)this).BackwardsCompatibleSchemaVersionForCrawlComponent;
				break;
			default:
				return (TriState)0;
			}
			if (version >= version2)
			{
				((SPDelegate)this).Log.DebugTag(2474524u, string.Format(CultureInfo.InvariantCulture, "Schema version compatibility check passed! The database: '{0}' has a schema version: '{1}' that is compatible with the backward compatibility schema versions: '{2}' of the component: '{3}'.", ((SPPersistedObject)((SPDatabaseSequence)this).Database).Name, version.ToString(), version2.ToString(), searchComponent.Name));
				return (TriState)1;
			}
			((SPDelegate)this).Log.WarningTag(2474525u, string.Format(CultureInfo.InvariantCulture, "Schema version compatibility check failed! The database: '{0}'on server: '{1}' has a schema version: '{2}' that is less than the backward compatibility schema versions: '{3}' of the component: '{4}'.", ((SPPersistedObject)((SPDatabaseSequence)this).Database).Name, ((SPPersistedObject)((SPDatabaseSequence)this).Database.Server).DisplayName, version.ToString(), version2.ToString(), searchComponent.Name));
			return (TriState)0;
		}
		return (TriState)2;
	}

	public override void Upgrade()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		TriState isBackwardsCompatible = ((SPSequence)this).IsBackwardsCompatible;
		if ((int)isBackwardsCompatible == 2)
		{
			((SPDelegate)this).Log.ErrorTag(2474527u, string.Format(CultureInfo.InvariantCulture, "Schema version compatibility check failed! The database: '{0}' on the server: '{1}' has a schema version: '{2}' that is greater than the target schema version: '{3}'supported by the farm.", ((SPPersistedObject)((SPDatabaseSequence)this).Database).Name, ((SPPersistedObject)((SPDatabaseSequence)this).Database.Server).DisplayName, ((ISchemaVersioned)this).SchemaVersion.ToString(), ((ISchemaVersioned)this).TargetSchemaVersion.ToString()));
			ULS.SendMappedEventTag(1702323513u, ULSEvent.eventLowDownTimeOSSUpgradeFailed, ((SPPersistedObject)((SPDatabaseSequence)this).Database).Name, ((SPPersistedObject)((SPDatabaseSequence)this).Database.Server).DisplayName, ((SPPersistedObject)SearchApplication).Name, ((ISchemaVersioned)this).SchemaVersion.ToString(), ((ISchemaVersioned)this).TargetSchemaVersion.ToString());
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.UnSupportedSearchDatabase), new object[1] { ((SPPersistedObject)((SPDatabaseSequence)this).Database).Name }));
		}
		((SPDelegate)this).Log.DebugTag(2474528u, string.Format(CultureInfo.InvariantCulture, "Executing upgrade script on search Database '{0}'", new object[1] { SearchDatabase.FullName }));
		((SPDatabaseSequence)this).Upgrade();
		SPStoredProcedureVerifier val = SearchAdminUtils.InstantiateSPStoredProcedureVerifier((SPDatabaseSequence)(object)this, DatabaseManager, ((SPDelegate)this).Log, ExecuteSqlFileTimeOut);
		((SPDelegate)this).Log.DebugTag(2474529u, "Refreshing stored procedures and functions.");
		val.RefreshAll();
	}

	public override void PostUpgrade()
	{
		((SPDelegate)this).Log.DebugTag(2474530u, string.Format(CultureInfo.InvariantCulture, "Executing post-upgrade script on database '{0}'", new object[1] { SearchDatabase.FullName }));
		((SPDelegate)this).Log.DebugTag(2474531u, string.Format(CultureInfo.InvariantCulture, "Configure the database version property '{0}' to '{1}'.", new object[2]
		{
			BuildVersionGuid.ToString(),
			((IBuildVersioned)this).TargetBuildVersion.ToString()
		}));
		SearchAdminUtils.SetStringProperty(SqlSession, BuildVersionGuid.ToString(), ((IBuildVersioned)this).TargetBuildVersion.ToString());
		((SPDelegate)this).Log.DebugTag(2474560u, "Verifying that no previously validated stored procedure, stored function , trigger and/or view has been dropped.");
		SearchAdminUtils.RetrieveIncorrectlyModifiedStoredProcedures((SPDatabaseSequence)(object)this, DatabaseManager, ((SPDelegate)this).Log, ExecuteSqlFileTimeOut);
		((SPActionSequence)this).PostUpgrade();
	}

	protected abstract SearchServiceApplication GetSearchApp();
}
