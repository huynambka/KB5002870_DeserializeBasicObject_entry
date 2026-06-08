using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema;

[DataContract]
public class ModifiedProperty : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OldValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string NewValue { get; set; }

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
