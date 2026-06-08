using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AutodiscoverResponse
{
	public Dictionary<AutodiscoverSetting, Uri> Urls { get; set; }

	public AutodiscoverError Error { get; set; }
}
