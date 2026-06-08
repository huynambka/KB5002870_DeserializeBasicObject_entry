using System;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal interface IStream : IDisposable
{
	int PreferredChunkSize { get; }

	int RequiredAlignmentSize { get; }

	void Write(DataChunk chunk);

	int Read(DataChunk chunk);
}
