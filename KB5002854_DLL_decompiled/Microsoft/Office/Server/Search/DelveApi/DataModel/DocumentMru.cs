using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class DocumentMru
{
	[DataMember]
	public string Application { get; set; }

	[DataMember]
	public string FileName { get; set; }

	[DataMember]
	public string IconUrl { get; set; }

	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string IsPinned { get; set; }

	[DataMember]
	public string LinkLocation { get; set; }

	[DataMember]
	public string TimeStamp { get; set; }
}
