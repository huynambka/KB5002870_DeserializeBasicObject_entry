using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Utils.Async;
using Microsoft.Ceres.HostController.WcfTypes;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class CeresTopologyHandler : ISearchTopologyHandler
{
	public const string BasicAdminAgentName = "AdminService";

	protected ISearchTopologyManager Manager;

	private readonly Type componentType;

	private readonly SearchTopology searchTopology;

	private readonly Guid MissingHostPropertyKillSwitch = new Guid("65b3ebf3-b029-47c0-965a-40dccde22c3a");

	private readonly Guid HostControllerRunningWithShortTimeout = new Guid("ae944024-ac86-419a-a941-5a916159e077");

	public Type ComponentType => componentType;

	public string ConstellationName => searchTopology.ConstellationName;

	protected CeresTopologyHandler(ISearchTopologyManager manager, Type componentType, SearchTopology topology)
	{
		searchTopology = topology;
		this.componentType = componentType;
		Manager = manager;
	}

	protected SystemClient GetSystemClient()
	{
		return searchTopology.GetSystemClient();
	}

	public virtual void Validate(SearchTopology previousTopology, SearchTopology newTopology)
	{
		if (!newTopology.Components.Any((Component x) => x.GetType() == componentType))
		{
			throw new InvalidTopologyException("Topology does not contain any components of type " + componentType);
		}
	}

	public virtual bool AddComponent(Component component)
	{
		ULS.SendTraceTag(2412636u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Adding component '{0}', constellation {1}", component.Name, ConstellationName);
		SystemClient systemClient = GetSystemClient();
		try
		{
			if (!(SPKillSwitch.IsActivated(HostControllerRunningWithShortTimeout, "2018-12-04", "TWSSBC_HostControllerRunningShortTimeout") ? ApplicationAdminLayer.IsHostControllerRunningOnServer(component.ServerName) : ApplicationAdminLayer.IsHostControllerRunningOnServer(component.ServerName, TimeSpan.FromSeconds(30.0))))
			{
				throw new SearchTopologyActivationException("Could not connect to HostController on server" + component.ServerName);
			}
			bool flag = Manager.Admin.IsComponentAdded(component, ConstellationName);
			bool flag2 = !SearchTopologyUtils.GetConstellationNodeNames(Manager, ConstellationName).Contains(component.Name, StringComparer.OrdinalIgnoreCase);
			if (flag2)
			{
				if (flag)
				{
					ULS.SendTraceTag(2412638u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Orphan node detected : '{0}' in Server {1}, constellation {2}", component.Name, component.ServerName, ConstellationName);
					throw new SearchTopologyActivationException("Orphan node " + component.Name + " found in server " + component.ServerName);
				}
				ULS.SendTraceTag(2412637u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Adding to [Admin Service] node : '{0}', constellation {1}", component.Name, ConstellationName);
				AddNode((AbstractSystemClient)(object)systemClient, component);
			}
			IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
			string text = $"net.tcp://{component.ServerName}/ceres/hostcontroller/nettcp";
			if (!flag)
			{
				text = managementAgentClient.AddHost(new Uri(text));
				managementAgentClient.AddNodeMapping(component.Name, text);
				ULS.SendTraceTag(2412639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Adding to [HostController] node : '{0}', constellation {1}", component.Name, ConstellationName);
				Manager.Admin.StartComponent(component, ConstellationName);
			}
			else if (!flag2)
			{
				try
				{
					CheckNodeHostProperty(component, managementAgentClient, systemClient, text);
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
					ULS.SendTraceTag(22323598u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to check host property for node {0} in constellation {1}, exception was: {2}", component.Name, ConstellationName, ex3);
				}
			}
			return flag2;
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	public virtual void AddNode(AbstractSystemClient systemManager, Component component)
	{
		PollingForAdminBusy(systemManager);
		INodeOperationsManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<INodeOperationsManagementAgent>(systemManager.NodeName, component.AdminAgentName);
		managementAgentClient.AddNamedNode(component.Name);
	}

	public virtual bool RemoveComponent(Component component)
	{
		ULS.SendTraceTag(2412640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing component '{0}'", component.Name);
		SystemClient systemClient = GetSystemClient();
		try
		{
			IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
			List<string> source = (from x in managementAgentClient.AllNodesInfo()
				select x.Name.ToUpperInvariant()).ToList();
			bool flag = source.Contains(component.Name, StringComparer.OrdinalIgnoreCase);
			if (flag)
			{
				ULS.SendTraceTag(2412641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing from [Admin Service] node : '{0}'", component.Name);
				RemoveNode((AbstractSystemClient)(object)systemClient, component);
			}
			try
			{
				if (Manager.Admin.IsComponentAdded(component, ConstellationName))
				{
					ULS.SendTraceTag(2412642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing from [HostController] node  : '{0}'", component.Name);
					StopWaitKillComponent(component, ConstellationName);
					((INodeManagement)Manager.Admin.GetHostController(component)).RemoveNode(ConstellationName, component.Name);
				}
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
				ULS.SendTraceTag(2412643u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not remove from [HostController] node : '{0}'. Exception {1}", component, ex3);
			}
			return flag;
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	public virtual void RemoveNode(AbstractSystemClient systemManager, Component component)
	{
		PollingForAdminBusy(systemManager);
		INodeOperationsManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<INodeOperationsManagementAgent>(systemManager.NodeName, component.AdminAgentName);
		managementAgentClient.RemoveNode(component.Name);
	}

	public virtual IEnumerable<Component> GetComponents()
	{
		return null;
	}

	public virtual void ReadyComponents(IEnumerable<Component> components)
	{
	}

	public virtual void RedistributeData(SearchTopology previousTopology, SearchTopology newTopology)
	{
	}

	public virtual void ActivateTopology(SearchTopology topology)
	{
	}

	private void CheckNodeHostProperty(Component component, IAdminServiceManagementAgent basicAdmin, SystemClient systemManager, string hostUri)
	{
		if (SPKillSwitch.IsActivated(MissingHostPropertyKillSwitch, "2016-03-06", "TWSSBC_MissingHostProperty"))
		{
			ULS.SendTraceTag(22323599u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Missing host property killswitch enabled");
			return;
		}
		if (string.IsNullOrEmpty(component.ServerName))
		{
			ULS.SendTraceTag(22323600u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Component ServerName is not set for component {0}, cannot add host missing property.", component.Name);
			return;
		}
		NodeInfo val = basicAdmin.NodeInfo(component.Name);
		if (val != null && val.Host == null)
		{
			hostUri = basicAdmin.AddHost(new Uri(hostUri));
			basicAdmin.AddNodeMapping(component.Name, hostUri);
			ULS.SendTraceTag(22323601u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Missing host property for node, adding mapping: node '{0}', hosturi '{1}', constellation {2}", component.Name, hostUri, ConstellationName);
			ActivateUpdates((AbstractSystemClient)(object)systemManager);
		}
	}

	private void StopWaitKillComponent(Component component, string constellationName)
	{
		if (Manager.Admin.IsComponentStopped(component, constellationName))
		{
			return;
		}
		IHostController hostController = Manager.Admin.GetHostController(component);
		try
		{
			((INodeManagement)hostController).ShutdownNode(constellationName, component.Name);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(919574u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Failure to stop component {0}, waiting for it to stop on its own", component.Name);
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (!Manager.Admin.IsComponentStopped(component, constellationName) && stopwatch.ElapsedMilliseconds <= 300000)
		{
			Thread.Sleep(5000);
		}
		if (Manager.Admin.IsComponentStopped(component, constellationName))
		{
			return;
		}
		try
		{
			((INodeManagement)hostController).KillNode(constellationName, component.Name);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(919575u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Failure to kill component {0}, trying to remove.", component.Name);
		}
	}

	protected virtual void ActivateUpdates(ISearchTopology topology)
	{
		SystemClient systemClient = topology.GetSystemClient();
		try
		{
			ActivateUpdates((AbstractSystemClient)(object)systemClient);
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	protected virtual void ActivateUpdates(AbstractSystemClient systemManager)
	{
		ULS.SendTraceTag(919576u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Activating updates... System Manager Node Name: {0}", systemManager.NodeName);
		UpdateConfigurationWithRetries(systemManager, 3);
		ApplicationAdminLayer.WaitForAdminComponents(systemManager);
		ULS.SendTraceTag(919578u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Activating updates completed successfully");
	}

	private void UpdateConfigurationWithRetries(AbstractSystemClient systemManager, int retryLimit)
	{
		Random random = new Random();
		for (int i = 1; i <= retryLimit; i++)
		{
			try
			{
				UpdateConfiguration(systemManager);
			}
			catch (Exception ex)
			{
				if (i < retryLimit)
				{
					int num = random.Next(2, 15);
					ULS.SendTraceTag(34451466u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "UpdateConfiguration failed with [{0}]. Trying again in [{1}] seconds", ex.Message, num);
					Thread.Sleep(num * 1000);
					continue;
				}
				ULS.SendTraceTag(34451467u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "UpdateConfiguration failed with [{0}]. Giving up.", ex.Message);
				throw;
			}
		}
	}

	private void UpdateConfiguration(AbstractSystemClient systemManager)
	{
		ULS.SendTraceTag(2221144u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating configurations.");
		try
		{
			ULS.SendTraceTag(17040835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PollingForAdminBusy");
			PollingForAdminBusy(systemManager);
			ULS.SendTraceTag(17040836u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetManagementAgentClient");
			IAdminServiceManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(systemManager.NodeName, "AdminService");
			ULS.SendTraceTag(17040837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "StartUpdateConfiguration");
			AsyncHandle val = managementAgentClient.StartUpdateConfiguration();
			ULS.SendTraceTag(17040838u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PollUpdateConfiguration");
			bool flag = default(bool);
			while (!managementAgentClient.PollUpdateConfiguration(val, ref flag))
			{
				ULS.SendTraceTag(5330646u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Waiting for system manager to start applying constellation.");
				Thread.Sleep(20000);
			}
			while (managementAgentClient.IsPendingReconfiguration)
			{
				ULS.SendTraceTag(2221149u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Waiting until pending configurations to finish.");
				Thread.Sleep(20000);
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(2221146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to Update configuration. {0}", ex);
			throw;
		}
		ULS.SendTraceTag(2221145u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Configurations updated.");
		LogAdminServiceAndConstellationNodes(systemManager);
	}

	protected NodeInfo GetNodeInformation(Component component, ISearchTopology topology)
	{
		SystemClient systemClient = topology.GetSystemClient();
		try
		{
			IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
			return managementAgentClient.NodeInfo(component.Name);
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	private void LogAdminServiceAndConstellationNodes(AbstractSystemClient systemManager)
	{
		IEnumerable<string> constellationNodeNames = SearchTopologyUtils.GetConstellationNodeNames(Manager, ConstellationName);
		ULS.SendTraceTag(2412672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format("[ Constellation ] Nodes : {0}, constellation {1}", string.Join(", ", constellationNodeNames), systemManager.SystemName));
		IAdminServiceManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(systemManager.NodeName, "AdminService");
		List<string> values = (from x in managementAgentClient.AllNodesInfo()
			select x.Name.ToUpperInvariant()).ToList();
		ULS.SendTraceTag(2412673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format("[ Admin Service ] Nodes : {0}, constellation {1}", string.Join(", ", values), systemManager.SystemName));
	}

	private void PollingForAdminBusy(AbstractSystemClient systemManager)
	{
		IAdminServiceManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(systemManager.NodeName, "AdminService");
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (managementAgentClient.IsPendingReconfiguration)
		{
			if (stopwatch.ElapsedMilliseconds > 300000)
			{
				ULS.SendTraceTag(2454789u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Polling for BasicAdmin busy has timed out.");
				break;
			}
			ULS.SendTraceTag(2454790u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "BasicAdmin is busy. IsPendingReconfiguration returned true. Will re-try again.");
			Thread.Sleep(60000);
		}
	}
}
