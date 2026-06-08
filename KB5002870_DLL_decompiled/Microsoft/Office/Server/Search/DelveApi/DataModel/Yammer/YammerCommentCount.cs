using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;

[DataContract]
internal class YammerCommentCount
{
	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public int Count { get; set; }
}
