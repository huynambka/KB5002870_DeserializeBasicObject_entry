using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Automata;

namespace Microsoft.Ceres.NlpBase.Dictionaries.Util;

internal struct PartialDictionaryMatch : IAnnotationRange
{
	public State State { get; private set; }

	public Range Range { get; private set; }

	public State FinalState { get; private set; }

	public Range RangeofFinalState { get; private set; }

	public PartialDictionaryMatch(Range range, State state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		this = default(PartialDictionaryMatch);
		Range = range;
		State = state;
		if (((State)(ref state)).IsFinal)
		{
			FinalState = state;
			RangeofFinalState = range;
		}
	}

	public void UpdatePartialMatch(Range range, State state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		State = state;
		Range = range;
		if (((State)(ref state)).IsFinal)
		{
			FinalState = state;
			RangeofFinalState = range;
		}
	}
}
