using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams;

[DataContract]
public class KeyValuePair : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Key { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Value { get; set; }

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
