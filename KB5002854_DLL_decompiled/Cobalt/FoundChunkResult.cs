using System;

namespace Cobalt;

public class FoundChunkResult : FindNextChunkResult
{
	public Range Location;

	public byte[] Signature;

	public string DiagnosticId;

	public bool IsLastChunk;

	public Func<UnitOfChangeAnalyzer> CreateAnalyzer { get; set; }
}
