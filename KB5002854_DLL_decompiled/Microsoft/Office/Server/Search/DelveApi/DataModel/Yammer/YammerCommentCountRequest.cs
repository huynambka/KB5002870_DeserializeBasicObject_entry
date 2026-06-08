using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;

[DataContract]
public sealed class YammerCommentCountRequest
{
	[DataMember]
	public string[] Urls { get; set; }
}
