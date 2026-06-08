using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("LayoutsSelector", MinInputCount = 1, MaxInputCount = 1)]
[Serializable]
public class LayoutsSelectorOperator : QueryPipelineTimedOperatorBase<LayoutsSelectorOperator>, ITransformationBasedOperator
{
	internal const string ResultPropertyName = "resultFieldName";

	internal const string SearchApplicationIdPropertyName = "searchApplicationIdFieldName";

	internal const string CorrelationIdPropertyName = "correlationIdFieldName";

	internal const string DefaultSearchApplicationIdFieldName = "SearchApplicationId";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	[Property(Name = "resultFieldName", DefaultValue = "Result")]
	public string ResultFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	public LayoutsSelectorOperator()
	{
		ResultFieldName = "Result";
		SearchApplicationIdFieldName = "SearchApplicationId";
		CorrelationIdFieldName = "CorrelationId";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, ResultFieldName, "resultFieldName");
			ValidationUtils.ValidatePropertySet(status, SearchApplicationIdFieldName, "searchApplicationIdFieldName");
			ValidationUtils.ValidateTypedInputFieldExistence(status, ResultFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddOwn(ResultFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
