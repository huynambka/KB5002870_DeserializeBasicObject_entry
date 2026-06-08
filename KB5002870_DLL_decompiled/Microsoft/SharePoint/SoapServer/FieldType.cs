using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "FieldType")]
public enum FieldType
{
	Invalid,
	Integer,
	Text,
	Note,
	DateTime,
	Counter,
	Choice,
	Lookup,
	Boolean,
	Number,
	Currency,
	URL,
	Computed,
	Threading,
	Guid,
	MultiChoice,
	GridChoice,
	Calculated,
	File,
	Attachments,
	User,
	Recurrence,
	CrossProjectLink,
	ModStat,
	AllDayEvent,
	Geolocation,
	Error
}
