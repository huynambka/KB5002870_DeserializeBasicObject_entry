using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("AcronymDefinitionDedupOperator")]
[Serializable]
public class AcronymDefinitionDedupOperator : QueryPipelineOperatorBase<AcronymDefinitionDedupOperator>
{
	internal const string DefaultQueryFieldName = "Query";

	internal const string DefaultResultCollectionFieldName = "ResultCollection";

	internal const string DefaultResultTypesFieldName = "ResultTypes";

	internal const string DefaultPathFieldName = "path";

	internal const string DefaultAcronymFieldName = "acronymaggre";

	internal const string DefaultAcronymExpansionFieldName = "acronymexpansionaggre";

	internal const string DefaultDefinitionFieldName = "defaggre";

	internal const string DefaultDefinitionContentFieldName = "definitioncontentaggre";

	[Property(Name = "queryFieldName", DefaultValue = "Query")]
	public string QueryFieldName { get; set; }

	[Property(Name = "resultCollectionFieldName", DefaultValue = "ResultCollection")]
	public string ResultCollectionFieldName { get; set; }

	[Property(Name = "pathFieldName", DefaultValue = "path")]
	public string PathFieldName { get; set; }

	[Property(Name = "acronymFieldName", DefaultValue = "acronymaggre")]
	public string AcronymFieldName { get; set; }

	[Property(Name = "acronymExpansionFieldName", DefaultValue = "acronymexpansionaggre")]
	public string AcronymExpansionFieldName { get; set; }

	[Property(Name = "definitionFieldName", DefaultValue = "defaggre")]
	public string DefinitionFieldName { get; set; }

	[Property(Name = "definitionContentFieldName", DefaultValue = "definitioncontentaggre")]
	public string DefinitionContentFieldName { get; set; }

	public AcronymDefinitionDedupOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, ResultCollectionFieldName, "resultCollectionFieldName");
			ValidationUtils.ValidatePropertySet(status, AcronymFieldName, "acronymFieldName");
			ValidationUtils.ValidatePropertySet(status, AcronymExpansionFieldName, "acronymExpansionFieldName");
			ValidationUtils.ValidatePropertySet(status, DefinitionFieldName, "definitionFieldName");
			ValidationUtils.ValidatePropertySet(status, DefinitionContentFieldName, "definitionContentFieldName");
			ValidationUtils.ValidatePropertySet(status, PathFieldName, "pathFieldName");
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
