using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using Microsoft.Office.Access.Server.BackgroundTasks;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

internal abstract class LoadBalancer : IDisposable
{
	internal delegate void CoreNewSessionMethod(ServerSession serverSession);

	internal delegate WaitCallback HealthCheckHandler(ServerInfo serverInfo);

	internal delegate ServerSession CreateServerSessionMethod(ServerInfo currentServerInfo);

	private enum UpdateServerAction
	{
		RemoveServer = -1,
		PreserveServer,
		PreserveServerUpdateUrl,
		AddServer
	}

	private sealed class UpdateServerEntry
	{
		private UpdateServerAction m_action;

		private EcsInstanceInformation m_server;

		private ServerInfo m_originalServerData;

		internal UpdateServerAction Action
		{
			get
			{
				return m_action;
			}
			set
			{
				m_action = value;
			}
		}

		internal EcsInstanceInformation Server
		{
			get
			{
				return m_server;
			}
			set
			{
				m_server = value;
			}
		}

		internal ServerInfo OriginalServerData => m_originalServerData;

		internal UpdateServerEntry(UpdateServerAction action, EcsInstanceInformation server, ServerInfo originalServerData)
		{
			m_action = action;
			m_server = server;
			m_originalServerData = originalServerData;
		}
	}

	private const int RefreshHealthBasedCandidatesInterval = 1;

	private const int PrimeConstant = 62851;

	private BackgroundTaskManager m_backgroundTaskManager = new BackgroundTaskManager();

	private List<ServerInfo> m_serverList = new List<ServerInfo>();

	private EcsReaderWriterLock m_readWriteLock = new EcsReaderWriterLock();

	private DateTime m_lastUpdate;

	private List<ServerInfo> m_healthBasedCandidatesList = new List<ServerInfo>();

	private TimeStamp m_healthBasedCandidatesLastUpdate = new TimeStamp();

	private int m_nextHealthBasedIndex;

	private ServerInfo m_localAdsServer;

	private AccessModel m_accessModel;

	internal static UlsEvents StaticProxyEvents => UlsEvents.Singleton;

	internal AccessModel AccessModel => m_accessModel;

	protected internal abstract UlsEvents ProxyEvents { get; }

	protected internal abstract bool EcsSettingsAvailable { get; }

	protected abstract LoadBalancingScheme EcsLoadBalancingScheme { get; }

	protected abstract EcsInstanceInformation[] FarmServerList { get; }

	protected abstract IExcelServerProxyHost ProxyHost { get; }

	private static int WriterLockTimeout => 1620000;

	private List<ServerInfo> ServerList => m_serverList;

	internal ServerInfo LocalAdsServer
	{
		get
		{
			if (m_localAdsServer == null)
			{
				m_localAdsServer = GetLocalAdsServer();
			}
			return m_localAdsServer;
		}
	}

	private List<ServerInfo> HealthCandidatesServerList
	{
		get
		{
			return m_healthBasedCandidatesList;
		}
		set
		{
			m_healthBasedCandidatesList = value;
		}
	}

