using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "MountPointInfo", ServerTypeId = "{30BC42FC-5AEB-4221-9BF1-6181619B9AA0}")]
internal sealed class SPMountPointInfo
{
	[ClientCallableProperty(SetProperty = false)]
	internal string Name { get; private set; }

	internal Guid SiteId { get; private set; }

	internal Guid WebId { get; private set; }

	internal Guid ItemUniqueId { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Uri RedirectUrl { get; private set; }

	internal Uri ViewUrl { get; private set; }

	internal SPMountPointInfo(string name, Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId, Uri redirectUrl, Uri viewUrl)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (null == redirectUrl)
		{
			throw new ArgumentNullException("redirectUrl");
		}
		if (null == viewUrl)
		{
			throw new ArgumentNullException("viewUrl");
		}
		Name = name;
		SiteId = targetSiteId;
		WebId = targetWebId;
		ItemUniqueId = targetItemUniqueId;
		RedirectUrl = redirectUrl;
		ViewUrl = viewUrl;
	}
}
