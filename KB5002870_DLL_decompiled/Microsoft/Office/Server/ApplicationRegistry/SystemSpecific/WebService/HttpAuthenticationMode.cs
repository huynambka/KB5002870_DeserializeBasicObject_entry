using System;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
public enum HttpAuthenticationMode
{
	PassThrough = 0,
	RevertToSelf = 2,
	Credentials = 3,
	WindowsCredentials = 4
}
