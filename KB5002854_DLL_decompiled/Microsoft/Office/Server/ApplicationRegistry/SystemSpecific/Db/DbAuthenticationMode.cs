using System;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
public enum DbAuthenticationMode
{
	PassThrough = 0,
	RevertToSelf = 2,
	RdbCredentials = 3,
	WindowsCredentials = 4
}
