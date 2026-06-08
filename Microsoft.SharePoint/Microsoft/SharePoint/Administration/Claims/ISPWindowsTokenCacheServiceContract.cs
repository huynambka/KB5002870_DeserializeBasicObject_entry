using System;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B9C RID: 7068
	[ServiceContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPWindowsTokenCacheServiceContract
	{
		// Token: 0x06011950 RID: 72016
		[OperationContract]
		void CacheHandle(IntPtr windowsHandle, int callerPid);

		// Token: 0x06011951 RID: 72017
		[OperationContract]
		IntPtr GetUserHandle(int callerPid);

		// Token: 0x06011952 RID: 72018
		[OperationContract]
		bool IsUserHandleCached(string username);
	}
}
