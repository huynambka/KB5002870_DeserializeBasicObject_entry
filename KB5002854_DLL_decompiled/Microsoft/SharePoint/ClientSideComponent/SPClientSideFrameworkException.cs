using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ClientSideComponent;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPClientSideFrameworkException : SPMonitoredScopeException
{
	public SPClientSideFrameworkException(string exceptionData, SPClientSideFrameworkExceptionType exceptionType, bool isExpectedFailure = false)
		: base(isExpectedFailure, exceptionData, (int)exceptionType)
	{
	}

	public SPClientSideFrameworkException(string exceptionData, Exception innerEx, bool isExpectedFailure = false)
		: base(isExpectedFailure, exceptionData, innerEx)
	{
	}
}
