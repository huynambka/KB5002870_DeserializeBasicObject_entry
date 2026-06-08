using System.IO.Compression;
using Cobalt.Base.IO;

namespace Cobalt.Compression;

internal class DeflateCompression
{
	public static Atom Compress(Bytes data)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		using (DeflateStream streamDest = new DeflateStream(atomBuilder, CompressionMode.Compress))
		{
			data.CopyTo(streamDest);
		}
		return atomBuilder.FinishBuild();
	}

	public static Atom Decompress(Bytes data)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		using (DeflateStream deflateStream = new DeflateStream(new StreamFromBytes(data), CompressionMode.Decompress))
		{
			deflateStream.CopyTo(atomBuilder);
		}
		return atomBuilder.FinishBuild();
	}
}
