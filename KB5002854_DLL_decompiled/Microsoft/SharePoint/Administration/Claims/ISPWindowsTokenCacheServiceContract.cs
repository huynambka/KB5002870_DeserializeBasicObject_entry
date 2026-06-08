using System;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPWindowsTokenCacheServiceContract
{
	[OperationContract]
	void CacheHandle(IntPtr windowsHandle, int callerPid);

	[OperationContract]
	IntPtr GetUserHandle(int callerPid);

	[OperationContract]
	bool IsUserHandleCached(string username);
}
