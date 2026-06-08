using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class Editor
{
	[DataMember]
	public string title { get; set; }

	[DataMember]
	public string email { get; set; }
}
