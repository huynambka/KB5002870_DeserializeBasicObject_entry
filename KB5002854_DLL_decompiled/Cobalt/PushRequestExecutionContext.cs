using Cobalt.Base.Collections;

namespace Cobalt;

public class PushRequestExecutionContext : PushToCallContext<PushRequestExecutionContext>
{
	public RequestExecutionContext ExecutionContext { get; set; }

	public static RequestExecutionContext Current => PushToCallContext<PushRequestExecutionContext>.CurrentInstance?.ExecutionContext;

	public PushRequestExecutionContext(RequestExecutionContext executionContext)
	{
		ExecutionContext = executionContext;
	}

	public override StackItem<PushRequestExecutionContext> Clone(ItemManagedStack<PushRequestExecutionContext> stack)
	{
		return new PushRequestExecutionContext(stack, this);
	}

	private PushRequestExecutionContext(ItemManagedStack<PushRequestExecutionContext> stack, PushRequestExecutionContext source)
		: base(stack)
	{
		ExecutionContext = source.ExecutionContext;
	}
}
