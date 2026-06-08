using System.Runtime.Serialization;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public enum ContentOrigin
{
	[EnumMember]
	Unspecified,
	[EnumMember]
	PreExisting,
	[EnumMember]
	EditSession
}
