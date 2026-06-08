using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[DataContract]
public class IdentityTypeValuePair : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string ID { get; set; }

	[DataMember(IsRequired = true)]
	public IdentityType Type { get; set; }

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
