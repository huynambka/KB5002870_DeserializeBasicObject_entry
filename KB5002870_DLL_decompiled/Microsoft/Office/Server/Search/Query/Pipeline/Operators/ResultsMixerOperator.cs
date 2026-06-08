using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("ResultsMixer", MinInputCount = 1, MaxInputCount = 1)]
[Serializable]
public class ResultsMixerOperator : QueryPipelineTimedOperatorBase<ResultsMixerOperator>, ITransformationBasedOperator
{
	internal const string DefaultQueryRouterResultFieldName = "QueryRouterResult";

	internal const string DefaultResultFieldName = "Result";

	internal const string DefaultRowLimitFieldName = "RowLimit";

	[Property(Name = "queryRouterResultFieldName", DefaultValue = "QueryRouterResult")]
	public string QueryRouterResultFieldName { get; set; }

	[Property(Name = "resultFieldName", DefaultValue = "Result")]
	public string ResultFieldName { get; set; }

	[Property(Name = "rowLimitFieldName", DefaultValue = "RowLimit")]
	public string RowLimitFieldName { get; set; }

	public ResultsMixerOperator()
	{
		QueryRouterResultFieldName = "QueryRouterResult";
		ResultFieldName = "Result";
		RowLimitFieldName = "RowLimit";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, ResultFieldName, "resultFieldName");
			ValidationUtils.ValidateFieldDoesNotExist(status, ResultFieldName, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryRouterResultFieldName, (ITypeDescriptor)(object)BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.StringType, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType), inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			base.Specification.AddOwn(ResultFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
