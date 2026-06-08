using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

internal class ServerBody : ServerBody
{
	public DatabaseCollection databases;

	public AssemblyCollection assemblies;

	public RoleCollection roles;

	public TraceCollection traces;

	public ServerBody(Server parent)
		: base((Server)(object)parent)
	{
		databases = new DatabaseCollection(parent);
		assemblies = new AssemblyCollection(parent);
		roles = new RoleCollection(parent);
		traces = new TraceCollection(parent);
	}
}
