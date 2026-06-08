using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum DataModelingRolePermission
{
	None,
	Read,
	Refresh,
	ReadRefresh,
	Administrator
}
