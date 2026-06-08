using System;

namespace Microsoft.SharePoint.WebPartPages;

[Flags]
public enum ConsumerParameterCapabilities
{
	SupportsSingleValue = 0,
	SupportsAllValue = 1,
	SupportsEmptyValue = 2,
	SupportsMultipleValues = 4
}
