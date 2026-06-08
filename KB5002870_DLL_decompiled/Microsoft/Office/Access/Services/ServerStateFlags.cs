using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services;

[Flags]
public enum ServerStateFlags
{
	[XmlIgnore]
	None = 0,
	[XmlIgnore]
	Probation = 1,
	ShuttingDown = 2
}
