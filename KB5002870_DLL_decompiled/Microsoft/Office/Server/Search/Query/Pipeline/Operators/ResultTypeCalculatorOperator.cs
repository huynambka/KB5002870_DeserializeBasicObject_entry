using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("ResultTypeCalculator", MinInputCount = 2, MaxInputCount = 2, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class ResultTypeCalculatorOperator : TypedOperatorBase<ResultTypeCalculatorOperator>, ITransformationBasedOperator
{
	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultQueryTreeFieldName = "QueryTree";

	internal const string DefaultSearchApplicationIdFieldName = "SearchApplicationId";

	internal const string DefaultTenantIdFieldName = "TenantId";

	internal const string DefaultSiteCollectionIdFieldName = "SiteId";

	internal const string DefaultIndexSystemFieldName = "IndexSystem";

	internal const string DefaultGenerationIdFieldName = "GenerationId";

	internal const string DefaultTimeoutFieldName = "Timeout";

	internal const string MetadataName = "metadataInputFieldName";

	public int MetadataInputPosition = -1;

	public int HitsInputPosition = -1;

	[Property(Name = "queryTreeFieldName", DefaultValue = "QueryTree")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "siteCollectionIdFieldName", DefaultValue = "SiteId")]
	public string SiteCollectionIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", DefaultValue = "IndexSystem")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "generationIdFieldName", DefaultValue = "GenerationId")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "timeoutFieldName", DefaultValue = "Timeout")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "bypassResultTypesFieldName", DefaultValue = "BypassResultTypes")]
	public string BypassResultTypesFieldName { get; set; }

	[Property(Name = "hitHighlightedPropertiesFieldName", DefaultValue = "HitHighlightedProperties")]
	public string HitHighlightedPropertiesFieldName { get; set; }

	[Property(Name = "metadataInputFieldName")]
	public string MetadataInputFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public ResultTypeCalculatorOperator()
	{
		CorrelationIdFieldName = "CorrelationId";
		SourceIdFieldName = "SourceId";
		QueryTreeFieldName = "QueryTree";
		SearchApplicationIdFieldName = "SearchApplicationId";
		BypassResultTypesFieldName = "BypassResultTypes";
		HitHighlightedPropertiesFieldName = "HitHighlightedProperties";
		TenantIdFieldName = "TenantId";
		SiteCollectionIdFieldName = "SiteId";
		IndexSystemFieldName = "IndexSystem";
		GenerationIdFieldName = "GenerationId";
		TimeoutFieldName = "Timeout";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateFieldDoesNotExist(status, "ResultTypeId", inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SiteCollectionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, IndexSystemFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidatePropertySet(status, MetadataInputFieldName, "metadataInputFieldName");
			MetadataInputPosition = this.GetInputPositionForUpstream(MetadataInputFieldName);
			if (MetadataInputPosition == -2)
			{
				status.AddError("Unable to uniquely identify a metadata input edge using the label '" + MetadataInputFieldName + "'", "metadataInputFieldName");
				return;
			}
			if (MetadataInputPosition == -1)
			{
				status.AddError("Unable to find an upstream operator with the label '" + MetadataInputFieldName + "'", "metadataInputFieldName");
				return;
			}
			HitsInputPosition = 1 - MetadataInputPosition;
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[HitsInputPosition].RecordSetType);
			Specification.AddOwn("ResultTypeId", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, canBeNull: false);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
