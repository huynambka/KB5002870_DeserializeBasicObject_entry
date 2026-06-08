using System;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Flags]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
public enum PackageContents
{
	Model = 1,
	LocalizedNames = 2,
	Permissions = 4,
	Properties = 8
}
