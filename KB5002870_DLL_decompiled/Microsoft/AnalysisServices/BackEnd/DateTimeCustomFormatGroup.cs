using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum DateTimeCustomFormatGroup
{
	GeneralLongDateTime,
	GeneralShortDateTime,
	LongDate,
	ShortDate,
	YearMonth,
	MonthDay,
	LongTime,
	ShortTime,
	SortableDateTime
}
