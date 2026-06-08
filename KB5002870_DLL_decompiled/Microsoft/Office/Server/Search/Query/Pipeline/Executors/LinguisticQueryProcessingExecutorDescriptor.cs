using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Engine.Executor;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

public class LinguisticQueryProcessingExecutorDescriptor : FlowExecutorDescriptor
{
	public int QuerySpellingCorrectionSuggestionThreshold { get; set; }

	public int QuerySpellingCorrectionTokenLimit { get; set; }

	public double QuerySpellingCorrectionDictionaryCoefficient { get; set; }

	public double StemWeight { get; set; }

	public double SynonymWeight { get; set; }

	internal string LanguageField { get; set; }

	internal bool DisableQuerySuggestion { get; set; }

	public LinguisticQueryProcessingExecutorDescriptor(IRecordSetTypeDescriptor inputDescriptor)
		: base(inputDescriptor)
	{
	}

	protected override bool InternalEquals(FlowExecutorDescriptor other)
	{
		if (!(other is LinguisticQueryProcessingExecutorDescriptor linguisticQueryProcessingExecutorDescriptor))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionSuggestionThreshold == QuerySpellingCorrectionSuggestionThreshold && linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionTokenLimit == QuerySpellingCorrectionTokenLimit && linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionDictionaryCoefficient.Equals(QuerySpellingCorrectionDictionaryCoefficient) && linguisticQueryProcessingExecutorDescriptor.StemWeight.Equals(StemWeight) && linguisticQueryProcessingExecutorDescriptor.SynonymWeight.Equals(SynonymWeight) && linguisticQueryProcessingExecutorDescriptor.LanguageField.Equals(LanguageField))
		{
			return linguisticQueryProcessingExecutorDescriptor.DisableQuerySuggestion == DisableQuerySuggestion;
		}
		return false;
	}

	protected override int GetInternalHashCode()
	{
		int querySpellingCorrectionSuggestionThreshold = QuerySpellingCorrectionSuggestionThreshold;
		querySpellingCorrectionSuggestionThreshold = (querySpellingCorrectionSuggestionThreshold * 397) ^ QuerySpellingCorrectionTokenLimit;
		querySpellingCorrectionSuggestionThreshold = (querySpellingCorrectionSuggestionThreshold * 397) ^ QuerySpellingCorrectionDictionaryCoefficient.GetHashCode();
		querySpellingCorrectionSuggestionThreshold = (querySpellingCorrectionSuggestionThreshold * 397) ^ StemWeight.GetHashCode();
		querySpellingCorrectionSuggestionThreshold = (querySpellingCorrectionSuggestionThreshold * 397) ^ SynonymWeight.GetHashCode();
		querySpellingCorrectionSuggestionThreshold = (querySpellingCorrectionSuggestionThreshold * 397) ^ LanguageField.GetHashCode();
		querySpellingCorrectionSuggestionThreshold = (querySpellingCorrectionSuggestionThreshold * 397) ^ DisableQuerySuggestion.GetHashCode();
		if (querySpellingCorrectionSuggestionThreshold == 0)
		{
			querySpellingCorrectionSuggestionThreshold = 1;
		}
		return querySpellingCorrectionSuggestionThreshold;
	}

	public override string ToString()
	{
		return "LinguisticQueryProcessingExecutorDescriptor { QuerySpellingCorrectionSuggestionThreshold = " + QuerySpellingCorrectionSuggestionThreshold + ", QuerySpellingCorrectionTokenLimit = " + QuerySpellingCorrectionTokenLimit + ", QuerySpellingCorrectionDictionaryCoefficient = " + QuerySpellingCorrectionDictionaryCoefficient + ", StemWeight = " + StemWeight + ", SynonymWeight = " + SynonymWeight + ", LanguageField = " + LanguageField + ", DisableQuerySuggestion = " + DisableQuerySuggestion + " }";
	}
}
