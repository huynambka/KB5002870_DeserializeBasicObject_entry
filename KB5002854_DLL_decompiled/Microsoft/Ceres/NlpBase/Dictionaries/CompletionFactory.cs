using System;
using System.IO;
using System.Reflection;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public sealed class CompletionFactory
{
	private static readonly CompletionFactory Singleton = new CompletionFactory();

	public static CompletionFactory Instance => Singleton;

	private CompletionFactory()
	{
	}

	public ICompletion Get(CompletionSourceType type, AssemblyName assemblyName, int maximumEditDistance, double minimalSimilarity, int exactPrefixLength, int scoreThreshold = 180)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 16)
		{
			return (ICompletion)(object)new MultiWordCompletionProducer(type, assemblyName, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
		}
		if ((int)type == 256)
		{
			return (ICompletion)(object)new FastTraversableSingleCompletionProducer(type, assemblyName, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
		}
		return (ICompletion)(object)new StringCompletionProducer(type, assemblyName, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
	}

	public ICompletion Get(CompletionSourceType type, string dictionaryName, Stream dictionaryStream, int maximumEditDistance, double minimalSimilarity, int exactPrefixLength, int scoreThreshold = 180)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)type == 256)
			{
				return (ICompletion)(object)new FastTraversableSingleCompletionProducer(type, dictionaryName, dictionaryStream, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
			}
			return (ICompletion)(object)new StringCompletionProducer(type, dictionaryName, dictionaryStream, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4532192u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Could not load zip archive '{0}' from stream: {1}", new object[2] { dictionaryName, ex.Message });
			return null;
		}
	}

	internal ICompletion Get(CompletionSourceType type, string name, IStringDictionary dictionary, int maximumEditDistance, double minimalSimilarity, int exactPrefixLength, int scoreThreshold = 180)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 256)
		{
			return (ICompletion)(object)new FastTraversableSingleCompletionProducer(type, name, dictionary, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
		}
		return (ICompletion)(object)new StringCompletionProducer(type, name, dictionary, maximumEditDistance, minimalSimilarity, exactPrefixLength, scoreThreshold);
	}

	public ICompletion Get(CompletionParameters completionParameters)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)completionParameters.Type == 256)
		{
			return (ICompletion)(object)new FastTraversableSingleCompletionProducer(completionParameters.Type, completionParameters.Name, completionParameters.Stream, completionParameters.MaxEditDistance, completionParameters.SimilarityThreshold, completionParameters.ExcactPrefixLength, completionParameters.ScoreThreshold, completionParameters.ThresholdTimer);
		}
		return (ICompletion)(object)new StringCompletionProducer(completionParameters.Type, completionParameters.Name, completionParameters.Stream, completionParameters.MaxEditDistance, completionParameters.SimilarityThreshold, completionParameters.ExcactPrefixLength, completionParameters.ScoreThreshold);
	}

	public ICompletion Get(ICompletionParameters completionParameters)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)completionParameters.Type == 256)
		{
			return (ICompletion)(object)new FastTraversableSingleCompletionProducer(completionParameters.Type, completionParameters.Name, completionParameters.Stream, completionParameters.MaxEditDistance, completionParameters.SimilarityThreshold, completionParameters.ExactPrefixLength, completionParameters.ScoreThreshold, completionParameters.ThresholdTimer);
		}
		return (ICompletion)(object)new StringCompletionProducer(completionParameters.Type, completionParameters.Name, completionParameters.Stream, completionParameters.MaxEditDistance, completionParameters.SimilarityThreshold, completionParameters.ExactPrefixLength, completionParameters.ScoreThreshold);
	}
}
