using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("QueryTransformer", MinInputCount = 1, MaxInputCount = 1)]
[Serializable]
public class QueryTransformOperator : QueryPipelineTimedOperatorBase<QueryTransformOperator>, ITransformationBasedOperator
{
	internal const string DefaultQueryTextFieldName = "TextualQueryText";

	internal const string DefaultQueryIdFieldName = "Id";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultSourceIdFieldName = "SourceId";

	[Property(Name = "queryTextFieldName", DefaultValue = "TextualQueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "queryIdFieldName", DefaultValue = "Id")]
	public string QueryIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	public QueryTransformOperator()
	{
		QueryTextFieldName = "TextualQueryText";
		QueryIdFieldName = "Id";
		CorrelationIdFieldName = "CorrelationId";
		SourceIdFieldName = "SourceId";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextFieldName, (ITypeDescriptor)(object)TextualType.Singleton, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
