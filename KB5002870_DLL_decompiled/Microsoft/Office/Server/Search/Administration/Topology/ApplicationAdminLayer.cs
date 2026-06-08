using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.WcfUtils;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Clustering;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.HostController.WcfClient;
using Microsoft.Ceres.HostController.WcfTypes;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class ApplicationAdminLayer
{
	public const int NodeActionTimeoutMilliseconds = 300000;

	public const int NodeActionSleepMilliseconds = 5000;

	private readonly IDictionary<Guid, WcfHostControllerClient> hostControllers = new Dictionary<Guid, WcfHostControllerClient>();

	private readonly SearchTopologyManager manager;

	public SystemClient SystemManager { get; private set; }

	public ApplicationAdminLayer(SearchTopologyManager manager)
	{
		this.manager = manager;
	}

	internal IHostController GetHostController(string serverName, Guid serverId)
	{
		if (!hostControllers.ContainsKey(serverId))
		{
			hostControllers.Add(serverId, SearchTopologyUtils.ConnectHostController(serverName));
		}
		return hostControllers[serverId].HostController;
	}

	internal IHostController GetHostController(Component component)
	{
		return GetHostController(component.ServerName, component.ServerId);
	}

	internal static bool IsHostControllerRunningOnServer(string serverName, TimeSpan? timeout = null)
	{
		try
		{
			if (timeout.HasValue)
			{
				TimeSpan value = timeout.Value;
				ULS.SendTraceTag(34451464u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connecting to HostController in [{0}] with timeout [{1}] seconds", serverName, value.TotalSeconds);
				SearchTopologyUtils.ConnectHostController(serverName, value, TimeSpan.FromSeconds(5.0), value).Dispose();
			}
			else
			{
				ULS.SendTraceTag(34451465u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connecting to HostController in [{0}] with with default timeout", serverName);
				SearchTopologyUtils.ConnectHostController(serverName).Dispose();
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1127044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not find or connect to hostcontroller on server {0}. Exception: {1}\n{2}", serverName, ex.Message, ex.StackTrace);
			return false;
		}
	}

	internal static void StartHostControllerOnServer(string serverName, bool force = false)
	{
		SearchRuntimeServiceInstance serviceInstanceOnServer = SearchAdminUtils.GetServiceInstanceOnServer<SearchRuntimeServiceInstance>(serverName);
		SearchAdminUtils.StartServiceInstance((SPWindowsServiceInstance)(object)serviceInstanceOnServer, force);
	}

	internal bool IsComponentAdded(Component component, string constellationName)
	{
		return ((INodeManagement)GetHostController(component)).GetNodeNames(constellationName).Contains(component.Name);
	}

	internal bool IsComponentStopped(Component component, string constellationName)
	{
		string state = ((INodeManagement)GetHostController(component)).GetNodeInformation(constellationName, component.Name).State;
		if (!state.Equals("NotStarted") && !state.Equals("Killed"))
		{
			return state.Equals("Terminated");
		}
		return true;
	}

	internal void StartComponent(Component component, string constellationName)
	{
		try
		{
			IHostController hostController = GetHostController(component);
			string state = ((INodeManagement)hostController).GetNodeInformation(constellationName, component.Name).State;
			if (!state.Equals(((object)(NodeState)5).ToString()) && !state.Equals(((object)(NodeState)3).ToString()) && !state.Equals(((object)(NodeState)4).ToString()))
			{
				((INodeManagement)hostController).StartNode(constellationName, component.Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(594835u, ULSCat.msoulscat_SEARCH_Admin, ex, "Failed to start node {0} on server {1}", component.Name, component.ServerName);
			throw;
		}
	}

	internal void StopComponent(Component component, string constellationName)
	{
		try
		{
			IHostController hostController = GetHostController(component);
			if (!IsComponentStopped(component, constellationName))
			{
				((INodeManagement)hostController).ShutdownNode(constellationName, component.Name);
				return;
			}
			ULS.SendTraceTag(2488157u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Skipped stopping {0} because the comnponent is in Terminated or Terminaing state.", component.Name);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(2488158u, ULSCat.msoulscat_SEARCH_Admin, ex3, "Failed to stop node {0} on server {1}", component.Name, component.ServerName);
			throw;
		}
	}

	internal void RestartComponent(Component component, string constellationName)
	{
		try
		{
			IHostController hostController = GetHostController(component);
			((INodeManagement)hostController).KillAndRestartNode(constellationName, component.Name);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(2488159u, ULSCat.msoulscat_SEARCH_Admin, ex3, "Failed to kill node {0} for restart on server {1}", component.Name, component.ServerName);
			throw;
		}
	}

	internal bool Reconnect()
	{
		Disconnect();
		if (manager.SearchApplication.SystemManagerLocations != null && manager.SearchApplication.SystemManagerLocations.Count > 0)
		{
			for (int i = 0; i < 3; i++)
			{
				try
				{
					SystemManager = manager.SearchApplication.GetSystemClient();
					WaitForAdminComponents((AbstractSystemClient)(object)SystemManager);
					return true;
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(2208016u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to connect to system client using GetSystemClient(). Exception: {0}\n{1}", ex.Message, ex.StackTrace);
				}
				ULS.SendTraceTag(2446037u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Retrying to connect to client using GetSystemClient(). Retry number : [{0}]", i + 1);
			}
		}
		return false;
	}

	internal void Disconnect()
	{
		if (SystemManager != null)
		{
			((AbstractSystemClient)SystemManager).Disconnect();
			SystemManager = null;
		}
		foreach (WcfHostControllerClient value in hostControllers.Values)
		{
			value.Dispose();
		}
		hostControllers.Clear();
	}

	internal bool ValidateSystemClientConnection(string constellationName)
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				SystemClient systemClient = GetSystemClient(constellationName);
				try
				{
					WaitForAdminComponents((AbstractSystemClient)(object)systemClient);
					return true;
				}
				finally
				{
					((IDisposable)systemClient)?.Dispose();
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(17129694u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to connect to system using GetSystemClient() with constellation {0}. Exception: {1}\n{2}", constellationName, ex.Message, ex.StackTrace);
			}
			ULS.SendTraceTag(17129695u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Retrying to connect to system using GetSystemClient() with constellation {0}. Retry number : [{1}]", constellationName, i + 1);
		}
		return false;
	}

	internal SystemClient GetSystemClient(string constellationName)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		Lease val = ((!SPKillSwitch.IsActivated(LeasePersistenceLayser.LeaseOutageKillSwitch, "2016-09-01", "FASTSFX_LeaseOutage")) ? LeasePersistenceLayser.GetCurrentLeaseFailoverSession(manager.SearchApplication.SearchAdminDatabase.FailoverSqlSession, "SystemManager", constellationName) : LeasePersistenceLayser.GetCurrentLease(manager.SearchApplication.SearchAdminDatabase.SqlSession, "SystemManager", constellationName));
		if (val == null)
		{
			throw new InvalidOperationException("No system manager locations set, search application might not be ready yet for constellation " + constellationName);
		}
		string uriString = val.MemberName.Replace("Services/InvokerService", "Management");
		Uri uri = new Uri(uriString);
		ULS.SendTraceTag(17129696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSystemClient got SystemManagerLocation with constellation {0}: {1}", constellationName, ToStringUtils.SafeUri(uri));
		SearchRuntimeService service = SearchRuntimeService.GetService(((SPPersistedObject)manager.SearchApplication).Farm);
		EndpointIdentity endpointIdentity = GetEndpointIdentity(service);
		if (endpointIdentity == null)
		{
			ULS.SendTraceTag(17129697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Endpoint identity could not be created and is null");
		}
		Binding binding = ClientFactory.CreateBinding(uri, true, true);
		SharePointServiceConfigurator sharePointServiceConfigurator = new SharePointServiceConfigurator();
		SystemClient val2 = new SystemClient(binding, endpointIdentity, (WcfServiceConfigurator)(object)sharePointServiceConfigurator);
		((AbstractSystemClient)val2).SystemManagerLocations = new List<Uri> { uri };
		SystemClient val3 = val2;
		if (!((AbstractSystemClient)val3).Connect())
		{
			throw new InvalidOperationException("Failed to connect to system manager. SystemManagerLocations: " + uri, ((AbstractSystemClient)val3).ConnectionException);
		}
		ULS.SendTraceTag(17129698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSystemClient connected SystemClient with constellation {0}", constellationName);
		return val3;
	}

	private EndpointIdentity GetEndpointIdentity(SearchRuntimeService service)
	{
		if (!((SPPersistedObject)(object)service != (SPPersistedObject)null) || !((SPPersistedObject)(object)((SPWindowsService)service).ProcessIdentity != (SPPersistedObject)null) || ((SPWindowsService)service).ProcessIdentity.Username == null)
		{
			return null;
		}
		return EndpointIdentity.CreateUpnIdentity(((SPWindowsService)service).ProcessIdentity.Username);
	}

	public SystemClient BootstrapAdminService(Component component, bool writeBootstrapConfig, string constellationName, ConstellationTypes constellationType)
	{
		ULS.SendTraceTag(919573u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Bootstrapping admin component {0}, constellation name {1}, constellation type {2}", component, constellationName, constellationType);
		IHostController hostController = GetHostController(component);
		if (!IsComponentAdded(component, constellationName))
		{
			NodeProfile val = AdminBootstrapper.GenerateNodeProfile(component.Name, constellationName);
			val.NodeProperties.Add("Managed.Node.SearchServiceApplicationName", manager.SearchApplication.ApplicationName);
			val.NodeProperties.Add("Managed.Node.SystemDisplayName", ((SPPersistedObject)manager.SearchApplication).Id);
			val.NodeProperties.Add("Managed.Node.ShutdownOnComponentFailed", true);
			val = ((INodeManagement)hostController).DeployNode(val);
			if (writeBootstrapConfig)
			{
				CleanExistingConfigs(manager.SearchApplication.ApplicationName, constellationName);
				AdminBootstrapper.PersistBootstrapConfiguration(val, constellationType);
				AdminBootstrapper.PersistBootstrapConstellation(val, constellationType);
			}
		}
		SystemClient val2 = StartAndWaitForSystemManager(component, constellationName);
		WaitForAdminComponents((AbstractSystemClient)(object)val2);
		IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)val2).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)val2).NodeName, "AdminService");
		string uriString = $"net.tcp://{component.ServerName}/ceres/hostcontroller/nettcp";
		managementAgentClient.AddHost(new Uri(uriString));
		return val2;
	}

	public static void WaitForAdminComponents(AbstractSystemClient systemClient)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		IAdminServiceManagementAgent val = null;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (stopwatch.ElapsedMilliseconds <= 60000)
		{
			try
			{
				if (val == null)
				{
					val = systemClient.GetManagementAgentClient<IAdminServiceManagementAgent>(systemClient.NodeName, "AdminService");
				}
				NodeInfo val2 = val.NodeInfo(systemClient.NodeName);
				if (val2 != null && (int)val2.State == 1)
				{
					return;
				}
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(1413455u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Communication exception while waiting for component {0} to enter state 'Active'. Retrying... {1}", systemClient.NodeName, ex);
				val = null;
			}
			Thread.Sleep(5000);
		}
		ULS.SendTraceTag(1413456u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Component {0} never entered state 'Active'.", systemClient.NodeName);
	}

	private SystemClient StartAndWaitForSystemManager(Component component, string constellationName)
	{
		StartComponent(component, constellationName);
		IHostController hostController = GetHostController(component);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (stopwatch.ElapsedMilliseconds <= 300000 && !(((INodeManagement)hostController).GetNodeInformation(constellationName, component.Name).State == "Running"))
		{
			Thread.Sleep(5000);
		}
		stopwatch = new Stopwatch();
		stopwatch.Start();
		while (stopwatch.ElapsedMilliseconds <= 300000)
		{
			try
			{
				return GetSystemClient(constellationName);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(2208018u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not connect to system manager, probably not started yet. Exception: {0}\n{1}", ex.Message, ex.StackTrace);
			}
			Thread.Sleep(5000);
		}
		return GetSystemClient(constellationName);
	}

	private void CleanExistingConfigs(string searchServiceApplicationName, string constellationName)
	{
		SharePointConfigurationPersistenceLayer sharePointConfigurationPersistenceLayer = new SharePointConfigurationPersistenceLayer(searchServiceApplicationName, constellationName);
		sharePointConfigurationPersistenceLayer.CleanTables();
	}
}
