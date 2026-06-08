using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPFeatureLock
{
	private Guid m_lockerId;

	private DateTime m_lockExpiration;

	private DateTime m_lastUpdated;

	private SPSite m_site;

	private int m_lockTimeoutMinutes = 5;

	public SPSite Site => m_site;

	public Guid LockerId => m_lockerId;

	internal DateTime LockExpiration => m_lockExpiration;

	internal DateTime LastUpdated => m_lastUpdated;

	internal SPFeatureLock(SPSite site, Guid lockerId)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
		m_lastUpdated = DateTime.MinValue;
		m_lockerId = lockerId;
		m_lockExpiration = DateTime.UtcNow.AddSeconds(-30.0);
	}

	public bool ReleaseLock()
	{
		if (!Site.ContentDatabase.SupportsFeatureLock)
		{
			return false;
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ReleaseFeatureLock(Site.SiteId, LockerId);
			Site.ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(17367698u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occured while trying to acquire a lock for a content database ({0}): {1}", Site.SiteId, ex.Message);
			return false;
		}
		return true;
	}

	public bool AcquireLock(Guid featureId, out FeatureLockStatus lockStatus)
	{
		lockStatus = FeatureLockStatus.Unknown;
		SPSite site = Site;
		if (site == null)
		{
			m_lastUpdated = DateTime.UtcNow;
			return false;
		}
		AcquireLock(Site, featureId, LockerId, m_lockTimeoutMinutes, out lockStatus, out var _);
		switch (lockStatus)
		{
		case FeatureLockStatus.LockedByMe:
		case FeatureLockStatus.LockOverriden:
			m_lockExpiration = DateTime.UtcNow.AddMinutes(m_lockTimeoutMinutes);
			m_lastUpdated = DateTime.UtcNow;
			return true;
		case FeatureLockStatus.LockedByOther:
			m_lastUpdated = DateTime.UtcNow;
			return false;
		default:
			ULS.SendTraceTag(17367699u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred while trying to acquire the lock for the Site: {0}", Site.SiteId);
			return false;
		}
	}

	private static void AcquireLock(SPSite site, Guid featureId, Guid lockerId, int lockTimeout, out FeatureLockStatus lockStatus, out Guid overrideLockerId)
	{
		lockStatus = FeatureLockStatus.Unknown;
		overrideLockerId = Guid.Empty;
		if (!site.ContentDatabase.SupportsFeatureLock)
		{
			ULS.SendTraceTag(17367700u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred trying to acquire the lock for the Site: {0}, The Database {1} does not Support FeatureLock Functionality", site.SiteId, site.ContentDatabase.Name);
			return;
		}
		try
		{
			SqlParameter LockStatus;
			SqlParameter OverrideLockerId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetFeatureLock(site.SiteId, featureId, lockerId, lockTimeout, out LockStatus, out OverrideLockerId);
			site.ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				lockStatus = FeatureLockStatus.Error;
			}
			if (LockStatus.Value != DBNull.Value)
			{
				lockStatus = (FeatureLockStatus)LockStatus.Value;
			}
			if (OverrideLockerId.Value != DBNull.Value)
			{
				overrideLockerId = (Guid)OverrideLockerId.Value;
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(17367701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occured while trying to acquire a lock for site ({0}): {1}", site.SiteId, ex.Message);
		}
	}
}
