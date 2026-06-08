using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Flags]
public enum WebObjectType
{
	Project = 1,
	Task = 2,
	Document = 4,
	Issue = 8,
	Risk = 0x10,
	Commitment = 0x20,
	GenericSharePointListItem = 0x40,
	AllObjectTypes = 0xFF
}
