using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.Monitor;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public class TaskGenerator : ComplianceTask<ComplianceTaskData>
{
	private const string LoggingClientId = "TaskGenerator";

	private const int DefaultRetryCount = 20;

	private const int DefaultRetryIntervalInSeconds = 10;

	public override string TaskType => "Common.TaskGenerator";

	protected internal PolicyApplicationMonitorManager MonitorManager { get; set; }

	public TaskGenerator()
	{
		Category = DarTaskCategory.Urgent;
		base.TaskRetryTotalCount = 20;
		base.TaskRetryInterval = new TimeSpan(0, 0, 10);
	}

	public static DateTime CalculateNextScheduledTime(DateTime currenScheduledTime, RecurrenceFrequency frequency, int recurrenceInterval)
	{
		return frequency switch
		{
			RecurrenceFrequency.Day => currenScheduledTime + TimeSpan.FromDays(recurrenceInterval), 
			RecurrenceFrequency.Hour => currenScheduledTime + TimeSpan.FromHours(recurrenceInterval), 
			RecurrenceFrequency.Minute => currenScheduledTime + TimeSpan.FromMinutes(recurrenceInterval), 
			_ => DateTime.MaxValue, 
		};
	}

	public static DateTime CalculatePreviousScheduledTime(DateTime currenScheduledTime, RecurrenceFrequency frequency, int recurrenceInterval)
	{
		return frequency switch
		{
			RecurrenceFrequency.Day => currenScheduledTime - TimeSpan.FromDays(recurrenceInterval), 
			RecurrenceFrequency.Hour => currenScheduledTime - TimeSpan.FromHours(recurrenceInterval), 
			RecurrenceFrequency.Minute => currenScheduledTime - TimeSpan.FromMinutes(recurrenceInterval), 
			_ => DateTime.MinValue, 
		};
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		try
		{
			MonitorManager = new PolicyApplicationMonitorManager(MonitorTaskType.TaskGenerator, darTaskManager.ServiceProvider.PerformanceCounter, darTaskManager.ServiceProvider.AlertProvider, base.TenantId, base.Id);
			MonitorManager.MarkTaskStart();
			DarTaskAggregate darTaskAggregate = darTaskManager.ServiceProvider.DarTaskAggregateProvider.Find(base.TenantId, "Common.TaskGenerator");
			darTaskManager.ServiceProvider.ExecutionLog.LogInformation("TaskGenerator", base.TenantId, CorrelationId, "TaskGenerator: Beginning Task Generation", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator1.ToString()));
			if (darTaskAggregate == null)
			{
				darTaskManager.ServiceProvider.ExecutionLog.LogError("TaskGenerator", base.TenantId, CorrelationId, null, "TaskGenerator: Cannot find DarTaskAggregate for Task Generator. Cannot generate tasks", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator2.ToString()));
				return DarTaskExecutionResult.Failed;
			}
			IEnumerable<DarTaskAggregate> enumerable = darTaskManager.ServiceProvider.DarTaskAggregateProvider.FindAll(base.TenantId);
			IEnumerable<DarTask> lastScheduledTasks = darTaskManager.ServiceProvider.DarTaskQueue.GetLastScheduledTasks(base.TenantId);
			Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
			foreach (DarTask item in lastScheduledTasks)
			{
				dictionary.Add(item.TaskType, item.MinTaskScheduleTime);
			}
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = utcNow;
			dateTime = CalculateNextScheduledTime(utcNow, darTaskAggregate.RecurrenceFrequency, darTaskAggregate.RecurrenceInterval);
			darTaskManager.ServiceProvider.ExecutionLog.LogInformation("TaskGenerator", base.TenantId, CorrelationId, $"TaskGenerator: Generating tasks between {utcNow} and {dateTime}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator3.ToString()));
			foreach (DarTaskAggregate item2 in enumerable)
			{
				try
				{
					if (item2.RecurrenceType != RecurrenceType.Recurrent)
					{
						continue;
					}
					DateTime dateTime2 = DateTime.MinValue;
					DateTime dateTime3 = DateTime.MinValue;
					if (dictionary.ContainsKey(item2.TaskType))
					{
						dateTime2 = dictionary[item2.TaskType];
					}
					while (dateTime3 <= dateTime)
					{
						if (dateTime2 == DateTime.MinValue)
						{
							dateTime3 = utcNow;
						}
						else
						{
							dateTime3 = CalculateNextScheduledTime(dateTime2, item2.RecurrenceFrequency, item2.RecurrenceInterval);
							dateTime3 = ((dateTime3 > utcNow) ? dateTime3 : utcNow);
						}
						darTaskManager.ServiceProvider.ExecutionLog.LogInformation("TaskGenerator", base.TenantId, CorrelationId, $"TaskGenerator: Processing Task type: {item2.TaskType}. Last Scheduled time: {dateTime2} Next Scheduled time: {dateTime3}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator4.ToString()));
						if (dateTime3 <= dateTime)
						{
							darTaskManager.ServiceProvider.ExecutionLog.LogInformation("TaskGenerator", base.TenantId, CorrelationId, $"TaskGenerator: Generating task for Task type: {item2.TaskType} with Scheduled time: {dateTime3}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator5.ToString()));
							DarTask darTask = darTaskManager.ServiceProvider.DarTaskFactory.CreateTask(item2.TaskType);
							darTask.MinTaskScheduleTime = dateTime3;
							darTask.TenantId = base.TenantId;
							darTaskManager.Enqueue(darTask);
						}
						else
						{
							darTaskManager.ServiceProvider.ExecutionLog.LogInformation("TaskGenerator", base.TenantId, CorrelationId, $"TaskGenerator: Skipping generating task for Task type: {item2.TaskType} as Next Scheduled time: {dateTime3} is greater than Generation Period End time: {dateTime}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator6.ToString()));
						}
						dateTime2 = dateTime3;
					}
				}
				catch (Exception exception)
				{
					string text = $"Fail to generate task of type {item2.TaskType}";
					darTaskManager.ServiceProvider.ExecutionLog.LogError("TaskGenerator", base.TenantId, CorrelationId, exception, text, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator8.ToString()));
					MonitorManager.MarkTaskError(MonitorErrorType.TaskGenerateError, exception, text);
				}
			}
			return DarTaskExecutionResult.Completed;
		}
		catch (Exception ex)
		{
			string text2 = $"TaskGenerator: Error when generating tasks: {ex} ";
			darTaskManager.ServiceProvider.ExecutionLog.LogError("TaskGenerator", base.TenantId, CorrelationId, null, text2, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.TaskGenerator7.ToString()));
			MonitorManager.MarkTaskError(MonitorErrorType.TaskGenerateError, ex, text2);
			return DarTaskExecutionResult.Failed;
		}
		finally
		{
			MonitorManager.MarkTaskEnd();
		}
	}

	public override void CompleteTask(DarTaskManager darTaskManager)
	{
	}
}
