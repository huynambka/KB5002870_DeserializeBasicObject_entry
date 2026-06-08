using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ViewScope", ServerTypeId = "{ABA82FB7-B9B3-4b03-9D2A-0D82F3199037}")]
[SubsetCallableType]
public enum SPViewScope
{
	[ClientCallable(Name = "DefaultValue")]
	Default,
	Recursive,
	RecursiveAll,
	FilesOnly
}
