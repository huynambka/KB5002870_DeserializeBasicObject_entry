using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Services.SystemManager;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class AdminTopologyHandler : CeresTopologyHandler
{
	public AdminTopologyHandler(SearchTopologyManager manager, SearchTopology topology)
		: base(manager, typeof(AdminComponent), topology)
	{
	}

	public override void Validate(SearchTopology previousTopology, SearchTopology newTopology)
	{
		base.Validate(previousTopology, newTopology);
		if (previousTopology != null && previousTopology.ComponentCount > 0)
		{
			SystemClient systemClient = previousTopology.GetSystemClient();
			try
			{
				IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
				List<string> existingNodeNamesUpper = (from x in managementAgentClient.AllNodesInfo()
					select x.Name.ToUpperInvariant()).ToList();
				foreach (Component component in newTopology.Components)
				{
					while (HasComponentWithDuplicateName(previousTopology, newTopology, component, existingNodeNamesUpper))
					{
						string text = newTopology.GenerateNextComponentName(component.GetType());
						ULS.SendTraceTag(919564u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found duplicate components for component {0} with possibly different deployment properties, renaming to {1}.", component, text);
						component.Name = text;
					}
				}
				Manager.Storage.StoreTopology(newTopology);
				ULS.SendTraceTag(17129683u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Validate completed with previoustopology != null, constellation {0}", base.ConstellationName);
				return;
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
		}
		ULS.SendTraceTag(17129684u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Validate completed with previoustopology == null, constellation {0}", base.ConstellationName);
	}

	private static bool HasComponentWithDuplicateName(SearchTopology previousTopology, SearchTopology newTopology, Component component, List<string> existingNodeNamesUpper)
	{
		if (newTopology.Components.Count((Component x) => string.Equals(x.Name, component.Name, StringComparison.OrdinalIgnoreCase)) > 1)
		{
			return true;
		}
		if (previousTopology.Components.Any((Component x) => string.Equals(x.Name, component.Name, StringComparison.OrdinalIgnoreCase) && !x.EqualsDeployment(component)))
		{
			return true;
		}
		if (existingNodeNamesUpper.Contains(component.Name.ToUpperInvariant()) && !previousTopology.Components.Any((Component x) => string.Equals(x.Name, component.Name, StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	public override void AddNode(AbstractSystemClient systemManager, Component component)
	{
		IAdminServiceManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(systemManager.NodeName, component.AdminAgentName);
		managementAgentClient.AddAdminNode(component.Name);
		ActivateUpdates(systemManager);
	}

	public override void RemoveNode(AbstractSystemClient systemManager, Component component)
	{
		string name = component.Name;
		string adminAgentName = component.AdminAgentName;
		ULS.SendTraceTag(2221139u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing {0}, Constellation {1}", name, base.ConstellationName);
		IAdminServiceManagementAgent managementAgentClient = systemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(systemManager.NodeName, adminAgentName);
		managementAgentClient.RemoveAdminNode(component.Name);
		ULS.SendTraceTag(2221140u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removed {0} successfully, constellation {1}.", name, base.ConstellationName);
		ActivateUpdates(systemManager);
	}

	public override bool RemoveComponent(Component component)
	{
		SystemClient systemClient = GetSystemClient();
		try
		{
			if (string.Equals(component.Name, ((AbstractSystemClient)systemClient).NodeName, StringComparison.OrdinalIgnoreCase))
			{
				ActivateUpdates((AbstractSystemClient)(object)systemClient);
				ISystemManagerManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<ISystemManagerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "SystemManager");
				managementAgentClient.PrimaryCandidate = false;
				ULS.SendTraceTag(17129685u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Setting {0} to primaryCandidate=False and waiting for another admin component to take over as primary, constellation {1}", component.Name, base.ConstellationName);
				if (managementAgentClient.Primary)
				{
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					bool flag = false;
					while (true)
					{
						SystemClient systemClient2 = GetSystemClient();
						try
						{
							Thread.Sleep(5000);
							if (!flag)
							{
								goto IL_00e0;
							}
							if (!Manager.Admin.ValidateSystemClientConnection(base.ConstellationName))
							{
								continue;
							}
							managementAgentClient = ((AbstractSystemClient)systemClient2).GetManagementAgentClient<ISystemManagerManagementAgent>(((AbstractSystemClient)systemClient2).NodeName, "SystemManager");
							flag = false;
							Manager.Admin.Disconnect();
							goto IL_00e0;
							IL_00e0:
							if (managementAgentClient.Primary && stopwatch.ElapsedMilliseconds <= 300000)
							{
								ULS.SendTraceTag(17129686u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, $"SystemManager {((AbstractSystemClient)systemClient).NodeName} is still primary, waiting until another admin to become primary, constellation {base.ConstellationName}.");
								continue;
							}
							break;
						}
						catch (CommunicationException ex)
						{
							ULS.SendTraceTag(17129687u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to determine whether SystemManager {0} is still primary, will retry after forcing reconnect, constellation {1}. - {2}", ((AbstractSystemClient)systemClient2).NodeName, base.ConstellationName, ex);
							flag = true;
						}
						finally
						{
							((IDisposable)systemClient2)?.Dispose();
						}
					}
					if (managementAgentClient.Primary)
					{
						managementAgentClient.PrimaryCandidate = true;
						throw new InvalidTopologyOperationException("Unable to remove primary admin component [ " + component.Name + " ]. No other admin took over as primary within the allocated time, constellation " + base.ConstellationName);
					}
					if (!Manager.Admin.ValidateSystemClientConnection(base.ConstellationName))
					{
						managementAgentClient.PrimaryCandidate = true;
						throw new SearchTopologyActivationException("Unable to connect to new system manager after switching to a new primary admin, constellation " + base.ConstellationName);
					}
				}
			}
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
		return base.RemoveComponent(component);
	}

	public override void ReadyComponents(IEnumerable<Component> components)
	{
		SystemClient systemClient = GetSystemClient();
		try
		{
			ActivateUpdates((AbstractSystemClient)(object)systemClient);
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}
}
