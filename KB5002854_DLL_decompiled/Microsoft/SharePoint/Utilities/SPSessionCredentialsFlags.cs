using System;

namespace Microsoft.SharePoint.Utilities;

[Flags]
public enum SPSessionCredentialsFlags : byte
{
	None = 0,
	RequireAuthentication = 1
}
