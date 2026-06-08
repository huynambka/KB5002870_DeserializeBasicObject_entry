using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum FormatCategory
{
	General,
	Number,
	Currency,
	DateTime,
	Boolean,
	Binary,
	Other
}
