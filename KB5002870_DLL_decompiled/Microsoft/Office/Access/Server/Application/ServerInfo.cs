using System;
using System.Globalization;
using System.Net;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

internal class ServerInfo
{
	private enum HealthState
	{
		Healthy,
		Semihealthy,
		Unreachable
	}

	internal const float UnhealthyAdsScore = 500f;

	private const int AdsHealthCheckTimeoutInSeconds = 20;

	private Uri m_serverUrl;

	private string m_serverId;

	private bool m_runningLocally;

	private TimeStamp m_lastSentRequest = new TimeStamp(stamp: true);

	private TimeStamp m_lastReceivedResponse = new TimeStamp(stamp: true);

	private float m_healthScore;

	private double m_adjustedHealthScore;

	private HealthState m_healthState;

	private TimeStamp m_lastAdjustment = new TimeStamp(stamp: true);

	private ServerStateFlags m_serverStateFlags;

	private string m_serverVersion = string.Empty;

	private int m_activeRequestsCount;

	private int m_pendingAdsHealthCheck;

	internal string ServerId => m_serverId;

	internal Uri ServerUrl => m_serverUrl;

	internal string LogServerUrl => ServerUrl.OriginalString.Replace(".asmx", "*.asmx");

	internal bool RunningLocally => m_runningLocally;

	internal TimeStamp LastSentRequest => m_lastSentRequest;

	internal TimeStamp LastReceivedResponse => m_lastReceivedResponse;

	internal bool NeedAdsHealthCheck => LastReceivedResponse.HasExpired(20);

	internal bool Healthy
	{
		get
		{
			AdjustHealth();
			return m_healthState == HealthState.Healthy;
		}
	}

	internal bool Semihealthy
	{
		get
		{
			AdjustHealth();
			return m_healthState == HealthState.Semihealthy;
		}
	}

	internal bool Unreachable
	{
		get
		{
			AdjustHealth();
			return m_healthState == HealthState.Unreachable;
		}
	}

	internal float HealthScore => m_healthScore;

	internal double AdjustedHealthScore
	{
		get
		{
			AdjustHealth();
			return m_adjustedHealthScore;
		}
		set
		{
			m_healthState = MapAdjustedScoreToHealthState(value);
			m_adjustedHealthScore = value;
			m_lastAdjustment.Stamp();
		}
	}

	internal ServerStateFlags ServerStateFlags => m_serverStateFlags;

	internal bool IsShuttingDown => (m_serverStateFlags & ServerStateFlags.ShuttingDown) == ServerStateFlags.ShuttingDown;

	internal bool IsProbation => (m_serverStateFlags & ServerStateFlags.Probation) == ServerStateFlags.Probation;

	internal string ServerVersion => m_serverVersion;

	internal ServerInfo(Uri serverUrl, string serverId, bool runningLocally)
	{
		if (serverUrl == null)
		{
			throw ExceptionHelper.NewArgumentNullException("serverUrl");
		}
		m_serverUrl = serverUrl;
		m_serverId = serverId;
		m_runningLocally = runningLocally;
		SetConnectionLimit(serverUrl);
	}

	public override string ToString()
	{
		try
		{
			return string.Format(CultureInfo.InvariantCulture, "Proxy ServerInfo: Url='{0}', HS={1}, AdjustedHS={2}, ServerStateFlags={3}, LastReceivedResponse (seconds ago)={4}, Unreachable={5}, RunningLocally={6}", LogServerUrl, HealthScore, AdjustedHealthScore, ServerStateFlags, LastReceivedResponse.GetAge().TotalSeconds, Unreachable, RunningLocally);
		}
		catch (OutOfMemoryException)
		{
			return "OutOfMemory";
		}
	}

	private void AdjustHealth()
	{
		if (m_lastAdjustment.HasExpired(20))
		{
			double totalMinutes = m_lastReceivedResponse.GetAge().TotalMinutes;
			double num = Math.Pow(0.7, totalMinutes);
			AdjustedHealthScore = num * (double)m_healthScore;
		}
	}

