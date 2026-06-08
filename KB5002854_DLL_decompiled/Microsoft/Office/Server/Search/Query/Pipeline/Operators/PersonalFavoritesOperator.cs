using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("PersonalFavoritesOperator", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class PersonalFavoritesOperator : QueryPipelineOperatorBase<PersonalFavoritesOperator>, ITransformationBasedOperator
{
	internal const string DefaultQueryTextFieldName = "QueryText";

	internal const string DefaultEnableStemmingFieldName = "EnableStemming";

	internal const string DefaultCultureFieldName = "Culture";

	internal const string DefaultResultTypesFieldName = "ResultTypes";

	internal const string DefaultResultCollectionFieldName = "ResultCollection";

	internal const string DefaultPartitionIdFieldName = "PartitionId";

	internal const string DefaultSiteIdFieldName = "SiteId";

	internal const string DefaultWebIdFieldName = "WebId";

	internal const string DefaultParentCorrelationIdFieldName = "ParentCorrelationId";

	internal const string DefaultPropertyBagFieldName = "PropertyBag";

	[Property(Name = "QueryTextFieldName", DefaultValue = "QueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "EnableStemmingFieldName", DefaultValue = "EnableStemming")]
	public string EnableStemmingFieldName { get; set; }

	[Property(Name = "CultureFieldName", DefaultValue = "Culture")]
	public string CultureFieldName { get; set; }

	[Property(Name = "resultTypesFieldName", DefaultValue = "ResultTypes")]
	public string ResultTypesFieldName { get; set; }

	[Property(Name = "resultCollectionFieldName", DefaultValue = "ResultCollection")]
	public string ResultCollectionFieldName { get; set; }

	[Property(Name = "partitionIdFieldName", DefaultValue = "PartitionId")]
	public string PartitionIdFieldName { get; set; }

	[Property(Name = "siteIdFieldName", DefaultValue = "SiteId")]
	public string SiteIdFieldName { get; set; }

	[Property(Name = "webIdFieldName", DefaultValue = "WebId")]
	public string WebIdFieldName { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DefaultValue = "ParentCorrelationId")]
	public string ParentCorrelationIdFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DefaultValue = "PropertyBag")]
	public string PropertyBagFieldName { get; set; }

	public PersonalFavoritesOperator()
	{
		QueryTextFieldName = "QueryText";
		EnableStemmingFieldName = "EnableStemming";
		CultureFieldName = "Culture";
		ResultTypesFieldName = "ResultTypes";
		ResultCollectionFieldName = "ResultCollection";
		PartitionIdFieldName = "PartitionId";
		SiteIdFieldName = "SiteId";
		WebIdFieldName = "WebId";
		ParentCorrelationIdFieldName = "ParentCorrelationId";
		PropertyBagFieldName = "PropertyBag";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, ResultCollectionFieldName, ResultCollectionFieldName);
			ValidationUtils.ValidateFieldDoesNotExist(status, ResultCollectionFieldName, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, EnableStemmingFieldName, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CultureFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ResultTypesFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ParentCorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, WebIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SiteIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			base.Specification.AddOwn(ResultCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
