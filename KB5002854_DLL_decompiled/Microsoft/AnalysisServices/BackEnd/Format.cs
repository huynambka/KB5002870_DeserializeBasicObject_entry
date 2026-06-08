using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum Format
{
	Text,
	General,
	NumberDecimal,
	NumberWhole,
	CurrencyGeneral,
	Currency,
	Percentage,
	Scientific,
	DateTimeGeneral,
	DateTimeShortDatePattern,
	DateTimeCustom,
	Boolean,
	Binary,
	Other,
	Ambiguous,
	Custom
}
