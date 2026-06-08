using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ClientSideComponent;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMonitoredScopeException : SPException
{
	public bool IsExpectedFailure { get; private set; }

	public SPMonitoredScopeException(bool isExpectedFailure, string exceptionData, int errorCode)
		: base(exceptionData, errorCode)
	{
		IsExpectedFailure = isExpectedFailure;
	}

	public SPMonitoredScopeException(bool isExpectedFailure, string exceptionData, Exception innerEx)
		: base(exceptionData, innerEx)
	{
		IsExpectedFailure = IsExpectedFailure;
	}

	public SPMonitoredScopeException(bool isExpectedFailure, string exceptionData)
		: base(exceptionData)
	{
		IsExpectedFailure = isExpectedFailure;
	}

	protected SPMonitoredScopeException(SerializationInfo si, StreamingContext sctx)
		: base(si, sctx)
	{
	}
}
