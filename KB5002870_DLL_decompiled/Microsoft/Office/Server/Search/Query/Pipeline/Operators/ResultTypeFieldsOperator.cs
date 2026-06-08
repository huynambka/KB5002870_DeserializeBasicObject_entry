using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("ResultTypeFields", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class ResultTypeFieldsOperator : TypedOperatorBase<ResultTypeFieldsOperator>, ITransformationBasedOperator
{
	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultBypassResultTypesFieldName = "BypassResultTypes";

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "bypassResultTypesFieldName", DefaultValue = "BypassResultTypes")]
	public string BypassResultTypesFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public ResultTypeFieldsOperator()
	{
		CorrelationIdFieldName = "CorrelationId";
		SourceIdFieldName = "SourceId";
		BypassResultTypesFieldName = "BypassResultTypes";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
