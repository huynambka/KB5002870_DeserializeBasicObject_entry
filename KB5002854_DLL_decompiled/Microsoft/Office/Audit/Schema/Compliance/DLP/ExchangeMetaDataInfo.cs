using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP;

[DataContract]
public class ExchangeMetaDataInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public string MessageID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string From { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> To { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> CC { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> BCC { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Subject { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? Sent { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? RecipientCount { get; set; }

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
