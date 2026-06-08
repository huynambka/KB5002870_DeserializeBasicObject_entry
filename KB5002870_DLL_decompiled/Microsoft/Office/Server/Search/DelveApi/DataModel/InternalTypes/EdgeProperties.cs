using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal sealed class EdgeProperties
{
	[DataMember]
	public int Action { get; set; }

	[DataMember]
	public byte[] Blob { get; set; }

	[DataMember]
	public string BlobContent { get; set; }

	[DataMember]
	public int ObjectSource { get; set; }

	[DataMember]
	public string Time { get; set; }

	[DataMember]
	public int Weight { get; set; }
}
