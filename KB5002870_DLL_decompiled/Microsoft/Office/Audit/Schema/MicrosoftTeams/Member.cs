using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams;

[DataContract]
public class Member : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public string UPN { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public MemberRoleType Role { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CurrentRole { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OldRole { get; set; }

	[DataMember(EmitDefaultValue = false)]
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
