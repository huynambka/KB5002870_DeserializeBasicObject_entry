using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;

public abstract class Decoder
{
	public virtual State MoveStartState(State state, IRecord inputRecord)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return MoveStartState(state, (IReadOnlyDictionary<string, string>)new RecordAsReadOnlyDictionaryAdapter(inputRecord));
	}

	public virtual State MoveStartState(State state, IReadOnlyDictionary<string, string> metadata)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return state;
	}

	public virtual State MoveFinalState(State state, IRecord inputRecord)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return state;
	}

	public virtual IEnumerable<DictionaryMatch> FilterMatches(IEnumerable<DictionaryMatch> matches, IRecord inputRecord)
	{
		return matches;
	}

	public virtual KeyValuePair<string, IEnumerable<DictionaryMatch>> RewriteEntry(KeyValuePair<string, IEnumerable<DictionaryMatch>> entry)
	{
		return entry;
	}
}
