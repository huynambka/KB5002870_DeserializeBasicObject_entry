using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("QLogStatsReader", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class QLogStatsReaderOperator : TypedOperatorBase<QLogStatsReaderOperator>, ITransformationBasedOperator
{
	internal const string DefaultQueryTextFieldName = "TextualQueryText";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultFarmIdFieldName = "FarmId";

	internal const string DefaultPartitionIdFieldName = "PartitionId";

	internal const string DefaultSiteIdFieldName = "SiteId";

	internal const string DefaultWebIdFieldName = "WebId";

	internal const string DefaultLanguageFieldName = "language";

	internal int DefaultMaxQueryTextLength = 1023;

	[Property(Name = "farmIdFieldName", DefaultValue = "FarmId")]
	public string FarmIdFieldName { get; set; }

	[Property(Name = "partitionIdFieldName", DefaultValue = "PartitionId")]
	public string PartitionIdFieldName { get; set; }

	[Property(Name = "siteIdFieldName", DefaultValue = "SiteId")]
	public string SiteIdFieldName { get; set; }

	[Property(Name = "webIdFieldName", DefaultValue = "WebId")]
	public string WebIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SorceIdFieldName { get; set; }

	[Property(Name = "queryTextFieldName", DefaultValue = "TextualQueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "languageFieldName", DefaultValue = "language")]
	public string LanguageFieldName { get; set; }

	[Property(Name = "maxQueryTextLength", DefaultValue = "1023")]
	[Validate(FieldType = "Int32", Mandatory = false)]
	public int? MaxQueryTextLength { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public QLogStatsReaderOperator()
	{
		QueryTextFieldName = "TextualQueryText";
		SorceIdFieldName = "SourceId";
		FarmIdFieldName = "FarmId";
		PartitionIdFieldName = "PartitionId";
		SiteIdFieldName = "SiteId";
		WebIdFieldName = "WebId";
		LanguageFieldName = "language";
		MaxQueryTextLength = DefaultMaxQueryTextLength;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, "CorrelationId", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SorceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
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
