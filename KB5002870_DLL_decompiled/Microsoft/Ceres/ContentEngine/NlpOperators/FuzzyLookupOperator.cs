using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("FuzzyLookup", MinInputCount = 1, MaxInputCount = 2, MinOutputCount = 1, MaxOutputCount = 1, Description = "Perform a fuzzy lookup on a given text. If annotation ranges are given, their start and end points restrict the positions where dictionary matches can start and end.")]
[Serializable]
public class FuzzyLookupOperator : DictionaryLookupOperatorBase<FuzzyLookupOperator>
{
	internal const string FuzzyNotSupportedForModeMultiple = "Fuzzy matching is not supported for range mode \"MultipleAnnotations\" or \"MultipleWords\".";

	internal const string FuzzyOnlySupportedForComplete = "Fuzzy matching is not supported for match modes other than Complete.";

	internal const string SimilarityThreshholdOutofRange = "Negative values are not allowed.";

	internal const string LimitForFuzzyAnnotationsOutofRange = "Negative values are not allowed.";

	internal const string EditDistanceOutofRange = "Edit distance cannot be negative.";

	[Property(Name = "fuzzyMatchAlgorithm", DisplayName = "Fuzzy matching algorithm to be used for dictionary lookup", Description = "The input length for fuzzy matching must not be longer than 1000", DefaultValue = "\"None\"")]
	public override FuzzyMatchAlgorithm? FuzzyMatchAlgorithm { get; set; }

	[Property(Name = "similarityThreshold", DisplayName = "Threshold for fuzzy matching", DefaultValue = "0.77", Description = "String similarity for fuzzy matching. For more similar matches increase the threshold. Setting threshold to 1 implies exact matching.", Example = "0.7")]
	public override double? SimilarityThreshold { get; set; }

	[Property(Name = "limitForFuzzyAnnotations", DisplayName = "Limit number of fuzzy matches", Description = "The maximal number of fuzzy matches to annotate. Leave this field empty if you want to get all fuzzy matches above the specified threshold.", Example = "10")]
	public override int? LimitForFuzzyAnnotations { get; set; }

	[Property(Name = "editDistanceBoundary", DisplayName = "Used internally to bound the max. edit distance", DefaultValue = "3", Description = "Maximal number of transformations allowed. E.g., matching contoso.con to contoso.com requires 1 transformation.")]
	public override int? EditDistanceBoundary { get; set; }

	protected override string ProducedName => "void";

	public override Edge PrimaryInput
	{
		get
		{
			int inputPositionForUpstream = this.GetInputPositionForUpstream(base.DictionarySource);
			int index = 1 - inputPositionForUpstream;
			return base.Inputs[index];
		}
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		if (inputPosition != base.MainEdgePosition)
		{
			return EvaluationMode.Pull;
		}
		return base.Outputs[0].Mode;
	}

	public FuzzyLookupOperator()
	{
		base.MultipleMatching = false;
		base.CharacterLevelAnchoring = (CharacterLevelAnchoring)2;
		FuzzyMatchAlgorithm = Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.FuzzyMatchAlgorithm.None;
		SimilarityThreshold = 0.77;
		EditDistanceBoundary = 3;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		CheckPropertyDependencies(status);
	}

	private void CheckPropertyDependencies(OperatorStatus status)
	{
		FuzzyMatchAlgorithm? fuzzyMatchAlgorithm = FuzzyMatchAlgorithm;
		if (fuzzyMatchAlgorithm.GetValueOrDefault() != Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.FuzzyMatchAlgorithm.None || !fuzzyMatchAlgorithm.HasValue)
		{
			CheckFuzzyMatchProperties(status);
		}
	}

	private void CheckFuzzyMatchProperties(OperatorStatus status)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (base.MultipleMatching)
		{
			status.AddError("Fuzzy matching is not supported for range mode \"MultipleAnnotations\" or \"MultipleWords\".");
		}
		if ((int)base.CharacterLevelAnchoring != 2)
		{
			status.AddError("Fuzzy matching is not supported for match modes other than Complete.");
		}
		if (SimilarityThreshold < 0.0 || SimilarityThreshold > 1.0)
		{
			status.AddError("Negative values are not allowed.");
		}
		if (EditDistanceBoundary < 0)
		{
			status.AddError("Edit distance cannot be negative.");
		}
		if (LimitForFuzzyAnnotations < 0)
		{
			status.AddError("Negative values are not allowed.");
		}
	}
}
