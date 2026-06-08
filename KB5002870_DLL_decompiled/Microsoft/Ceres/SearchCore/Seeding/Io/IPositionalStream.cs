using System;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal interface IPositionalStream : IStream, IDisposable
{
	long Size { get; set; }

	long Position { get; set; }

	void Write(long position, DataChunk chunk);

	int Read(long position, DataChunk chunk);
}
