using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services;

[Flags]
public enum OpenWorkbookFlags
{
	[XmlIgnore]
	None = 0,
	NewWorkbook = 1,
	EditMode = 2,
	DisableUndo = 4,
	Recyclable = 8,
	ShouldCheckCanary = 0x10,
	InternalWorkbook = 0x20,
	EmbedView = 0x40,
	DisallowXls = 0x80
}
