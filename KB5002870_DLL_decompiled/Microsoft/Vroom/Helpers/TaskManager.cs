using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Vroom.Helpers;

internal class TaskManager
{
	internal Guid SiteId { get; private set; }

	internal Guid TenantId { get; private set; }

	private SPOperationId ParentOperationId { get; set; }

	internal TaskManager(SPOperationId parentOperationId, Guid siteId, Guid tenantId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SiteId = siteId;
		TenantId = tenantId;
		ParentOperationId = parentOperationId;
	}

	internal static string GetTaskErrorStatus(string taskName, Task tempTask)
	{
		if (tempTask == null)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(taskName))
		{
			taskName = string.Empty;
		}
		string text = null;
		if (tempTask.IsCanceled)
		{
			text = "Canceled";
		}
		else if (tempTask.IsFaulted)
		{
			text = "Faulted";
		}
		if (text != null)
		{
			return taskName + "_" + text;
		}
		return string.Empty;
	}

	internal TaskManagerOperationStatus PerformOperation(Func<TaskManagerErrorData, bool> operation, bool reThrowOperationException, SPOperationId parentOperationId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ObjectExtensions.ThrowIfArgumentNull((object)operation, "operation");
		OutgoingRequestQosEvent monitor = CreateQosEvent(parentOperationId);
		TaskManagerErrorData taskManagerErrorData = new TaskManagerErrorData();
		Exception ex = null;
		TaskManagerOperationStatus taskManagerOperationStatus;
		try
		{
			taskManagerOperationStatus = ((!operation(taskManagerErrorData)) ? TaskManagerOperationStatus.Failed : TaskManagerOperationStatus.Succeeded);
		}
		catch (Exception ex2)
		{
			taskManagerOperationStatus = TaskManagerOperationStatus.Faulted;
			ex = ex2;
		}
		LogQosEvent(taskManagerOperationStatus, ex, monitor, taskManagerErrorData);
		if (taskManagerOperationStatus == TaskManagerOperationStatus.Faulted && reThrowOperationException)
		{
			Exception ex3 = ItemToItemHelper.TranslateExceptionToVroomException(ex, (ErrorType)1);
			throw ex3;
		}
		return taskManagerOperationStatus;
	}

	internal async Task<TaskManagerOperationStatus> PerformTaskWithTimeOut(Func<TaskManagerErrorData, CancellationToken, Task<bool>> operation, TimeSpan timeOutTimeSpan, bool reThrowOperationException, SPOperationId parentOperationId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ObjectExtensions.ThrowIfArgumentNull((object)operation, "operation");
		OutgoingRequestQosEvent monitor = CreateQosEvent(parentOperationId);
		TaskManagerErrorData errorData = new TaskManagerErrorData();
		CancellationTokenSource cts = new CancellationTokenSource(timeOutTimeSpan);
		Task<bool> operationTask = operation(errorData, cts.Token);
		ObjectExtensions.ThrowIfArgumentNull((object)operationTask, "Task returned by operation is null");
		Task[] taskArray = new Task[2]
		{
			operationTask,
			Task.Delay(timeOutTimeSpan)
		};
		TaskManagerOperationStatus operationStatus = ((await Task.WhenAny(taskArray) != operationTask) ? TaskManagerOperationStatus.TimedOut : (operationTask.Status switch
		{
			TaskStatus.RanToCompletion => (!operationTask.Result) ? TaskManagerOperationStatus.Failed : TaskManagerOperationStatus.Succeeded, 
			TaskStatus.Faulted => TaskManagerOperationStatus.Faulted, 
			TaskStatus.Canceled => TaskManagerOperationStatus.Canceled, 
			_ => TaskManagerOperationStatus.DefaultOperationStatus, 
		}));
		LogQosEvent(operationStatus, operationTask.Exception, monitor, errorData);
		if (reThrowOperationException)
		{
			await PropogateException(operationTask, operationStatus);
		}
		return operationStatus;
	}

	private static async Task PropogateException(Task<bool> operationTask, TaskManagerOperationStatus operationStatus)
	{
		if (operationStatus == TaskManagerOperationStatus.Faulted)
		{
			try
			{
				await operationTask;
			}
			catch (Exception e)
			{
				Exception ex = ItemToItemHelper.TranslateExceptionToVroomException(e, (ErrorType)1);
				throw ex;
			}
		}
	}

	private OutgoingRequestQosEvent CreateQosEvent(SPOperationId targetOperationId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		OutgoingRequestQosEvent result = null;
		try
		{
			result = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)targetOperationId), NullableEnum.op_Implicit((Enum)(object)(SPScenarioId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)(object)ParentOperationId), NullableEnum.op_Implicit((Enum)null), true, (string)null, SiteId, ULS.CorrelationGetVisibleID());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36573339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CreateQosEvent : Exception = {0}", new object[1] { ex });
		}
		return result;
	}

	private static void LogQosEvent(TaskManagerOperationStatus operationStatus, Exception operationException, OutgoingRequestQosEvent monitor, TaskManagerErrorData errorData)
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (monitor == null)
		{
			ULS.SendTraceTag(36573340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: monitor is null, skipping Geneva logging");
			return;
		}
		try
		{
			if (operationStatus == TaskManagerOperationStatus.Succeeded)
			{
				((QosEventBase)monitor).SetResult((QosErrorType)0, "Success", 0, errorData.GetErrorInfo());
			}
			else
			{
				string text = ((!string.IsNullOrEmpty(errorData.ErrorCode)) ? string.Concat(operationStatus, "_", errorData.ErrorCode) : operationStatus.ToString());
				if (operationStatus == TaskManagerOperationStatus.Failed)
				{
					ULSTraceLevel val = (ULSTraceLevel)10;
					if (errorData.IsExpectedError)
					{
						val = (ULSTraceLevel)100;
						((QosEventBase)monitor).SetResult((QosErrorType)1, text, 0, errorData.GetErrorInfo());
					}
					else
					{
						((QosEventBase)monitor).SetResult((QosErrorType)2, text, 0, errorData.GetErrorInfo());
					}
					ULS.SendTraceTag(36573341u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, val, "Operation = {0} : ErrorInfo = {1}", new object[2]
					{
						monitor.ParentOperationName,
						errorData.GetErrorInfo()
					});
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (operationException != null && operationStatus == TaskManagerOperationStatus.Faulted)
					{
						if (operationException is AggregateException ex)
						{
							foreach (Exception innerException in ex.Flatten().InnerExceptions)
							{
								stringBuilder.Append(innerException);
								ULS.SendTraceTag(36573342u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Operation = {0} : Inner Exception = {1}", new object[2] { monitor.ParentOperationName, innerException });
							}
						}
						else
						{
							stringBuilder.Append(operationException);
							ULS.SendTraceTag(36709584u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Operation = {0} : Exception = {1}", new object[2] { monitor.ParentOperationName, operationException });
						}
					}
					((QosEventBase)monitor).SetResult((QosErrorType)2, text, 0, stringBuilder.ToString());
				}
			}
			SPLogger.LogEvent((object)monitor, (SPLogLevel)4, "LogQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\Vroom\\src\\Helpers\\ItemToItem\\TaskManager.cs", 377);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36573343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Operation = {0} : Exception = {1}", new object[2] { monitor.TargetOperationName, ex2 });
		}
	}
}
