using System;
using System.Collections.Generic;

namespace Cobalt.Base.IO;

public interface IMemoryBytes
{
	bool IsMemoryAccessAvailable { get; }

	IList<ArraySegment<byte>> MemoryArrayRanges { get; }
}
