using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("RefinementRetrieval", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 2, MaxOutputCount = 2)]
[Serializable]
public sealed class RefinementRetrievalOperator : BasicMarsLookupOperator<RefinementRetrievalOperator>
{
	[Property(Name = "refinersFieldName", Role = "InputField", DefaultValue = "RefinerSpecs")]
	public string RefinersFieldName { get; set; }

	[Property(Name = "refinersOutputLabel", Role = "OutputOperatorLabel", DefaultValue = "Refiners")]
	public string RefinersOutputLabel { get; set; }

	public RefinementRetrievalOperator()
	{
		RefinersFieldName = "RefinerSpec";
		RefinersOutputLabel = "Refiners";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (inputEdges.Count == 0)
		{
			status.AddError("No input defined, 1 is required. No output schema defined.");
			return;
		}
		SetQueryOutput(status, ValidateAndTypeQueryOutput(status, inputEdges));
		BasicMarsLookupOperator<RefinementRetrievalOperator>.ValidateInputField(status, RefinersFieldName, GetQueryInput(inputEdges).RecordSetType, (ITypeDescriptor x) => ((object)x).Equals((object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)), $"Refiners field with name {RefinersFieldName} does not exist in input", $"Refiners field with name {RefinersFieldName} has the wrong field type. Expected {BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)}");
		bool use;
		int outEdgeIndex = MarsLookupUtils.ValidateRefinerOutput(status, null, BasicMarsLookupOperator<RefinementRetrievalOperator>.IsFieldNameSet(RefinersFieldName), RefinersOutputLabel, base.Outputs, out use);
		if (use)
		{
			status.SetOutput(outEdgeIndex, MarsLookupUtils.ConstructRefinerOutput());
		}
	}

	public override EvaluationMode GetOutputMode(int outputPosition)
	{
		return EvaluationMode.Push;
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		return EvaluationMode.Push;
	}

	public override bool AddQueueListener(IQueueListener listener)
	{
		queueListener = listener;
		return true;
	}
}
