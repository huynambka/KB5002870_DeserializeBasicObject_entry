using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.ThreatIntelligence;

[DataContract]
public class AttachmentData : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public string FileName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FileType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SHA256 { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MalwareFamily { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? FileVerdict { get; set; }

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
