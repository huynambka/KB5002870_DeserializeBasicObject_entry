using System;
using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class CorrelationStarter : IDisposable
{
	private bool CorrelationStarted { get; set; }

	public Guid CorrelationGuid { get; private set; }

	private bool PerfCounterCorrelationStarted { get; set; }

	private Stack<Guid> ExistingCorrelations { get; set; }

	public CorrelationStarter()
	{
		CorrelationGuid = Log.CorrelationGet();
		CorrelationStarted = false;
		if (CorrelationGuid.Equals(Guid.Empty))
		{
			CorrelationGuid = Log.CorrelationStart();
			CorrelationStarted = true;
		}
	}

	public CorrelationStarter(Guid correlationGuid)
	{
		CorrelationGuid = correlationGuid;
		CorrelationStarted = false;
		if (!correlationGuid.Equals(Log.CorrelationGet()))
		{
			ExistingCorrelations = new Stack<Guid>();
			Guid guid = Log.CorrelationGet();
			while (guid != Guid.Empty)
			{
				ExistingCorrelations.Push(guid);
				Log.CorrelationEnd();
				guid = Log.CorrelationGet();
			}
			Log.CorrelationStart(correlationGuid);
			CorrelationStarted = true;
		}
	}

	public CorrelationStarter(Guid correlationGuid, IPerfCorrelatable perfCorrelation)
		: this(correlationGuid)
	{
		if (perfCorrelation != null)
		{
			PerfCounterCorrelationStarted = HostEnvironment.PerfCounterAdapter.SetCorrelationId(perfCorrelation);
		}
	}

	public CorrelationStarter(IPerfCorrelatable perfCorrelation)
	{
		CorrelationStarted = false;
		if (perfCorrelation != null)
		{
			PerfCounterCorrelationStarted = HostEnvironment.PerfCounterAdapter.SetCorrelationId(perfCorrelation);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	~CorrelationStarter()
	{
		Dispose(disposing: false);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (CorrelationStarted)
		{
			Log.CorrelationEnd();
			CorrelationStarted = false;
			Guid guid = Log.CorrelationGet();
			while (guid != Guid.Empty)
			{
				Log.TraceTag(17339073u, (LogCategory)385, Log.Level.Error, "BUG! Correlation {0} is not properly ended. Ending it now.", guid);
				Log.CorrelationEnd();
				guid = Log.CorrelationGet();
			}
			if (ExistingCorrelations != null)
			{
				while (ExistingCorrelations.Count > 0)
				{
					Log.CorrelationStart(ExistingCorrelations.Pop());
				}
			}
		}
		if (PerfCounterCorrelationStarted)
		{
			HostEnvironment.PerfCounterAdapter.SetCorrelationId(null);
			PerfCounterCorrelationStarted = false;
		}
	}
}
