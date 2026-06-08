using System;
using Cobalt.Base.Collections;

namespace Cobalt.Base.IO;

public class PushStreamAccessHints : PushToCallContext<PushStreamAccessHints>
{
	public StreamAccessHints StreamAccessHints { get; private set; }

	public PushStreamAccessHints(StreamAccessHints streamAccessHints)
	{
		StreamAccessHints = streamAccessHints;
	}

	public override StackItem<PushStreamAccessHints> Clone(ItemManagedStack<PushStreamAccessHints> stack)
	{
		throw new NotSupportedException();
	}
}
