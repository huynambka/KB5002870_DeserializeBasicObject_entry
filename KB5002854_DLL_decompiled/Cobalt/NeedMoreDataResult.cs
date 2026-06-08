using System;

namespace Cobalt;

public class NeedMoreDataResult : FindNextChunkResult
{
	public Range MinimumNextUnitOfChange { get; set; }

	public Func<UnitOfChangeAnalyzer> CreateAnalyzer { get; set; }
}
