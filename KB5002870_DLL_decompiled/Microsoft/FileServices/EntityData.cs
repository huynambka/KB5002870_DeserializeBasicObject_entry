using System.Runtime.Serialization;

namespace Microsoft.FileServices;

[DataContract]
internal class EntityData
{
	[DataMember(EmitDefaultValue = false)]
	public string SPGroupID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string PrincipalType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AccountName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Email { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SPUserID { get; set; }
}
