using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("QueryRouter", MinInputCount = 1, MaxInputCount = 1)]
[Serializable]
public class QueryRouterOperator : QueryPipelineTimedOperatorBase<QueryRouterOperator>, ITransformationBasedOperator
{
	internal const string DefaultQueryIdFieldName = "Id";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultResultFieldName = "QueryRouterResult";

	internal const string DefaultProviderFlowResultFieldName = "result";

	[Property(Name = "queryIdFieldName", DefaultValue = "Id")]
	public string QueryIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "resultFieldName", DefaultValue = "QueryRouterResult")]
	public string ResultFieldName { get; set; }

	[Property(Name = "providerFlowResultFieldName", DefaultValue = "result")]
	public string ProviderFlowResultFieldName { get; set; }

	public QueryRouterOperator()
	{
		QueryIdFieldName = "Id";
		CorrelationIdFieldName = "CorrelationId";
		SourceIdFieldName = "SourceId";
		ResultFieldName = "QueryRouterResult";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, ResultFieldName, "resultFieldName");
			ValidationUtils.ValidatePropertySet(status, ResultFieldName, "providerFlowResultFieldName");
			ValidationUtils.ValidateFieldDoesNotExist(status, ResultFieldName, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			base.Specification.AddOwn(ResultFieldName, (ITypeDescriptor)(object)BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.StringType, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType), canBeNull: false);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
