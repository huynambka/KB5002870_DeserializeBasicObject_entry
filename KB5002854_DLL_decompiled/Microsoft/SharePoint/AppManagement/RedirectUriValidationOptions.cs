using System;

namespace Microsoft.SharePoint.AppManagement;

[Flags]
internal enum RedirectUriValidationOptions
{
	None = 0,
	AllowHttp = 1,
	AllowHttps = 2,
	AllowAnyScheme = 3
}
