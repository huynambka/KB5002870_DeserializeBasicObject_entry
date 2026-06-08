using System.IO;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class CompletionParameters
{
	public CompletionSourceType Type { get; set; }

	public string Name { get; set; }

	public Stream Stream { get; set; }

	public int MaxEditDistance { get; set; }

	public double SimilarityThreshold { get; set; }

	public int ExcactPrefixLength { get; set; }

	public int ScoreThreshold { get; set; }

	public IThresholdTimer ThresholdTimer { get; set; }
}
