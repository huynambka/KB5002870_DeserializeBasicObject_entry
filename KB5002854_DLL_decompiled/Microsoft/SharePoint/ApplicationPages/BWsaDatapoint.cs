using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationPages;

[DataContract]
internal class BWsaDatapoint
{
	[DataMember(IsRequired = true)]
	internal uint Id;

	[DataMember(IsRequired = true)]
	internal uint Val;

	[DataMember(IsRequired = true)]
	internal uint Tic;
}
