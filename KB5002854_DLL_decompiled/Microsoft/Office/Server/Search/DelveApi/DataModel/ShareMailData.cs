using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ShareMailData
{
	[DataMember]
	public string ContentId { get; set; }

	[DataMember]
	public string MessageText { get; set; }

	[DataMember]
	public string[] RecipientEmailsList { get; set; }

	internal byte[] ImageBytes { get; set; }

	internal byte[] SendersMugshot { get; set; }

	internal byte[] AppstoreImageBytes { get; set; }

	internal string MessageBody { get; set; }

	internal string DocumentTitle { get; set; }

	internal string DocumentAddress { get; set; }

	internal string SenderFullName { get; set; }
}
