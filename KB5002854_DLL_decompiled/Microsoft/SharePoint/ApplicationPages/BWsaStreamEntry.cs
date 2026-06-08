using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationPages;

[DataContract]
internal class BWsaStreamEntry
{
	[DataMember(IsRequired = true)]
	internal uint Id;

	[DataMember(IsRequired = true)]
	internal uint Width;

	[DataMember(IsRequired = true)]
	internal WsaStreamRow[] Rows;
}
