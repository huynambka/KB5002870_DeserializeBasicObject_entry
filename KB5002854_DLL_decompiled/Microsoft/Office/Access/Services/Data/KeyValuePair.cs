using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Data;

[Imported]
[Serializable]
public struct KeyValuePair
{
	[PreserveCase]
	public object Key;

	[PreserveCase]
	[XmlElement(IsNullable = true)]
	public object Value;
}
