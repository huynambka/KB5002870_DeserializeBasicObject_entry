using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Linq;

[DataContract]
public enum EntityState
{
	[EnumMember]
	Unchanged,
	[EnumMember]
	ToBeInserted,
	[EnumMember]
	ToBeUpdated,
	[EnumMember]
	ToBeRecycled,
	[EnumMember]
	ToBeDeleted,
	[EnumMember]
	Deleted
}
