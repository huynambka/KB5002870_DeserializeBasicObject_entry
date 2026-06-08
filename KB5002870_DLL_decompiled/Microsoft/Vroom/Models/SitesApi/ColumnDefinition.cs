using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;

namespace Microsoft.Vroom.Models.SitesApi;

[ComplexType]
[DataContract(Name = "columnDefinition", Namespace = "oneDrive")]
public class ColumnDefinition : VroomObject
{
	[DataMember(Name = "columnGroup")]
	public string ColumnGroup { get; set; }

	[DataMember(Name = "customFormatter")]
	public string CustomFormatter { get; set; }

	[DataMember(Name = "description")]
	public string Description { get; set; }

	[DataMember(Name = "displayName")]
	public string DisplayName { get; set; }

	[DataMember(Name = "enforceUniqueValues")]
	public bool EnforceUniqueValues { get; set; }

	[DataMember(Name = "hidden")]
	public bool Hidden { get; set; }

	[DataMember(Name = "id")]
	public string Id { get; set; }

	[DataMember(Name = "indexed")]
	public bool Indexed { get; set; }

	[DataMember(Name = "name")]
	public string Name { get; set; }

	[DataMember(Name = "readOnly")]
	public bool ReadOnly { get; set; }

	[DataMember(Name = "required")]
	public bool Required { get; set; }
}
