using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "{7D40E829-711F-4672-9A7C-4098782BFA58}", Name = "ShortcutTargetInfo", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ShortcutTargetInfo
{
	[ClientCallable]
	internal string url { get; set; }

	[ClientCallable]
	internal Guid siteId { get; set; }

	[ClientCallable]
	internal Guid webId { get; set; }

	[ClientCallable]
	internal Guid uniqueId { get; set; }
}
