using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class UserActivity
{
	[DataMember]
	public List<ContentItem> RecentlyModified { get; set; }
}
