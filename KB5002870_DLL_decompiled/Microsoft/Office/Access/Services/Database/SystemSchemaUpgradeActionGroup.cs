using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SystemSchemaUpgradeActionGroup
{
	private List<SystemSchemaUpgradeAction> m_upgradeActions;

	private readonly SystemSchemaUpgradeAction.UpgradeActionType m_groupType;

	internal static List<SystemSchemaUpgradeActionGroup> CreateActionGroups(IEnumerable<SystemSchemaUpgradeAction> actions, Version currentAppVersion, Version targetAppVersion, Version minRequiredVersion)
	{
		string text = StringUtilities.ToScrubFreeVersionString(currentAppVersion);
		string text2 = StringUtilities.ToScrubFreeVersionString(targetAppVersion);
		string text3 = StringUtilities.ToScrubFreeVersionString(minRequiredVersion);
		ULS.SendTraceTag(6681570u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CreateActionGroups: Grouping upgrade actions. Current version = {0}, target version = {1}, min required version = {2}.", text, text2, text3);
		List<SystemSchemaUpgradeActionGroup> list = new List<SystemSchemaUpgradeActionGroup>();
		SystemSchemaUpgradeActionGroup systemSchemaUpgradeActionGroup = null;
		foreach (SystemSchemaUpgradeAction action in actions)
		{
			if (action.Version > targetAppVersion)
			{
				break;
			}
			if (!(action.Version <= currentAppVersion))
			{
				if (systemSchemaUpgradeActionGroup != null && action.ActionType == SystemSchemaUpgradeAction.UpgradeActionType.Light)
				{
					systemSchemaUpgradeActionGroup.AddUpgradeAction(action);
				}
				else
				{
					systemSchemaUpgradeActionGroup = new SystemSchemaUpgradeActionGroup(action);
					list.Add(systemSchemaUpgradeActionGroup);
				}
				if (action.ActionType != SystemSchemaUpgradeAction.UpgradeActionType.Light || action.Version == minRequiredVersion)
				{
					systemSchemaUpgradeActionGroup = null;
				}
			}
		}
		ULS.SendTraceTag(6681571u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CreateActionGroups: Finished grouping upgrade actions. Current version = {0}, target version = {1}, min required version = {2}.", text, text2, text3);
		return list;
	}

	internal SystemSchemaUpgradeActionGroup(SystemSchemaUpgradeAction action)
	{
		ULS.SendTraceTag(6681600u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup: Creating a new group for upgrade action with version {0}.", action.ScrubFreeVersion);
		m_upgradeActions = new List<SystemSchemaUpgradeAction>();
		m_upgradeActions.Add(action);
		m_groupType = action.ActionType;
	}

	internal void AddUpgradeAction(SystemSchemaUpgradeAction action)
	{
		ULS.SendTraceTag(6923297u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "AddUpgradeAction: Adding upgrade action for version {0}.", action.ScrubFreeVersion);
		m_upgradeActions.Add(action);
	}

	internal Version Execute(Version previousVersion, IDatabaseConfiguration dbConfig, ElevatedSqlConnectionScope scope)
	{
		if (m_groupType == SystemSchemaUpgradeAction.UpgradeActionType.Free)
		{
			return ExecuteFreeGroup(previousVersion, dbConfig, scope);
		}
		return ExecuteLightOrHeavyGroup(previousVersion, dbConfig, scope);
	}

	internal Version ExecuteLightOrHeavyGroup(Version previousVersion, IDatabaseConfiguration dbConfig, ElevatedSqlConnectionScope scope)
	{
		Version version = m_upgradeActions.Last().Version;
		string scrubFreeVersion = m_upgradeActions.Last().ScrubFreeVersion;
		SystemSchemaUpgradeEntities systemSchemaUpgradeEntities = new SystemSchemaUpgradeEntities();
		SystemSchemaUpgradeActions2.DeferredActions deferredActions = new SystemSchemaUpgradeActions2.DeferredActions();
		SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("ApplicationUpgradeV2");
		using (SecureSqlCommand secureSqlCommand = scope.Connection.CreateCommand())
		{
			secureSqlCommand.Transaction = sqlTransaction;
			foreach (SystemSchemaUpgradeAction upgradeAction in m_upgradeActions)
			{
				using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "ExecuteSSUpgradeAction");
				ULS.SendTraceTag(6681604u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.Execute: Performing upgrade action for version {0}.", upgradeAction.ScrubFreeVersion);
				monitoredScopeToLogResponseData.AppendNote("ExecuteSSUpgradeAction", "Version = " + upgradeAction.ScrubFreeVersion);
				try
				{
					upgradeAction.Action(secureSqlCommand, systemSchemaUpgradeEntities, deferredActions, dbConfig);
				}
				catch (Exception errorDetails)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
					throw;
				}
				ULS.SendTraceTag(6681605u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.Execute: Finished upgrade action for version {0}.", upgradeAction.ScrubFreeVersion);
			}
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData2 = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "SSEntitiesAndDeferredActions");
			monitoredScopeToLogResponseData2.AppendNote("SSEntitiesAndDeferredActions", "Version = " + scrubFreeVersion);
			try
			{
				systemSchemaUpgradeEntities.CreateEntities(secureSqlCommand, version);
				deferredActions.PerformDeferredActions(secureSqlCommand, dbConfig);
			}
			catch (Exception errorDetails2)
			{
				monitoredScopeToLogResponseData2.SetErrorDetails(errorDetails2);
				throw;
			}
			ULS.SendTraceTag(6923329u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteLightOrHeavyGroup: Finished creating entities and running deferred actions.");
		}
		CompleteGroupUpgrade(previousVersion, version, scope, sqlTransaction);
		sqlTransaction.Commit();
		ULS.SendTraceTag(6681606u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteLightOrHeavyGroup: Committed upgrade transaction.");
		return version;
	}

	internal Version ExecuteFreeGroup(Version previousVersion, IDatabaseConfiguration dbConfig, ElevatedSqlConnectionScope scope)
	{
		SystemSchemaUpgradeAction systemSchemaUpgradeAction = m_upgradeActions.First();
		Version version = systemSchemaUpgradeAction.Version;
		string scrubFreeVersion = systemSchemaUpgradeAction.ScrubFreeVersion;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "ExecuteSSFreeUpgradeAction"))
		{
			ULS.SendTraceTag(6923330u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteFreeGroup: Performing upgrade action for version {0}.", scrubFreeVersion);
			monitoredScopeToLogResponseData.AppendNote("ExecuteSSFreeUpgradeAction", "Version = " + scrubFreeVersion);
			if (!DataHost.ServerIsSQLAzure(scope.Connection) || DataHost.IsSterlingServer(dbConfig.PrimaryServerName))
			{
				ULS.SendTraceTag(7128979u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteFreeGroup: Starting free upgrade action for OnPrem/Sterling Server for version {0}.", scrubFreeVersion);
				monitoredScopeToLogResponseData.AppendNote("ExecuteSSFreeUpgradeAction", "OnPrem/Sterling Server");
				using (SecureSqlCommand arg = scope.Connection.CreateCommand())
				{
					try
					{
						systemSchemaUpgradeAction.Action(arg, null, null, dbConfig);
					}
					catch (Exception errorDetails)
					{
						monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
						throw;
					}
				}
				ULS.SendTraceTag(7128980u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteFreeGroup: Finished free upgrade action for OnPrem/Sterling Server for version {0}.", scrubFreeVersion);
			}
			else
			{
				scope.Connection.Close();
				try
				{
					using SecureSqlConnection secureSqlConnection = DataHost.OpenConnectionForDatabaseManagement(dbConfig).Connection;
					using SecureSqlCommand arg2 = secureSqlConnection.CreateCommand();
					systemSchemaUpgradeAction.Action(arg2, null, null, dbConfig);
					ULS.SendTraceTag(6923331u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteFreeGroup: Completed free action.");
				}
				catch (Exception errorDetails2)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(errorDetails2);
					throw;
				}
				finally
				{
					scope.ClearConnectionPool();
					scope.ResetConnection();
				}
				ULS.SendTraceTag(7389783u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActionGroup.ExecuteFreeGroup: Finished free upgrade action for version {0}.", scrubFreeVersion);
			}
		}
		CompleteGroupUpgrade(previousVersion, version, scope, null);
		return version;
	}

	private static void CompleteGroupUpgrade(Version previousVersion, Version newVersion, ElevatedSqlConnectionScope scope, SqlTransaction transaction)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "CompleteGroupUpgrade");
		string text = StringUtilities.ToScrubFreeVersionString(previousVersion);
		string text2 = StringUtilities.ToScrubFreeVersionString(newVersion);
		ULS.SendTraceTag(6681607u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CompleteGroupUpgrade: Completing upgrade from schema version {0} to schema version {1}.", text, text2);
		monitoredScopeToLogResponseData.AppendNote("CompleteGroupUpgrade", "Previous Version = " + text + ", New Version = " + text2);
		ULS.SendTraceTag(6681609u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CompleteGroupUpgrade: Stamping the database with system schema version {0}. Previous version {1}", text2, text);
		ContextScope.Current.Application.Properties.UpdateIf(ApplicationProperty.SystemSchemaVersion, previousVersion.ToString(), newVersion.ToString(), scope.Connection, transaction);
		ContextScope.Current.Application.Properties.Update(ApplicationProperty.CountOfFailedSchemaUpgrades, "0", scope.Connection, transaction);
		ULS.SendTraceTag(6681610u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CompleteGroupUpgrade: Upgrade from schema version {0} to schema version {1} completed.", text, text2);
	}
}
