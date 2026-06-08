using System;

namespace Microsoft.SharePoint.Portal.WebControls;

[Flags]
internal enum PropertyValidationType
{
	None = 0,
	Required = 1,
	Custom = 2,
	CustomRequired = 3
}
