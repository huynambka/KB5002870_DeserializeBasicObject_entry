using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class SensitiveInformationInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public Guid? SensitiveType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? Count { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? UniqueCount { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? Confidence { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Location { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SensitiveInformationDetections>")]
	public SensitiveInformationDetectionsInfo SensitiveInformationDetections { get; set; }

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
