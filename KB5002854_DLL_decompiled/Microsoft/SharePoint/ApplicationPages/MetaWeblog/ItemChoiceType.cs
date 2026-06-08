using System;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
[XmlType(IncludeInSchema = false)]
public enum ItemChoiceType
{
	array,
	base64,
	boolean,
	[XmlEnum("dateTime.iso8601")]
	dateTimeiso8601,
	@double,
	i4,
	@int,
	@string,
	@struct,
	value
}
