using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "E6E88CA4-B529-4E87-9199-AEAA3F9D0CF9", Name = "WopiWebAppProperties", ValueObject = true, IsBeta = true)]
[SubsetCallableType]
public class SPWOPIWebAppProperties
{
	[ClientCallable]
	public string App { get; set; }

	[ClientCallable]
	public string BootstrapperUrl { get; set; }

	[ClientCallable]
	public List<SPWebAppUrlsByAction> ListByAction { get; set; }
}
