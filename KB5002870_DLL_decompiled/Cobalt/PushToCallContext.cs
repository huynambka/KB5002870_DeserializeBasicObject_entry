using System;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class PushToCallContext<T> : StackItem<T> where T : PushToCallContext<T>
{
	private readonly IDisposable _ensureCallContextForCurrentThread;

	public static T CurrentInstance
	{
		get
		{
			ItemManagedStack<T> itemManagedStack = CallContext.Current?.GetStack<T>();
			if (itemManagedStack == null)
			{
				return null;
			}
			return itemManagedStack.Top;
		}
	}

	protected PushToCallContext()
		: this(CallContext.Ensure())
	{
	}

	protected PushToCallContext(ItemManagedStack<T> stack)
		: base(stack)
	{
	}

	protected PushToCallContext(IDisposable ensureCallContextForCurrentThread)
		: base(CallContext.Current.GetStack<T>())
	{
		_ensureCallContextForCurrentThread = ensureCallContextForCurrentThread;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing && _ensureCallContextForCurrentThread != null)
		{
			_ensureCallContextForCurrentThread.Dispose();
		}
	}
}
