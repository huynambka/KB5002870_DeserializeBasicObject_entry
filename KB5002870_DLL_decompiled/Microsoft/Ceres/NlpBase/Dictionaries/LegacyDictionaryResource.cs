using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal class LegacyDictionaryResource : IDictionaryResourceInternal, IDictionaryResource
{
	internal const string InvalidDictionaryResourcePackageFormat = "Invalid Dictionary Resource Package Format ({0}), expected version: {1}.{2}.{3}.x";

	private DictionaryHandle handle;

	public Automaton Automaton => handle.Automaton;

	IEnumerable<string> IDictionaryResource.SecondaryKeys => null;

	public Transformation Transformation => handle.Transformation;

	public string PerformanceCounterMatches => null;

	public Version Version => null;

	public DateTime CreationTime => DateTime.MinValue;

	public DictionaryHandle DictionaryHandle => handle;

	public LegacyDictionaryResource(Stream automaton, Transformation transformation)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Automaton aut = Automaton.Load(automaton);
		handle = new DictionaryHandle
		{
			LazyAutomaton = new Lazy<Automaton>(() => aut),
			Transformation = transformation
		};
	}
}
