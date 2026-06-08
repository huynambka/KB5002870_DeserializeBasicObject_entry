using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(ServerTypeId = "{F0BE8AB9-1B53-41FA-84B3-BC6145595FCB}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MySiteDocumentMoveUtility
{
	[ClientCallable]
	public static bool FirstRunDocumentMove(SPWeb web)
	{
		MySiteDocumentMoveHelper mySiteDocumentMoveHelper = new MySiteDocumentMoveHelper(web);
		return mySiteDocumentMoveHelper.MoveDocsInMysiteToMybrary();
	}
}
