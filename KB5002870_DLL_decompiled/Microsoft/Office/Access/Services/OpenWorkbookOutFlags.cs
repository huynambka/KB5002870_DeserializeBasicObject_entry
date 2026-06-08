using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services;

[Flags]
public enum OpenWorkbookOutFlags
{
	[XmlIgnore]
	None = 0,
	ViewOnly = 1,
	HasOpenItemPermission = 2,
	HasEditItemPermission = 4,
	RequiresCheckOut = 8,
	Biff8Format = 0x100,
	HasUnsupportedFeatures = 0x200,
	SupportsEditing = 0x400
}
