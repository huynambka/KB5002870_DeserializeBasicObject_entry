using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "073E22D2-B763-4F8E-B3B0-8DC1E425AC62", Name = "WebAppUrlsByAction", ValueObject = true, IsBeta = true)]
[SubsetCallableType]
public class SPWebAppUrlsByAction
{
	[ClientCallable]
	public string Action { get; set; }

	[ClientCallable]
	public List<WebAppExtUrlPair> UrlsByExt { get; set; }
}
