using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Services;

public class RoundRobinServiceLoadBalancer
{
	private enum ServiceLoadBalancerStatus
	{
		Succeeded,
		Failed
	}

	private class ServerStatus
	{
		private long _failureExpirationDateTimeInTicks;

		private TimeSpan _expireFailedServerInterval;

		public Guid ServerId { get; private set; }

		public ServiceLoadBalancerStatus Status
		{
			get
			{
				if (_failureExpirationDateTimeInTicks == 0 || _failureExpirationDateTimeInTicks < DateTime.UtcNow.Ticks)
				{
					return ServiceLoadBalancerStatus.Succeeded;
				}
				return ServiceLoadBalancerStatus.Failed;
			}
			set
			{
				switch (value)
				{
				case ServiceLoadBalancerStatus.Succeeded:
					_failureExpirationDateTimeInTicks = 0L;
					break;
				case ServiceLoadBalancerStatus.Failed:
					_failureExpirationDateTimeInTicks = DateTime.UtcNow.Ticks + _expireFailedServerInterval.Ticks;
					break;
				}
			}
		}

		public ServerStatus(Guid serverId, TimeSpan expireFailedServerInterval)
		{
			ServerId = serverId;
			_expireFailedServerInterval = expireFailedServerInterval;
		}
	}

	private List<ServerStatus> _serverStatusesVector = new List<ServerStatus>();

	private Dictionary<Guid, ServerStatus> _serverStatususByServerId = new Dictionary<Guid, ServerStatus>();

	private int _nextServerIndex = -1;

	private Random _rand = new Random();

	private Timer _timer;

	private ReaderWriterLockSlim _lockObject = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private static readonly TimeSpan s_expireFailedServerInterval = TimeSpan.FromMinutes(10.0);

	private static readonly TimeSpan s_maximumStaleServerInfoTime = TimeSpan.FromHours(1.0);

	public int ServerCount => _serverStatusesVector.Count;

	protected virtual TimeSpan ExpireFailedServerInterval => s_expireFailedServerInterval;

	public RoundRobinServiceLoadBalancer()
	{
		InitializeServerListAndRegisterForUpdates();
	}

