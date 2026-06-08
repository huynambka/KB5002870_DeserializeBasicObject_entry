using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("ContentAlignmentFilter")]
[Serializable]
public class ContentAlignmentFilterOperator : TypedOperatorBase<ContentAlignmentFilterOperator>
{
	[Property(Name = "termsPerTenantField", DisplayName = "_TermsPerTenantField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TermsPerTenantField { get; set; }

	[Property(Name = "scoreThresholdField", DisplayName = "_ScoreThresholdField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string ScoreThresholdField { get; set; }

	[Property(Name = "frequencyThresholdField", DisplayName = "_FrequencyThresholdField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string FrequencyThresholdField { get; set; }

	[Property(Name = "tenantIdField", DisplayName = "Tenant_IdField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TenantIdField { get; set; }

	[Property(Name = "frequencyField", DisplayName = "_FrequencyField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string FrequencyField { get; set; }

	[Property(Name = "termField", DisplayName = "Term_Field")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TermField { get; set; }

	[Property(Name = "querySpellingCorrectionSuggestionThreshold", DefaultValue = "180", DisplayName = "Query Spelling Correction Suggestion Threshold")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public int QuerySpellingCorrectionSuggestionThreshold { get; set; }

	[Property(Name = "querySpellingCorrectionDictionaryCoefficient", DefaultValue = "6.0", DisplayName = "Query Spelling Correction Dictionary Coefficient")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public double QuerySpellingCorrectionDictionaryCoefficient { get; set; }

	[Property(Name = "correlationId", DisplayName = "Correlation ID")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CorrelationId { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		if (CorrelationId == null)
		{
			CorrelationId = string.Empty;
		}
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges);
			if (status != null && inputEdges != null && status.Status != ValidationStatus.Error)
			{
				status.SetSingleOutput(inputEdges[0].RecordSetType);
			}
		}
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
