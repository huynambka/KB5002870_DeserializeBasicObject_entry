namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class SynchronousDelegateUserOperation : UserOperation
{
	private SynchronousDelegateHandler m_handler;

	private object m_returnedObject;

	internal object ReturnedObject
	{
		get
		{
			return m_returnedObject;
		}
		set
		{
			m_returnedObject = value;
		}
	}

	internal SynchronousDelegateUserOperation(SynchronousDelegateHandler handler)
		: this(handler, Operation.EmptyOperationBehavior)
	{
	}

	internal SynchronousDelegateUserOperation(SynchronousDelegateHandler handler, OperationBehaviorAttribute behavior)
	{
		m_handler = handler;
		SetOperationBehavior(behavior);
	}

	protected override void StartExecution()
	{
		ReturnedObject = m_handler(this);
		Finish();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
