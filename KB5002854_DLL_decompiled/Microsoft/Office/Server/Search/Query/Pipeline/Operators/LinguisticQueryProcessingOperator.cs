using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("LinguisticQueryProcessing")]
[Serializable]
public sealed class LinguisticQueryProcessingOperator : QueryPipelineOperatorBase<LinguisticQueryProcessingOperator>
{
	private static readonly string ComponentName = typeof(LinguisticQueryProcessingOperator).FullName;

	[NonSerialized]
	private QueryPipelineComponent queryPipelineComponent;

	[Property(Name = "querySpellingCorrectionSuggestionThreshold", DisplayName = "Query spelling correction suggestion threshold", Description = "The threshold for query suggestions to be considered; an integer between 1 and 255.", Example = "querySpellingCorrectionSuggestionThreshold=\"180\"")]
	[Validate(FieldType = "Int32", Mandatory = true)]
	public int? QuerySpellingCorrectionSuggestionThreshold { get; set; }

	[Property(Name = "querySpellingCorrectionTokenLimit", DisplayName = "Query spelling correction token limit", Description = "The maximum length of queries (in tokens) to consider for spelling correction.", Example = "querySpellingCorrectionTokenLimit=\"100\"")]
	[Validate(FieldType = "Int32", Mandatory = true)]
	public int? QuerySpellingCorrectionTokenLimit { get; set; }

	[Property(Name = "querySpellingCorrectionDictionaryCoefficient", DisplayName = "Query spelling correction dictionary coefficient", Description = "The coefficient with which the frequencies in the spelling dictionary are multiplied.", Example = "querySpellingCorrectionDictionaryCoefficient=\"6.0\"")]
	[Validate(FieldType = "Double", Mandatory = true)]
	public double? QuerySpellingCorrectionDictionaryCoefficient { get; set; }

	[Property(Name = "languageField", DisplayName = "Language Field", Description = "The field containing the language/culture info.", Example = "languageField=\"language\"")]
	[Validate(FieldType = "String", Mandatory = true)]
	public string LanguageField { get; set; }

	[Property(Name = "stemWeight", Description = "Weight of stems produced by the stemmer. The value should be larger than 0; 1 is the default weight.", DisplayName = "Weight of stems produced by the stemmer.")]
	[Validate(FieldType = "Double", Mandatory = true)]
	public double? StemWeight { get; set; }

	[Property(Name = "synonymWeight", Description = "Weight of synonyms produced by the thesaurus lookup. The value should be larger than 0; 1 is the default weight.", DisplayName = "Weight of synonyms produced by the thesaurus lookup.")]
	[Validate(FieldType = "Double", Mandatory = true)]
	public double? SynonymWeight { get; set; }

	internal QueryPipelineComponent QueryPipelineComponent
	{
		private get
		{
			return queryPipelineComponent;
		}
		set
		{
			queryPipelineComponent = value;
		}
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199950u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, ComponentName + " : LinguisticQueryProcessingOperator: OnDuplicate");
		}
		LinguisticQueryProcessingOperator linguisticQueryProcessingOperator = (LinguisticQueryProcessingOperator)copy;
		linguisticQueryProcessingOperator.QueryPipelineComponent = QueryPipelineComponent;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199951u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, ComponentName + " : LinguisticQueryProcessingOperator: ValidateAndType! TokenCountLimit={0}", new object[1] { QuerySpellingCorrectionTokenLimit });
		}
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges);
		LinguisticQueryProcessingExecutorDescriptor linguisticQueryProcessingExecutorDescriptor = new LinguisticQueryProcessingExecutorDescriptor(inputEdges[0].RecordSetType);
		linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionSuggestionThreshold = QuerySpellingCorrectionSuggestionThreshold ?? 0;
		linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionTokenLimit = QuerySpellingCorrectionTokenLimit ?? 0;
		linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionDictionaryCoefficient = QuerySpellingCorrectionDictionaryCoefficient ?? 0.0;
		linguisticQueryProcessingExecutorDescriptor.StemWeight = StemWeight ?? 0.0;
		linguisticQueryProcessingExecutorDescriptor.SynonymWeight = SynonymWeight ?? 0.0;
		linguisticQueryProcessingExecutorDescriptor.LanguageField = LanguageField;
		LinguisticQueryProcessingExecutorDescriptor linguisticQueryProcessingExecutorDescriptor2 = linguisticQueryProcessingExecutorDescriptor;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2168342u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": ValidateAndType: Descriptor = " + linguisticQueryProcessingExecutorDescriptor2);
		}
		QueryPipelineFlowExecutor executorForOperator = QueryPipelineComponent.GetExecutorForOperator("LinguisticQueryProcessingExecutor", (FlowExecutorDescriptor)(object)linguisticQueryProcessingExecutorDescriptor2, base.Owner.Name);
		executorForOperator.ValidateAndType(status);
		QueryPipelineComponent.ReleaseExecutorForOperator("LinguisticQueryProcessingExecutor", executorForOperator);
	}
}
