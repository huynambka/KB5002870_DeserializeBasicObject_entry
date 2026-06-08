using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class PerfCounterAdapterBase : IGetSetPerfCounterAdapter, IPerfCounterAdapter, ISimplePerfCounterAdapter
{
	public virtual bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
	{
		throw new NotImplementedException();
	}

	public virtual void Initialize()
	{
	}

	public virtual void Set(PerfCounterId id, long value)
	{
		throw new NotImplementedException();
	}

	public virtual void Set(PerfCounterId id, string instanceName, long value)
	{
		throw new NotImplementedException();
	}

	public virtual void Add(PerfCounterId id, long value)
	{
		throw new NotImplementedException();
	}

	public virtual void Add(PerfCounterId id, string instanceName, long value)
	{
		throw new NotImplementedException();
	}

	public virtual long GetCountValue(PerfCounterId id)
	{
		throw new NotImplementedException();
	}

	public virtual long GetCountValue(PerfCounterId id, string instanceName)
	{
		throw new NotImplementedException();
	}

	public virtual long GetRawValue(PerfCounterId id)
	{
		throw new NotImplementedException();
	}

	public virtual long GetRawValue(PerfCounterId id, string instanceName)
	{
		throw new NotImplementedException();
	}
}
