using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams;

[DataContract]
public class Member : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, Name = "<UPN>")]
	public string UPN { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<Role>")]
	public MemberRoleType Role { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CurrentRole { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OldRole { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DisplayName>")]
	public string DisplayName { get; set; }

	ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

	public virtual void Initialize()
	{
	}

	public virtual void Validate()
	{
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
