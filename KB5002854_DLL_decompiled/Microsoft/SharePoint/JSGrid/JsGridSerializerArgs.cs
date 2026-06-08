using System.Runtime.Serialization;

namespace Microsoft.SharePoint.JSGrid;

[DataContract]
internal class JsGridSerializerArgs
{
	[DataMember]
	public string[] PagingInfo { get; set; }

	[DataMember]
	public int RequestType { get; set; }
}
