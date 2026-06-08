using Cobalt.Base.Collections;

namespace Cobalt;

public class PushExtendedGuidAllocator : PushToCallContext<PushExtendedGuidAllocator>
{
	private ExtendedGuid.Allocator _allocator;

	public ExtendedGuid.Allocator Allocator
	{
		get
		{
			ExtendedGuid.Allocator allocator = _allocator;
			if (allocator == null)
			{
				if (base.Previous == null)
				{
					return null;
				}
				allocator = base.Previous.Allocator;
			}
			return allocator;
		}
		set
		{
			_allocator = value;
		}
	}

	public static ExtendedGuid.Allocator Current => PushToCallContext<PushExtendedGuidAllocator>.CurrentInstance?.Allocator;

	public PushExtendedGuidAllocator(ExtendedGuid.Allocator allocator = null)
	{
		Allocator = allocator;
	}

	public override StackItem<PushExtendedGuidAllocator> Clone(ItemManagedStack<PushExtendedGuidAllocator> stack)
	{
		return new PushExtendedGuidAllocator(stack, this);
	}

	private PushExtendedGuidAllocator(ItemManagedStack<PushExtendedGuidAllocator> stack, PushExtendedGuidAllocator source)
		: base(stack)
	{
		Allocator = source.Allocator;
	}
}
