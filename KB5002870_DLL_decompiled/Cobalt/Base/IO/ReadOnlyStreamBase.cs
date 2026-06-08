using System;

namespace Cobalt.Base.IO;

public abstract class ReadOnlyStreamBase : CobaltStream
{
	public override bool CanRead => true;

	public sealed override bool CanWrite => false;

	public sealed override void Flush()
	{
	}

	public sealed override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException("Read only");
	}
}
