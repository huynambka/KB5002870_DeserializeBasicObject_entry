using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUserCodeWebPartWrapper : SPUserCodeWrapper
{
	public override object Execute(SPUserCodeExecutionContext executionContext)
	{
		return null;
	}
}
