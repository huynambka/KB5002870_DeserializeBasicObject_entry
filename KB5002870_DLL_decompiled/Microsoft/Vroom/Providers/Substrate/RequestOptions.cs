using System;

namespace Microsoft.Vroom.Providers.Substrate;

[Flags]
public enum RequestOptions
{
	None = 0,
	SkipFileSecurityTrimming = 1,
	AllowAutoRedirect = 2
}
