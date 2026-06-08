using System.IO;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class SeedIoStreamOutputStream : SeedIoOutputStream
{
	internal readonly Stream stream;

	internal SeedIoStreamOutputStream(IPath path, Stream stream, long size)
		: base(path, size)
	{
		this.stream = stream;
	}

	public override void Dispose()
	{
		if (base.DisposeBackingStream)
		{
			stream.Close();
			stream.Dispose();
		}
	}

	protected override void CloseStream()
	{
		stream.Close();
	}
}
