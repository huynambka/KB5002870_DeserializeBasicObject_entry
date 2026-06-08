namespace Microsoft.AnalysisServices.Tabular;

internal class AssemblyBody : MajorObjectBody
{
	public ImpersonationInfo impersonationInfo;

	public AssemblyBody(Assembly parent)
		: base((MajorObject)(object)parent)
	{
	}
}
