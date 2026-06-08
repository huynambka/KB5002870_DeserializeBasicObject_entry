using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net.Mail;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal class ActionEventManager
{
	internal enum ActionEventType
	{
		SendEmail
	}

	internal enum ActionEventArgumentDataType
	{
		EmailAddresses,
		String
	}

	internal enum ActionEventStatus
	{
		Pending,
		Completed
	}

	private class ActionEventContext
	{
		public Application App { get; set; }

		public CurrentUser User { get; set; }
	}

	internal const string ActionEventContextTableName = "#ActionEventContext";

	internal const string ActionEventTableName = "ActionEvents?";

	internal const string ActionEventArgumentTableName = "ActionEventArguments?";

	private const int LockValidDuration = 5;

	private const int MaxRetryCount = 3;

	internal const string ActionEventBegin = "CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);";

	internal const string ActionEventEnd = "SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;";

	public static void ProcessPendingActionEvents(Application application, CurrentUser user)
	{
		ApplicationHost.QueueUserWorkItem(InternalProcessPendingActionEvents, new ActionEventContext
		{
			App = application,
			User = user
		});
	}

	private static void InternalProcessPendingActionEvents(object state)
	{
		Application app = ((ActionEventContext)state).App;
		CurrentUser user = ((ActionEventContext)state).User;
		using (CorrelationMaker.EnterCorrelationScope(Guid.NewGuid()))
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ActionEvents, ActionEventOperationType.ProcessActionEvents);
			try
			{
				IList<DataRow> eventList = new List<DataRow>();
				IDictionary<int, IDictionary<string, string>> eventParamsDict = new Dictionary<int, IDictionary<string, string>>();
				FillPendingActionEventsAndParams(app, user, eventList, eventParamsDict);
				List<int> list = new List<int>();
				List<int> failureIdList = new List<int>();
				ExecuteActionEvents(app, eventList, eventParamsDict, list, failureIdList);
				DeleteAndUpdateActionEvents(app, user, list, failureIdList);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6136908u, ULSCat.msoulscat_ACCSRV_Data, ex, "ActionEventManager.InternalProcessPendingActionEvents: Failed in processing pending action events.");
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
		}
	}

	private static void FillPendingActionEventsAndParams(Application application, CurrentUser user, IList<DataRow> eventList, IDictionary<int, IDictionary<string, string>> eventParamsDict)
	{
		ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Write | UserPrivileges.Read);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
			sqlStringBuilder.AppendLine(SqlString.Format("SELECT [Id], [Type] FROM [Access].[{0}] WHERE [Status] = 0 AND (LockedAt IS NULL OR ABS(DATEDIFF(minute, LockedAt, SYSUTCDATETIME())) > {1}) and [RetryCount] < {2};", SqlString.Constant("ActionEvents?"), SqlString.Value(5), SqlString.Value(3)));
			sqlStringBuilder.AppendLine(SqlString.Format("SELECT aea.* FROM [Access].[{0}] aea INNER JOIN [Access].[{1}] ae on ae.Id = aea.EventId Where ae.[Status] = 0 AND (ae.LockedAt IS NULL OR ABS(DATEDIFF(minute, ae.LockedAt, SYSUTCDATETIME())) > {2}) and ae.[RetryCount] < {3};", SqlString.Constant("ActionEventArguments?"), SqlString.Constant("ActionEvents?"), SqlString.Value(5), SqlString.Value(3)));
			sqlStringBuilder.AppendLine(SqlString.Format("UPDATE [Access].[{0}] SET [LockedAt] = SYSUTCDATETIME() WHERE [Status] = 0 AND (LockedAt IS NULL OR ABS(DATEDIFF(minute, LockedAt, SYSUTCDATETIME())) > {1}) and [RetryCount] < {2};", SqlString.Constant("ActionEvents?"), SqlString.Value(5), SqlString.Value(3)));
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			SqlTransaction sqlTransaction = (secureSqlCommand.Transaction = commandScope.Connection.BeginTransaction(IsolationLevel.Serializable, "ActionEventsRetrieveAndLock"));
			secureSqlCommand.CommandText = sqlStringBuilder.ToString();
			using DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			try
			{
				secureSqlCommand.FillLogged(dataSet);
				sqlTransaction.Commit();
			}
			catch
			{
				sqlTransaction.Rollback();
				throw;
			}
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				eventList.Add(row);
			}
			foreach (DataRow row2 in dataSet.Tables[1].Rows)
			{
				int key = (int)row2["EventId"];
				if (!eventParamsDict.ContainsKey(key))
				{
					eventParamsDict[key] = new Dictionary<string, string>();
				}
				eventParamsDict[key].Add(row2["Key"].ToString(), row2["Value"].ToString());
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
	}

	private static void ExecuteActionEvents(Application application, IList<DataRow> eventList, IDictionary<int, IDictionary<string, string>> eventParamsDict, IList<int> successIdLIst, IList<int> failureIdList)
	{
		foreach (DataRow @event in eventList)
		{
			int num = (int)@event["Id"];
			int num2 = (int)@event["Type"];
			IDictionary<string, string> paramDict = eventParamsDict[num];
			bool flag = false;
			if (num2 == 0)
			{
				flag = ExecuteSendEmailAction(application, num, num2, paramDict);
			}
			else
			{
				ULS.SendTraceTag(6136909u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "ActionEventManager.ExecuteSendEmailAction: SiteId='{0}'; DatabaseName='{1}'; EventId='{2}'; EventType='{3}'. Unsupported events.", application.SiteId, application.DatabaseName, num, num2);
			}
			if (flag)
			{
				successIdLIst.Add(num);
			}
			else
			{
				failureIdList.Add(num);
			}
		}
	}

	private static bool ExecuteSendEmailAction(Application application, int eventId, int eventType, IDictionary<string, string> paramDict)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ActionEvents, ActionEventOperationType.SendEmail);
		try
		{
			ULS.SendTraceTag(6136910u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ActionEventManager.ExecuteSendEmailAction: SiteId='{0}'; DatabaseName='{1}'; EventId='{2}'; EventType='{3}'. Email is sending.", application.SiteId, application.DatabaseName, eventId, eventType);
			string text = "";
			text = paramDict["Body"];
			text = text.Replace("\r\n", "<br/>");
			string fromName = string.Empty;
			if (!string.IsNullOrEmpty(application.Title))
			{
				fromName = application.Title;
			}
			ApplicationHost.SendEmail(application.SiteId, fromName, paramDict["To"], paramDict.ContainsKey("Cc") ? paramDict["Cc"] : string.Empty, paramDict.ContainsKey("Bcc") ? paramDict["Bcc"] : string.Empty, paramDict["Subject"], text);
			return true;
		}
		catch (InvalidEmailRecipientException ex)
		{
			ULS.SendExceptionTag(6611723u, ULSCat.msoulscat_ACCSRV_Data, ex, "ActionEventManager.ExecuteSendEmailAction:  SiteId='{0}'; DatabaseName='{1}'; EventId='{2}'; EventType='{3}'. Email sending failed due to '{4}'.", application.SiteId, application.DatabaseName, eventId, eventType, ex.Message);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		catch (SmtpFailedRecipientException ex2)
		{
			ULS.SendExceptionTag(6611724u, ULSCat.msoulscat_ACCSRV_Data, ex2, "ActionEventManager.ExecuteSendEmailAction:  SiteId='{0}'; DatabaseName='{1}'; EventId='{2}'; EventType='{3}'. Email sending failed due to '{4}'.", application.SiteId, application.DatabaseName, eventId, eventType, ex2.Message);
			monitoredScopeToLogResponseData.SetErrorDetails(ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(6136911u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "ActionEventManager.ExecuteSendEmailAction:  SiteId='{0}'; DatabaseName='{1}'; EventId='{2}'; EventType='{3}'. Email sending failed due to '{4}'.", application.SiteId, application.DatabaseName, eventId, eventType, ex3.Message);
			monitoredScopeToLogResponseData.SetErrorDetails(ex3);
		}
		return false;
	}

	private static void DeleteAndUpdateActionEvents(Application application, CurrentUser user, IList<int> successIdList, IList<int> failureIdList)
	{
		if (successIdList.Count == 0 && failureIdList.Count == 0)
		{
			return;
		}
		SqlStringBuilder sbSuccessIds = new SqlStringBuilder();
		if (successIdList.Count > 0)
		{
			sbSuccessIds.Append(SqlString.Value(successIdList[0]));
			for (int i = 1; i < successIdList.Count; i++)
			{
				sbSuccessIds.Append(SqlString.Constant(","));
				sbSuccessIds.Append(SqlString.Value(successIdList[i]));
			}
		}
		SqlStringBuilder sbFailureIds = new SqlStringBuilder();
		if (failureIdList.Count > 0)
		{
			sbFailureIds.Append(SqlString.Value(failureIdList[0]));
			for (int j = 1; j < failureIdList.Count; j++)
			{
				sbFailureIds.Append(SqlString.Constant(","));
				sbFailureIds.Append(SqlString.Value(failureIdList[j]));
			}
		}
		ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Write);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
			if (sbSuccessIds.Length > 0)
			{
				sqlStringBuilder.Append(SqlString.Format("DELETE FROM [Access].[{0}] WHERE [Id] in ({1}); ", SqlString.Constant("ActionEvents?"), SqlString.ValueAsConstant(sbSuccessIds)));
			}
			if (sbFailureIds.Length > 0)
			{
				sqlStringBuilder.Append(SqlString.Format("UPDATE [Access].[{0}] SET [RetryCount] = ([RetryCount] + 1) WHERE [Id] in ({1}); ", SqlString.Constant("ActionEvents?"), SqlString.ValueAsConstant(sbFailureIds)));
			}
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			secureSqlCommand.CommandText = sqlStringBuilder.ToString();
			secureSqlCommand.ExecuteNonQueryLogged();
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
	}
}
