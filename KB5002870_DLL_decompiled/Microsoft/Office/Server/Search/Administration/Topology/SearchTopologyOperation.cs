using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal abstract class SearchTopologyOperation : SPAutoSerializingObject
{
	[Persisted]
	private Guid _operationId;

	[Persisted]
	private Guid _topologyId;

	[Persisted]
	private string _hostname;

	[Persisted]
	private DateTime _createdUtc;

	[Persisted]
	private JobOperationType _operationType;

	public Guid OperationId => _operationId;

	public Guid TopologyId => _topologyId;

	public string Hostname => _hostname;

	public DateTime CreatedUtc => _createdUtc;

	public JobOperationType OperationType => _operationType;

	public int HoursSinceCeation => (int)(DateTime.UtcNow - CreatedUtc).TotalHours;

	public SearchTopologyOperation()
	{
	}

	public SearchTopologyOperation(ISearchTopology topology, string hostname, JobOperationType operationType)
	{
		if (topology == null)
		{
			throw new ArgumentNullException("Topology could not be null");
		}
		_operationId = Guid.NewGuid();
		_createdUtc = DateTime.UtcNow;
		_topologyId = topology.TopologyId;
		_hostname = hostname;
		_operationType = operationType;
		ResolveIfEmptyHostname(topology);
		Validate();
	}

	public abstract bool TryCreateJob(SearchServiceApplication application, out SearchTopologyMainJobDefinition job);

	private void Validate()
	{
		if (_operationId == Guid.Empty)
		{
			throw new ArgumentNullException("OperationId could not be empty guid");
		}
		if (_topologyId == Guid.Empty)
		{
			throw new ArgumentNullException("TopologyId could not be empty guid");
		}
		if (string.IsNullOrWhiteSpace(_hostname))
		{
			throw new ArgumentNullException("Hostname could not be empty");
		}
	}

	private void ResolveIfEmptyHostname(ISearchTopology topology)
	{
		if (!SPKillSwitch.IsActivated(SearchServiceInstance.AutohealStuckOperations, "7/6/2017", "Fast_TWS_SBC_hkbrten Avoid stuck topology operations"))
		{
			ResolveIfEmptyHostnameFlighted(topology);
		}
		else
		{
			if (!string.IsNullOrWhiteSpace(_hostname))
			{
				return;
			}
			_hostname = FindPrimaryAdmin(topology);
			List<SPServer> appropriateServersForTopologyOperations = SearchTopologyUtils.GetAppropriateServersForTopologyOperations();
			if (string.IsNullOrWhiteSpace(_hostname))
			{
				_hostname = FindAdmin(topology, appropriateServersForTopologyOperations);
				if (string.IsNullOrWhiteSpace(_hostname))
				{
					_hostname = GetRandomServer(appropriateServersForTopologyOperations);
					ULS.SendTraceTag(20739218u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Hostname was resolved for Constellation: {1} as part of [{2}]", _hostname, topology.ConstellationName, this);
				}
			}
		}
	}

	private void ResolveIfEmptyHostnameFlighted(ISearchTopology topology)
	{
		ULS.SendTraceTag(23458314u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Resolving hostname with flighted method");
		if (!string.IsNullOrWhiteSpace(_hostname))
		{
			return;
		}
		List<string> excludedOperationsHosts = topology.ExcludedOperationsHosts;
		IEnumerable<string> source = from s in SearchTopologyUtils.GetAppropriateServersForTopologyOperations()
			select s.Address;
		List<string> prioritisedServersForTopologyOperations = SearchTopologyUtils.GetPrioritisedServersForTopologyOperations(topology);
		ULS.SendTraceTag(23458315u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Resolving hostname for operation [{0}]. Candidates are: [{1}]", this, string.Join(",", prioritisedServersForTopologyOperations));
		if (excludedOperationsHosts.Count > 0)
		{
			ULS.SendTraceTag(23458316u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Hosts [{0}] are excluded", string.Join(",", excludedOperationsHosts));
		}
		foreach (string item in prioritisedServersForTopologyOperations)
		{
			if (excludedOperationsHosts.Contains(item))
			{
				ULS.SendTraceTag(23458317u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Candidate [{0}] rejected because it is specifically excluded", item);
				continue;
			}
			if (!source.Contains(item))
			{
				ULS.SendTraceTag(23458318u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Candidate [{0}] rejected because SPTimerV4 or SPSearchHostController is not online", item);
				continue;
			}
			if (!ApplicationAdminLayer.IsHostControllerRunningOnServer(item))
			{
				ULS.SendTraceTag(23458319u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Candidate [{0}] rejected because HostController is not running", item);
				continue;
			}
			ULS.SendTraceTag(23458320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Candidate [{0}] was selected", item);
			_hostname = item;
			return;
		}
		string text = "";
		text += $"Could not find any appropriate server for topology operation in constellation [{topology.ConstellationName}].";
		text += string.Format("Servers [{0}] were considered. ", string.Join(",", prioritisedServersForTopologyOperations));
		if (excludedOperationsHosts.Count > 0)
		{
			text += string.Format("Servers [{0}] were excluded. ", string.Join(",", excludedOperationsHosts));
		}
		ULS.SendTraceTag(23458321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
		_hostname = source.FirstOrDefault();
	}

	private string FindPrimaryAdmin(ISearchTopology topology)
	{
		string result = string.Empty;
		try
		{
			SystemClient systemClient = topology.GetSystemClient();
			try
			{
				result = ((AbstractSystemClient)systemClient).SystemManagerLocations.First().Host;
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20739219u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to Find Primary Admin for ConstellationName: {0} with Exception: {1}", topology.ConstellationName, ex2.Message);
		}
		return result;
	}

	private string FindAdmin(ISearchTopology topology, List<SPServer> onlineServers)
	{
		string text = string.Empty;
		IEnumerable<ISearchComponent> source = from t in topology.GetComponents()
			where t is AdminComponent && !string.IsNullOrWhiteSpace(t.ServerName) && onlineServers.Any((SPServer si) => si.Address.Equals(t.ServerName))
			select t;
		if (!source.Any())
		{
			ULS.SendTraceTag(20739220u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "There are no components of Admin type for ConstellationName: ({0}) as part of [{1}]", topology.ConstellationName, this);
		}
		else
		{
			text = source.OrderBy((ISearchComponent c) => c.ServerName).First().ServerName;
			ULS.SendTraceTag(20739221u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Will use Admin hostname: ({0}) for ConstellationName: ({1}) as part of [{2}]", text, topology.ConstellationName, this);
		}
		return text;
	}

	private string GetRandomServer(List<SPServer> onlineServers)
	{
		if (onlineServers.Count == 0)
		{
			ULS.SendTraceTag(20739222u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "GetRandomServer there is no Online SearchServiceInstance. Returning empty host.");
			return string.Empty;
		}
		onlineServers.Sort((SPServer s1, SPServer s2) => string.Compare(s1.Address, s2.Address, ignoreCase: true));
		Random random = new Random();
		string address = onlineServers[random.Next(0, onlineServers.Count)].Address;
		ULS.SendTraceTag(20739223u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "GetRandomServer. Will use hostname: ({0}) for {1}", address, this);
		return address;
	}

	public abstract SearchTopologyOperation CloneWithNewIdentifiedHost(SearchServiceApplication application);

	public virtual SearchTopologyOperation Clone()
	{
		return (SearchTopologyOperation)((object)this).MemberwiseClone();
	}

	public override string ToString()
	{
		return $"[OperationId: {OperationId}, Type: {OperationType}, TopologyId: {TopologyId}, Server: {Hostname}, Created: {CreatedUtc}]";
	}
}
