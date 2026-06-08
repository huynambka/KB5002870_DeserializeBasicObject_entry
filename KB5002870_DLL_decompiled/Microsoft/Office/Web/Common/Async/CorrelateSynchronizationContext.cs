using System;
using System.Threading;

namespace Microsoft.Office.Web.Common.Async;

internal class CorrelateSynchronizationContext : SynchronizationContext
{
	private readonly Guid _correlation;

	public CorrelateSynchronizationContext(Guid correlation)
	{
		_correlation = correlation;
	}

	public override void Post(SendOrPostCallback callback, object state)
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			RunAsync(callback, state);
		});
	}

	private void RunAsync(SendOrPostCallback callback, object state)
	{
		SynchronizationContext.SetSynchronizationContext(this);
		if (Config.GetValue("UseResetRequestCorrelationStackInCorrelateSynchronizationContext", defaultValue: false))
		{
			Log.ResetRequestCorrelationStack(Guid.Empty);
		}
		else
		{
			Guid guid = Log.CorrelationGet();
			while (guid != Guid.Empty)
			{
				Log.CorrelationEnd();
				guid = Log.CorrelationGet();
			}
		}
		using (new CorrelationStarter(_correlation))
		{
			callback(state);
		}
	}
}
