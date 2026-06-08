using System.IO;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public interface ICompletionParameters
{
	CompletionSourceType Type { get; set; }

	string Name { get; set; }

	Stream Stream { get; set; }

	int MaxEditDistance { get; set; }

	double SimilarityThreshold { get; set; }

	int ExactPrefixLength { get; set; }

	int ScoreThreshold { get; set; }

	IThresholdTimer ThresholdTimer { get; set; }
}
