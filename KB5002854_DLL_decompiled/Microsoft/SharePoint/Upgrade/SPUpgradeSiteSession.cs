using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUpgradeSiteSession : SPUpgradeSession
{
	private SPUpgradeSession m_rootUpgradeSession;

	[Persisted]
	private Guid m_rootUpgradeSessionId;

	private double m_rootSessionObjectRatio = 1.0;

	private SPSiteUpgradeStatus m_siteUpgradeStatus;

	private SPSite m_site;

	private bool m_maintenanceLogEnsured;

	private string m_dbLogFilePath;

	private string m_dbErrorFilePath;

	private SPUpgradeLogSiteFile m_siteLogFile;

	private SPUpgradeLogSiteFile m_siteErrorFile;

	internal SPSite Site
	{
		get
		{
			if (m_site == null)
			{
				m_site = new SPSite(base.RootObjectId);
			}
			return m_site;
		}
	}

	internal SPUpgradeSession RootUpgradeSession
	{
		get
		{
			return m_rootUpgradeSession;
		}
		set
		{
			m_rootUpgradeSession = value;
		}
	}

	internal Guid RootUpgradeSessionId
	{
		get
		{
			return m_rootUpgradeSessionId;
		}
		set
		{
			m_rootUpgradeSessionId = value;
		}
	}

	internal double RootSessionObjectRatio
	{
		get
		{
			return m_rootSessionObjectRatio;
		}
		set
		{
			m_rootSessionObjectRatio = value;
		}
	}

	internal bool HasRootUpgradeSession => RootUpgradeSession != null;

	internal SPSiteUpgradeStatus SiteUpgradeStatus
	{
		get
		{
			return m_siteUpgradeStatus;
		}
		set
		{
			m_siteUpgradeStatus = value;
		}
	}

	internal string DbLogFilePath
	{
		get
		{
			return m_dbLogFilePath;
		}
		set
		{
			m_dbLogFilePath = value;
		}
	}

	internal string DbErrorFilePath
	{
		get
		{
			return m_dbErrorFilePath;
		}
		set
		{
			m_dbErrorFilePath = value;
		}
	}

	internal bool MaintenanceLogsEnsured
	{
		get
		{
			return m_maintenanceLogEnsured;
		}
		set
		{
			m_maintenanceLogEnsured = value;
		}
	}

	internal SPUpgradeLogSiteFile SiteLogFile
	{
		get
		{
			return m_siteLogFile;
		}
		set
		{
			m_siteLogFile = value;
		}
	}

	internal SPUpgradeLogSiteFile SiteErrorFile
	{
		get
		{
			return m_siteErrorFile;
		}
		set
		{
			m_siteErrorFile = value;
		}
	}

	internal override double Percentage
	{
		get
		{
			return base.Percentage;
		}
		set
		{
			if (value < 0.0)
			{
				base.Log.InfoTag(3538964u, "Upgrade percentage value {0} less than 0.0", value);
				value = 0.0;
			}
			else if (value > 100.0)
			{
				base.Log.InfoTag(3538965u, "Upgrade percentage value {0} greater than 100.0", value);
				value = 100.0;
			}
			base.Percentage = value;
			if (HasRootUpgradeSession)
			{
				RootUpgradeSession.SetOverallProgressPercentage(RootUpgradeSession.PreviousPercentage + base.Percentage * RootSessionObjectRatio);
			}
		}
	}

	internal override string CurrentDelegate
	{
		get
		{
			return m_strCurrentDelegate;
		}
		set
		{
			m_strCurrentDelegate = value;
			if (HasRootUpgradeSession)
			{
				m_rootUpgradeSession.m_strCurrentDelegate = value;
			}
		}
	}

	internal SPUpgradeSiteSession(SPFarm farm, SPManager manager, Guid id, bool hasServerLock, bool globalSession, Mode mode)
		: base(farm, manager, id, hasServerLock, globalSession, mode)
	{
	}

	public SPUpgradeSiteSession()
	{
	}

	internal override void IncrementErrorCount()
	{
		base.ErrorCount++;
		if (HasRootUpgradeSession)
		{
			m_rootUpgradeSession.IncrementErrorCount();
		}
	}

	internal override void IncrementWarningCount()
	{
		base.WarningCount++;
		if (HasRootUpgradeSession)
		{
			m_rootUpgradeSession.IncrementWarningCount();
		}
	}

	internal override void AddToErrorsList(string error)
	{
		if (base.ErrorList.Count <= 30)
		{
			if (base.ErrorList.Count == 30)
			{
				base.ErrorList.Add(null);
			}
			else
			{
				error = TrimStackTrace(error);
				base.ErrorList.Add(error);
			}
			if (HasRootUpgradeSession)
			{
				m_rootUpgradeSession.AddToErrorsList(error);
			}
		}
	}

	protected override void OverridePersistedStoreProvider()
	{
		base.PersistedStoreProvider = null;
	}

	internal override void CheckPoint()
	{
		if (!HasRootUpgradeSession)
		{
			base.CheckPoint();
		}
	}

	public override void Update()
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSiteUpgradeSession(LogFileLocation: (!MaintenanceLogsEnsured) ? "" : DbLogFilePath, SiteId: base.RootObjectId, SessionId: base.Id, SessionXML: GetStateXml().InnerXml, UpgradeStatus: (int)SiteUpgradeStatus, ErrorCount: base.ErrorCount, WarningCount: base.WarningCount);
		Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 1:
			SPLock.ClearSiteSessionById(base.RootObjectId, base.Id);
			throw new SPUpgradeException("Could not save site upgrade session because lock expired.");
		default:
			SPLock.ClearSiteSessionById(base.RootObjectId, base.Id);
			throw new SPUpgradeException("Unexpected return code while acquiring site upgrade lock.");
		case 0:
			break;
		}
	}

	public static bool AcquireSiteUpgradeLock(SPSite locksite, Guid lockid, bool checkConcurrentSessionLimit = true)
	{
		bool flag = false;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AcquireSiteUpgradeSession(locksite.ID, lockid, checkConcurrentSessionLimit);
		locksite.SqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 0:
			flag = true;
			SPLock.TrackSiteSession(locksite.ID, lockid);
			return flag;
		case 1:
			throw new SPUpgradeException("Another thread is upgrading this Site.");
		case 2:
			throw new SPUpgradeException("The Site is removed from the upgrade queue.");
		case 3:
			throw new SPUpgradeException(SPResource.GetString("SiteUpgradeLimitExceeded"));
		default:
			throw new SPUpgradeException("Unexpected return code while acquiring site upgrade lock.");
		}
	}

	public static bool ReleaseSiteUpgradeLock(Guid siteId, Guid sessionId, int siteUpgradeStatus)
	{
		SPLock.ClearSiteSession(siteId);
		bool flag = false;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ReleaseSiteUpgradeSession(siteId, sessionId, siteUpgradeStatus);
		using SPSite sPSite = new SPSite(siteId, new SPUserToken(null));
		sPSite.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue switch
		{
			0 => true, 
			1 => throw new SPUpgradeException("Could not successfully clear upgrade lock."), 
			_ => throw new SPUpgradeException("Unexpected return code while clearing site upgrade lock."), 
		};
	}

	public static void RefreshSiteUpgradeLock(SPSiteUpgradeSessionRecord record)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_HeartbeatSiteUpgradeSession(record.SiteId, record.SessionId);
		SPSite sPSite = null;
		try
		{
			sPSite = new SPSite(record.SiteId, new SPUserToken(null));
			sPSite.SqlSession.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 0:
				SPLock.TrackSiteSession(record);
				break;
			case 1:
				SPLock.ClearSiteSessionById(record.SiteId, record.SessionId);
				throw new SPUpgradeException("Could not successfully refresh upgrade lock.");
			default:
				SPLock.ClearSiteSessionById(record.SiteId, record.SessionId);
				throw new SPUpgradeException("Unexpected return code while acquiring site upgrade lock.");
			}
		}
		catch (Exception)
		{
			SPLock.ClearSiteSessionById(record.SiteId, record.SessionId);
		}
		finally
		{
			sPSite?.Close();
		}
	}

	internal override void EnsureLogFiles()
	{
		DateTime now = DateTime.Now;
		string text = "SiteUpgrade-";
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0:D4}{1:D2}{2:D2}-{3:D2}{4:D2}{5:D2}-{6}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, now.Millisecond);
		string text3 = text + text2;
		base.LogFilePath = string.Format(CultureInfo.InvariantCulture, "{0}.log", new object[1] { text3 });
		base.ErrorFilePath = string.Format(CultureInfo.InvariantCulture, "{0}-error.log", new object[1] { text3 });
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
		localMachineRegistryValue = Environment.ExpandEnvironmentVariables(localMachineRegistryValue);
		base.LogFilePath = Path.Combine(localMachineRegistryValue, base.LogFilePath);
		base.ErrorFilePath = Path.Combine(localMachineRegistryValue, base.ErrorFilePath);
		if (string.IsNullOrEmpty(base.LogFilePath))
		{
			EnsureFile(base.LogFilePath);
		}
		if (string.IsNullOrEmpty(base.ErrorFilePath))
		{
			EnsureFile(base.ErrorFilePath);
		}
		string text4 = "_catalogs/MaintenanceLogs/";
		string text5 = text4 + text2;
		DbLogFilePath = string.Format(CultureInfo.InvariantCulture, "{0}.txt", new object[1] { text5 });
		DbErrorFilePath = string.Format(CultureInfo.InvariantCulture, "{0}-error.txt", new object[1] { text5 });
		SiteLogFile = new SPUpgradeLogSiteFile(base.Id, DbLogFilePath, this);
		SiteErrorFile = new SPUpgradeLogSiteFile(base.Id, DbErrorFilePath, this);
	}
}
