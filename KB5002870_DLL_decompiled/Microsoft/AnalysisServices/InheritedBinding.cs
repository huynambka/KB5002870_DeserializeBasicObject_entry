using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("15691EBF-A2CF-4213-9280-E1AC5AE2A050")]
public sealed class InheritedBinding : Binding
{
	public override Binding Clone()
	{
		return new InheritedBinding();
	}
}
