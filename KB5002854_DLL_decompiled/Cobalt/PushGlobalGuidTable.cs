using Cobalt.Base.Collections;

namespace Cobalt;

public class PushGlobalGuidTable : PushToCallContext<PushGlobalGuidTable>
{
	public GuidTable GuidTable { get; set; }

	public static GuidTable Current => PushToCallContext<PushGlobalGuidTable>.CurrentInstance?.GuidTable;

	public static GuidTable CurrentThrow
	{
		get
		{
			PushGlobalGuidTable currentInstance = PushToCallContext<PushGlobalGuidTable>.CurrentInstance;
			if (currentInstance != null && currentInstance.GuidTable != null)
			{
				return currentInstance.GuidTable;
			}
			throw new ErrorExceptionTag(18675463u, ErrorValue.GlobalGuidTableNotFound);
		}
	}

	public PushGlobalGuidTable(GuidTable guidTable = null)
	{
		GuidTable = guidTable;
	}

	public PushGlobalGuidTable(IdCompressionInfo idCompressionInfo)
		: this(idCompressionInfo?.GuidTable)
	{
	}

	public override StackItem<PushGlobalGuidTable> Clone(ItemManagedStack<PushGlobalGuidTable> stack)
	{
		return new PushGlobalGuidTable(stack, this);
	}

	private PushGlobalGuidTable(ItemManagedStack<PushGlobalGuidTable> stack, PushGlobalGuidTable source)
		: base(stack)
	{
		GuidTable = source.GuidTable;
	}
}
