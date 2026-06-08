using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum SandboxVersion
{
	None,
	SQL10_Kilimanjaro,
	SQL11_Denali,
	SQL11_O15,
	SQL15,
	Unsupported
}
