using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
public enum ChangeTypes
{
	Add = 1,
	All = 0xF,
	Delete = 4,
	Metadata = 8,
	Modify = 2,
	None = 0
}
