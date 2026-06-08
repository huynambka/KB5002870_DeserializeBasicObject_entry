using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ProtocolUpgrader
{
	private Version m_targetProtocolVersion;

	private string m_scrubFreeTargetProtocolVersion;

	internal ProtocolUpgrader()
	{
		m_targetProtocolVersion = ServerUpgradeVersionManager.TargetProtocolVersion;
		m_scrubFreeTargetProtocolVersion = StringUtilities.ToScrubFreeVersionString(m_targetProtocolVersion);
	}

	public bool NeedUpgrade(Version protocolVersion)
	{
		string text = StringUtilities.ToScrubFreeVersionString(protocolVersion);
		if (protocolVersion == m_targetProtocolVersion)
		{
			ULS.SendTraceTag(6681552u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.NeedUpgrade: The application's protocol version is current. Version: {0}.", text);
			return false;
		}
		if (protocolVersion > m_targetProtocolVersion && protocolVersion <= ServerVersion.ServerProtocolVersion)
		{
			ULS.SendTraceTag(6681553u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ProtocolUpgrader.NeedUpgrade: The application's protocol version is newer than the current target version. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetProtocolVersion);
			return false;
		}
		if (protocolVersion < ProtocolUpgradeActions.List.First().Version)
		{
			ULS.SendTraceTag(6681554u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ProtocolUpgrader.NeedUpgrade: The application's protocol version is not one that Access Services understands. AppProtocolVersion: {0}. TargetProtocolVersion: {1}.", text, m_scrubFreeTargetProtocolVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		if (protocolVersion > ServerVersion.ServerProtocolVersion)
		{
			ULS.SendTraceTag(6681555u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ProtocolUpgrader.NeedUpgrade: The application's protocol version is not one that Access Services understands. AppProtocolVersion: {0}. TargetProtocolVersion: {1}.", text, m_scrubFreeTargetProtocolVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		ProtocolUpgradeAction protocolUpgradeAction = ProtocolUpgradeActions.List.FirstOrDefault((ProtocolUpgradeAction upgradeAction) => protocolVersion == upgradeAction.Version);
		if (protocolUpgradeAction != null && protocolUpgradeAction.IsParkingVersion)
		{
			ULS.SendTraceTag(6681556u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.NeedUpgrade: The application's protocol version is a parking version. Version: {0}.", text);
			return false;
		}
		ULS.SendTraceTag(6681557u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.NeedUpgrade: The application's protocol must be upgraded. Version: {0}.", text);
		return true;
	}

	public bool Upgrade(Version applicationProtocolVersion, IDatabaseConfiguration dbConfig)
	{
		string text = StringUtilities.ToScrubFreeVersionString(applicationProtocolVersion);
		try
		{
			ULS.SendTraceTag(6681558u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.Upgrade: Upgrading the database protocol from version={0} to target versions={1}.", text, m_scrubFreeTargetProtocolVersion);
			using (new MonitoredScope("ProtocolUpgrader.Upgrade", MonitoredScope.MediumOperation))
			{
				using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseUpgrade(dbConfig);
				string text2 = ContextScope.Current.Application.Properties.Select(ApplicationProperty.ProtocolVersion, elevatedSqlConnectionScope.Connection);
				if (!Version.TryParse(text2, out var result))
				{
					ULS.SendTraceTag(6681559u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ProtocolUpgrader.Upgrade: Could not read or parse Protocol version {0}.", text2);
					throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
				}
				if (result != applicationProtocolVersion)
				{
					string text3 = StringUtilities.ToScrubFreeVersionString(result);
					ULS.SendTraceTag(6681560u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.Upgrade: Protocol got upgraded while waiting for a design lock. Old version: {0}, new version: {1}.", text, text3);
					return false;
				}
				using SqlTransaction sqlTransaction = elevatedSqlConnectionScope.Connection.BeginTransaction("ProtocolUpgrade");
				Version version = applicationProtocolVersion;
				ProtocolUpgradeAction[] list = ProtocolUpgradeActions.List;
				foreach (ProtocolUpgradeAction protocolUpgradeAction in list)
				{
					if (protocolUpgradeAction.Version > m_targetProtocolVersion)
					{
						break;
					}
					string text4 = StringUtilities.ToScrubFreeVersionString(protocolUpgradeAction.Version);
					if (protocolUpgradeAction.Version > applicationProtocolVersion)
					{
						ULS.SendTraceTag(6681561u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.Upgrade: Performing upgrade action to upgrade to version {0}.", text4);
						using (SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand())
						{
							secureSqlCommand.Transaction = sqlTransaction;
							protocolUpgradeAction.Action(secureSqlCommand);
							version = protocolUpgradeAction.Version;
						}
						ULS.SendTraceTag(6681562u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.Upgrade: Finished performing upgrade action to version {0}.", text4);
					}
					if (protocolUpgradeAction.Version >= applicationProtocolVersion && protocolUpgradeAction.IsParkingVersion)
					{
						break;
					}
				}
				ULS.SendTraceTag(6681563u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ProtocolUpgrader.Upgrade: Updating the protocol version stamp on the database to {0}.", m_scrubFreeTargetProtocolVersion);
				ContextScope.Current.Application.Properties.UpdateIf(ApplicationProperty.ProtocolVersion, applicationProtocolVersion.ToString(), version.ToString(), elevatedSqlConnectionScope.Connection, sqlTransaction);
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			string @string = string.Format(CultureInfo.InvariantCulture, "ProtocolUpgrader.Upgrade: Application Protocol Version={0}. Target Protocol Version={1}. Server Protocol Version={2}.", new object[3]
			{
				applicationProtocolVersion,
				m_scrubFreeTargetProtocolVersion,
				ServerVersion.ServerProtocolVersion
			});
			ULSEvent.eventAccSrvApplicationUpgradeFailed.Send(@string, ULS.CorrelationGetVisibleID().ToString(), ex.Message);
			throw;
		}
		return true;
	}

	public static void ExecuteProtocolUpgradeActions(Version beginProtocolVersion, Version endProtocolVersion, IDatabaseConfiguration databaseConfiguration)
	{
		try
		{
			ULS.SendTraceTag(6681564u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ExecuteProtocolUpgradeActions: Executing the protocol upgrade actions from version {0} to version {1}.", beginProtocolVersion, endProtocolVersion);
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseUpgrade(databaseConfiguration);
			using (SqlTransaction sqlTransaction = elevatedSqlConnectionScope.Connection.BeginTransaction("ExecuteProtocolUpgradeActions"))
			{
				ProtocolUpgradeAction[] list = ProtocolUpgradeActions.List;
				foreach (ProtocolUpgradeAction protocolUpgradeAction in list)
				{
					if (protocolUpgradeAction.Version > beginProtocolVersion && protocolUpgradeAction.Version <= endProtocolVersion)
					{
						ULS.SendTraceTag(6681565u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ExecuteProtocolUpgradeActions: Executing upgrade action for version {0}.", protocolUpgradeAction.Version);
						using (SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand())
						{
							secureSqlCommand.Transaction = sqlTransaction;
							protocolUpgradeAction.Action(secureSqlCommand);
						}
						ULS.SendTraceTag(6681566u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ExecuteProtocolUpgradeActions: Finished executing upgrade action for version {0}.", protocolUpgradeAction.Version);
					}
				}
				sqlTransaction.Commit();
			}
			ULS.SendTraceTag(6681567u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ExecuteProtocolUpgradeActions: Successfully executed the protocol version actions from {0} to {1}.", beginProtocolVersion, endProtocolVersion);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6681568u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ExecuteProtocolUpgradeActions: Database protocol was not successfully upgraded. Message = '{0}'.", ex.Message);
			throw;
		}
	}
}
