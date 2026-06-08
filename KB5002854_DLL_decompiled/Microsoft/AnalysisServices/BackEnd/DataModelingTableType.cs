using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum DataModelingTableType
{
	Regular,
	Date
}
