using System;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

[Flags]
[Serializable]
public enum ChangeTypes
{
	Add = 2,
	All = 0x20,
	Delete = 8,
	Metadata = 0x10,
	Modify = 4,
	None = 1
}
