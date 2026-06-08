using System.Runtime.Serialization;

namespace Microsoft.FileServices;

[DataContract]
internal class PeoplePickerEntity
{
	[DataMember(EmitDefaultValue = false)]
	public EntityData EntityData;

	[DataMember(EmitDefaultValue = false)]
	public string ResolveText { get; set; }

	[DataMember]
	public bool IsResolved { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AutoFillKey { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Key { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AutoFillDisplayText { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DisplayText { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EntityType { get; set; }
}
