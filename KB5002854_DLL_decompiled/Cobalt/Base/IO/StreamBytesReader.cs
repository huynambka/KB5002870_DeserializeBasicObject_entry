using System.IO;

namespace Cobalt.Base.IO;

public sealed class StreamBytesReader : StreamReader
{
	public StreamBytesReader(Bytes bytes)
		: base(new StreamFromBytes(bytes))
	{
	}

	public StreamBytesReader(Bytes bytes, long position)
		: base(new StreamFromBytes(bytes, checked((ulong)position)))
	{
	}
}
