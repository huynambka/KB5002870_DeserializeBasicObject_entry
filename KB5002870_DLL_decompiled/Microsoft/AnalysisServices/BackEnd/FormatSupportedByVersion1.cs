using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum FormatSupportedByVersion1
{
	Text,
	General,
	NumberDecimal,
	NumberWhole,
	CurrencyGeneral,
	Accounting,
	Currency,
	Percentage,
	Scientific,
	DateGeneral,
	DateLongDatePattern,
	DateShortDatePattern,
	DateMMDDYYY,
	DateDDDDMMMMDDYYYY,
	DateDDDDDDMMMMYYYY,
	DateMD,
	DateMonthDayPattern,
	DateDMMM,
	DateMMMD,
	DateDMMMYY,
	DateMMMDYY,
	DateMMMYY,
	DateMMMMYY,
	DateYearMonthPattern,
	DateMMMMDYYYY,
	DateDMMMMYYYY,
	DateMDYYHMMAMPM,
	DateMDYYHM,
	Datehmmsstt,
	DateHHmmss,
	Datehmmtt,
	DateHHmm,
	Boolean,
	Other,
	Ambiguous,
	Custom
}
