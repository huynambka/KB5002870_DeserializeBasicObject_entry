using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ApplicationDatabaseUpgrader
{
	[Flags]
	private enum WhatToUpgrade
	{
		Nothing = 0,
		SystemSchema = 1,
		ProtocolAuto = 2,
		ProtocolLatest = 4
	}

	private enum UpgradeStatus
	{
		Current,
		MustUpgrade,
		MayUpgrade
	}

	private Version m_targetSystemSchemaVersion;

	private Version m_targetProtocolVersion;

	private string m_scrubFreeTargetSystemSchemaVersion;

	private string m_scrubFreeTargetProtocolVersion;

	internal ApplicationDatabaseUpgrader()
	{
		m_targetSystemSchemaVersion = ServerUpgradeVersionManager.TargetSystemSchemaVersion;
		m_targetProtocolVersion = ServerUpgradeVersionManager.TargetProtocolVersion;
		m_scrubFreeTargetSystemSchemaVersion = StringUtilities.ToScrubFreeVersionString(m_targetSystemSchemaVersion);
		m_scrubFreeTargetProtocolVersion = StringUtilities.ToScrubFreeVersionString(m_targetProtocolVersion);
	}

	public bool UpgradeIfNecessary(IDatabaseConfiguration databaseConfiguration, Version systemSchemaVersion, Version protocolVersion)
	{
		WhatToUpgrade whatToUpgrade = WhatToUpgrade.Nothing;
		if (GetSystemSchemaUpgradeStatus(systemSchemaVersion) == UpgradeStatus.MustUpgrade)
		{
			whatToUpgrade |= WhatToUpgrade.SystemSchema;
		}
		if (GetProtocolUpgradeStatus(protocolVersion) == UpgradeStatus.MustUpgrade)
		{
			whatToUpgrade |= WhatToUpgrade.ProtocolAuto;
		}
		if (whatToUpgrade != WhatToUpgrade.Nothing)
		{
			Upgrade(whatToUpgrade, databaseConfiguration, systemSchemaVersion, protocolVersion);
			return true;
		}
		return false;
	}

	private void Upgrade(WhatToUpgrade whatNeedsUpgrade, IDatabaseConfiguration databaseConfiguration, Version applicationSystemSchemaVersion, Version applicationProtocolVersion)
	{
		try
		{
			using (new MonitoredScope("ApplicationDatabaseUpgrader.Upgrade", MonitoredScope.MediumOperation))
			{
				ULS.SendTraceTag(787553u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Upgrading the database[system schema={0}; protocol={1}] to target versions[system schema={2}; protocol={3}].", StringUtilities.ToScrubFreeVersionString(applicationSystemSchemaVersion), StringUtilities.ToScrubFreeVersionString(applicationProtocolVersion), m_scrubFreeTargetSystemSchemaVersion, m_scrubFreeTargetProtocolVersion);
				SystemSchemaUpgradeActions.DeferredActions deferredActions = new SystemSchemaUpgradeActions.DeferredActions(m_targetSystemSchemaVersion);
				using (new DesignLock(databaseConfiguration))
				{
					ExecuteUpgradeTransaction(whatNeedsUpgrade, databaseConfiguration, applicationSystemSchemaVersion, applicationProtocolVersion, deferredActions);
				}
				ULS.SendTraceTag(787584u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Successfully upgraded the database's system schema to version {0}.", m_scrubFreeTargetSystemSchemaVersion);
			}
		}
		catch (Exception ex)
		{
			string @string = string.Format(CultureInfo.InvariantCulture, "Application: [SystemSchema={0}; Protocol={1}]. Target:[SystemSchema={2}; Protocol={3}]. Server:[SystemSchema={4}; Protocol={5}]", applicationSystemSchemaVersion, applicationProtocolVersion, m_scrubFreeTargetSystemSchemaVersion, m_scrubFreeTargetProtocolVersion, ServerVersion.ServerSystemSchemaVersion, ServerVersion.ServerProtocolVersion);
			ULSEvent.eventAccSrvApplicationUpgradeFailed.Send(@string, ULS.CorrelationGetVisibleID().ToString(), ex.Message);
			throw;
		}
	}

	private void ExecuteUpgradeTransaction(WhatToUpgrade whatNeedsUpgrade, IDatabaseConfiguration databaseConfiguration, Version applicationSystemSchemaVersion, Version applicationProtocolVersion, SystemSchemaUpgradeActions.DeferredActions deferredActions)
	{
		using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseUpgrade(databaseConfiguration);
		using (SqlTransaction sqlTransaction = elevatedSqlConnectionScope.Connection.BeginTransaction("ApplicationUpgrade"))
		{
			if ((whatNeedsUpgrade & WhatToUpgrade.SystemSchema) == WhatToUpgrade.SystemSchema)
			{
				UpgradeSystemSchema(databaseConfiguration, applicationSystemSchemaVersion, deferredActions, elevatedSqlConnectionScope, sqlTransaction);
			}
			if ((whatNeedsUpgrade & (WhatToUpgrade.ProtocolAuto | WhatToUpgrade.ProtocolLatest)) != WhatToUpgrade.Nothing)
			{
				UpgradeProtocol(whatNeedsUpgrade, applicationProtocolVersion, elevatedSqlConnectionScope, sqlTransaction);
			}
			sqlTransaction.Commit();
		}
		using SecureSqlCommand command = elevatedSqlConnectionScope.Connection.CreateCommand();
		deferredActions.PerformDeferredActions(SystemSchemaUpgradeActions.DeferUntil.AfterTransaction, command, databaseConfiguration);
	}

	private void UpgradeSystemSchema(IDatabaseConfiguration databaseConfiguration, Version applicationSystemSchemaVersion, SystemSchemaUpgradeActions.DeferredActions deferredActions, ElevatedSqlConnectionScope scope, SqlTransaction transaction)
	{
		SystemSchemaUpgradeActions.SystemSchemaUpgradeAction[] list = SystemSchemaUpgradeActions.List;
		foreach (SystemSchemaUpgradeActions.SystemSchemaUpgradeAction systemSchemaUpgradeAction in list)
		{
			if (systemSchemaUpgradeAction.Version > m_targetSystemSchemaVersion)
			{
				break;
			}
			string text = StringUtilities.ToScrubFreeVersionString(systemSchemaUpgradeAction.Version);
			if (systemSchemaUpgradeAction.Version > applicationSystemSchemaVersion)
			{
				ULS.SendTraceTag(787554u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Performing upgrade action to upgrade to version {0}.", text);
				using (SecureSqlCommand secureSqlCommand = scope.Connection.CreateCommand())
				{
					secureSqlCommand.Transaction = transaction;
					systemSchemaUpgradeAction.Action(secureSqlCommand, deferredActions);
				}
				ULS.SendTraceTag(787555u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Finished performing upgrade action to version {0}.", text);
			}
		}
		using (SecureSqlCommand secureSqlCommand2 = scope.Connection.CreateCommand())
		{
			secureSqlCommand2.Transaction = transaction;
			deferredActions.CreateEntities(secureSqlCommand2);
			deferredActions.PerformDeferredActions(SystemSchemaUpgradeActions.DeferUntil.AfterObjectCreation, secureSqlCommand2, databaseConfiguration);
		}
		ULS.SendTraceTag(787590u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Stamping the database with system schema version {0}.", m_scrubFreeTargetSystemSchemaVersion);
		ContextScope.Current.Application.Properties.UpdateIf(ApplicationProperty.SystemSchemaVersion, applicationSystemSchemaVersion.ToString(), ServerUpgradeVersionManager.TargetSystemSchemaVersion.ToString(), scope.Connection, transaction);
	}

	private void UpgradeProtocol(WhatToUpgrade whatNeedsUpgrade, Version applicationProtocolVersion, ElevatedSqlConnectionScope scope, SqlTransaction transaction)
	{
		Version version = applicationProtocolVersion;
		ProtocolUpgradeAction[] list = ProtocolUpgradeActions.List;
		foreach (ProtocolUpgradeAction protocolUpgradeAction in list)
		{
			if (protocolUpgradeAction.Version > m_targetProtocolVersion)
			{
				break;
			}
			string text = StringUtilities.ToScrubFreeVersionString(protocolUpgradeAction.Version);
			if (protocolUpgradeAction.Version > applicationProtocolVersion)
			{
				ULS.SendTraceTag(1085888u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Performing upgrade action to upgrade to version {0}.", text);
				using (SecureSqlCommand secureSqlCommand = scope.Connection.CreateCommand())
				{
					secureSqlCommand.Transaction = transaction;
					protocolUpgradeAction.Action(secureSqlCommand);
					version = protocolUpgradeAction.Version;
				}
				ULS.SendTraceTag(1085889u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Finished performing upgrade action to version {0}.", text);
			}
			if ((whatNeedsUpgrade & WhatToUpgrade.ProtocolAuto) == WhatToUpgrade.ProtocolAuto && protocolUpgradeAction.Version >= applicationProtocolVersion && protocolUpgradeAction.IsParkingVersion)
			{
				break;
			}
		}
		ULS.SendTraceTag(1085890u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Updating the protocol version stamp on the database to {0}.", m_scrubFreeTargetProtocolVersion);
		ContextScope.Current.Application.Properties.UpdateIf(ApplicationProperty.ProtocolVersion, applicationProtocolVersion.ToString(), version.ToString(), scope.Connection, transaction);
	}

	private UpgradeStatus GetSystemSchemaUpgradeStatus(Version systemSchemaVersion)
	{
		string text = StringUtilities.ToScrubFreeVersionString(systemSchemaVersion);
		if (systemSchemaVersion == m_targetSystemSchemaVersion)
		{
			ULS.SendTraceTag(787551u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application system schema is current. Version: {0}.", text);
			return UpgradeStatus.Current;
		}
		if (systemSchemaVersion > m_targetSystemSchemaVersion && systemSchemaVersion <= ServerVersion.ServerSystemSchemaVersion)
		{
			ULS.SendTraceTag(4257437u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "The application's system schema version is newer than the current target version. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			return UpgradeStatus.Current;
		}
		if (systemSchemaVersion < SystemSchemaUpgradeActions.List.First().Version)
		{
			ULS.SendTraceTag(787552u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "The application's system schema version is older than what the current version of Access Services understands. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		if (systemSchemaVersion > ServerVersion.ServerSystemSchemaVersion)
		{
			ULS.SendTraceTag(4257438u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "The application's system schema version is newer than what the current version of Access Services understands. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		ULS.SendTraceTag(1085891u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's system schema must be upgraded. Version: {0}.", text);
		return UpgradeStatus.MustUpgrade;
	}

	private UpgradeStatus GetProtocolUpgradeStatus(Version protocolVersion)
	{
		string text = StringUtilities.ToScrubFreeVersionString(protocolVersion);
		if (protocolVersion == m_targetProtocolVersion)
		{
			ULS.SendTraceTag(1085892u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's protocol version is current. Version: {0}.", text);
			return UpgradeStatus.Current;
		}
		if (protocolVersion > m_targetProtocolVersion && protocolVersion <= ServerVersion.ServerProtocolVersion)
		{
			ULS.SendTraceTag(4257439u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "The application's protocol version is newer than the current target version. AppVersion: {0}. TargetVersion {1}.", text, m_scrubFreeTargetSystemSchemaVersion);
			return UpgradeStatus.Current;
		}
		if (protocolVersion < ProtocolUpgradeActions.List.First().Version)
		{
			ULS.SendTraceTag(1085893u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "The application's protocol version is not one that Access Services understands. AppProtocolVersion: {0}. TargetProtocolVersion: {1}.", text, m_scrubFreeTargetProtocolVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		if (protocolVersion > ServerVersion.ServerProtocolVersion)
		{
			ULS.SendTraceTag(4257440u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "The application's protocol version is not one that Access Services understands. AppProtocolVersion: {0}. TargetProtocolVersion: {1}.", text, m_scrubFreeTargetProtocolVersion);
			throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
		}
		ProtocolUpgradeAction protocolUpgradeAction = ProtocolUpgradeActions.List.FirstOrDefault((ProtocolUpgradeAction upgradeAction) => protocolVersion == upgradeAction.Version);
		if (protocolUpgradeAction != null && protocolUpgradeAction.IsParkingVersion)
		{
			ULS.SendTraceTag(1085894u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's protocol may be upgraded, but it is not required. Version: {0}.", text);
			return UpgradeStatus.MayUpgrade;
		}
		ULS.SendTraceTag(1085895u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's protocol must be upgraded. Version: {0}.", text);
		return UpgradeStatus.MustUpgrade;
	}

	[Conditional("DEBUG")]
	private static void CheckBestVersionsHaveUpgraders()
	{
		if (SystemSchemaUpgradeActions.List.Last().Version != ServerVersion.ServerSystemSchemaVersion || ProtocolUpgradeActions.List.Last().Version != ServerVersion.ServerProtocolVersion)
		{
			ULS.SendExceptionExTag(1667649u, ULSCat.msoulscat_ACCSRV_Database, new VersioningException(), null, "Latest version number out of sync with upgrader list. Please ensure that the version numbers in the following files match: %accsrv%\\core\\database\\SystemSchemaUpgradeActions.cs with %accsrv%\\core\\dll\\Constants.h, and %accsrv%\\core\\database\\ProtocolUpgradeActions.cs with %otools%\\inc\\axl\\ProtocolVersion.h.");
		}
	}

	public static void ExecuteProtocolUpgradeActions(Version beginProtocolVersion, Version endProtocolVersion, IDatabaseConfiguration databaseConfiguration)
	{
		try
		{
			ULS.SendTraceTag(2451616u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabaseUpgrader.ExecuteProtocolUpgradeActions: Executing the protocol upgrade actions from version {0} to version {1}.", beginProtocolVersion, endProtocolVersion);
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseUpgrade(databaseConfiguration);
			using (SqlTransaction sqlTransaction = elevatedSqlConnectionScope.Connection.BeginTransaction("ApplicationUpgrade"))
			{
				ProtocolUpgradeAction[] list = ProtocolUpgradeActions.List;
				foreach (ProtocolUpgradeAction protocolUpgradeAction in list)
				{
					if (protocolUpgradeAction.Version > beginProtocolVersion && protocolUpgradeAction.Version <= endProtocolVersion)
					{
						ULS.SendTraceTag(2451617u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabaseUpgrader.ExecuteProtocolUpgradeActions: Executing upgrade action for version {0}.", protocolUpgradeAction.Version);
						using (SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand())
						{
							secureSqlCommand.Transaction = sqlTransaction;
							protocolUpgradeAction.Action(secureSqlCommand);
						}
						ULS.SendTraceTag(2451618u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabaseUpgrader.ExecuteProtocolUpgradeActions: Finished executing upgrade action for version {0}.", protocolUpgradeAction.Version);
					}
				}
				sqlTransaction.Commit();
			}
			ULS.SendTraceTag(2451619u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabaseUpgrader.ExecuteProtocolUpgradeActions: Successfully executed the protocol version actions from {0} to {1}.", beginProtocolVersion, endProtocolVersion);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2451648u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Database was not successfully upgraded. Message = '{0}'.", ex.Message);
			throw;
		}
	}

	public static void Fail()
	{
		ULS.SendTraceTag(787591u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "The application's system schema version is too old for us to know how to upgrade it.");
		throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
	}
}
