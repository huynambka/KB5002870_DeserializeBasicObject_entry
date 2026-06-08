using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.SharePoint;

namespace Microsoft.Vroom.Models.SitesApi;

[DataContract(Name = "baseItem", Namespace = "oneDrive")]
[EntityType]
public class BaseItem : VroomObject
{
	[Caml("Author", new string[] { "Author_x005f_Name", "Author_x005f_Title", "AppAuthor" })]
	[DataMember(Name = "createdBy")]
	public virtual IdentitySet CreatedBy { get; set; }

	[Caml("Created", new string[] { "Created_x0020_Date" })]
	[DataMember(Name = "createdDateTime")]
	public virtual DateTimeOffset? CreatedDateTime { get; set; }

	[DataMember(Name = "description")]
	public virtual string Description { get; set; }

	[Caml("DocConcurrencyNumber")]
	[DataMember(Name = "eTag")]
	public virtual string ETag { get; set; }

	[Caml("ID")]
	[DataMember(Name = "id")]
	[Key]
	public virtual string Id { get; set; }

	[Caml("Editor", new string[] { "Editor_x005f_Name", "Editor_x005f_Title", "AppEditor" })]
	[DataMember(Name = "lastModifiedBy")]
	public virtual IdentitySet LastModifiedBy { get; set; }

	[Caml("Modified", new string[] { "Last_x0020_Modified" })]
	[DataMember(Name = "lastModifiedDateTime")]
	public virtual DateTimeOffset? LastModifiedDateTime { get; set; }

	[DataMember(Name = "name")]
	public virtual string Name { get; set; }

	[Caml("ParentUniqueId")]
	[DataMember(Name = "parentReference")]
	public virtual ItemReference ParentReference { get; set; }

	[Caml("FileRef")]
	[DataMember(Name = "webUrl")]
	public virtual string WebUrl { get; set; }
}
