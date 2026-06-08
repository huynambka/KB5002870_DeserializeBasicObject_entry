using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("D6636A59-84BB-4356-A528-5FBEEDD14F4A")]
public sealed class TimeAttributeBinding : Binding
{
	public override Binding Clone()
	{
		return new TimeAttributeBinding();
	}
}
