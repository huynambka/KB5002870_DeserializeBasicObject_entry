using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public class ExchangeFolder : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Id { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Path { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MemberSid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MemberRights { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MemberUpn { get; set; }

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
