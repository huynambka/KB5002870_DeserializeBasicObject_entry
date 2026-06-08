using Cobalt.Base.Collections;

namespace Cobalt;

public class PushLocalGuidTable : PushToCallContext<PushLocalGuidTable>
{
	public GuidTable GuidTable { get; set; }

	public static GuidTable Current => PushToCallContext<PushLocalGuidTable>.CurrentInstance?.GuidTable;

	public static GuidTable CurrentThrow
	{
		get
		{
			PushLocalGuidTable currentInstance = PushToCallContext<PushLocalGuidTable>.CurrentInstance;
			if (currentInstance != null && currentInstance.GuidTable != null)
			{
				return currentInstance.GuidTable;
			}
			throw new ErrorExceptionTag(18675462u, ErrorValue.LocalGuidTableNotFound);
		}
	}

	public PushLocalGuidTable(GuidTable guidTable = null)
	{
		GuidTable = guidTable;
	}

	public override StackItem<PushLocalGuidTable> Clone(ItemManagedStack<PushLocalGuidTable> stack)
	{
		return new PushLocalGuidTable(stack, this);
	}

	private PushLocalGuidTable(ItemManagedStack<PushLocalGuidTable> stack, PushLocalGuidTable source)
		: base(stack)
	{
		GuidTable = source.GuidTable;
	}
}
