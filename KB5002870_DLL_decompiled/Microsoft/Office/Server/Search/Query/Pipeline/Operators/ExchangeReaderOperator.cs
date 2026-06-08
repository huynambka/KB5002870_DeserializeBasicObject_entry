using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("ExchangeReader")]
[Serializable]
public class ExchangeReaderOperator : QueryPipelineOperatorBase<ExchangeReaderOperator>
{
	internal const string DefaultQueryTextFieldName = "QueryText";

	internal const string DefaultTimeZoneIDFieldName = "TimeZoneID";

	internal const string DefaultSearchApplicationIdFieldName = "SearchApplicationId";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultRefinementFiltersFieldName = "RefinementFilters";

	internal const string DefaultPropertyBagFieldName = "PropertyBag";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultTrimDuplicatesFieldName = "TrimDuplicates";

	internal const string DefaultLocaleFieldName = "Locale";

	internal const string DefaultPartitionIdFieldName = "PartitionId";

	internal const string DefaultRowLimitFieldName = "RowLimit";

	internal const string DefaultStartRowFieldName = "StartRow";

	internal const string DefaultSiteIdFieldName = "SiteId";

	internal const string DefaultResultCollectionFieldName = "Result";

	[Property(Name = "queryTextFieldName", DefaultValue = "QueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "timeZoneIDFieldName", DefaultValue = "TimeZoneID")]
	public string TimeZoneIDFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "refinementFiltersFieldName", DefaultValue = "RefinementFilters")]
	public string RefinementFiltersFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DefaultValue = "PropertyBag")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "trimDuplicatesFieldName", DefaultValue = "TrimDuplicates")]
	public string TrimDuplicatesFieldName { get; set; }

	[Property(Name = "localeFieldName", DefaultValue = "Locale")]
	public string LocaleFieldName { get; set; }

	[Property(Name = "partitionIdFieldName", DefaultValue = "PartitionId")]
	public string PartitionIdFieldName { get; set; }

	[Property(Name = "rowLimitFieldName", DefaultValue = "RowLimit")]
	public string RowLimitFieldName { get; set; }

	[Property(Name = "startRowFieldName", DefaultValue = "StartRow")]
	public string StartRowFieldName { get; set; }

	[Property(Name = "siteIdFieldName", DefaultValue = "SiteId")]
	public string SiteIdFieldName { get; set; }

	[Property(Name = "resultCollectionFieldName", DefaultValue = "Result")]
	public string ResultCollectionFieldName { get; set; }

	public ExchangeReaderOperator()
	{
		QueryTextFieldName = "QueryText";
		SearchApplicationIdFieldName = "SearchApplicationId";
		CorrelationIdFieldName = "CorrelationId";
		TimeZoneIDFieldName = "TimeZoneID";
		RefinementFiltersFieldName = "RefinementFilters";
		PropertyBagFieldName = "PropertyBag";
		SourceIdFieldName = "SourceId";
		TrimDuplicatesFieldName = "TrimDuplicates";
		LocaleFieldName = "Locale";
		PartitionIdFieldName = "PartitionId";
		RowLimitFieldName = "RowLimit";
		StartRowFieldName = "StartRow";
		SiteIdFieldName = "SiteId";
		ResultCollectionFieldName = "Result";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, TimeZoneIDFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, RowLimitFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, StartRowFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			base.Specification.AddOwn(ResultCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
