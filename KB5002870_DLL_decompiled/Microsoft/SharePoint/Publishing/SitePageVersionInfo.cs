using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageVersionInfo", ServerTypeId = "a76110e2-0be3-4472-950b-f45d7efab716", ValueObject = true)]
internal sealed class SitePageVersionInfo
{
	[ClientCallable(IsBeta = true)]
	public string LastVersionCreatedBy { get; internal set; }

	[ClientCallable(IsBeta = true)]
	public DateTime LastVersionCreated { get; internal set; }
}
