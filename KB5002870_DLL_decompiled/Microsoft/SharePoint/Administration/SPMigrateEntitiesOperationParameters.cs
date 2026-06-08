using System;
using System.Collections.Generic;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

public class SPMigrateEntitiesOperationParameters
{
	private HashSet<SPContentDatabase> m_DatabasesSubset;

	private bool m_MigrateDatabaseSubset;

	private bool m_MigrateSites;

	private bool m_MigrateSecurityPolicies;

	private NTAccount m_Account;

	private bool m_RemoveAccountPermissionsAfter;

	private string m_LoggingDirectory;

	private Guid? m_SingleTenantSiteSubscriptionId = null;

	internal int DatabaseCount => m_DatabasesSubset.Count;

	public IEnumerable<SPContentDatabase> DatabasesSubsetToMigrate => m_DatabasesSubset;

	internal bool MigrateAllDatabases => !m_MigrateDatabaseSubset;

	public bool MigrateSites
	{
		get
		{
			return m_MigrateSites;
		}
		set
		{
			m_MigrateSites = value;
		}
	}

	public bool MigrateSecurityPolicies
	{
		get
		{
			return m_MigrateSecurityPolicies;
		}
		set
		{
			m_MigrateSecurityPolicies = value;
		}
	}

	public NTAccount Account
	{
		get
		{
			return m_Account;
		}
		set
		{
			m_Account = value;
		}
	}

	public bool RemoveAccountPermissionsAfter
	{
		get
		{
			return m_RemoveAccountPermissionsAfter;
		}
		set
		{
			m_RemoveAccountPermissionsAfter = value;
		}
	}

	public string LoggingDirectory
	{
		get
		{
			return m_LoggingDirectory;
		}
		set
		{
			m_LoggingDirectory = value;
		}
	}

	public SPMigrateEntitiesOperationParameters()
	{
		m_DatabasesSubset = new HashSet<SPContentDatabase>();
		m_MigrateDatabaseSubset = false;
		m_MigrateSites = true;
		m_MigrateSecurityPolicies = true;
	}

	public SPMigrateEntitiesOperationParameters(SPWebApplication.SPMigrateUserParameters parameters)
	{
		if (parameters == null)
		{
			ULS.SendTraceTag(20283720u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The parameters is null.");
			throw new ArgumentNullException("parameters");
		}
		m_DatabasesSubset = new HashSet<SPContentDatabase>();
		m_MigrateSecurityPolicies = true;
		if (parameters.OnlyMigratePolicyUsers)
		{
			m_MigrateSites = false;
		}
		else
		{
			m_MigrateSites = true;
		}
		if (parameters.HasDatabaseToMigrate)
		{
			m_MigrateDatabaseSubset = true;
			m_DatabasesSubset = new HashSet<SPContentDatabase>(parameters.DatabasesToMigrate);
		}
		else
		{
			m_MigrateDatabaseSubset = false;
		}
	}

	public void AddDatabaseToMigrate(SPContentDatabase database)
	{
		if (null == database)
		{
			ULS.SendTraceTag(20283721u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The database is null.");
			throw new ArgumentNullException("database");
		}
		if (!m_MigrateSites)
		{
			throw new NotSupportedException();
		}
		m_MigrateDatabaseSubset = true;
		m_DatabasesSubset.Add(database);
	}

	internal bool TryGetSingleTenantSiteSubscriptionId(out Guid siteSubscriptionId)
	{
		bool result = false;
		siteSubscriptionId = default(Guid);
		if (m_SingleTenantSiteSubscriptionId.HasValue)
		{
			if (m_SingleTenantSiteSubscriptionId.Value == Guid.Empty)
			{
				ULS.SendTraceTag(22410581u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The parameters object has an empty GUID for the single site subscription ID. TryGetSingleTenantSiteSubscriptionId returns false.");
			}
			else
			{
				result = true;
				siteSubscriptionId = m_SingleTenantSiteSubscriptionId.Value;
			}
		}
		return result;
	}
}
