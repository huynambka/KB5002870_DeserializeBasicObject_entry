using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("SummarizerOperator")]
[Serializable]
public class SummarizerOperator : QueryPipelineOperatorBase<SummarizerOperator>
{
	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "partitionIdFieldName", DefaultValue = "PartitionId")]
	public string PartitionIdFieldName { get; set; }

	[Property(Name = "mergeWithDefaultPartitionFieldName", DefaultValue = "MergeWithDefaultPartition")]
	public string MergeWithDefaultPartitionFieldName { get; set; }

	[Property(Name = "languageFieldName", DefaultValue = "language")]
	public string LanguageFieldName { get; set; }

	[Property(Name = "summaryLengthFieldName", DefaultValue = "SummaryLength")]
	public string SummaryLengthFieldName { get; set; }

	[Property(Name = "maxSnippetLengthFieldName", DefaultValue = "MaxSnippetLength")]
	public string MaxSnippetLengthFieldName { get; set; }

	[Property(Name = "desiredSnippetLengthFieldName", DefaultValue = "DesiredSnippetLength")]
	public string DesiredSnippetLengthFieldName { get; set; }

	[Property(Name = "propertiesToBeHitHighlightedFieldName", DefaultValue = "HitHighlightedProperties")]
	public string PropertiesToBeHitHighlightedFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DefaultValue = "PropertyBag")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "resultTableCollectionFieldName", DefaultValue = "result")]
	public string ResultTableCollectionFieldName { get; set; }

	[Property(Name = "enableOrderingHitHighlightedPropertyFieldName", DefaultValue = "EnableOrderingHitHighlightedProperty")]
	public string EnableOrderingHitHighlightedPropertyFieldName { get; set; }

	[Property(Name = "hitHighlightedMultivaluePropertyLimitFieldName", DefaultValue = "HitHighlightedMultivaluePropertyLimit")]
	public string HitHighlightedMultivaluePropertyLimitFieldName { get; set; }

	[Property(Name = "CultureFieldName", DefaultValue = "Culture")]
	public string CultureFieldName { get; set; }

	[Property(Name = "queryTokenWeight", Description = "Weight of tokens produced by the wordbreaker; only used in query processing. The value should be larger than 0; 1 is the default weight.", DisplayName = "Weight of Tokens Used in Queries")]
	public double QueryTokenWeight { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	public SummarizerOperator()
	{
		QueryTokenWeight = 1.0;
		CorrelationIdFieldName = "CorrelationId";
		CultureFieldName = "Culture";
		EnableOrderingHitHighlightedPropertyFieldName = "EnableOrderingHitHighlightedProperty";
		HitHighlightedMultivaluePropertyLimitFieldName = "HitHighlightedMultivaluePropertyLimit";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, MergeWithDefaultPartitionFieldName, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, LanguageFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SummaryLengthFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, MaxSnippetLengthFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, DesiredSnippetLengthFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertiesToBeHitHighlightedFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ResultTableCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CultureFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
