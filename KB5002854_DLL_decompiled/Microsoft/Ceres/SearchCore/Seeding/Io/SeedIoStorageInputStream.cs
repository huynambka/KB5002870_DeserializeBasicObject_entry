using System;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class SeedIoStorageInputStream : SeedIoInputStream
{
	internal readonly IStorageContent stream;

	internal SeedIoStorageInputStream(SeedIoStorageAdaptor adaptor, IPath path, IStorageContent stream, long size)
		: base(adaptor, path, size)
	{
		this.stream = stream;
	}

	public override bool WaitForCompletion()
	{
		throw new InvalidOperationException("WaitForCompletion only supported from TCP streams.");
	}

	public override bool Equals(object obj)
	{
		if (obj is SeedIoStorageInputStream seedIoStorageInputStream)
		{
			if (!object.ReferenceEquals(stream, seedIoStorageInputStream.stream))
			{
				return ((object)stream).Equals((object)seedIoStorageInputStream.stream);
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((object)stream).GetHashCode();
	}

	public override void Dispose()
	{
		Close();
		((IDisposable)stream).Dispose();
	}

	protected override void CloseStream()
	{
		stream.Close();
	}
}
