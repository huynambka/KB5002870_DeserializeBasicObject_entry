using System;

namespace Microsoft.SharePoint;

[Flags]
public enum SPWebPropertyBagUpdateFlags
{
	None = 0,
	BypassQuotaCheck = 1
}
