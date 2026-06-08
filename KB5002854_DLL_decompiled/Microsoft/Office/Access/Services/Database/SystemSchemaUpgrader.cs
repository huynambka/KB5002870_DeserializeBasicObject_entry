using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Database;

internal class SystemSchemaUpgrader
{
	private Version m_targetSystemSchemaVersion;

	private string m_scrubFreeTargetSystemSchemaVersion;

	public SystemSchemaUpgrader()
	{
		m_targetSystemSchemaVersion = ServerUpgradeVersionManager.TargetSystemSchemaVersion;
		m_scrubFreeTargetSystemSchemaVersion = StringUtilities.ToScrubFreeVersionString(m_targetSystemSchemaVersion);
	}

	public bool NeedUpgrade(Version systemSchemaVersion)
	{
		string text = StringUtilities.ToScrubFreeVersionString(systemSchemaVersion);
		if (systemSchemaVersion == m_targetSystemSchemaVersion)
		{
			ULS.SendTraceTag(6681617u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgrader.NeedUpgrade: The application system schema is current. Version: {0}.", text);
			return false;
		}
		if (systemSchemaVersion > m_targetSystemSchemaVersion && systemSchemaVersion <= ServerVersion.ServerSystemSchemaVersion)
		{
			ULS.SendTraceTag(6681618u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "SystemSchemaUpgrader.NeedUpgrade: The application's system schema version is newer than the current target version. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			return false;
		}
		if (systemSchemaVersion < SystemSchemaUpgradeActions.List.First().Version)
		{
			ULS.SendTraceTag(6681619u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "SystemSchemaUpgrader.NeedUpgrade: The application's system schema version is older than what the current version of Access Services understands. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		if (systemSchemaVersion > ServerVersion.ServerSystemSchemaVersion)
		{
			ULS.SendTraceTag(6681620u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "SystemSchemaUpgrader.NeedUpgrade: The application's system schema version is newer than what the current version of Access Services understands. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		ULS.SendTraceTag(6681621u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgrader.NeedUpgrade: The application's system schema must be upgraded. Version: {0}.", text);
		return true;
	}

	public bool Upgrade(Version appVersion, IDatabaseConfiguration dbConfig)
	{
		Version appVersion2 = appVersion;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SystemSchemaUpgrader.Upgrade", TaggingUtilities.ReserveTag(21549129u), TaggingUtilities.ReserveTag(21549130u), TaggingUtilities.ReserveTag(21549131u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(6681622u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgrader.Upgrade: Upgrading the database system schema from {0} to {1}.", StringUtilities.ToScrubFreeVersionString(appVersion), m_scrubFreeTargetSystemSchemaVersion);
				using (new MonitoredScope("SystemSchemaUpgrader.Upgrade", MonitoredScope.MediumOperation))
				{
					using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseUpgrade(dbConfig);
					if (!ShouldUpgradeNow(ref appVersion2, m_targetSystemSchemaVersion, SystemSchemaUpgradeActions2.MinRequiredSchemaVersion, elevatedSqlConnectionScope.Connection, ContextScope.Current.Application.Properties))
					{
						ULS.SendTraceTag(6681623u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgrader.Upgrade: Too early to upgrade system schema from {0} to {1}.", StringUtilities.ToScrubFreeVersionString(appVersion2), m_scrubFreeTargetSystemSchemaVersion);
						return false;
					}
					List<SystemSchemaUpgradeActionGroup> list = SystemSchemaUpgradeActionGroup.CreateActionGroups(SystemSchemaUpgradeActions2.List, appVersion2, m_targetSystemSchemaVersion, SystemSchemaUpgradeActions2.MinRequiredSchemaVersion);
					foreach (SystemSchemaUpgradeActionGroup item in list)
					{
						appVersion2 = item.Execute(appVersion2, dbConfig, elevatedSqlConnectionScope);
					}
					ULS.ShipAssertTag(6681624u, ULSCat.msoulscat_ACCSRV_Database, appVersion2 == m_targetSystemSchemaVersion, "SystemSchemaUpgrader.Upgrade: Current version {0} is different from target version {1}.", StringUtilities.ToScrubFreeVersionString(appVersion2), m_scrubFreeTargetSystemSchemaVersion);
				}
				ULS.SendTraceTag(6681625u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgrader.Upgrade: Completed upgrading the database system schema from {0} to {1}.", StringUtilities.ToScrubFreeVersionString(appVersion), m_scrubFreeTargetSystemSchemaVersion);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "AppSystemSchema before upgrade: {0}, Current AppSystemSchema: {1}; Target AppSystemSchema: {2}; ServerSystemSchemaVersion: {3}; MinimumRequiredSchemaVersion: {4};", StringUtilities.ToScrubFreeVersionString(appVersion), StringUtilities.ToScrubFreeVersionString(appVersion2), m_scrubFreeTargetSystemSchemaVersion, StringUtilities.ToScrubFreeVersionString(ServerVersion.ServerSystemSchemaVersion), StringUtilities.ToScrubFreeVersionString(SystemSchemaUpgradeActions2.MinRequiredSchemaVersion));
				sPReliabilityMonitor.UnexpectedFailure(string.Format(CultureInfo.InvariantCulture, "SystemSchemaUpgrader.Upgrade: Upgrade failed. Upgrade Info: {0} Error: {1}.", new object[2] { text, ex.Message }));
				ULS.SendTraceTag(6681626u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "SystemSchemaUpgrader.Upgrade: Upgrade failed. Upgrade Info: {0} Error: {1}.", text, ex.Message);
				if (appVersion2 < SystemSchemaUpgradeActions2.MinRequiredSchemaVersion)
				{
					ULSEvent.eventAccSrvApplicationUpgradeFailed.Send(text, ULS.CorrelationGetVisibleID().ToString(), ex.Message);
					throw;
				}
			}
			sPReliabilityMonitor.Success();
		}
		return true;
	}

	public static bool ShouldUpgradeNow(ref Version appVersion, Version targetVersion, Version minRequiredVersion, SecureSqlConnection secureSqlConnection, IApplicationProperties appProperties)
	{
		string text = StringUtilities.ToScrubFreeVersionString(appVersion);
		string text2 = StringUtilities.ToScrubFreeVersionString(targetVersion);
		string text3 = StringUtilities.ToScrubFreeVersionString(minRequiredVersion);
		ULS.SendTraceTag(6681627u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ShouldUpgradeNow: Checking to determine if we should upgrade app from version {0} to version {1}.", text, text2);
		string text4 = appProperties.Select(ApplicationProperty.SystemSchemaVersion, secureSqlConnection);
		if (!Version.TryParse(text4, out var result))
		{
			ULS.SendTraceTag(6681628u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ShouldUpgradeNow: Could not read or parse System Schema version {0}.", text4);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		if (result != appVersion)
		{
			string text5 = StringUtilities.ToScrubFreeVersionString(result);
			ULS.SendTraceTag(6681629u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ShouldUpgradeNow: System schema got upgraded while waiting for a design lock. Old version: {0}, new version: {1}.", text, text5);
			appVersion = result;
			text = text5;
			if (appVersion == targetVersion)
			{
				return false;
			}
		}
		text4 = appProperties.Select(ApplicationProperty.CountOfFailedSchemaUpgrades, secureSqlConnection);
		int num = ((text4 != null) ? (num = int.Parse(text4, CultureInfo.InvariantCulture)) : (num = 0));
		bool flag;
		if (appVersion < minRequiredVersion || num == 0)
		{
			ULS.SendTraceTag(6681630u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ShouldUpgradeNow: Upgrade needed. AppVersion: {0}; MinimumRequiredSchemaVersion: {1}; countOfFailedSchemaUpgrades: {2};", text, text3, num);
			flag = true;
		}
		else
		{
			text4 = appProperties.Select(ApplicationProperty.LastSchemaUpgradeTimeStamp, secureSqlConnection);
			DateTime result2;
			if (text4 == null)
			{
				ULS.SendTraceTag(6681631u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ShouldUpgradeNow: Missing LastSchemaUpgradeTimeStamp property. CountOfFailedSchemaUpgrades: {0}", num);
				flag = true;
			}
			else if (!DateTime.TryParse(text4, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result2))
			{
				ULS.SendTraceTag(7422663u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ShouldUpgradeNow: Could not parse Last Schema Upgrade Time {0}.", text4);
				flag = true;
			}
			else
			{
				flag = DateTime.Now.ToLocalTime() > result2.AddMinutes(2.0 * (double)num);
				ULS.SendTraceTag(6681632u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ShouldUpgradeNow: Upgrade needed: {0}; AppVersion: {1}; CountOfFailedSchemaUpgrades: {2}; LastSchemaUpgradeTime: {3};", flag, text, num, result2);
			}
		}
		if (flag)
		{
			appProperties.Update(ApplicationProperty.LastSchemaUpgradeTimeStamp, DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture), secureSqlConnection);
			appProperties.Update(ApplicationProperty.CountOfFailedSchemaUpgrades, (num + 1).ToString(CultureInfo.InvariantCulture), secureSqlConnection);
			ULS.SendTraceTag(6681633u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ShouldUpgradeNow: Will try to upgrade from version {0} to version {1}.", text, text2);
		}
		return flag;
	}
}
