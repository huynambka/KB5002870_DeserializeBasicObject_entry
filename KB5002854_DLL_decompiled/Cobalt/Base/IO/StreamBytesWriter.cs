using System.IO;

namespace Cobalt.Base.IO;

public sealed class StreamBytesWriter : StreamWriter
{
	public StreamBytesWriter(Bytes bytes)
		: base(new StreamFromBytes(bytes))
	{
	}

	public StreamBytesWriter(Bytes bytes, long position)
		: base(new StreamFromBytes(bytes, checked((ulong)position)))
	{
	}
}
