using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.UsageReporting;

public class UsageReportingClient : IWorkbookModelUsage, IDisposable
{
	private const string UsageServiceSuffix = "/_vti_bin/PowerPivot16/UsageReporting.svc";

	private static Dictionary<string, UsageReportingClient> usageClientMap = new Dictionary<string, UsageReportingClient>();

	private static object syncRoot = new object();

	private object clientLock = new object();

	private PowerPivotUsageReportingService UsageClient { get; set; }

	internal string SiteUrl { get; set; }

	private string UsageUrl { get; set; }

	private ICredentials S2SCreds { get; set; }

	internal event EventHandler<ModelHandleRetrievedEventArgs> ModelHandleRetrieved;

	internal event EventHandler<ConnectionHandleRetrievedEventArgs> ConnectionHandleRetrieved;

	private static UsageReportingClient GetUsageClient(string workbookUrl)
	{
		string text = workbookUrl.Substring(0, workbookUrl.LastIndexOf("/") + 1);
		text += "_vti_bin/PowerPivot16/UsageReporting.svc";
		if (!usageClientMap.ContainsKey(text))
		{
			lock (syncRoot)
			{
				if (!usageClientMap.ContainsKey(text))
				{
					usageClientMap.Add(text, new UsageReportingClient(text));
				}
			}
		}
		return usageClientMap[text];
	}

	public static string GetUsageUrl(string siteUrl)
	{
		return siteUrl + "/_vti_bin/PowerPivot16/UsageReporting.svc";
	}

	public UsageReportingClient(string siteUrl)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::UsageReportingClient Ctor");
		SiteUrl = siteUrl;
		UsageUrl = GetUsageUrl(siteUrl);
		S2SCreds = Reflection.GetCredentialsUsingReflection(ServerPool.S2SCertFriendlyName);
		UsageClient = new PowerPivotUsageReportingService(S2SCreds);
		UsageClient.Url = UsageUrl;
	}

	public void Dispose()
	{
		lock (clientLock)
		{
			UsageClient.Dispose();
			UsageClient = null;
			S2SCreds = null;
		}
	}

	internal bool Ping()
	{
		try
		{
			UsageClient.IsAvailable(out var IsAvailableResult, out var _);
			return IsAvailableResult;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal void ResetCert()
	{
		lock (clientLock)
		{
			S2SCreds = Reflection.GetCredentialsUsingReflection(ServerPool.S2SCertFriendlyName);
			UsageClient = new PowerPivotUsageReportingService(S2SCreds);
			UsageClient.Url = UsageUrl;
		}
	}

	public Guid Connect(Guid modelHandle, string userName)
	{
		lock (clientLock)
		{
			Guid empty = Guid.Empty;
			empty = Guid.Parse(UsageClient.Connect(modelHandle.ToString(), userName));
			NotifyConnectionHandleRetrieved(empty, modelHandle);
			return empty;
		}
	}

	public Guid Load(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, string userName, int imageSize, int dbSize, int healthScore, int elapsedTime)
	{
		lock (clientLock)
		{
			Guid empty = Guid.Empty;
			empty = Guid.Parse(UsageClient.Load(serverName, databaseName, imageUrl, imageID, fileVersion, fileVersionSpecified: true, userName, imageSize, imageSizeSpecified: true, dbSize, dbSizeSpecified: true, healthScore, healthScoreSpecified: true, elapsedTime, elapsedTimeSpecified: true));
			NotifyModelHandleRetrieved(empty);
			return empty;
		}
	}

	public void MachineHealthCalculated(string serverName, long highMemoryLimitKB, long lowMemoryLimitKB, long memoryUsageKB, long shrinkableMemoryKB, int percentProcessorUtilization)
	{
		lock (clientLock)
		{
			UsageClient.MachineHealthCalculated(serverName, highMemoryLimitKB, highMemoryLimitKBSpecified: true, lowMemoryLimitKB, lowMemoryLimitKBSpecified: true, memoryUsageKB, memoryUsageKBSpecified: true, shrinkableMemoryKB, shrinkableMemoryKBSpecified: true, percentProcessorUtilization, percentProcessorUtilizationSpecified: true);
		}
	}

	public void RequestComplete(Guid connectionHandle, RequestType reqType, int elapsedTime)
	{
		lock (clientLock)
		{
			UsageClient.RequestComplete(connectionHandle.ToString(), reqType, reqTypeSpecified: true, elapsedTime, elapsedTimeSpecified: true);
		}
	}

	public void Unload(Guid modelHandle, int elapsedTime)
	{
		lock (clientLock)
		{
			UsageClient.Unload(modelHandle.ToString(), elapsedTime, elapsedTimeSpecified: true);
		}
	}

	public void UnloadAbandoned(string serverName, string databaseName, string imageUrl, int elapsedTime)
	{
		lock (clientLock)
		{
			UsageClient.UnloadAbandoned(serverName, databaseName, imageUrl, elapsedTime, elapsedTimeSpecified: true);
		}
	}

	private void NotifyModelHandleRetrieved(Guid modelHandle)
	{
		if (this.ModelHandleRetrieved != null)
		{
			this.ModelHandleRetrieved(this, new ModelHandleRetrievedEventArgs
			{
				ModelHandle = modelHandle,
				SiteUrl = SiteUrl
			});
		}
	}

	private void NotifyConnectionHandleRetrieved(Guid connectionHandle, Guid modelHandle)
	{
		if (this.ConnectionHandleRetrieved != null)
		{
			this.ConnectionHandleRetrieved(this, new ConnectionHandleRetrievedEventArgs
			{
				ConnectionHandle = connectionHandle,
				SiteUrl = SiteUrl,
				ModelHandle = modelHandle
			});
		}
	}
}
