using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "BrowserFileHandling")]
[SubsetCallableType]
public enum SPBrowserFileHandling
{
	Permissive,
	Strict
}
