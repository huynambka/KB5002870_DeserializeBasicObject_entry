using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("ResultTableCollectionGenerator", MinInputCount = 1, MaxInputCount = int.MaxValue)]
[Serializable]
public class ResultTableCollectionGeneratorOperator : TypedOperatorBase<ResultTableCollectionGeneratorOperator>, ITransformationBasedOperator
{
	private const string MetadataName = "metadataInputName";

	private const string InputToTableTypeMapName = "inputToTableTypeMap";

	private const string ResultTableCollectionName = "resultTableCollectionFieldName";

	private const string SearchTermsName = "searchTermsFieldName";

	private const string QuerySuggestionName = "querySuggestionFieldName";

	private const string ExtraRefinersFieldPropertyName = "extraRefinersFieldName";

	private const string DefaultWasGroupRestrictedFieldName = "WasGroupRestricted";

	private TransformationSpecification transformation;

	[Property(Name = "searchTermsFieldName", DefaultValue = "SearchTerms")]
	public string SearchTermsFieldName { get; set; }

	[Property(Name = "querySuggestionFieldName")]
	public string QuerySuggestionFieldName { get; set; }

	[Property(Name = "metadataInputName")]
	public string MetadataInputName { get; set; }

	[Property(Name = "resultTableCollectionFieldName", DefaultValue = "result")]
	public string ResultTableCollectionFieldName { get; set; }

	[Property(Name = "inputToTableTypeMap")]
	public IDictionary<string, string> InputToTableTypeMap { get; set; }

	[Property(Name = "extraRefinersFieldName")]
	public string ExtraRefinersFieldName { get; set; }

	[Property(Name = "wasGroupRestrictedFieldName", DefaultValue = "WasGroupRestricted")]
	public string WasGroupRestrictedFieldName { get; set; }

	[Property(Name = "filteredProperties")]
	public IList<string> FilteredProperties { get; set; }

	[Property(Name = "bypassResultTypesFieldName")]
	public string BypassResultTypesFieldName { get; set; }

	public TransformationSpecification Specification => transformation;

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidatePropertySet(status, MetadataInputName, "metadataInputName");
		ValidationUtils.ValidatePropertySet(status, ResultTableCollectionFieldName, "resultTableCollectionFieldName");
		ValidationUtils.ValidatePropertySet(status, InputToTableTypeMap, "inputToTableTypeMap");
		if (ExtraRefinersFieldName != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, ExtraRefinersFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		}
		int inputPositionForUpstream = this.GetInputPositionForUpstream(MetadataInputName);
		switch (inputPositionForUpstream)
		{
		case -2:
			status.AddError("Unable to uniquely identify a metadata input edge using the label '" + MetadataInputName + "'", "metadataInputName");
			return;
		case -1:
			status.AddError("Unable to find an upstream operator with the label '" + MetadataInputName + "'", "metadataInputName");
			break;
		}
		foreach (KeyValuePair<string, string> item in InputToTableTypeMap)
		{
			int inputPositionForUpstream2 = this.GetInputPositionForUpstream(item.Key);
			if (inputPositionForUpstream2 == -2)
			{
				status.AddError("Unable to uniquely identify an input edge using the label '" + item.Key + "'", "inputToTableTypeMap");
				return;
			}
			if (inputPositionForUpstream == -1)
			{
				status.AddError("Unable to find an upstream operator with the label '" + item.Key + "'", "inputToTableTypeMap");
			}
		}
		transformation = new TransformationSpecification();
		transformation.AddAll(0, inputEdges[inputPositionForUpstream].RecordSetType);
		transformation.AddOwn(ResultTableCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
		status.SetSingleOutput(transformation.MakeOutputType());
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		return EvaluationMode.Pull;
	}

	public override EvaluationMode GetOutputMode(int outputPosition)
	{
		return EvaluationMode.Pull;
	}
}
