using System;

namespace Microsoft.Office.Server.Discovery;

[Flags]
public enum SearchEverythingOptions
{
	None = 0,
	Exchange = 1,
	Sharepoint = 2
}
