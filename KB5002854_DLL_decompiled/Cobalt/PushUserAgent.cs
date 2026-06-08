using Cobalt.Base.Collections;

namespace Cobalt;

public class PushUserAgent : PushToCallContext<PushUserAgent>
{
	public UserAgent UserAgent { get; private set; }

	public static UserAgent PushedUserAgent
	{
		get
		{
			if (PushToCallContext<PushUserAgent>.CurrentInstance == null)
			{
				return null;
			}
			return PushToCallContext<PushUserAgent>.CurrentInstance.UserAgent;
		}
	}

	public PushUserAgent(UserAgent userAgent)
	{
		UserAgent = userAgent;
	}

	public PushUserAgent(UserAgent userAgent, ItemManagedStack<PushUserAgent> stack)
		: base(stack)
	{
		UserAgent = userAgent;
	}

	public override StackItem<PushUserAgent> Clone(ItemManagedStack<PushUserAgent> stack)
	{
		return new PushUserAgent(UserAgent, stack);
	}
}
