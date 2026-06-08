using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal interface IDictionaryResourceInternal : IDictionaryResource
{
	Automaton Automaton { get; }

	DictionaryHandle DictionaryHandle { get; }
}
