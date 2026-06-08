using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum DAXAggregation
{
	Sum,
	Count,
	Average,
	Max,
	Min,
	StdDev,
	StdDevp,
	Var,
	Varp,
	DistinctCount
}
