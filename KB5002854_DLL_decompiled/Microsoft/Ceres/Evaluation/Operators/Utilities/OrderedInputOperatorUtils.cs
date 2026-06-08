using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class OrderedInputOperatorUtils
{
	public static int[] ValidateInputOrder(PlugInStatus status, IOrderedInputsOperator orderedInputOperator)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!(orderedInputOperator is OperatorBase operatorBase))
		{
			throw new SchemaException("The IOrderedInputsOperator must be an OperatorBase, and must not be null.");
		}
		if (orderedInputOperator.InputOrder == null || orderedInputOperator.InputOrder.Count == 0)
		{
			return Enumerable.Range(0, operatorBase.InputCount).ToArray();
		}
		int count = orderedInputOperator.InputOrder.Count;
		if (count < operatorBase.InputCount)
		{
			status.AddError("When specifying the input order, it should be specified for all inputs.");
			return null;
		}
		if (orderedInputOperator.InputOrder.Distinct().Count() != count)
		{
			status.AddError("When specifying the input order, labels may be used only once each.");
			return null;
		}
		int[] orderedInputs = GetOrderedInputs(orderedInputOperator);
		if (orderedInputs.Any((int i) => i < 0))
		{
			int num = orderedInputs.Count((int k) => k == -1);
			int num2 = orderedInputs.Count((int k) => k == -2);
			string[] labels = orderedInputOperator.InputOrder.ToArray();
			if (num > 0)
			{
				HandleUnknownLabels(status, orderedInputs, labels);
				return null;
			}
			if (num2 > 1)
			{
				HandleMultipleNonUniquePaths(status, orderedInputs, labels);
				return null;
			}
			if (num2 == 1)
			{
				int num3 = Enumerable.Range(0, orderedInputs.Length).Except(orderedInputs).First();
				int num4 = Array.FindIndex(orderedInputs, (int k) => k == -2);
				orderedInputs[num4] = num3;
			}
		}
		return orderedInputs;
	}

	private static int[] GetOrderedInputs(IOrderedInputsOperator orderedInputsOperator)
	{
		OperatorBase op = orderedInputsOperator as OperatorBase;
		if (orderedInputsOperator.InputOrder != null)
		{
			return orderedInputsOperator.InputOrder.Select((string label) => op.GetInputPositionForUpstream(label)).ToArray();
		}
		return Enumerable.Range(0, op.InputCount).ToArray();
	}

	private static void HandleUnknownLabels(PlugInStatus status, int[] positions, string[] labels)
	{
		for (int i = 0; i < positions.Length; i++)
		{
			if (positions[i] == -1)
			{
				status.AddError("No operator with label " + labels[i] + " is present upstream in the graph.");
			}
		}
	}

	private static void HandleMultipleNonUniquePaths(PlugInStatus status, int[] positions, string[] labels)
	{
		IList<string> list = new List<string>();
		for (int i = 0; i < positions.Length; i++)
		{
			if (positions[i] == -2)
			{
				list.Add(labels[i]);
			}
		}
		status.AddError("The operators with labels " + ToStringUtils.ConcatenateToString<string>((IEnumerable<string>)list) + " specified in the input order property can be reached by more than one path from the operator. Specify other upstream operators, or insert dummy operators to make all paths unique.");
	}

	public static IList<T> MapInputs<T>(IOrderedInputsOperator orderedInputsOperator, IList<T> inputs)
	{
		return orderedInputsOperator.OrderedInputs.Select((int i) => inputs[i]).ToList();
	}
}
