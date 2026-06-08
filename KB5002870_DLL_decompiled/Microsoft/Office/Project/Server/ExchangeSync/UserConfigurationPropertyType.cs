using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[Flags]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum UserConfigurationPropertyType
{
	Id = 1,
	Dictionary = 2,
	XmlData = 4,
	BinaryData = 8,
	All = 0x10
}
