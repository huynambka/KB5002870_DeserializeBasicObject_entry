using System;
using System.Collections.Generic;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPReliabilityMonitor))]
internal class SPReliabilityMonitorWrapper : SPWrapperBase<SPReliabilityMonitor>, ISPReliabilityMonitor, IDisposable
{
	public SPReliabilityMonitorWrapper(SPReliabilityMonitor underlying, ISelma selma)
		: base(underlying, selma)
	{
	}

	public void Dispose()
	{
		((SPReliabilityMonitorBase)base.Underlying).Dispose();
	}

	public void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)base.Underlying).ExpectedFailure(tag, ex, properties);
	}

	public void Success(Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)base.Underlying).Success((Dictionary<string, object>)null);
	}

	public void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)base.Underlying).UnexpectedFailure(ex, properties);
	}

	public void UnexpectedFailure(string message, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)base.Underlying).UnexpectedFailure(message, properties);
	}

	public void UnexpectedFailure(uint tag, string message, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)base.Underlying).UnexpectedFailure(tag, message, properties);
	}

	public void UnexpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)base.Underlying).UnexpectedFailure(tag, ex, properties);
	}
}
