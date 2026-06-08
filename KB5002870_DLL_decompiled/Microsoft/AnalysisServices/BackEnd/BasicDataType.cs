using System;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Flags]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum BasicDataType
{
	Text = 1,
	DateTime = 2,
	NumberDecimal = 4,
	NumberNatural = 8,
	Currency = 0x10,
	Boolean = 0x20,
	Other = 0x40,
	Ambiguous = 0x80,
	Binary = 0x100,
	Auto = 0x200
}
