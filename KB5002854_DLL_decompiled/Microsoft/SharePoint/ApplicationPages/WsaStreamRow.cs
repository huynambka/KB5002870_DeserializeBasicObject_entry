using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationPages;

[DataContract]
internal class WsaStreamRow
{
	[DataMember(IsRequired = true)]
	internal uint Tic;

	[DataMember(IsRequired = true)]
	internal object[] Vals;
}
