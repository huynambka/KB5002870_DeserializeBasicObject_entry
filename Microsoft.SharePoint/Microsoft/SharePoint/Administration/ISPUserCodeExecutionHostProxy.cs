using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F96 RID: 8086
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPUserCodeExecutionHostProxy
	{
		// Token: 0x06013F11 RID: 81681
		object Execute(Type userCodeWrapperType, Guid siteCollectionId, SPUserToken userToken, string affinityBucketName, SPUserCodeExecutionContext executionContext);

		// Token: 0x06013F12 RID: 81682
		bool Ping();
	}
}
