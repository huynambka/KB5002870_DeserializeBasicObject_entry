using System.IO;

namespace AbsBlobStore;

public sealed class AbsBinaryWriter : BinaryWriter
{
	public long Position
	{
		get
		{
			Flush();
			return BaseStream.Position;
		}
		set
		{
			Flush();
			BaseStream.Position = value;
		}
	}

	public AbsBinaryWriter(Stream stream)
		: base(stream)
	{
	}

	public void Seek(long offset, SeekOrigin seekOrigin)
	{
		Flush();
		BaseStream.Seek(offset, seekOrigin);
	}
}
