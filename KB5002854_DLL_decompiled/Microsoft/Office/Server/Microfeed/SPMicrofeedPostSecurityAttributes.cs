using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
public enum SPMicrofeedPostSecurityAttributes
{
	None = 0,
	PersistToPrivateFolder = 1,
	SecurityTrimContentUrl = 2
}
