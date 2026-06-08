using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal class StringCompletionProducer : MultiWordCompletionProducer
{
	protected override string ComponentName => "StringCompletionProducer";

	internal StringCompletionProducer(CompletionSourceType type, AssemblyName dictionaryName, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180)
		: base(type, dictionaryName, maxEditDistance, similarityThreshold, exactPrefixLength, scoreThreshold)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	internal StringCompletionProducer(CompletionSourceType type, string sourceName, Stream dictionaryStream, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180)
		: base(type, sourceName, dictionaryStream, maxEditDistance, similarityThreshold, exactPrefixLength, scoreThreshold)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	internal StringCompletionProducer(CompletionSourceType type, string sourceName, IStringDictionary theDictionary, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180)
		: base(type, sourceName, theDictionary, maxEditDistance, similarityThreshold, exactPrefixLength, scoreThreshold)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	internal override IEnumerable<IMatchResult> GenerateCompletionCandidates(string normalizedQuery, string language, IReadOnlyDictionary<string, string> metaData, int maxSuggestions)
	{
		normalizedQuery = StringUtils.RemoveDuplicateSpaces(normalizedQuery);
		if (normalizedQuery.Length < exactPrefixLength)
		{
			return Enumerable.Empty<IMatchResult>();
		}
		return GetSingleSuggestions(normalizedQuery, language, metaData, ref maxSuggestions, isLastItem: true);
	}

	protected override string TrimMultiWordPrefix(string candidate, out int matchOffset)
	{
		matchOffset = 0;
		return candidate;
	}

	protected override bool FoundMultiWordSpace(int currentChar)
	{
		return false;
	}
}
