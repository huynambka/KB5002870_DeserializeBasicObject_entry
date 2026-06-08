using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public interface ISearchTopology
{
	SearchTopologyState State { get; }

	Guid TopologyId { get; }

	DateTime CreationDate { get; }

	int ComponentCount { get; }

	string ConstellationName { get; }

	ConstellationTypes ConstellationType { get; }

	List<string> ExcludedOperationsHosts { get; }

	void Activate();

	void Store();

	void Delete();

	void Synchronize();

	void Validate();

	bool IsIndexComponentActive(IndexComponent indexComponent, IList<QueryProcessingComponent> inactiveQueryProcessingComponentsComponents);

	ISearchTopology Clone();

	void AddComponent(ISearchComponent component);

	void RemoveComponent(ISearchComponent component);

	IEnumerable<ISearchComponent> GetComponents();

	void RecoverAdminComponent(AdminComponent adminComponent, string serverName);

	SystemClient GetSystemClient();

	bool VerifyStateOfIndexComponents(bool paused, bool checkAll);

	bool VerifyPauseStateOfComponents(bool paused, DateTime endWaitTimeUTC);

	bool VerifyIfSynchronizeShouldExecute();

	void FailoverIndexComponents(IEnumerable<string> failoverServerNames);
}
