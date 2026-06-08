using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("QueryClassifier", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class QueryClassifierOperator : TypedOperatorBase<QueryClassifierOperator>, ITransformationBasedOperator
{
	internal const string DefaultQueryTextFieldName = "TextualQueryText";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultFarmIdFieldName = "FarmId";

	internal const string DefaultPartitionIdFieldName = "PartitionId";

	internal const string DefaultSiteIdFieldName = "SiteId";

	internal const string DefaultWebIdFieldName = "WebId";

	internal const string DefaultLanguageFieldName = "language";

	internal const string DefaultTokenAnnotationName = "token";

	internal const string DefaultEntityAnnotationName = "entity";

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

	[Property(Name = "queryTextFieldName", DefaultValue = "TextualQueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "tokenAnnotationName", DefaultValue = "token")]
	public string TokenAnnotationName { get; set; }

	[Property(Name = "entityAnnotationName", DefaultValue = "entity")]
	public string EntityAnnotationName { get; set; }

	[Property(Name = "languageFieldName", DefaultValue = "language")]
	public string LanguageFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public QueryClassifierOperator()
	{
		QueryTextFieldName = "TextualQueryText";
		TokenAnnotationName = "token";
		EntityAnnotationName = "entity";
		SourceIdFieldName = "SourceId";
		FarmIdFieldName = "FarmId";
		PartitionIdFieldName = "PartitionId";
		SiteIdFieldName = "SiteId";
		WebIdFieldName = "WebId";
		LanguageFieldName = "language";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, TokenAnnotationName, "tokenAnnotationName");
			ValidationUtils.ValidatePropertySet(status, EntityAnnotationName, "entityAnnotationName");
			ValidationUtils.ValidateTypedInputFieldExistence(status, "CorrelationId", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextFieldName, (ITypeDescriptor)(object)TextualType.Singleton, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, FarmIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SiteIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, WebIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, LanguageFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
