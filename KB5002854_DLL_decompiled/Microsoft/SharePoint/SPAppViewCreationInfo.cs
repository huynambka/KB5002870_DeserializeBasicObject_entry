using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "52A8011D-98C5-466F-9CDE-2E5EF9CC811B", ValueObject = true, IsBeta = true, Name = "AppViewCreationInfo")]
internal class SPAppViewCreationInfo
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public Guid AppId { get; set; }

	[ClientCallable]
	public bool IsPrivate { get; set; }
}
