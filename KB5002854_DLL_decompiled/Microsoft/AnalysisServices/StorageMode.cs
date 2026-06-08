using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("D5057FA3-045C-413b-A2F5-9C785BA55303")]
public enum StorageMode
{
	Molap,
	Rolap,
	Holap,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	InMemory
}
