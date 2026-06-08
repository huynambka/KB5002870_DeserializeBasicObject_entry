using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public sealed class SPClientSideApplicationManifest : SPClientSideComponentManifest
{
	[DataMember(Name = "preloadOptions")]
	public SPClientSideApplicationPreloadOptions PreloadOptions { get; set; }

	[DataMember(Name = "title")]
	public Dictionary<string, string> Title { get; set; }

	[DataMember(Name = "description")]
	public Dictionary<string, string> Description { get; set; }

	[DataMember(Name = "assemblyId")]
	public Guid AssemblyId { get; set; }

	[DataMember(Name = "cssLinks")]
	public string[] CssLinks { get; set; }

	[DataMember(Name = "properties")]
	public Dictionary<string, string> Properties { get; set; }

	internal override SPClientSideComponentManifest DeepCopy()
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = new SPClientSideApplicationManifest();
		DeepCopyInternal(sPClientSideComponentManifest);
		return sPClientSideComponentManifest;
	}

	protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		base.DeepCopyInternal(deepCopy);
		if (deepCopy is SPClientSideApplicationManifest sPClientSideApplicationManifest)
		{
			if (PreloadOptions != null)
			{
				sPClientSideApplicationManifest.PreloadOptions = PreloadOptions.DeepCopy();
			}
			if (Title != null)
			{
				sPClientSideApplicationManifest.Title = new Dictionary<string, string>(Title);
			}
			if (Description != null)
			{
				sPClientSideApplicationManifest.Description = new Dictionary<string, string>(Description);
			}
			sPClientSideApplicationManifest.AssemblyId = AssemblyId;
			if (CssLinks != null)
			{
				sPClientSideApplicationManifest.CssLinks = new string[CssLinks.Length];
				CssLinks.CopyTo(sPClientSideApplicationManifest.CssLinks, 0);
			}
			if (Properties != null)
			{
				sPClientSideApplicationManifest.Properties = new Dictionary<string, string>(Properties);
			}
		}
	}
}
