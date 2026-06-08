namespace Microsoft.AnalysisServices;

internal class PermissionBody : MajorObjectBody
{
	public string roleID;

	public bool process;

	public ReadDefinitionAccess readDefinition;

	public ReadAccess read;

	public WriteAccess write;

	public PermissionBody(Permission parent)
		: base((MajorObject)(object)parent)
	{
	}
}
