using System;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class GraphIndexStore : ISignalStore
{
	private readonly SystemClient systemClient;

	private readonly string IndexAgentName = "IndexController";

	public string Name => "GraphIndex";

	public GraphIndexStore(SystemClient systemClient)
	{
		this.systemClient = systemClient;
	}

	public ActorIdentifiers GetActorIds(long fromActorId)
	{
		if (systemClient == null)
		{
			throw new ArgumentException("SystemClient is null");
		}
		IIndexDiagnostics managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexDiagnostics>(((AbstractSystemClient)systemClient).NodeName, IndexAgentName);
		return managementAgentClient.GetActorIdentifiers(fromActorId);
	}

	public ActorIdentifiers GetActorIds(long fromActorId, long toActorId)
	{
		throw new NotSupportedException("Graph Index does not allow range queries for retrieving actor identifiers.");
	}
}
