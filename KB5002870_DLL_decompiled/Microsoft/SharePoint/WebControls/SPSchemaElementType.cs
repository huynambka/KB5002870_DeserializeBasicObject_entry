using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
public enum SPSchemaElementType
{
	[EnumMember]
	None,
	[EnumMember]
	TableViewOnly,
	[EnumMember]
	DetailViewOnly,
	[EnumMember]
	Both
}
