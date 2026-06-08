using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public interface IMatchResultCandidate
{
	IEnumerable<IMatchResult> GetCandidates(IDictionaryStateTraverser<int, string> traverser, IThresholdTimer thresholdTimer);
}
