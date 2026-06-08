using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideComponentModulePath
{
	[DataMember(Name = "default")]
	public string Default { get; set; }

	[DataMember(Name = "debug")]
	public string Debug { get; set; }
}
