using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;
using Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public interface IStringDictionary : IDictionary<string, IEnumerable<DictionaryMatch>>, ICollection<KeyValuePair<string, IEnumerable<DictionaryMatch>>>, IEnumerable<KeyValuePair<string, IEnumerable<DictionaryMatch>>>, IEnumerable
{
	IDictionaryResource Properties { get; }

	IEnumerable<DictionaryMatch> Lookup(IRecord record, SeekableTextReader reader);

	IEnumerable<DictionaryMatch> Lookup(IRecord record, SeekableTextReader reader, MatchPolicy policy, CharacterLevelAnchoring characterLevelAnchoring);

	IEnumerable<DictionaryMatch> Lookup(SeekableTextReader reader);

	IEnumerable<DictionaryMatch> Lookup(SeekableTextReader reader, MatchPolicy policy, CharacterLevelAnchoring characterLevelAnchoring);

	IEnumerable<DictionaryMatch> Lookup(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator);

	IEnumerable<DictionaryMatch> Lookup(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring);

	IEnumerable<DictionaryMatch> Lookup(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring, bool multipleMatching);

	IEnumerable<DictionaryMatch> Lookup(IAnnotationTextReaderEnumerator stringEnumerator);

	IEnumerable<DictionaryMatch> Lookup(IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring);

	IEnumerable<DictionaryMatch> Lookup(IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring, bool multipleMatching);

	IDictionaryStateTraverser<int, string> GetStateTraverser();

	IDictionaryStateTraverser<int, string> GetStateTraverser(IRecord record);

	IDictionaryStateTraverser<int, string> GetStateTraverser(IRecord record, int[] prefix);

	IDictionaryStateTraverser<int, string> GetStateTraverser(IReadOnlyDictionary<string, string> metaData, int[] prefix, int maxResults = 32767);

	bool TryGetValue(string key, IRecord record, out IEnumerable<DictionaryMatch> value);

	bool TryGetValue(string key, IReadOnlyDictionary<string, string> metaData, out IEnumerable<DictionaryMatch> value);
}