	public Guid GetNextOnlineServerId()
	{
		using (new ReadLockWith(_lockObject))
		{
			Guid id = ((SPPersistedObject)GetLocalServer()).Id;
			if (_serverStatususByServerId.ContainsKey(id) && _serverStatususByServerId[id].Status == ServiceLoadBalancerStatus.Succeeded)
			{
				ULS.SendTraceTag(17044174u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Project services are available locally; routing to local server");
				return id;
			}
		}
		using (new WriteLockWith(_lockObject))
		{
			for (int i = 0; i < _serverStatusesVector.Count; i++)
			{
				ServerStatus serverStatus = _serverStatusesVector[_nextServerIndex];
				_nextServerIndex = (_nextServerIndex + 1) % _serverStatusesVector.Count;
				if (serverStatus.Status == ServiceLoadBalancerStatus.Succeeded)
				{
					ULS.SendTraceTag(17044175u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Project services are not available locally; routing to server " + serverStatus.ServerId);
					return serverStatus.ServerId;
				}
			}
			if (_serverStatusesVector.Any())
			{
				ServerStatus serverStatus2 = _serverStatusesVector[_rand.Next(_serverStatusesVector.Count)];
				ULS.SendTraceTag(17044176u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, string.Concat("No Project service servers in good standing are available.  Routing to failed server ", serverStatus2.ServerId, " in case its status has improved"));
				return serverStatus2.ServerId;
			}
			ULS.SendTraceTag(17044177u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "The PsiService is not provisioned and online on any server in the farm.  Refreshing service list now in an attempt to look for recent topology changes.");
			RefreshServerList();
			if (_serverStatusesVector.Any())
			{
				ULS.SendTraceTag(17044178u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "A server was found after the Refresh.");
				return GetNextOnlineServerId();
			}
			string text = "The PsiService must be provisioned and online on at least one server in the farm.";
			ULS.SendTraceTag(17044179u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Monitorable, text);
			throw new InvalidOperationException(text);
		}
	}

	public void SetConnectionSuccessResult(Guid serverId)
	{
		SetCommunicationResult(serverId, ServiceLoadBalancerStatus.Succeeded);
	}

	public void SetConnectionResultFromException(Guid serverId, Exception ex)
	{
		SetCommunicationResult(serverId, IsExceptionRetriable(ex) ? ServiceLoadBalancerStatus.Failed : ServiceLoadBalancerStatus.Succeeded);
	}

	public static bool IsExceptionRetriable(Exception e)
	{
		if (!(e is EndpointNotFoundException))
		{
			return e is ServerTooBusyException;
		}
		return true;
	}

	private void SetCommunicationResult(Guid serverId, ServiceLoadBalancerStatus status)
	{
		ServerStatus value;
		using (new ReadLockWith(_lockObject))
		{
			if (!_serverStatususByServerId.TryGetValue(serverId, out value))
			{
				return;
			}
			ULS.SendTraceTag(17044180u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Verbose, "Marking server {0} with load balancer status {1}", serverId, status);
			if (value.Status == status)
			{
				return;
			}
		}
		using (new WriteLockWith(_lockObject))
		{
			if (_serverStatususByServerId.TryGetValue(serverId, out value))
			{
				value.Status = status;
			}
		}
	}

	protected void RefreshServerList()
	{
		ULS.SendTraceTag(21288257u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Starting RefreshServerList()");
		using (new UpgradeableReadLockWith(_lockObject))
		{
			Guid? nextServerId = ((_nextServerIndex != -1) ? new Guid?(_serverStatusesVector[_nextServerIndex].ServerId) : ((Guid?)null));
			Guid[] array = _serverStatusesVector.Select((ServerStatus ss) => ss.ServerId).ToArray();
			Guid[] array2 = (from s in GetServerList()
				where IsServerRunningProjectServices(s)
				select ((SPPersistedObject)s).Id).ToArray();
			IEnumerable<Guid> enumerable = array2.Except(array);
			HashSet<Guid> deletedServers = array.Except(array2).ToSet();
			if (enumerable.Any() || deletedServers.Any())
			{
				using (new WriteLockWith(_lockObject))
				{
					foreach (Guid item in enumerable)
					{
						_serverStatusesVector.Add(new ServerStatus(item, ExpireFailedServerInterval));
					}
					_serverStatusesVector.RemoveAll((ServerStatus ss) => deletedServers.Contains(ss.ServerId));
					ULS.SendTraceTag(17044181u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Project services server list was refreshed.  Servers available: {0}", string.Join(", ", _serverStatusesVector.Select((ServerStatus ss) => ss.ServerId)));
					_serverStatususByServerId = _serverStatusesVector.ToDictionary((ServerStatus ss) => ss.ServerId);
					_nextServerIndex = _serverStatusesVector.FindIndex(delegate(ServerStatus ss)
					{
						Guid serverId = ss.ServerId;
						Guid? guid = nextServerId;
						return serverId == guid;
					});
					if (_nextServerIndex == -1)
					{
						_nextServerIndex = _rand.Next(_serverStatusesVector.Count);
					}
				}
			}
			if (_timer != null)
			{
				_timer.Change(s_maximumStaleServerInfoTime, TimeSpan.FromMilliseconds(-1.0));
			}
		}
		ULS.SendTraceTag(21288258u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Finishing RefreshServerList()");
	}

	protected virtual SPServer GetLocalServer()
	{
		return SPServer.Local;
	}

	protected virtual IEnumerable<SPServer> GetServerList()
	{
		return (IEnumerable<SPServer>)SPFarm.Local.Servers;
	}

	protected virtual bool IsServerRunningProjectServices(SPServer server)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if ((int)((SPPersistedObject)server).Status != 0 || (int)server.Role == 0)
		{
			return false;
		}
		PsiServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<PsiServiceInstance>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			return (int)((SPPersistedObject)value).Status == 0;
		}
		return false;
	}

	protected virtual void InitializeServerListAndRegisterForUpdates()
	{
		_timer = new Timer(delegate
		{
			RefreshServerList();
		});
		RefreshServerList();
	}
}
