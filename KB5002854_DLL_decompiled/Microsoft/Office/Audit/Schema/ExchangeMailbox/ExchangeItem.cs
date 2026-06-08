using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public class ExchangeItem : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Id { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Subject { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public ExchangeFolder ParentFolder { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Attachments { get; set; }

	ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

	public virtual void Initialize()
	{
		if (ParentFolder != null)
		{
			ParentFolder.Initialize();
		}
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
