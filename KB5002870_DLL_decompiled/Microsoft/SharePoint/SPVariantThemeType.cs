using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true)]
public enum SPVariantThemeType
{
	None = 0,
	Soft = 2,
	Strong = 3
}
