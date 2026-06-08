using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum DataSourceTypeGroup
{
	Relational_Database,
	Multidimensional_Source,
	Data_Feed,
	Text_File
}
