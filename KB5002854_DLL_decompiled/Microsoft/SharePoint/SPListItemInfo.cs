using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPListItemInfo
{
	[PoundPercentUnsafe(ID = "7037a270-75cb-45ba-a80a-1ff19d5488c1", AlternateNotImplemented = true)]
	public string Url { get; set; }

	public int Id { get; set; }

	public string Title { get; set; }

	public bool IsFolder { get; set; }

	internal SPListItemInfo(string url, int id, string title, bool isFolder)
	{
		Url = url;
		Id = id;
		Title = title;
		IsFolder = isFolder;
	}
}
