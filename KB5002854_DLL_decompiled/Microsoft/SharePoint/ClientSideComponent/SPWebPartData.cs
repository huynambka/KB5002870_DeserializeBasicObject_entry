using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public class SPWebPartData
{
	[DataMember(Name = "id")]
	public string Id { get; set; }

	[DataMember(Name = "instanceId")]
	public string InstanceId { get; set; }

	[DataMember(Name = "title")]
	public string Title { get; set; }

	[DataMember(Name = "description")]
	public string Description { get; set; }

	[DataMember(Name = "version")]
	public string Version { get; set; }

	[DataMember(Name = "properties")]
	public object Properties { get; set; }

	[DataMember(Name = "htmlProperties")]
	public object HtmlProperties { get; set; }
}
