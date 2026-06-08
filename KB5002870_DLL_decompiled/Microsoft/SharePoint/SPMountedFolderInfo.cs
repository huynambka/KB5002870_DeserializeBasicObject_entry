using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "MountedFolderInfo", ServerTypeId = "{5F2BBB09-0544-46D4-B398-33BD3962D5BF}")]
internal sealed class SPMountedFolderInfo
{
	[ClientCallableProperty(SetProperty = false)]
	internal Uri WebUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Uri FolderUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Uri ListViewUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal int ItemId { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPListTemplateType ListTemplateType { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool HasEditPermission { get; private set; }

	internal SPMountedFolderInfo(Uri webUrl, Uri folderUrl, Uri listViewUrl, int itemId, SPListTemplateType listTemplateType, bool hasEditPermission)
	{
		if (null == webUrl)
		{
			throw new ArgumentNullException("webUrl");
		}
		if (null == folderUrl)
		{
			throw new ArgumentNullException("folderUrl");
		}
		if (null == listViewUrl)
		{
			throw new ArgumentNullException("listViewUrl");
		}
		WebUrl = webUrl;
		FolderUrl = folderUrl;
		ListViewUrl = listViewUrl;
		ItemId = itemId;
		ListTemplateType = listTemplateType;
		HasEditPermission = hasEditPermission;
	}
}
