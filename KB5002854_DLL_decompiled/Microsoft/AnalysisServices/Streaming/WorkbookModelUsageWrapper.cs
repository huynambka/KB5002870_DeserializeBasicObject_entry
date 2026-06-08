using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.Excel.Streaming.UsageReporting;
using Microsoft.Office.Excel.Server.WebServices;

namespace Microsoft.AnalysisServices.Streaming;

internal static class WorkbookModelUsageWrapper
{
	internal static object LoadTracker(string fqtn)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		IWorkbookModelUsage val = null;
		ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "Setting UsageTracker to '{0}'", fqtn);
		Type type = Type.GetType(fqtn);
		if (null != type)
		{
			val = (IWorkbookModelUsage)Activator.CreateInstance(type);
			if (val == null)
			{
				ServerPool.Diagnostics.LogMessage(TraceLevel.High, "Unable to create type for UsageTracker, '{0}'", fqtn);
			}
		}
		else
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.High, "Unable to load type for UsageTracker, '{0}'", fqtn);
		}
		return val;
	}

	private static string GetSiteUrl(string fileUrl)
	{
		return fileUrl.Substring(0, fileUrl.LastIndexOf("/"));
	}

	internal static object Load(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, string userName, int imageSize, int dbSize, int healthScore, int elapsedTime)
	{
		try
		{
			if (ServerPool.UsageTracker != null)
			{
				return LoadInternal(serverName, databaseName, imageUrl, imageID, fileVersion, userName, imageSize, dbSize, healthScore, elapsedTime);
			}
			if (ServerPool.UsageReportingClient != null)
			{
				return LoadInternalWS(serverName, databaseName, imageUrl, imageID, fileVersion, userName, imageSize, dbSize, healthScore, elapsedTime);
			}
			return null;
		}
		catch (Exception)
		{
		}
		return null;
	}

	internal static object LoadInternal(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, string userName, int imageSize, int dbSize, int healthScore, int elapsedTime)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return ((IWorkbookModelUsage)ServerPool.UsageTracker).Load(serverName, databaseName, imageUrl, imageID, fileVersion, userName, imageSize, dbSize, healthScore, elapsedTime);
	}

	internal static object LoadInternalWS(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, string userName, int imageSize, int dbSize, int healthScore, int elapsedTime)
	{
		UsageReportingClient client = ServerPool.UsageReportingClient.GetClient(GetSiteUrl(imageUrl));
		Guid guid;
		try
		{
			guid = client.Load(serverName, databaseName, imageUrl, imageID, fileVersion, userName, imageSize, dbSize, healthScore, elapsedTime);
		}
		catch
		{
			return null;
		}
		return guid;
	}

	internal static object Clone(object modelHandle, string serverName, string databaseName, string userName, int dbSize, int healthScore, int elapsedTime)
	{
		return modelHandle;
	}

	internal static object Connect(object modelHandle, string userName)
	{
		try
		{
			if (ServerPool.UsageTracker != null)
			{
				return ConnectInternal(modelHandle, userName);
			}
			if (ServerPool.UsageReportingClient != null)
			{
				return ConnectInternalWS(modelHandle, userName);
			}
			return null;
		}
		catch (Exception)
		{
		}
		return null;
	}

	internal static object ConnectInternal(object modelHandle, string userName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::WorkbookModelUsageWrapper ConnectInternal");
		return ((IWorkbookModelUsage)ServerPool.UsageTracker).Connect(modelHandle, userName);
	}

	internal static object ConnectInternalWS(object modelHandle, string userName)
	{
		if (!(modelHandle is Guid))
		{
			return null;
		}
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::WorkbookModelUsageWrapper ConnectInternalWS");
		Guid modelHandle2 = (Guid)modelHandle;
		UsageReportingClient clientByModel = ServerPool.UsageReportingClient.GetClientByModel(modelHandle2);
		Guid guid;
		try
		{
			guid = clientByModel.Connect(modelHandle2, userName);
		}
		catch
		{
			return null;
		}
		return guid;
	}

	internal static void RequestComplete(object connectionHandle, string userName, int elapsedTime)
	{
		try
		{
			if (ServerPool.UsageTracker != null)
			{
				RequestCompleteInternal(connectionHandle, userName, elapsedTime);
			}
			else if (ServerPool.UsageReportingClient != null)
			{
				RequestCompleteInternalWS(connectionHandle, userName, elapsedTime);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void RequestCompleteInternal(object connectionHandle, string userName, int elapsedTime)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::WorkbookModelUsageWrapper RequestCompleteInternal");
		((IWorkbookModelUsage)ServerPool.UsageTracker).RequestComplete(connectionHandle, (RequestType)0, elapsedTime);
	}

	internal static void RequestCompleteInternalWS(object connectionHandle, string userName, int elapsedTime)
	{
		if (!(connectionHandle is Guid))
		{
			return;
		}
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::WorkbookModelUsageWrapper RequestCompleteInternalWS");
		Guid connectionHandle2 = (Guid)connectionHandle;
		UsageReportingClient clientByConnection = ServerPool.UsageReportingClient.GetClientByConnection(connectionHandle2);
		try
		{
			clientByConnection.RequestComplete(connectionHandle2, RequestType.Execute, elapsedTime);
		}
		catch
		{
		}
	}

	internal static void Unload(object modelHandle, int elapsedTime)
	{
		try
		{
			if (ServerPool.UsageTracker != null)
			{
				UnloadInternal(modelHandle, elapsedTime);
			}
			else if (ServerPool.UsageReportingClient != null)
			{
				UnloadInternalWS(modelHandle, elapsedTime);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void UnloadInternal(object modelHandle, int elapsedTime)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		((IWorkbookModelUsage)ServerPool.UsageTracker).Unload(modelHandle, elapsedTime);
	}

	internal static void UnloadInternalWS(object modelHandle, int elapsedTime)
	{
		if (!(modelHandle is Guid modelHandle2))
		{
			return;
		}
		UsageReportingClient clientByModel = ServerPool.UsageReportingClient.GetClientByModel(modelHandle2);
		try
		{
			clientByModel.Unload(modelHandle2, elapsedTime);
		}
		catch
		{
		}
	}

	internal static void UnloadAbandoned(string serverName, string databaseName, string imageUrl, int elapsedTime)
	{
		try
		{
			if (ServerPool.UsageTracker != null)
			{
				UnloadAbandonedInternal(serverName, databaseName, imageUrl, elapsedTime);
			}
			else if (ServerPool.UsageReportingClient != null)
			{
				UnloadAbandonedInternalWS(serverName, databaseName, imageUrl, elapsedTime);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void UnloadAbandonedInternal(string serverName, string databaseName, string imageUrl, int elapsedTime)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		((IWorkbookModelUsage)ServerPool.UsageTracker).UnloadAbandoned(serverName, databaseName, imageUrl, elapsedTime);
	}

	internal static void UnloadAbandonedInternalWS(string serverName, string databaseName, string imageUrl, int elapsedTime)
	{
		UsageReportingClient client = ServerPool.UsageReportingClient.GetClient(GetSiteUrl(imageUrl));
		try
		{
			client.UnloadAbandoned(serverName, databaseName, imageUrl, elapsedTime);
		}
		catch
		{
		}
	}

	internal static void MachineHealthCalculated(string serverName, long highMemoryLimitKB, long lowMemoryLimitKB, long memoryUsageKB, long shrinkableMemoryKB, int percentProcessorUtilization)
	{
		try
		{
			if (ServerPool.UsageTracker != null)
			{
				MachineHealthCalculatedInternal(serverName, highMemoryLimitKB, lowMemoryLimitKB, memoryUsageKB, shrinkableMemoryKB, percentProcessorUtilization);
			}
			else if (ServerPool.UsageReportingClient != null)
			{
				MachineHealthCalculatedInternalWS(serverName, highMemoryLimitKB, lowMemoryLimitKB, memoryUsageKB, shrinkableMemoryKB, percentProcessorUtilization);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void MachineHealthCalculatedInternal(string serverName, long highMemoryLimitKB, long lowMemoryLimitKB, long memoryUsageKB, long shrinkableMemoryKB, int percentProcessorUtilization)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		((IWorkbookModelUsage)ServerPool.UsageTracker).MachineHealthCalculated(serverName, highMemoryLimitKB, lowMemoryLimitKB, memoryUsageKB, shrinkableMemoryKB, percentProcessorUtilization);
	}

	internal static void MachineHealthCalculatedInternalWS(string serverName, long highMemoryLimitKB, long lowMemoryLimitKB, long memoryUsageKB, long shrinkableMemoryKB, int percentProcessorUtilization)
	{
		List<UsageReportingClient> clientsByServerName = ServerPool.UsageReportingClient.GetClientsByServerName(serverName);
		try
		{
			foreach (UsageReportingClient item in clientsByServerName)
			{
				item.MachineHealthCalculated(serverName, highMemoryLimitKB, lowMemoryLimitKB, memoryUsageKB, shrinkableMemoryKB, percentProcessorUtilization);
			}
		}
		catch
		{
		}
	}
}
