using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.Home;

[ClientCallableType(ServerTypeId = "{B1CCFD39-CEE6-49E8-919C-36D99926D6DC}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
[Serializable]
internal sealed class SharePointHomeDataCacheContext
{
	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public int ListItemId { get; internal set; }

	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string Hash { get; internal set; }

	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string MySiteUrl { get; internal set; }

	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string Time { get; internal set; }

	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string Version { get; internal set; }

	[ClientCallable(RequiredRight = ResourceRight.None, IsBeta = true)]
	public SharePointHomeDataCacheContext()
	{
	}
}
