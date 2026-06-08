using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators.Executor;

[Operator("FragmentStart", MinInputCount = 0, MaxInputCount = 0)]
[Serializable]
public sealed class FragmentStartOperator : TypedOperatorBase<FragmentStartOperator>
{
	private IRecordSetTypeDescriptor descriptor;

	public IRecordSetTypeDescriptor Descriptor
	{
		get
		{
			return descriptor;
		}
		set
		{
			descriptor = value;
		}
	}

	public FragmentStartOperator()
		: this(RecordSetTypeDescriptors.Create())
	{
	}

	public FragmentStartOperator(IRecordSetTypeDescriptor descriptor)
	{
		this.descriptor = descriptor;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		status.SetAllOutputs(descriptor);
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		base.OnDuplicate(copy);
		FragmentStartOperator fragmentStartOperator = (FragmentStartOperator)copy;
		fragmentStartOperator.descriptor = descriptor;
	}
}
