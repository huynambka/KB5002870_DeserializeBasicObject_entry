using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("7A956EEC-0193-48df-880D-8DBA13A867B0")]
public enum DimensionStorageMode
{
	Molap,
	Rolap,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	InMemory
}
