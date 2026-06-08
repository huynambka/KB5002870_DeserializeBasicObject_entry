using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPNumberFormatTypes
{
	Automatic = -1,
	NoDecimal,
	OneDecimal,
	TwoDecimals,
	ThreeDecimals,
	FourDecimals,
	FiveDecimals
}
