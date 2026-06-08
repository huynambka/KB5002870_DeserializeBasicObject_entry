using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal class ExecutionLogger
{
	private IFileSyncRequest fileSyncRequest;

	private ExecutionLog executionLog;

	private DateTime currentStageStartTime;

	private ProcessingStage currentStage;

	public ExecutionLogger(ExecutionLog executionLog, IFileSyncRequest fileSyncRequest)
	{
		this.fileSyncRequest = fileSyncRequest;
		this.executionLog = executionLog;
	}

	internal void StartStage(ProcessingStage stage, string message)
	{
		currentStage = stage;
		currentStageStartTime = DateTime.UtcNow;
		LogData(LogLevel.Information, message);
	}

	internal void LogData(LogLevel level, string message)
	{
		if (executionLog != null)
		{
			string contextData = $"{currentStage}: {message ?? string.Empty}";
			switch (level)
			{
			case LogLevel.Information:
				executionLog.LogInformation(fileSyncRequest.ApplicationUserAgent, fileSyncRequest.TenantId.ToString(), fileSyncRequest.ClientCorrelationId, contextData);
				break;
			case LogLevel.Error:
				executionLog.LogError(fileSyncRequest.ApplicationUserAgent, fileSyncRequest.TenantId.ToString(), fileSyncRequest.ClientCorrelationId, null, contextData);
				break;
			}
		}
	}

	internal void LogData(LogLevel level, string message, TimeSpan timeElapsed)
	{
		if (executionLog != null)
		{
			string contextData = $"{currentStage}: {message ?? string.Empty}";
			switch (level)
			{
			case LogLevel.Information:
				executionLog.LogOneEntry(fileSyncRequest.ApplicationUserAgent, fileSyncRequest.TenantId.ToString(), fileSyncRequest.ClientCorrelationId, ExecutionLog.EventType.Information, string.Format("Elapsed: {0}", timeElapsed.ToString("d'd 'h'h 'm'm 's's'")), contextData, null, null);
				break;
			case LogLevel.Error:
				executionLog.LogOneEntry(fileSyncRequest.ApplicationUserAgent, fileSyncRequest.TenantId.ToString(), fileSyncRequest.ClientCorrelationId, ExecutionLog.EventType.Error, string.Format("Elapsed: {0}", timeElapsed.ToString("d'd 'h'h 'm'm 's's'")), contextData, null, null);
				break;
			}
		}
	}

	internal void EndStage(string endStageMessage)
	{
		TimeSpan timeElapsed = DateTime.UtcNow - currentStageStartTime;
		LogData(LogLevel.Information, endStageMessage, timeElapsed);
	}

	internal void EndStageAndTransitionToStage(string endStageMessage, ProcessingStage stage)
	{
		EndStageAndTransitionToStage(endStageMessage, stage, string.Empty);
	}

	internal void EndStageAndTransitionToStage(string endStageMessage, ProcessingStage stage, string startStageMessage)
	{
		EndStage(endStageMessage);
		StartStage(stage, startStageMessage);
	}
}
