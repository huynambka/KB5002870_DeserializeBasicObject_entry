using System;

namespace Microsoft.SharePoint.Publishing;

[Obsolete("This enum is obsolete - use the specialized Office services instead for conversions", false)]
public enum PageConversionPriority
{
	Immediately,
	High,
	Medium,
	Low
}
