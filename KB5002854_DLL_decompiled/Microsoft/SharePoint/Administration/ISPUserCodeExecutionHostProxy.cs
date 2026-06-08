using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPUserCodeExecutionHostProxy
{
	object Execute(Type userCodeWrapperType, Guid siteCollectionId, SPUserToken userToken, string affinityBucketName, SPUserCodeExecutionContext executionContext);

	bool Ping();
}
