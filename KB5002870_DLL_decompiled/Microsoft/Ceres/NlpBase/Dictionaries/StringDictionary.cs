using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Automata.Util;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;
using Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;
using Microsoft.Ceres.NlpBase.Transformers;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal class StringDictionary : IStringDictionary, IDictionary<string, IEnumerable<DictionaryMatch>>, ICollection<KeyValuePair<string, IEnumerable<DictionaryMatch>>>, IEnumerable<KeyValuePair<string, IEnumerable<DictionaryMatch>>>, IEnumerable
{
	private readonly IDictionaryResourceInternal resource;

	public IDictionaryResource Properties => (IDictionaryResource)resource;

	public int Count => resource.Automaton.Count;

	public bool IsReadOnly => true;

	public ICollection<string> Keys
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ICollection<IEnumerable<DictionaryMatch>> Values
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IEnumerable<DictionaryMatch> this[string key]
	{
		get
		{
			TryGetValue(key, (IReadOnlyDictionary<string, string>)null, out IEnumerable<DictionaryMatch> value);
			return value;
		}
		set
		{
			throw new NotSupportedException("Dictionary is read-only.");
		}
	}

	public StringDictionary(IDictionaryResourceInternal dictionaryResource)
	{
		resource = dictionaryResource;
	}

	public bool ContainsKey(string key)
	{
		byte[] array = Utf8Utils.ConvertStringToUtf8Bytes(key);
		return resource.Automaton.ContainsKey(array);
	}

	public IEnumerable<DictionaryMatch> Lookup(IRecord record, SeekableTextReader reader)
	{
		return Lookup(record, reader, (MatchPolicy)0, (CharacterLevelAnchoring)2);
	}

	public IEnumerable<DictionaryMatch> Lookup(IRecord record, SeekableTextReader reader, MatchPolicy policy, CharacterLevelAnchoring characterLevelAnchoring)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		DictionaryHandle dictionaryHandle = resource.DictionaryHandle;
		State state = dictionaryHandle.GetStartState(record);
		if (!((State)(ref state)).IsValid)
		{
			yield break;
		}
		TransformingSeekableTextReader normalizer = dictionaryHandle.Transformer.GetNormalizingReader(reader);
		switch (characterLevelAnchoring - 1)
		{
		case 2:
		{
			SeekableTextReaderWindow readerWindow = new SeekableTextReaderWindow(reader);
			if ((int)policy == 1)
			{
				for (int position = 0; position < reader.Length; position++)
				{
					readerWindow.ResetWindow((long)position);
					normalizer.Reset((SeekableTextReader)(object)readerWindow);
					foreach (State matchedState in LookupBeginOfStringAll((SeekableTextReader)(object)normalizer, state))
					{
						Range range = new Range(readerWindow.Start, readerWindow.Start + ((SeekableTextReader)readerWindow).Position);
						foreach (DictionaryMatch item in CreateDictionaryMatches(range, matchedState))
						{
							yield return item;
						}
					}
				}
				yield break;
			}
			long nextOffset = 0L;
			do
			{
				readerWindow.ResetWindow(readerWindow.Start + nextOffset);
				nextOffset = 1L;
				normalizer.Reset((SeekableTextReader)(object)readerWindow);
				foreach (State matchedState2 in LookupBeginOfStringLeftMostLongest((SeekableTextReader)(object)normalizer, state))
				{
					Range range2 = new Range(readerWindow.Start, readerWindow.Start + ((SeekableTextReader)readerWindow).Position);
					foreach (DictionaryMatch item2 in CreateDictionaryMatches(range2, matchedState2))
					{
						yield return item2;
					}
					nextOffset = ((SeekableTextReader)readerWindow).Position;
				}
			}
			while (((TextReader)(object)readerWindow).Peek() != -1);
			yield break;
		}
		case 0:
			throw new NotImplementedException("Unsupported CharacterLevelAnchoring.");
		}
		Func<SeekableTextReader, State, IEnumerable<State>> lookupFunction = GetLookupFunction(characterLevelAnchoring, policy);
		foreach (State matchedState3 in lookupFunction((SeekableTextReader)(object)normalizer, state))
		{
			Range range3 = new Range(0L, reader.Position);
			foreach (DictionaryMatch item3 in CreateDictionaryMatches(range3, matchedState3))
			{
				yield return item3;
			}
		}
	}

	public IEnumerable<DictionaryMatch> Lookup(SeekableTextReader reader)
	{
		return Lookup(reader, (MatchPolicy)0, (CharacterLevelAnchoring)2);
	}

	public IEnumerable<DictionaryMatch> Lookup(SeekableTextReader reader, MatchPolicy policy, CharacterLevelAnchoring characterLevelAnchoring)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Lookup(null, reader, policy, characterLevelAnchoring);
	}

	public IEnumerable<DictionaryMatch> Lookup(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator)
	{
		return Lookup(record, stringEnumerator, (MatchPolicy)0, (StringLevelAnchoring)3, (CharacterLevelAnchoring)2);
	}

	public IEnumerable<DictionaryMatch> Lookup(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring)
	{
		return Lookup(record, stringEnumerator, (MatchPolicy)0, (StringLevelAnchoring)3, (CharacterLevelAnchoring)2, multipleMatching: true);
	}

	public IEnumerable<DictionaryMatch> Lookup(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring, bool multipleMatching)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (multipleMatching)
		{
			return LookupMultiBoundaries(record, stringEnumerator, policy, stringLevelAnchoring, characterLevelAnchoring);
		}
		return LookupSingleBoundaries(record, stringEnumerator, policy, stringLevelAnchoring, characterLevelAnchoring);
	}

	public IEnumerable<DictionaryMatch> Lookup(IAnnotationTextReaderEnumerator stringEnumerator)
	{
		return Lookup(stringEnumerator, (MatchPolicy)0, (StringLevelAnchoring)3, (CharacterLevelAnchoring)2);
	}

	public IEnumerable<DictionaryMatch> Lookup(IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Lookup(stringEnumerator, policy, stringLevelAnchoring, characterLevelAnchoring, multipleMatching: true);
	}

	public IEnumerable<DictionaryMatch> Lookup(IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring, bool multipleMatching)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return Lookup(null, stringEnumerator, policy, stringLevelAnchoring, characterLevelAnchoring, multipleMatching);
	}

	public IDictionaryStateTraverser<int, string> GetStateTraverser(IRecord record, int[] prefix)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (prefix == null)
		{
			throw new ArgumentNullException("prefix");
		}
		State startState = resource.DictionaryHandle.GetStartState(record);
		if (((State)(ref startState)).IsValid)
		{
			for (int i = 0; i < prefix.Length && ((State)(ref startState)).Step(prefix[i]); i++)
			{
			}
		}
		AutomatonDictionaryStateTraverser stateTraverser = new AutomatonDictionaryStateTraverser(startState);
		return new CodePointStringDictionaryStateTraverser(stateTraverser);
	}

	public IDictionaryStateTraverser<int, string> GetStateTraverser(IReadOnlyDictionary<string, string> metaData, int[] prefix, int maxResults = 255)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		if (prefix == null)
		{
			throw new ArgumentNullException("prefix");
		}
		State startState = resource.DictionaryHandle.GetStartState(metaData);
		int i = 0;
		if (((State)(ref startState)).IsValid)
		{
			for (; i < prefix.Length && ((State)(ref startState)).Step(prefix[i]); i++)
			{
			}
		}
		int[] array = new int[i];
		Array.Copy(prefix, array, array.Length);
		AutomatonDictionaryStateTraverser stateTraverser = new AutomatonDictionaryStateTraverser(startState);
		return new CodePointStringDictionaryStateTraverser(stateTraverser, array);
	}

	public IDictionaryStateTraverser<int, string> GetStateTraverser(IRecord record)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		State startState = resource.DictionaryHandle.GetStartState(record);
		AutomatonDictionaryStateTraverser stateTraverser = new AutomatonDictionaryStateTraverser(startState);
		return new CodePointStringDictionaryStateTraverser(stateTraverser);
	}

	public IDictionaryStateTraverser<int, string> GetStateTraverser()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		AutomatonDictionaryStateTraverser stateTraverser = new AutomatonDictionaryStateTraverser(resource.Automaton.Start);
		return new CodePointStringDictionaryStateTraverser(stateTraverser);
	}

	public IEnumerator<KeyValuePair<string, IEnumerable<DictionaryMatch>>> GetEnumerator()
	{
		byte[] key = new byte[1024];
		DictionaryHandle dictionaryHandle = resource.DictionaryHandle;
		AutomatonDictionaryStateTraverser traverser = new AutomatonDictionaryStateTraverser(dictionaryHandle.Automaton.Start);
		try
		{
			while (traverser.MoveNext())
			{
				if (traverser.Depth > key.Length)
				{
					Array.Resize(ref key, key.Length + 256);
				}
				key[traverser.Depth - 1] = traverser.Current;
				if (traverser.IsFinal())
				{
					yield return dictionaryHandle.RewriteEntry(new KeyValuePair<string, IEnumerable<DictionaryMatch>>(Encoding.UTF8.GetString(key, 0, traverser.Depth), CreateDictionaryMatches(Range.MinRange, traverser.ValueAsString())));
				}
			}
		}
		finally
		{
			((IDisposable)traverser)?.Dispose();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<string, IEnumerable<DictionaryMatch>> item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotSupportedException("Dictionary is read-only.");
	}

	public bool Contains(KeyValuePair<string, IEnumerable<DictionaryMatch>> item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(KeyValuePair<string, IEnumerable<DictionaryMatch>>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<string, IEnumerable<DictionaryMatch>> item)
	{
		throw new NotSupportedException("Dictionary is read-only.");
	}

	public void Add(string key, IEnumerable<DictionaryMatch> value)
	{
		throw new NotSupportedException("Dictionary is read-only.");
	}

	public bool Remove(string key)
	{
		throw new NotSupportedException("Dictionary is read-only.");
	}

	public bool TryGetValue(string key, out IEnumerable<DictionaryMatch> value)
	{
		return TryGetValue(key, (IReadOnlyDictionary<string, string>)null, out value);
	}

	public bool TryGetValue(string key, IRecord record, out IEnumerable<DictionaryMatch> value)
	{
		return TryGetValue(key, (IReadOnlyDictionary<string, string>)new RecordAsReadOnlyDictionaryAdapter(record), out value);
	}

	public bool TryGetValue(string key, IReadOnlyDictionary<string, string> metaData, out IEnumerable<DictionaryMatch> value)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		State state = resource.DictionaryHandle.GetStartState(metaData);
		if (!((State)(ref state)).IsValid)
		{
			value = null;
			return false;
		}
		state = LookupBeginAndEndOfString((SeekableTextReader)new SeekableStringReader(key), state).FirstOrDefault();
		if (((State)(ref state)).IsFinal)
		{
			value = CreateDictionaryMatches(Range.MinRange, state);
			return true;
		}
		value = null;
		return false;
	}

	private static IEnumerable<DictionaryMatch> CreateDictionaryMatches(Range range, State state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return CreateDictionaryMatches(range, ((State)(ref state)).TryGetFinalStateValueAsString(Encoding.UTF8));
	}

	private static IEnumerable<DictionaryMatch> CreateDictionaryMatches(Range range, string value)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		foreach (string s in StringDictionaryEscape.SplitValues(value))
		{
			yield return new DictionaryMatch(((Range)(ref range)).Start, ((Range)(ref range)).End, StringDictionaryEscape.SplitAttributes(s));
		}
	}

	private static IEnumerable<State> LookupBeginAndEndOfString(SeekableTextReader textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int utf32CodePoint;
		int num;
		do
		{
			utf32CodePoint = (num = SeekableTextReaderExtensions.ReadCodePoint(textReader));
		}
		while (num != -1 && ((State)(ref state)).Step(utf32CodePoint));
		if (((State)(ref state)).IsValid)
		{
			yield return state;
		}
	}

	private static IEnumerable<State> LookupBeginOfStringAll(SeekableTextReader textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		while (true)
		{
			int num;
			int utf32CodePoint = (num = SeekableTextReaderExtensions.ReadCodePoint(textReader));
			if (num != -1 && ((State)(ref state)).Step(utf32CodePoint))
			{
				if (((State)(ref state)).IsFinal)
				{
					yield return state;
				}
				continue;
			}
			break;
		}
	}

	private static IEnumerable<State> LookupBeginOfStringLeftMostLongest(SeekableTextReader textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		long textReaderPositionOfFinalState = 0L;
		State lastFinalState = default(State);
		while (true)
		{
			int num;
			int utf32CodePoint = (num = SeekableTextReaderExtensions.ReadCodePoint(textReader));
			if (num == -1 || !((State)(ref state)).Step(utf32CodePoint))
			{
				break;
			}
			if (((State)(ref state)).IsFinal)
			{
				lastFinalState = state;
				textReaderPositionOfFinalState = textReader.Position;
			}
		}
		if (((State)(ref lastFinalState)).IsFinal)
		{
			textReader.Seek(textReaderPositionOfFinalState);
			yield return lastFinalState;
		}
	}

	private static IEnumerable<State> LookupAnywhereInStringAll(SeekableTextReader textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		for (int position = 0; position < textReader.Length; position++)
		{
			textReader.Seek((long)position);
			foreach (State item in LookupBeginOfStringAll(textReader, state))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<State> LookupAnywhereInStringLeftMostLongest(SeekableTextReader textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		do
		{
			foreach (State item in LookupBeginOfStringLeftMostLongest(textReader, state))
			{
				yield return item;
			}
		}
		while (((TextReader)(object)textReader).Peek() != -1);
	}

	private static IEnumerable<State> LookupAnywhereInStringAllExactPosition(SeekableTextReaderWindow textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		for (int position = 0; position < textReader.BaseSeekableTextReader.Length; position++)
		{
			textReader.ResetWindow((long)position);
			foreach (State item in LookupBeginOfStringAll((SeekableTextReader)(object)textReader, state))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<State> LookupAnywhereInStringLeftMostLongestExactPosition(SeekableTextReaderWindow textReader, State state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		do
		{
			textReader.ResetWindow(textReader.Start + ((SeekableTextReader)textReader).Position);
			foreach (State item in LookupBeginOfStringLeftMostLongest((SeekableTextReader)(object)textReader, state))
			{
				yield return item;
			}
		}
		while (((TextReader)(object)textReader).Peek() != -1);
	}

	private IEnumerable<DictionaryMatch> LookupSingleBoundaries(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		DictionaryHandle dictionaryHandle = resource.DictionaryHandle;
		State state = dictionaryHandle.GetStartState(record);
		if (!((State)(ref state)).IsValid)
		{
			yield break;
		}
		TransformingSeekableTextReader normalizer = dictionaryHandle.Transformer.GetNormalizingReader(SeekableTextReader.Null);
		Func<SeekableTextReader, State, IEnumerable<State>> lookupFunction = GetLookupFunction(characterLevelAnchoring, policy);
		using (stringEnumerator)
		{
			switch ((int)stringLevelAnchoring)
			{
			default:
				yield break;
			case 0:
			{
				if (!stringEnumerator.MoveNext())
				{
					yield break;
				}
				normalizer.Reset(stringEnumerator.Current);
				using IEnumerator<State> enumerator3 = lookupFunction((SeekableTextReader)(object)normalizer, state).GetEnumerator();
				while (enumerator3.MoveNext())
				{
					foreach (DictionaryMatch item in CreateDictionaryMatches(state: enumerator3.Current, range: stringEnumerator.CurrentRange))
					{
						yield return item;
					}
				}
				yield break;
			}
			case 2:
				if (!stringEnumerator.MoveNext())
				{
					yield break;
				}
				normalizer.Reset(stringEnumerator.Current);
				{
					foreach (State matchedState2 in lookupFunction((SeekableTextReader)(object)normalizer, state))
					{
						Range matchedRange = stringEnumerator.CurrentRange;
						if (stringEnumerator.MoveNext())
						{
							continue;
						}
						normalizer.Reset(stringEnumerator.Current);
						foreach (DictionaryMatch item2 in CreateDictionaryMatches(matchedRange, matchedState2))
						{
							yield return item2;
						}
					}
					yield break;
				}
			case 1:
			{
				SeekableTextReader lastAnnotation = null;
				Range lastRange = default(Range);
				while (stringEnumerator.MoveNext())
				{
					lastAnnotation = stringEnumerator.Current;
					lastRange = stringEnumerator.CurrentRange;
				}
				if (lastAnnotation == null)
				{
					yield break;
				}
				normalizer.Reset(lastAnnotation);
				{
					foreach (State matchedState in lookupFunction(lastAnnotation, state))
					{
						foreach (DictionaryMatch item3 in CreateDictionaryMatches(lastRange, matchedState))
						{
							yield return item3;
						}
					}
					yield break;
				}
			}
			case 3:
				break;
			}
			while (stringEnumerator.MoveNext())
			{
				normalizer.Reset(stringEnumerator.Current);
				((State)(ref state)).ResetToStart();
				using IEnumerator<State> enumerator7 = lookupFunction((SeekableTextReader)(object)normalizer, state).GetEnumerator();
				while (enumerator7.MoveNext())
				{
					foreach (DictionaryMatch item4 in CreateDictionaryMatches(state: enumerator7.Current, range: stringEnumerator.CurrentRange))
					{
						yield return item4;
					}
				}
			}
		}
	}

	private IEnumerable<DictionaryMatch> LookupMultiBoundaries(IRecord record, IAnnotationTextReaderEnumerator stringEnumerator, MatchPolicy policy, StringLevelAnchoring stringLevelAnchoring, CharacterLevelAnchoring characterLevelAnchoring)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		DictionaryHandle dictionaryHandle = resource.DictionaryHandle;
		State state = dictionaryHandle.GetStartState(record);
		if (!((State)(ref state)).IsValid)
		{
			yield break;
		}
		AnnotationQueue<PartialDictionaryMatch> queue = new AnnotationQueue<PartialDictionaryMatch>();
		TransformingSeekableTextReader normalizer = dictionaryHandle.Transformer.GetNormalizingReader(SeekableTextReader.Null);
		Func<SeekableTextReader, State, IEnumerable<State>> lookupFunction = GetLookupFunction(characterLevelAnchoring, policy);
		Func<SeekableTextReader, State, IEnumerable<State>> boundaryLookupFunction = GetBoundaryLookupFunction(characterLevelAnchoring, policy);
		Func<bool> loopCondition = stringEnumerator.MoveNext;
		if ((int)stringLevelAnchoring == 0 || (int)stringLevelAnchoring == 2)
		{
			loopCondition = () => queue.Count > 0 && stringEnumerator.MoveNext();
		}
		using (stringEnumerator)
		{
			if (!stringEnumerator.MoveNext())
			{
				yield break;
			}
			normalizer.Reset(stringEnumerator.Current);
			foreach (State matchedState in lookupFunction((SeekableTextReader)(object)normalizer, state))
			{
				queue.Enqueue(new PartialDictionaryMatch(stringEnumerator.CurrentRange, matchedState));
				if ((int)policy == 0 || (int)stringLevelAnchoring != 3)
				{
					break;
				}
				foreach (DictionaryMatch item in CreateDictionaryMatches(stringEnumerator.CurrentRange, matchedState))
				{
					yield return item;
				}
			}
			if (stringEnumerator.MoveNext())
			{
				do
				{
					normalizer.Reset(stringEnumerator.Current);
					while (queue.Count > 0)
					{
						Range range = queue.Peek().Range;
						long end = ((Range)(ref range)).End;
						Range currentRange = stringEnumerator.CurrentRange;
						if (end > ((Range)(ref currentRange)).Start)
						{
							break;
						}
						PartialDictionaryMatch partialMatch = queue.Dequeue();
						bool hit = false;
						Range range2 = partialMatch.Range;
						if (((Range)(ref range2)).End == stringEnumerator.CurrentBoundary)
						{
							state = partialMatch.State;
							Range range3 = partialMatch.Range;
							long end2 = ((Range)(ref range3)).End;
							Range currentRange2 = stringEnumerator.CurrentRange;
							if (end2 != ((Range)(ref currentRange2)).Start)
							{
								((State)(ref state)).Step(32);
							}
							if (((State)(ref state)).IsValid)
							{
								foreach (State matchedState2 in boundaryLookupFunction((SeekableTextReader)(object)normalizer, state))
								{
									State val = matchedState2;
									if (((State)(ref val)).IsFinal && (int)policy == 1 && ((int)stringLevelAnchoring == 3 || (int)stringLevelAnchoring == 0))
									{
										Range range4 = partialMatch.Range;
										long start = ((Range)(ref range4)).Start;
										Range currentRange3 = stringEnumerator.CurrentRange;
										partialMatch.UpdatePartialMatch(new Range(start, ((Range)(ref currentRange3)).End), matchedState2);
										foreach (DictionaryMatch item2 in CreateDictionaryMatches(partialMatch.RangeofFinalState, partialMatch.FinalState))
										{
											yield return item2;
										}
									}
									state = matchedState2;
									hit = true;
								}
								if (((TextReader)(object)stringEnumerator.Current).Peek() == -1 && hit)
								{
									Range range5 = partialMatch.Range;
									long start2 = ((Range)(ref range5)).Start;
									Range currentRange4 = stringEnumerator.CurrentRange;
									partialMatch.UpdatePartialMatch(new Range(start2, ((Range)(ref currentRange4)).End), state);
									queue.Enqueue(partialMatch);
								}
								((SeekableTextReader)normalizer).Reset();
							}
						}
						if (hit || (int)policy != 0)
						{
							continue;
						}
						State finalState = partialMatch.FinalState;
						if (!((State)(ref finalState)).IsFinal || ((int)stringLevelAnchoring != 3 && (int)stringLevelAnchoring != 0))
						{
							continue;
						}
						foreach (DictionaryMatch item3 in CreateDictionaryMatches(partialMatch.RangeofFinalState, partialMatch.FinalState))
						{
							yield return item3;
						}
						queue.Clear();
					}
					if ((int)stringLevelAnchoring != 3 && (int)stringLevelAnchoring != 1)
					{
						continue;
					}
					((State)(ref state)).ResetToStart();
					foreach (State matchedState3 in lookupFunction((SeekableTextReader)(object)normalizer, state))
					{
						queue.Enqueue(new PartialDictionaryMatch(stringEnumerator.CurrentRange, matchedState3));
						if ((int)policy == 0 || (int)stringLevelAnchoring != 3)
						{
							continue;
						}
						foreach (DictionaryMatch item4 in CreateDictionaryMatches(stringEnumerator.CurrentRange, matchedState3))
						{
							yield return item4;
						}
					}
				}
				while (loopCondition());
			}
			if ((int)policy != 0)
			{
				yield break;
			}
			foreach (PartialDictionaryMatch partialMatch2 in queue)
			{
				PartialDictionaryMatch partialDictionaryMatch = partialMatch2;
				State finalState2 = partialDictionaryMatch.FinalState;
				if (!((State)(ref finalState2)).IsFinal)
				{
					continue;
				}
				PartialDictionaryMatch partialDictionaryMatch2 = partialMatch2;
				Range rangeofFinalState = partialDictionaryMatch2.RangeofFinalState;
				PartialDictionaryMatch partialDictionaryMatch3 = partialMatch2;
				foreach (DictionaryMatch item5 in CreateDictionaryMatches(rangeofFinalState, partialDictionaryMatch3.FinalState))
				{
					yield return item5;
				}
				queue.Clear();
				break;
			}
		}
	}

	private static Func<SeekableTextReader, State, IEnumerable<State>> GetLookupFunction(CharacterLevelAnchoring characterLevelAnchoring, MatchPolicy policy)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		switch ((int)characterLevelAnchoring)
		{
		case 0:
			if ((int)policy == 1)
			{
				return LookupBeginOfStringAll;
			}
			return LookupBeginOfStringLeftMostLongest;
		case 2:
			return LookupBeginAndEndOfString;
		case 3:
			if ((int)policy == 1)
			{
				return LookupAnywhereInStringAll;
			}
			return LookupAnywhereInStringLeftMostLongest;
		default:
			return null;
		}
	}

	private static Func<SeekableTextReader, State, IEnumerable<State>> GetBoundaryLookupFunction(CharacterLevelAnchoring characterLevelAnchoring, MatchPolicy policy)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		switch ((int)characterLevelAnchoring)
		{
		case 0:
			if ((int)policy == 1)
			{
				return LookupBeginOfStringAll;
			}
			return LookupBeginOfStringLeftMostLongest;
		case 2:
			return LookupBeginAndEndOfString;
		case 3:
			if ((int)policy == 1)
			{
				return LookupBeginOfStringAll;
			}
			return LookupBeginOfStringLeftMostLongest;
		default:
			return null;
		}
	}
}
