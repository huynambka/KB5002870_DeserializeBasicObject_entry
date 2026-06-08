namespace Microsoft.AnalysisServices.Tabular;

internal class ClrAssemblyBody : AssemblyBody
{
	public ClrAssemblyFileCollection files = new ClrAssemblyFileCollection();

	public PermissionSet permissionSet;

	public ClrAssemblyBody(ClrAssembly parent)
		: base(parent)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_000b: Expected O, but got Unknown

}
