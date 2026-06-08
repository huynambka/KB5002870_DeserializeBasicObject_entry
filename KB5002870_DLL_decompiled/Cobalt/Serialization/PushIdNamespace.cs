using System;
using Cobalt.Base.Collections;

namespace Cobalt.Serialization;

public class PushIdNamespace : PushToCallContext<PushIdNamespace>
{
	private readonly IdNamespace _idNamespace;

	public static IdNamespace Current
	{
		get
		{
			PushIdNamespace currentInstance = PushToCallContext<PushIdNamespace>.CurrentInstance;
			if (currentInstance == null)
			{
				throw new InvalidOperationException("No IdNamespace exists");
			}
			return currentInstance._idNamespace;
		}
	}

	public static IdNamespace CurrentNullIfNone => PushToCallContext<PushIdNamespace>.CurrentInstance?._idNamespace;

	public PushIdNamespace(IdNamespace idNamespace)
	{
		_idNamespace = idNamespace;
	}

	public override StackItem<PushIdNamespace> Clone(ItemManagedStack<PushIdNamespace> stack)
	{
		return new PushIdNamespace(stack, this);
	}

	private PushIdNamespace(ItemManagedStack<PushIdNamespace> stack, PushIdNamespace source)
		: base(stack)
	{
		_idNamespace = source._idNamespace;
	}
}