	internal LoadBalancer()
	{
		ULS.SendTraceTag(16783365u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.LoadBalancer: Starting ...");
		AppDomain.CurrentDomain.DomainUnload += AppDomain_DomainUnload;
		m_lastUpdate = DateTime.MinValue;
		try
		{
			m_accessModel = DetermineAccessModel();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5273164u, UlsInformation.Wfe, ULSTraceLevel.High, "LoadBalancer.LoadBalancer: Failed to determine access model. Exception: {0}", ex);
			throw;
		}
		try
		{
			using (ExecutionContext.SuppressFlow())
			{
				AccessServicesHost.Host.RunWithElevatedPrivileges(delegate
				{
					m_backgroundTaskManager.RegisterTask("LoadBalancer.AdsHealthCheck", CheckLocalAdsHealth);
					RoundBackgroundTask task = new RoundBackgroundTask(new SimpleBackgroundTask(LogHealth), TimeSpan.FromMinutes(1.0));
					m_backgroundTaskManager.RegisterTask("LoadBalancer.LogHealth", task, TaskModel.Shared);
				});
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(16783366u, UlsInformation.Wfe, ULSTraceLevel.High, "LoadBalancer.LoadBalancer: Failed to register the health based monitor background task. Exception: {0}", ex2);
			throw;
		}
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			StringBuilder stringBuilder = new StringBuilder();
			NetworkInterface[] array = allNetworkInterfaces;
			foreach (NetworkInterface networkInterface in array)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "nic id: {0}, addresses: ", new object[1] { networkInterface.Id }));
				foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0};", new object[1] { unicastAddress.Address.ToString() }));
				}
			}
			ULS.SendTraceTag(5273166u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.LoadBalancer: Successfully acquired local IP properties. MachineName: {0}, IPs: {1}", Environment.MachineName, stringBuilder.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(5273167u, UlsInformation.Wfe, ULSTraceLevel.High, "LoadBalancer.LoadBalancer: Failed to acquire local IP properties. Exception: {0}", ex3);
		}
	}

	public void Dispose()
	{
		if (m_backgroundTaskManager != null)
		{
			m_backgroundTaskManager.Dispose();
			m_backgroundTaskManager = null;
		}
	}

	internal ServerSession ExecuteNewSessionMethod(CreateServerSessionMethod createServerSessionMethod, CoreNewSessionMethod newSessionMethod)
	{
		if (!EcsSettingsAvailable)
		{
			ULS.SendTraceTag(5273168u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteNewSessionMethod: Failed to access excel server settings during ExecuteNewSessionMethod.");
			throw NewRetryErrorException();
		}
		ServerInfo nextServer = GetNextServer();
		ServerSession serverSession = createServerSessionMethod(nextServer);
		newSessionMethod(serverSession);
		return serverSession;
	}

	internal bool TryGetServerByServerId(string serverId, string ecsSessionId, out ServerInfo serverInfo)
	{
		serverInfo = null;
		UpdateServerList();
		m_readWriteLock.AcquireReaderLock(540000);
		try
		{
			int serverIndexByServerIdNotThreadSafe = GetServerIndexByServerIdNotThreadSafe(serverId);
			if (serverIndexByServerIdNotThreadSafe < 0)
			{
				ULS.SendMappedEventTag(5273169u, ProxyEvents.WfeServerNotAvailable, serverId, ecsSessionId, ServerSession.StaticUserName);
				ULS.SendTraceTag(5273170u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "LoadBalancer.TryGetServerByServerId: No Ecs server is available to proccess the request for ecsSessionId: {0} with server: {1}", ecsSessionId, serverId);
				return false;
			}
			serverInfo = ServerList[serverIndexByServerIdNotThreadSafe];
			return true;
		}
		finally
		{
			m_readWriteLock.ReleaseReaderLock();
		}
	}

	internal ServerInfo GetFailoverServer(string excludeServerId)
	{
		UpdateServerList();
		ServerInfo nextServerHealthBased = GetNextServerHealthBased(excludeServerId);
		if (nextServerHealthBased == null)
		{
			ULS.SendTraceTag(5273171u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.GetFailoverServer: Failed to get a failover server using health based load balancing scheme.");
			throw NewRetryErrorException();
		}
		return nextServerHealthBased;
	}

	internal ServerSession CreateNewSession(ServerInfo serverInfo, SessionId ecsSessionId)
	{
		return CreateNewSession(serverInfo, ecsSessionId, failover: false, null);
	}

	internal void RemoveServerFromHealthBasedCandidatesList(ServerInfo server)
	{
		m_readWriteLock.AcquireWriterLock(540000);
		try
		{
			HealthCandidatesServerList.Remove(server);
		}
		finally
		{
			m_readWriteLock.ReleaseWriterLock();
		}
	}

	protected internal abstract ServerSession CreateNewSession(ServerInfo serverInfo, SessionId ecsSessionId, bool failover, string previousServerId);

	protected internal abstract AccessModel DetermineAccessModel();

	protected internal abstract BaseServerSessionException NewRetryErrorException();

	protected internal abstract BaseServerSessionException NewRetryErrorException(Exception ex);

	protected virtual ServerInfo CreateServerSession(EcsInstanceInformation configDBServerEntry, string serverId)
	{
		return new ServerInfo(configDBServerEntry.Url, serverId, configDBServerEntry.IsLocal);
	}

	private static Dictionary<string, UpdateServerEntry> CreateNewServerList(List<ServerInfo> currentServersList, EcsInstanceInformation[] configDBServerList, out bool serverListChanged)
	{
		long num = 0L;
		serverListChanged = false;
		Dictionary<string, UpdateServerEntry> dictionary = new Dictionary<string, UpdateServerEntry>(currentServersList.Count + configDBServerList.Length);
		foreach (ServerInfo currentServers in currentServersList)
		{
			UpdateServerEntry value = new UpdateServerEntry(UpdateServerAction.RemoveServer, null, currentServers);
			dictionary.Add(currentServers.ServerId, value);
		}
		if (configDBServerList == null || configDBServerList.Length == 0)
		{
			ULSEvent.eventAccSrvLbNoAdsServersInConfigDb.Send();
		}
		else
		{
			foreach (EcsInstanceInformation ecsInstanceInformation in configDBServerList)
			{
				string serverId = ecsInstanceInformation.ServerId;
				if (dictionary.ContainsKey(serverId))
				{
					UpdateServerEntry updateServerEntry = dictionary[serverId];
					if (updateServerEntry.OriginalServerData.ServerUrl != ecsInstanceInformation.Url)
					{
						updateServerEntry.Action = UpdateServerAction.PreserveServerUpdateUrl;
						serverListChanged = true;
					}
					else
					{
						updateServerEntry.Action = UpdateServerAction.PreserveServer;
					}
					updateServerEntry.Server = ecsInstanceInformation;
					num++;
				}
				else
				{
					UpdateServerEntry value2 = new UpdateServerEntry(UpdateServerAction.AddServer, ecsInstanceInformation, null);
					dictionary.Add(serverId, value2);
					serverListChanged = true;
				}
			}
		}
		if (num != dictionary.Count)
		{
			serverListChanged = true;
		}
		return dictionary;
	}

	private void AppDomain_DomainUnload(object sender, EventArgs e)
	{
		ULS.SendTraceTag(5273172u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Proxy: AppDomain shutdown initiated for '{0}'", AppDomain.CurrentDomain.FriendlyName);
		ULS.SendTraceTag(5273173u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Proxy: Reason for shutdown was: {0}", HostingEnvironment.ShutdownReason.ToString());
		Dispose();
	}

	internal virtual ServerInfo GetNextServer()
	{
		ServerInfo serverInfo = null;
		UpdateServerList();
		LoadBalancingScheme ecsLoadBalancingScheme = EcsLoadBalancingScheme;
		LoadBalancingScheme loadBalancingScheme = ecsLoadBalancingScheme;
		if (loadBalancingScheme == LoadBalancingScheme.RoundRobin)
		{
			serverInfo = GetNextServerHealthBased(null);
		}
		if (serverInfo == null)
		{
			ULS.SendTraceTag(5273175u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.GetNextServer: Failed to get ADS server.");
			throw NewRetryErrorException();
		}
		return serverInfo;
	}

	private bool IsHealthCandidateListRefreshNeeded(string excludeServerId)
	{
		if (HealthCandidatesServerList.Count == 0 || m_healthBasedCandidatesLastUpdate.HasExpired(1))
		{
			return true;
		}
		if (excludeServerId == null || HealthCandidatesServerList.Count > 1)
		{
			return false;
		}
		if (string.Equals(HealthCandidatesServerList[0].ServerId, excludeServerId, StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	private void ValidateAvailableServerCount(int countAvailableServers)
	{
		if (2 * countAvailableServers < ServerList.Count)
		{
			try
			{
				if (countAvailableServers == 0)
				{
					ULSEvent.eventAccSrvLbNoAvailableAdsServers.Send((ulong)ServerList.Count);
					ULS.SendTraceTag(5273184u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "LoadBalancer.ValidateAvailableServerCount: All servers are unreachable!");
					throw NewRetryErrorException();
				}
				ULSEvent.eventAccSrvLbNotEnoughAvailableAdsServers.Send((ulong)ServerList.Count, (ulong)countAvailableServers);
				return;
			}
			finally
			{
				LogHealthOfAllServers(ULSTraceLevel.Monitorable);
			}
		}
		ULS.SendTraceTag(5301254u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.ValidateAvailableServerCount: Have enough available ADS servers. # available servers={0}, # all servers={1}.", countAvailableServers, ServerList.Count);
	}

	private void AlertWhenNotEnoughHealthyServers(int countHealthyServers)
	{
		ULS.PerfmonSet(PCID.AsAdsTotalHealthyAvailableAdsServers, countHealthyServers);
		if (4 * countHealthyServers <= ServerList.Count)
		{
			if (countHealthyServers == 0)
			{
				ULSEvent.eventAccSrvLbNoHealthyAdsServers.Send((ulong)ServerList.Count);
			}
			else
			{
				ULSEvent.eventAccSrvLbNotEnoughHealthyAdsServers.Send((ulong)ServerList.Count, (ulong)countHealthyServers);
			}
			LogHealthOfAllServers(ULSTraceLevel.Monitorable);
		}
		else
		{
			ULS.SendTraceTag(5301255u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.AlertWhenNotEnoughHealthyServers: Have enough healthy ADS servers. # healthy servers={0}, # all servers={1}.", countHealthyServers, ServerList.Count);
		}
	}

	private List<ServerInfo> CreateHealthCandidatesList(List<ServerInfo> availableServers)
	{
		List<ServerInfo> list = availableServers.Where((ServerInfo serverInfo) => serverInfo.Healthy).ToList();
		AlertWhenNotEnoughHealthyServers(list.Count);
		double cutoffScore;
		if (list.Count > 0)
		{
			cutoffScore = list.Average((ServerInfo serverInfo) => serverInfo.AdjustedHealthScore) + 1.0;
		}
		else
		{
			cutoffScore = 1.3 * availableServers.Min((ServerInfo serverInfo) => serverInfo.AdjustedHealthScore);
		}
		List<ServerInfo> list2 = availableServers.Where((ServerInfo serverInfo) => serverInfo.AdjustedHealthScore <= cutoffScore).ToList();
		List<ServerInfo> list3 = list2.Where((ServerInfo serverInfo) => serverInfo.RunningLocally).ToList();
		if (list3.Count > 0)
		{
			return list3;
		}
		return list2;
	}

	private void RefreshListOfHealthCandidates(string excludeServerId)
	{
		if (!m_readWriteLock.IsReaderLockHeld)
		{
			throw new AccessServerSessionException(AccessServerMessageId.InternalError, null, new object[0]);
		}
		VerifyServerListNotThreadSafe();
		if (!IsHealthCandidateListRefreshNeeded(excludeServerId))
		{
			return;
		}
		LockCookie cookie = m_readWriteLock.UpgradeToWriterLock(WriterLockTimeout);
		try
		{
			if (IsHealthCandidateListRefreshNeeded(excludeServerId))
			{
				ULS.SendTraceTag(5273185u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.RefreshListOfHealthCandidates: Updating candidates for the health based load balancing. Current candidate list count is {{{0}}} and there are {{{1}}} servers in the server list", HealthCandidatesServerList.Count, ServerList.Count);
				List<ServerInfo> list = ServerList.Where((ServerInfo serverInfo) => !serverInfo.Unreachable).ToList();
				ValidateAvailableServerCount(list.Count);
				HealthCandidatesServerList = CreateHealthCandidatesList(list);
				m_healthBasedCandidatesLastUpdate.Stamp();
				ULS.ShipAssertTag(5273186u, UlsInformation.Wfe, HealthCandidatesServerList.Count > 0);
				ULS.SendTraceTag(5273187u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.RefreshListOfHealthCandidates: Successfully updated list of healthy candidates. New candidate-list count is {0}.", HealthCandidatesServerList.Count);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5273216u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.RefreshListOfHealthCandidates: Failed refreshing the load-balancing candidates. Exception: {0}", ex);
			throw;
		}
		finally
		{
			m_readWriteLock.DowngradeFromWriterLock(ref cookie);
		}
	}

	private ServerInfo GetNextServerHealthBased(string excludeServerId)
	{
		ServerInfo serverInfo = null;
		m_readWriteLock.AcquireReaderLock(540000);
		try
		{
			RefreshListOfHealthCandidates(excludeServerId);
			return RoundRobinSelectNextServer(excludeServerId);
		}
		finally
		{
			m_readWriteLock.ReleaseLock();
		}
	}

	private ServerInfo RoundRobinSelectNextServer(string excludeServerId)
	{
		if (!m_readWriteLock.IsReaderLockHeld)
		{
			throw new AccessServerSessionException(AccessServerMessageId.InternalError, null, new object[0]);
		}
		if (HealthCandidatesServerList.Count == 0)
		{
			ULS.SendTraceTag(5273217u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "LoadBalancer.RoundRobinSelectNextServer: There are no available servers in the farm.");
			return null;
		}
		int num = Interlocked.Increment(ref m_nextHealthBasedIndex);
		ServerInfo serverInfo = HealthCandidatesServerList[num % HealthCandidatesServerList.Count];
		if (string.Equals(serverInfo.ServerId, excludeServerId, StringComparison.Ordinal))
		{
			if (HealthCandidatesServerList.Count > 1)
			{
				ULS.SendTraceTag(5273218u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "LoadBalancer.RoundRobinSelectNextServer: Server {0} [id: {1}] is excluded, getting the next healthy server.", serverInfo.ServerUrl, serverInfo.ServerId);
				serverInfo = HealthCandidatesServerList[(num + 1) % HealthCandidatesServerList.Count];
			}
			else
			{
				ULS.SendTraceTag(5273219u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "LoadBalancer.RoundRobinSelectNextServer: Excluded server {0} [id: {1}] is the only available server.", serverInfo.ServerUrl, serverInfo.ServerId);
			}
		}
		return serverInfo;
	}

	private int GetServerIndexByServerIdNotThreadSafe(string serverId)
	{
		for (int i = 0; i < ServerList.Count; i++)
		{
			ServerInfo serverInfo = ServerList[i];
			if (string.Equals(serverInfo.ServerId, serverId, StringComparison.Ordinal))
			{
				return i;
			}
		}
		return -1;
	}

	private void VerifyServerListNotThreadSafe()
	{
		if (ServerList.Count == 0)
		{
			ULSEvent.eventAccSrvLbNoAdsServers.Send();
			throw new ServerSessionException(AccessServerMessageId.InternalError);
		}
	}

	private void UpdateServerList()
	{
		ULS.SendTraceTag(16783367u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.UpdateServerList: Updating list of servers. Old count: {0}", ServerList.Count);
		bool serverListChanged = false;
		if (ShouldUpdate(out var lastUpdateTimestamp, out var currentServerList))
		{
			ProxyHost.EnsureClientConfigurationLoaded();
			Dictionary<string, UpdateServerEntry> newServers = CreateNewServerList(currentServerList, FarmServerList, out serverListChanged);
			if (serverListChanged)
			{
				ProcessNewServers(lastUpdateTimestamp, newServers);
			}
		}
		ULS.SendTraceTag(16783368u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.UpdateServerList: Updated list of servers. New count: {0}", ServerList.Count);
	}

	private bool ShouldUpdate(out DateTime lastUpdateTimestamp, out List<ServerInfo> currentServerList)
	{
		bool flag = false;
		currentServerList = null;
		m_readWriteLock.AcquireReaderLock(WriterLockTimeout);
		lastUpdateTimestamp = m_lastUpdate;
		try
		{
			flag = m_lastUpdate == DateTime.MinValue || (DateTime.Now - m_lastUpdate).TotalSeconds > 30.0;
			if (flag)
			{
				currentServerList = new List<ServerInfo>(ServerList);
			}
		}
		finally
		{
			m_readWriteLock.ReleaseReaderLock();
		}
		return flag;
	}

	private void ProcessNewServers(DateTime lastUpdateTimestamp, Dictionary<string, UpdateServerEntry> newServers)
	{
		try
		{
			m_readWriteLock.AcquireWriterLock(WriterLockTimeout);
			if (lastUpdateTimestamp != m_lastUpdate)
			{
				return;
			}
			foreach (KeyValuePair<string, UpdateServerEntry> newServer in newServers)
			{
				UpdateServerEntry value = newServer.Value;
				UpdateServerAction action = value.Action;
				EcsInstanceInformation server = value.Server;
				string key = newServer.Key;
				int serverIndexByServerIdNotThreadSafe = GetServerIndexByServerIdNotThreadSafe(key);
				switch (action)
				{
				case UpdateServerAction.RemoveServer:
					if (serverIndexByServerIdNotThreadSafe >= 0)
					{
						ServerList.RemoveAt(serverIndexByServerIdNotThreadSafe);
						ULS.SendMappedEventTag(5273227u, ProxyEvents.WfeServerRemovedFromList, key, ServerSession.StaticUserName);
					}
					break;
				case UpdateServerAction.AddServer:
					if (serverIndexByServerIdNotThreadSafe < 0)
					{
						ServerInfo item = CreateServerSession(server, key);
						ServerList.Add(item);
						ULS.SendMappedEventTag(5273229u, ProxyEvents.WfeServerAddedToList, server.Url.OriginalString, ServerSession.StaticUserName);
					}
					break;
				case UpdateServerAction.PreserveServer:
				{
					if (serverIndexByServerIdNotThreadSafe < 0)
					{
						ULSEvent.eventAccSrv14WfeInternalError_s.Send(key);
						throw new ServerSessionException(AccessServerMessageId.InternalError);
					}
					ServerInfo serverInfo2 = ServerList[serverIndexByServerIdNotThreadSafe];
					ULS.SendTraceTag(5273231u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "LoadBalancer.ProcessNewServers: Successfully preserved server {0} [id: {1}]", serverInfo2.ServerUrl, serverInfo2.ServerId);
					break;
				}
				case UpdateServerAction.PreserveServerUpdateUrl:
				{
					if (serverIndexByServerIdNotThreadSafe < 0)
					{
						ULSEvent.eventESWfeInternalError_s.Send(key);
						throw new ServerSessionException(AccessServerMessageId.InternalError);
					}
					ServerInfo serverInfo = ServerList[serverIndexByServerIdNotThreadSafe];
					serverInfo.UpdateServerUrl(server.Url);
					ULS.SendTraceTag(5273232u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "LoadBalancer.ProcessNewServers: Successfully preserved server with updated url {0} [id: {1}]", serverInfo.ServerUrl, serverInfo.ServerId);
					break;
				}
				}
			}
			m_lastUpdate = DateTime.Now;
		}
		finally
		{
			m_readWriteLock.ReleaseLock();
		}
	}

	private TimeSpan LogHealth()
	{
		LogHealthOfAllServers(ULSTraceLevel.Verbose);
		return TimeSpan.FromSeconds(15.0);
	}

	private void LogHealthOfAllServers(ULSTraceLevel ulsTraceLevel)
	{
		ULS.SendTraceTag(5273234u, UlsInformation.Wfe, ulsTraceLevel, "************ Dumping health scores for all servers ************");
		using (new AutoReaderWriterLock(m_readWriteLock, AutoReaderWriterLock.LockState.Reader))
		{
			foreach (ServerInfo server in ServerList)
			{
				ULS.SendTraceTag(5273235u, UlsInformation.Wfe, ulsTraceLevel, "{0}", server);
			}
		}
		ULS.SendTraceTag(5273236u, UlsInformation.Wfe, ulsTraceLevel, "****************** End of Server health dump ******************");
	}

	private ServerInfo GetLocalAdsServer()
	{
		if (ServerList.Count == 0)
		{
			try
			{
				using (ProxyHost.CreateNonUserServiceContextScope())
				{
					UpdateServerList();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16783369u, UlsInformation.Wfe, ULSTraceLevel.High, "LoadBalancer.GetLocalAdsServer: Failed to update server list. Exception: {0}", ex);
			}
		}
		using (new AutoReaderWriterLock(m_readWriteLock, AutoReaderWriterLock.LockState.Reader))
		{
			return ServerList.FirstOrDefault((ServerInfo server) => server.RunningLocally);
		}
	}

	private TimeSpan CheckLocalAdsHealth()
	{
		TimeSpan result = TimeSpan.FromSeconds(30.0);
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.Access14AdsHealthCheck);
		if (!accessFeature.IsFeatureFlighted())
		{
			ULS.SendTraceTag(16783370u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.CheckLocalAdsHealth: Not pinging local ADS.");
		}
		else if (LocalAdsServer == null)
		{
			ULS.SendTraceTag(16783371u, UlsInformation.Wfe, ULSTraceLevel.High, "LoadBalancer.CheckLocalAdsHealth: No local ADS server. Number of servers in the farm: {0}", ServerList.Count);
		}
		else
		{
			if (LocalAdsServer.NeedAdsHealthCheck)
			{
				WaitCallback callBack = ProxyHealthCheckCallback(LocalAdsServer);
				ThreadPool.UnsafeQueueUserWorkItem(callBack, null);
				ULS.SendTraceTag(16783372u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.CheckLocalAdsHealth: Successfully queued GetHealthScoreCallback for server {0} [id: {1}]", LocalAdsServer.ServerUrl, LocalAdsServer.ServerId);
			}
			ULS.SendTraceTag(16783373u, UlsInformation.Wfe, ULSTraceLevel.Medium, "LoadBalancer.CheckLocalAdsHealth: Task completed successfully.");
		}
		return result;
	}

	private static WaitCallback ProxyHealthCheckCallback(ServerInfo serverInfo)
	{
		AccessServerSession accessServerSession = new AccessServerSession(serverInfo);
		return accessServerSession.GetHealthScoreCallback;
	}
}
