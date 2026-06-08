using System.Runtime.Serialization;

namespace Microsoft.Vroom.Helpers;

[DataContract]
public class ServerToServerIdentity
{
	[DataMember(IsRequired = true)]
	public IdentityProvider IdentityProvider { get; set; }

	[DataMember(IsRequired = false)]
	public string Cid { get; set; }

	[DataMember(IsRequired = true)]
	public string Puid { get; set; }

	[DataMember(IsRequired = true)]
	public string LocalizedDisplayName { get; set; }

	[DataMember(IsRequired = false)]
	public string TenantId { get; set; }

	[DataMember(IsRequired = false)]
	public string ObjectId { get; set; }

	[DataMember(IsRequired = false)]
	public string MemberName { get; set; }
}
