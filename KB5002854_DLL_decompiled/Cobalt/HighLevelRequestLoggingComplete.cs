using Cobalt.Base.Collections;

namespace Cobalt;

public class HighLevelRequestLoggingComplete : PushToCallContext<HighLevelRequestLoggingComplete>
{
	public static bool IsComplete => PushToCallContext<HighLevelRequestLoggingComplete>.CurrentInstance != null;

	public HighLevelRequestLoggingComplete()
	{
	}

	public override StackItem<HighLevelRequestLoggingComplete> Clone(ItemManagedStack<HighLevelRequestLoggingComplete> stack)
	{
		return new HighLevelRequestLoggingComplete(stack);
	}

	private HighLevelRequestLoggingComplete(ItemManagedStack<HighLevelRequestLoggingComplete> stack)
		: base(stack)
	{
	}
}
