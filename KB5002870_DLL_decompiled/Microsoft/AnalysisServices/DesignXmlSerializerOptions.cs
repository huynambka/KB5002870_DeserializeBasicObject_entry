using System;

namespace Microsoft.AnalysisServices;

[Flags]
internal enum DesignXmlSerializerOptions
{
	Default = 0,
	IncludeForeignComponent = 1,
	DontForceSiteName = 2,
	DontWriteStartDocument = 4,
	IgnoreDesignTimeProperties = 8,
	IgnoreRuntimeProperties = 0x10,
	DontWriteSiteName = 0x20,
	DoNotUseNamespaces = 0x40
}
