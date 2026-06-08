using System;
using System.IO;
using Microsoft.Ceres.SearchCore.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class SeedIoStreamInputStream : SeedIoInputStream
{
	internal readonly Stream stream;

	internal SeedIoStreamInputStream(SeedIoStorageAdaptor adaptor, IPath path, Stream stream, long size)
		: base(adaptor, path, size)
	{
		this.stream = stream;
	}

	public override bool WaitForCompletion()
	{
		Stream obj = stream;
		TcpChannelStream val = (TcpChannelStream)(object)((obj is TcpChannelStream) ? obj : null);
		if (val == null)
		{
			throw new InvalidOperationException("WaitForCompletion only supported from TCP streams.");
		}
		return val.WaitForCompletion();
	}

	public override bool Equals(object obj)
	{
		if (obj is SeedIoStreamInputStream seedIoStreamInputStream)
		{
			if (!object.ReferenceEquals(stream, seedIoStreamInputStream.stream))
			{
				return stream.Equals(seedIoStreamInputStream.stream);
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return stream.GetHashCode();
	}

	public override void Dispose()
	{
		Close();
		stream.Dispose();
	}

	protected override void CloseStream()
	{
		stream.Close();
	}
}
