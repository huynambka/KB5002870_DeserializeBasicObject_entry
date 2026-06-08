using System;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class EventHandlerWrapper
{
	private EventHandler handler;

	public EventHandlerWrapper(EventHandler handler)
	{
		this.handler = (EventHandler)Delegate.Combine(this.handler, handler);
	}

	public void Handler(object sender, EventArgs e)
	{
		GlobalExceptionHandlerHelper.TransactionFailureExceptionCatcher(delegate
		{
			handler(sender, e);
		});
	}
}
