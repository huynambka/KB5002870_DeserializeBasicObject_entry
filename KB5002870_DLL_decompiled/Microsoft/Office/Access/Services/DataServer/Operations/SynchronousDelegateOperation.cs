namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class SynchronousDelegateOperation : Operation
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

	internal SynchronousDelegateOperation(SynchronousDelegateHandler handler)
	{
		m_handler = handler;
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
