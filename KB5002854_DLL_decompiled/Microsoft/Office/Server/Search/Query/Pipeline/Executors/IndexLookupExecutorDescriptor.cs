using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Engine.Executor;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class IndexLookupExecutorDescriptor : FlowExecutorDescriptor
{
	internal IndexLookupExecutorDescriptor(IRecordSetTypeDescriptor inputDescriptor)
		: base(inputDescriptor)
	{
	}

	protected override bool InternalEquals(FlowExecutorDescriptor other)
	{
		if (!(other is IndexLookupExecutorDescriptor))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "IndexLookupExecutorDescriptor";
	}
}
