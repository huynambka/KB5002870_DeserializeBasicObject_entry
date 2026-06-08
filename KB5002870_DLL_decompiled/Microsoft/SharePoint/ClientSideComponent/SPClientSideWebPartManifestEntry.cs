using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public class SPClientSideWebPartManifestEntry
{
	[DataMember(Name = "title")]
	public Dictionary<string, string> Title { get; set; }

	[DataMember(Name = "description")]
	public Dictionary<string, string> Description { get; set; }

	[DataMember(Name = "officeFabricIconFontName")]
	public string OfficeFabricIconFontName { get; set; }

	[DataMember(Name = "iconImageUrl")]
	public string IconImageUrl { get; set; }

	[DataMember(Name = "groupId")]
	public string GroupId { get; set; }

	[DataMember(Name = "group")]
	public Dictionary<string, string> Group { get; set; }

	[DataMember(Name = "properties")]
	public Dictionary<string, object> Properties { get; set; }

	internal SPClientSideWebPartManifestEntry DeepCopy()
	{
		SPClientSideWebPartManifestEntry sPClientSideWebPartManifestEntry = new SPClientSideWebPartManifestEntry();
		if (Title != null)
		{
			sPClientSideWebPartManifestEntry.Title = new Dictionary<string, string>(Title);
		}
		if (Description != null)
		{
			sPClientSideWebPartManifestEntry.Description = new Dictionary<string, string>(Description);
		}
		sPClientSideWebPartManifestEntry.OfficeFabricIconFontName = OfficeFabricIconFontName;
		sPClientSideWebPartManifestEntry.IconImageUrl = IconImageUrl;
		sPClientSideWebPartManifestEntry.GroupId = GroupId;
		if (Group != null)
		{
			sPClientSideWebPartManifestEntry.Group = new Dictionary<string, string>(Group);
		}
		if (Properties != null)
		{
			sPClientSideWebPartManifestEntry.Properties = new Dictionary<string, object>(Properties);
		}
		return sPClientSideWebPartManifestEntry;
	}
}
