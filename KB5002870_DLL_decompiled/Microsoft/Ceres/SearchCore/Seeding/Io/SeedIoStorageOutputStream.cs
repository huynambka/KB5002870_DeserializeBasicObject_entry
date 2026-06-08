using System;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class SeedIoStorageOutputStream : SeedIoOutputStream
{
	internal readonly IStorageContent stream;

	internal SeedIoStorageOutputStream(IPath path, IStorageContent stream, long size)
		: base(path, size)
	{
		this.stream = stream;
	}

	public override void Dispose()
	{
		if (base.DisposeBackingStream)
		{
			Close();
			((IDisposable)stream).Dispose();
		}
	}

	protected override void CloseStream()
	{
		if (base.DisposeBackingStream)
		{
			stream.Close();
		}
	}
}
