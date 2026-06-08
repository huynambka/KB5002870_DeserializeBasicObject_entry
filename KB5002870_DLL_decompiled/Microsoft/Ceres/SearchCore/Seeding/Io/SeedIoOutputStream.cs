using System;
using System.Globalization;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal abstract class SeedIoOutputStream : IOutputStream, IDisposable
{
	protected bool closed;

	internal IPath Path { get; private set; }

	internal bool DisposeBackingStream { get; set; }

	internal bool Copied { get; set; }

	internal long Size { get; private set; }

	internal SeedIoOutputStream(IPath path, long size)
	{
		Path = path;
		DisposeBackingStream = true;
		Copied = false;
		Size = size;
	}

	public abstract void Dispose();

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
