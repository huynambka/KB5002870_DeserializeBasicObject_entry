using System;
using Cobalt.Base.Collections;

namespace Cobalt;

public sealed class PushContext : PushToCallContext<PushContext>
{
	private readonly Context _context;

	private readonly bool _disposeContext;

	internal Context Context => _context;

	internal static Context Current
	{
		get
		{
			PushContext currentInstance = PushToCallContext<PushContext>.CurrentInstance;
			if (currentInstance == null)
			{
				return Context.Global;
			}
			return currentInstance.Context;
		}
	}

	public PushContext(bool inheritCurrent = false)
	{
		_context = ((inheritCurrent && base.Previous != null) ? base.Previous.Context : null) ?? Context.CreateInstance();
		if (!object.ReferenceEquals(_context, Context.Global))
		{
			Log.WriteTag(23876486u, ComponentId.Context, Log.Level.Info, "Pushing local context");
		}
	}

	public PushContext(Context context, bool disposeContext = true)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_context = context;
		_disposeContext = disposeContext;
		if (!object.ReferenceEquals(_context, Context.Global))
		{
			Log.WriteTag(23876487u, ComponentId.Context, Log.Level.Info, "Pushing local context");
		}
	}

	public PushContext(ItemManagedStack<PushContext> stack, Context context, bool disposeContext = true)
		: base(stack)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_context = context;
		_disposeContext = disposeContext;
		if (!object.ReferenceEquals(_context, Context.Global))
		{
			Log.WriteTag(24512417u, ComponentId.Context, Log.Level.Info, "Pushing local context");
		}
	}

	public override StackItem<PushContext> Clone(ItemManagedStack<PushContext> stack)
	{
		return new PushContext(stack, this);
	}

	protected override void OnBeforePop()
	{
		base.OnBeforePop();
		if (_disposeContext)
		{
			_context.Dispose();
		}
		if (!object.ReferenceEquals(_context, Context.Global))
		{
			Log.WriteTag(23876488u, ComponentId.Context, Log.Level.Info, "Popping local context");
		}
	}

	private PushContext(ItemManagedStack<PushContext> stack, PushContext source)
		: base(stack)
	{
		_context = source._context;
	}
}
