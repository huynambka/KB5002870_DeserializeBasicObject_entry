using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("AcronymDefinitionQueryModifierOperator")]
[Serializable]
public class AcronymDefinitionQueryModifierOperator : QueryPipelineOperatorBase<AcronymDefinitionQueryModifierOperator>
{
	internal const string DefaultQueryFieldName = "Query";

	internal const string DefaultRowLimitFieldName = "RowLimit";

	internal const string DefaultSelectPropertiesFieldName = "SelectProperties";

	internal const string DefaultAcronymPropertyName = "acronymaggre";

	internal const string DefaultAcronymExpansionPropertyName = "acronymexpansionaggre";

	internal const string DefaultDefinitionPropertyName = "defaggre";

	internal const string DefaultDefinitionContentPropertyName = "definitioncontentaggre";

	internal const string DefaultPathPropertyName = "path";

	[Property(Name = "queryFieldName", DefaultValue = "Query")]
	public string QueryFieldName { get; set; }

	[Property(Name = "rowLimitFieldName", DefaultValue = "RowLimit")]
	public string RowLimitFieldName { get; set; }

	[Property(Name = "selectPropertiesFieldName", DefaultValue = "SelectProperties")]
	public string SelectPropertiesFieldName { get; set; }

	[Property(Name = "acronymPropertyName", DefaultValue = "acronymaggre")]
	public string AcronymPropertyName { get; set; }

	[Property(Name = "acronymExpansionPropertyName", DefaultValue = "acronymexpansionaggre")]
	public string AcronymExpansionPropertyName { get; set; }

	[Property(Name = "definitionPropertyName", DefaultValue = "defaggre")]
	public string DefinitionPropertyName { get; set; }

	[Property(Name = "definitionContentPropertyName", DefaultValue = "definitioncontentaggre")]
	public string DefinitionContentPropertyName { get; set; }

	[Property(Name = "pathPropertyName", DefaultValue = "path")]
	public string PathPropertyName { get; set; }

	public AcronymDefinitionQueryModifierOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidatePropertySet(status, PathPropertyName, "pathPropertyName");
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, RowLimitFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SelectPropertiesFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
