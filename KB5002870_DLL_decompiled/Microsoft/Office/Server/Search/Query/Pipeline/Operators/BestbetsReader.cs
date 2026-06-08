using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("BestbetsReader")]
[Serializable]
public class BestbetsReader : QueryPipelineOperatorBase<BestbetsReader>
{
	internal const string DefaultFarmIdFieldName = "FarmId";

	internal const string DefaultPartitionIdFieldName = "PartitionId";

	internal const string DefaultSiteIdFieldName = "SiteId";

	internal const string DefaultWebIdFieldName = "WebId";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultQueryTreeFieldName = "QueryTree";

	internal const string DefaultSearchApplicationIdFieldName = "SearchApplicationId";

	internal const string DefaultTimeZoneIDFieldName = "TimeZoneID";

	internal const string DefaultResultTypesFieldName = "ResultTypes";

	internal const string DefaultResultCollectionFieldName = "ResultCollection";

	internal const string DefaultQueryRulesFieldName = "QueryRules";

	internal const string DefaultQueryTextFieldName = "TextualQueryText";

	internal const string DefaultTokenAnnotationName = "token";

	internal const string DefaultParentCorrelationIdFieldName = "ParentCorrelationId";

	[Property(Name = "queryTreeFieldName", DefaultValue = "QueryTree")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "farmIdFieldName", DefaultValue = "FarmId")]
	public string FarmIdFieldName { get; set; }

	[Property(Name = "partitionIdFieldName", DefaultValue = "PartitionId")]
	public string PartitionIdFieldName { get; set; }

	[Property(Name = "siteIdFieldName", DefaultValue = "SiteId")]
	public string SiteIdFieldName { get; set; }

	[Property(Name = "webIdFieldName", DefaultValue = "WebId")]
	public string WebIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "timeZoneIDFieldName", DefaultValue = "TimeZoneID")]
	public string TimeZoneIDFieldName { get; set; }

	[Property(Name = "resultTypesFieldName", DefaultValue = "ResultTypes")]
	public string ResultTypesFieldName { get; set; }

	[Property(Name = "queryTextFieldName", DefaultValue = "TextualQueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "queryRulesFieldName", DefaultValue = "QueryRules")]
	public string QueryRulesFieldName { get; set; }

	[Property(Name = "resultCollectionFieldName", DefaultValue = "ResultCollection")]
	public string ResultCollectionFieldName { get; set; }

	[Property(Name = "tokenAnnotationName", DefaultValue = "token")]
	public string TokenAnnotationName { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DefaultValue = "ParentCorrelationId")]
	public string ParentCorrelationIdFieldName { get; set; }

	public BestbetsReader()
	{
		QueryTreeFieldName = "QueryTree";
		SiteIdFieldName = "SiteId";
		QueryTextFieldName = "TextualQueryText";
		QueryRulesFieldName = "QueryRules";
		TokenAnnotationName = "token";
		SourceIdFieldName = "SourceId";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, TokenAnnotationName, "tokenAnnotationName");
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, FarmIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SiteIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, WebIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, TimeZoneIDFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextFieldName, (ITypeDescriptor)(object)TextualType.Singleton, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryRulesFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.GuidType), inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ParentCorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			base.Specification.AddOwn(ResultCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
