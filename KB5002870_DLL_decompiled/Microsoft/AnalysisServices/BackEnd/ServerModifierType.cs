namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ServerModifierType
{
	public static readonly string None = string.Empty;

	public static readonly string Workspace = StorageSR.ServerModifierType_Workspace;

	public static readonly string Deployment = StorageSR.ServerModifierType_Deployment;

	public static readonly string Source = StorageSR.ServerModifierType_Source;

	private ServerModifierType()
	{
	}
}
