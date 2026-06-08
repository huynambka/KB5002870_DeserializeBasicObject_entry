using System;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal class SeedIoProgressReportingInputStream : IInputStream, IDisposable
{
	private readonly SeedIoInputStream stream;

	private readonly Action<long> progressTracker;

	internal SeedIoProgressReportingInputStream(SeedIoInputStream stream, Action<long> progressTracker)
	{
		this.stream = stream;
		this.progressTracker = progressTracker;
	}

	public void Dispose()
	{
		stream.Dispose();
	}

	public bool WaitForCompletion()
	{
		return stream.WaitForCompletion();
	}

	public IInputStream WithProgress(Action<long> progressCallback)
	{
		throw new InvalidOperationException("Currently multiple progress callbacks is not supported.");
	}

	public HashCopyResult CopyTo(IOutputStream output, bool calculateHash)
	{
		return stream.CopyTo(output, progressTracker, calculateHash);
	}

	public byte[] Hash()
	{
		return stream.Hash();
	}
}
