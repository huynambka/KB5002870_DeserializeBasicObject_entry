using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;

namespace Microsoft.Vroom.Models.SitesApi;

[DataContract(Name = "contentType", Namespace = "oneDrive")]
[EntityType]
public class ContentType : VroomObject
{
	[DataMember(Name = "id")]
	[Key]
	public string Id { get; set; }

	[DataMember(Name = "description")]
	public string Description { get; set; }

	[DataMember(Name = "group")]
	public string Group { get; set; }

	[DataMember(Name = "hidden")]
	public bool Hidden { get; set; }

	[DataMember(Name = "inheritedFrom")]
	public ItemReference InheritedFrom { get; set; }

	[DataMember(Name = "name")]
	public string Name { get; set; }

	[DataMember(Name = "parentId")]
	public string ParentId { get; set; }

	[DataMember(Name = "readOnly")]
	public bool ReadOnly { get; set; }

	[DataMember(Name = "sealed")]
	public bool Sealed { get; set; }
}
