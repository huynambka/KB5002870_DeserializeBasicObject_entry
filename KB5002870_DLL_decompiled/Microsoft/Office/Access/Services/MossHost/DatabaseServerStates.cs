using System;

namespace Microsoft.Office.Access.Services.MossHost;

[Flags]
public enum DatabaseServerStates
{
	Active = 1,
	Locked = 2,
	Reserved = 4
}
