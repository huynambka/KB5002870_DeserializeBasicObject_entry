using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

internal class DatabaseBody : DatabaseBody
{
	public RoleCollection roles;

	public AssemblyCollection assemblies;

	internal DatabaseBody(Database parent)
		: base((Database)(object)parent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		base.storageEngineUsed = (StorageEngineUsed)3;
		base.compatibilityLevel = 1200;
		roles = new RoleCollection(parent);
		assemblies = new AssemblyCollection(parent);
	}
}
