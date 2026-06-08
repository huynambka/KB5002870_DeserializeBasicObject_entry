using System;

namespace Microsoft.Office.InfoPath.Server.Converter;

[Flags]
internal enum CssStyleSearchOptions
{
	Default = 0,
	LocalOnly = 1,
	SearchAncestors = 2
}
