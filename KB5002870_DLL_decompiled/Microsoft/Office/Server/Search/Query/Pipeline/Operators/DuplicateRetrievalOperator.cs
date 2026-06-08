using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("DuplicateRetrieval")]
[Serializable]
public class DuplicateRetrievalOperator : QueryPipelineOperatorBase<DuplicateRetrievalOperator>
{
	internal const string DefaultQueryTreeFieldName = "QueryTree";

	internal const string DefaultDuplicatesQueryFieldName = "DuplicatesQuery";

	internal const string DefaultCollapseSpecificationFieldName = "CollapseSpecification";

	internal const string DefaultTrimDuplicatesIncludeIdFieldName = "TrimDuplicatesIncludeId";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultTenantIdFieldName = "TenantId";

	internal const string DefaultIndexSystemFieldName = "IndexSystem";

	internal const string DefaultSearchApplicationIdFieldName = "SearchApplicationId";

	internal const string DefaultLanguageFieldName = "language";

	[Property(Name = "queryTreeFieldName", DefaultValue = "QueryTree")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "duplicatesQueryFieldName", DefaultValue = "DuplicatesQuery")]
	public string DuplicatesQueryFieldName { get; set; }

	[Property(Name = "collapseSpecificationFieldName", DefaultValue = "CollapseSpecification")]
	public string CollapseSpecificationFieldName { get; set; }

	[Property(Name = "trimDuplicatesIncludeIdFieldName", DefaultValue = "TrimDuplicatesIncludeId")]
	public string TrimDuplicatesIncludeIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", DefaultValue = "IndexSystem")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "languageField", DefaultValue = "language")]
	public string LanguageField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, DuplicatesQueryFieldName, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, TrimDuplicatesIncludeIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, IndexSystemFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, LanguageField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
