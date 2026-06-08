using System.Security.Permissions;

namespace Microsoft.SharePoint.WebPartPages;

internal interface ISharePointDataConsumer
{
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	void SetData(int rowCount, object[,] data);
}
