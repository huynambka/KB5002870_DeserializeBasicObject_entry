using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Design", "CA1018:MarkAttributesWithAttributeUsage")]
[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
public sealed class PlugInAttribute : Attribute
{
	protected sealed void Finalize()
	{
		base.Finalize();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
