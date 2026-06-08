using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Graphs;

namespace Microsoft.Ceres.Evaluation.Operators.Executor;

public static class OperatorExecutorFragment
{
	public static Edge GetValidatedSingleInput<TOperator>(TOperator op, IRecordTypeDescriptor inputRecordDescriptor) where TOperator : OperatorBase
	{
		Edge edge;
		if (op.InputCount == 0)
		{
			edge = AddInput(op, inputRecordDescriptor);
			AddOutput(op);
			op.ValidateIfNotValidatedCascading();
		}
		else
		{
			edge = op.SingleInput;
			if (edge.RecordSetType == null)
			{
				op.ValidateIfNotValidatedCascading();
			}
		}
		return edge;
	}

	private static Edge AddInput<TOperator>(TOperator op, IRecordTypeDescriptor inputRecordDescriptor) where TOperator : OperatorBase
	{
		FragmentStartOperator fragmentStartOperator = new FragmentStartOperator(RecordSetTypeDescriptors.Create(inputRecordDescriptor));
		Edge edge = new Edge(fragmentStartOperator, op);
		op.AddInput(edge);
		fragmentStartOperator.AddOutput(edge);
		return edge;
	}

	public static IList<Edge> GetValidatedInputs(OperatorBase op, IEnumerable<IRecordTypeDescriptor> inputRecordDescriptors)
	{
		List<Edge> list = new List<Edge>();
		if (op.InputCount == 0)
		{
			foreach (IRecordTypeDescriptor inputRecordDescriptor in inputRecordDescriptors)
			{
				Edge item = AddInput(op, inputRecordDescriptor);
				list.Add(item);
			}
			AddOutput(op);
			op.ValidateIfNotValidatedCascading();
		}
		else
		{
			bool flag = false;
			foreach (Edge input in op.Inputs)
			{
				list.Add(input);
				if (input.RecordSetType == null)
				{
					flag = true;
				}
			}
			if (flag)
			{
				op.ValidateIfNotValidatedCascading();
			}
		}
		return list;
	}

	private static void AddOutput(OperatorBase op)
	{
		FragmentEndOperator fragmentEndOperator = new FragmentEndOperator();
		Edge edge = new Edge(op, fragmentEndOperator);
		op.AddOutput(edge);
		fragmentEndOperator.AddInput(edge);
	}
}
