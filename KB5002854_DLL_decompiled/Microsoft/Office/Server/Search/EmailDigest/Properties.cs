using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class Properties
{
	[DataMember]
	public int Action { get; set; }

	[DataMember]
	public int[] Blob { get; set; }

	[DataMember]
	public int ObjectSource { get; set; }

	[DataMember]
	public string Time { get; set; }

	[DataMember]
	public int Weight { get; set; }
}
