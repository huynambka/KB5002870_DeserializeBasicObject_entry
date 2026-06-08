using System;

namespace Microsoft.SharePoint.Client;

[Flags]
public enum ClientLibraryTargets
{
	None = 0,
	DotNetFramework = 1,
	JavaScript = 2,
	Silverlight = 4,
	RESTful = 8,
	IntrinsicRESTful = 0x10,
	All = 0xFFFFFFF,
	NonRESTful = 0xFFFFFE7,
	NonJavaScript = 0xFFFFFFD
}
