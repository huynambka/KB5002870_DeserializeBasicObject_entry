namespace Microsoft.AnalysisServices.Tabular;

internal class ComAssemblyBody : AssemblyBody
{
	public string source;

	public ComAssemblyBody(ComAssembly parent)
		: base(parent)
	{
	}
}
