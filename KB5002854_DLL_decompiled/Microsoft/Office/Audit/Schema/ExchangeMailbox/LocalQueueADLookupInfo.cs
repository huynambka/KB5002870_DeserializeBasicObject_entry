using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public class LocalQueueADLookupInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public string Puid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OrgIdPuid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Smtp { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SearchScope { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? ConsumerMailbox { get; set; }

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
