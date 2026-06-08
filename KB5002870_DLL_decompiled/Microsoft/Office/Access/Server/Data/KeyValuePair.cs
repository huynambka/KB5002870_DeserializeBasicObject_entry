using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Data;

[Serializable]
public struct KeyValuePair
{
	public object Key;

	[XmlElement(IsNullable = true)]
	public object Value;
}
