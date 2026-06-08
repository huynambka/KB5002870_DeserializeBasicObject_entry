using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum ShardingMode
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	NotSharded,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	Sharded
}