	private static HealthState MapAdjustedScoreToHealthState(double adjustedScore)
	{
		if (adjustedScore <= 171.5)
		{
			return HealthState.Healthy;
		}
		if (adjustedScore >= 3430.0)
		{
			return HealthState.Unreachable;
		}
		return HealthState.Semihealthy;
	}

	internal string UpdateServerVersion(string newVersion)
	{
		return Interlocked.Exchange(ref m_serverVersion, newVersion);
	}

	internal int InterlockedIncrementActiveRequestsCount()
	{
		return Interlocked.Increment(ref m_activeRequestsCount);
	}

	internal int InterlockedDecrementActiveRequestsCount()
	{
		return Interlocked.Decrement(ref m_activeRequestsCount);
	}

	internal bool AcquireHealthCheckPriviliges()
	{
		int num = Interlocked.CompareExchange(ref m_pendingAdsHealthCheck, 1, 0);
		if (num == 0)
		{
			ULS.SendTraceTag(16783374u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerInfo.AcquireHealthCheckPriviliges: Acquired HealthCheck priviliges for server '{0}'", LogServerUrl);
		}
		return num == 0;
	}

	internal void ReleaseHealthCheckPriviliges()
	{
		int num = Interlocked.CompareExchange(ref m_pendingAdsHealthCheck, 0, 1);
		if (num == 1)
		{
			ULS.SendTraceTag(16783375u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerInfo.ReleaseHealthCheckPriviliges: Released HealthCheck priviliges for server {0}", LogServerUrl);
		}
		else
		{
			ULS.SendTraceTag(16783376u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "ServerInfo.ReleaseHealthCheckPriviliges: Releasing healthcheck priviliges without acquiring them first.");
		}
	}

	internal void UpdateHealthScore(ServerHealthInformation info)
	{
		if (info == null)
		{
			m_healthScore = Math.Min((float)AdjustedHealthScore + 500f, 10000f);
		}
		else
		{
			m_serverStateFlags = info.StateFlags;
			if (IsProbation || IsShuttingDown)
			{
				m_healthScore = 10000f;
			}
			else if (info.HealthScore >= 500f)
			{
				m_healthScore = Math.Min((float)AdjustedHealthScore + 500f, 10000f);
			}
			else
			{
				m_healthScore = info.HealthScore;
			}
		}
		AdjustedHealthScore = m_healthScore;
		m_lastReceivedResponse.Stamp();
		ULS.SendTraceTag(5273247u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerInfo.UpdateHealthScore14: AdsHS={0}, {1}", info?.HealthScore ?? (-1f), ToString());
	}

	internal void StampLastReceivedResponse()
	{
		m_lastReceivedResponse.Stamp();
	}

	internal void StampLastSentRequest()
	{
		if (Unreachable)
		{
			ULS.SendTraceTag(5273248u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.StampLastSentRequest: server {0} [id: {1}] is unreachable", LogServerUrl, ServerId);
		}
		m_lastSentRequest.Stamp();
	}

	internal static bool IsServerVersionOkOrUnknown(string serverVersion)
	{
		if (IsServerVersionKnown(serverVersion))
		{
			return IsServerVersionEqual(serverVersion, AccessServicesHost.Host.BuildVersion);
		}
		return true;
	}

	internal static bool IsServerVersionKnown(string serverVersion)
	{
		return !string.IsNullOrEmpty(serverVersion);
	}

	internal static bool IsServerVersionEqual(string server1Version, string server2Version)
	{
		return string.Equals(server1Version, server2Version, StringComparison.Ordinal);
	}

	internal void UpdateServerUrl(Uri serverUrl)
	{
		m_serverUrl = serverUrl;
	}

	private static void SetConnectionLimit(Uri uri)
	{
		ThreadPool.GetMaxThreads(out var workerThreads, out var completionPortThreads);
		ULS.SendTraceTag(5273249u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerInfo.SetConnectionLimit: Setting connection limit for server url: {0}, maxThreadCount: {1}, maxCompletionThreads: {2}", uri, workerThreads, completionPortThreads);
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(uri);
		servicePoint.ConnectionLimit = workerThreads;
	}
}
