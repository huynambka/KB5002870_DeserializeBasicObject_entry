using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.Transformers;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal struct DictionaryHandle
{
	private Lazy<Automaton> lazyAutomaton;

	public List<Decoder> Decoders;

	public Transformation Transformation;

	private ITransformer theTransformer;

	public DateTime CreationTime;

	public IEnumerable<string> SecondaryKeys;

	public Version Version;

	public string PerformanceCounterMatches;

	public string Name;

	public Automaton Automaton => lazyAutomaton.Value;

	public Lazy<Automaton> LazyAutomaton
	{
		set
		{
			lazyAutomaton = value;
		}
	}

	public ITransformer Transformer => theTransformer ?? (theTransformer = TransformerFactory.Instance.Get(Transformation));

	public State GetStartState(IRecord record)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		State val = Automaton.Start;
		if (record != null && Decoders != null)
		{
			val = Decoders.Aggregate(val, (State current, Decoder decoder) => decoder.MoveStartState(current, record));
		}
		((State)(ref val)).SetCurrentPositionAsStartState();
		return val;
	}

	public State GetStartState(IReadOnlyDictionary<string, string> metaData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		State val = Automaton.Start;
		if (Decoders != null)
		{
			val = Decoders.Aggregate(val, (State current, Decoder decoder) => decoder.MoveStartState(current, metaData));
		}
		((State)(ref val)).SetCurrentPositionAsStartState();
		return val;
	}

	public KeyValuePair<string, IEnumerable<DictionaryMatch>> RewriteEntry(KeyValuePair<string, IEnumerable<DictionaryMatch>> entry)
	{
		if (Decoders != null)
		{
			KeyValuePair<string, IEnumerable<DictionaryMatch>> keyValuePair = entry;
			{
				foreach (Decoder decoder in Decoders)
				{
					keyValuePair = decoder.RewriteEntry(keyValuePair);
				}
				return keyValuePair;
			}
		}
		return entry;
	}
}
