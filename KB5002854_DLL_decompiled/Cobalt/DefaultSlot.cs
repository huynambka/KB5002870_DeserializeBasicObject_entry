using System;
using System.Threading;

namespace Cobalt;

public class DefaultSlot : CallContext.Slot
{
	private static readonly ThreadLocal<CallContext> ThreadCallContext = new ThreadLocal<CallContext>();

	private static readonly ThreadLocal<int> ThreadActiveEnsurersCount = new ThreadLocal<int>();

	public override bool IsAvailable => true;

	public override bool IsInUse => ThreadCallContext.Value != null;

	protected override object Id => Thread.CurrentThread.ManagedThreadId;

	protected override int ActiveEnsurersCount
	{
		get
		{
			return ThreadActiveEnsurersCount.Value;
		}
		set
		{
			ThreadActiveEnsurersCount.Value = value;
		}
	}

	public override CallContext GetCallContext()
	{
		return ThreadCallContext.Value;
	}

	protected override void OnSetCallContext(CallContext callContext)
	{
		if (ThreadCallContext.Value != null)
		{
			throw new InvalidOperationException($"Managed thread {Thread.CurrentThread.ManagedThreadId} already has a CallContext");
		}
		ThreadCallContext.Value = callContext;
	}

	protected override void OnClearCallContext(CallContext callContext)
	{
		if (!object.ReferenceEquals(ThreadCallContext.Value, callContext))
		{
			throw new InvalidOperationException($"The specified CallContext is not associated to the Slot on the current thread, ID {Thread.CurrentThread.ManagedThreadId}.");
		}
		ThreadCallContext.Value = null;
	}

	public override string ToString()
	{
		return $"Default CallContext Slot, managed thread ID {Id}";
	}
}
