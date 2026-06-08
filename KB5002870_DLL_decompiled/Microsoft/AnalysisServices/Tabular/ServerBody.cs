using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

internal class ServerBody : ServerBody
{
	public DatabaseCollection databases;

	public RoleCollection roles;

	public TraceCollection traces;

	public AssemblyCollection assemblies;

	public ServerBody(Server parent)
		: base((Server)(object)parent)
	{
		traces = new TraceCollection(parent);
		roles = new RoleCollection(parent);
		databases = new DatabaseCollection(parent);
		assemblies = new AssemblyCollection(parent);
	}
}
