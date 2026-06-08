using System;
using System.Globalization;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal abstract class SeedIoInputStream : IInputStream, IDisposable
{
	private readonly SeedIoStorageAdaptor adaptor;

	protected bool closed;

	internal IPath Path { get; private set; }

	internal long Size { get; private set; }

	internal bool Copied { get; set; }

	internal SeedIoInputStream(SeedIoStorageAdaptor adaptor, IPath path, long size)
	{
		this.adaptor = adaptor;
		Path = path;
		Size = size;
		Copied = false;
	}

	public IInputStream WithProgress(Action<long> progressCallback)
	{
		return (IInputStream)(object)new SeedIoProgressReportingInputStream(this, progressCallback);
	}

	public abstract bool WaitForCompletion();

	public abstract void Dispose();

	internal HashCopyResult CopyTo(IOutputStream output, Action<long> progressTracker, bool calculateHash)
	{
		return adaptor.Copy((IInputStream)(object)this, output, progressTracker, calculateHash);
	}

	public HashCopyResult CopyTo(IOutputStream output, bool calculateHash = false)
	{
		return CopyTo(output, null, calculateHash);
	}

	public byte[] Hash()
	{
		return adaptor.Hash((IInputStream)(object)this, Size);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2]
		{
			GetType().Name,
			Path
		});
	}

	internal void Close()
	{
		if (!closed)
		{
			closed = true;
			CloseStream();
		}
	}

	protected abstract void CloseStream();
}
