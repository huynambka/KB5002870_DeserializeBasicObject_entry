using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils.Thread;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class CloseableSynchronizer : Synchronizer, IStateChangeNotifier
{
	private readonly IWorkerMonitor monitor;

	private bool closed;

	internal CloseableSynchronizer(IClock clock, IWorkerMonitor monitor)
		: base(clock, monitor)
	{
		this.monitor = monitor;
	}

	internal void Close()
	{
		closed = true;
		monitor.PulseAll((object)this);
	}

	public void NotifyStateChange()
	{
		monitor.PulseAll((object)this);
	}

	protected override void Wait(TimeSpan period)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (closed)
		{
			throw new JournalException("Callback manager has been disposed, not waiting.");
		}
		try
		{
			((Synchronizer)this).Wait(period);
		}
		finally
		{
			if (closed)
			{
				throw new JournalException("Callback manager has been disposed, not waiting.");
			}
		}
	}
}
