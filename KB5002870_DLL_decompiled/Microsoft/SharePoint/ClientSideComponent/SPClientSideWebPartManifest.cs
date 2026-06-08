using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public sealed class SPClientSideWebPartManifest : SPClientSideComponentManifest
{
	[DataMember(Name = "preconfiguredEntries")]
	public SPClientSideWebPartManifestEntry[] PreConfiguredEntries { get; set; }

	[DataMember(Name = "disabledOnClassicSharepoint")]
	public bool DisabledOnClassicSharePoint { get; set; }

	[DataMember(Name = "searchablePropertyNames")]
	public string[] SearchablePropertyNames { get; set; }

	[DataMember(Name = "linkPropertyNames")]
	public string[] LinkPropertyNames { get; set; }

	[DataMember(Name = "imageLinkPropertyNames")]
	public string[] ImageLinkPropertyNames { get; set; }

	[DataMember(Name = "hiddenFromToolbox")]
	public bool HiddenFromToolbox { get; set; }

	[DataMember(Name = "supportsFullBleed")]
	public bool SupportsFullBleed { get; set; }

	[DataMember(Name = "requiredCapabilities")]
	public SPClientSideWebPartCapabilityCollection RequiredCapabilities { get; set; }

	internal override SPClientSideComponentManifest DeepCopy()
	{
		SPClientSideWebPartManifest sPClientSideWebPartManifest = new SPClientSideWebPartManifest();
		DeepCopyInternal(sPClientSideWebPartManifest);
		return sPClientSideWebPartManifest;
	}

	protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		base.DeepCopyInternal(deepCopy);
		if (!(deepCopy is SPClientSideWebPartManifest sPClientSideWebPartManifest))
		{
			return;
		}
		sPClientSideWebPartManifest.DisabledOnClassicSharePoint = DisabledOnClassicSharePoint;
		sPClientSideWebPartManifest.HiddenFromToolbox = HiddenFromToolbox;
		sPClientSideWebPartManifest.SupportsFullBleed = SupportsFullBleed;
		if (PreConfiguredEntries != null)
		{
			sPClientSideWebPartManifest.PreConfiguredEntries = new SPClientSideWebPartManifestEntry[PreConfiguredEntries.Length];
			for (int i = 0; i < PreConfiguredEntries.Length; i++)
			{
				sPClientSideWebPartManifest.PreConfiguredEntries[i] = PreConfiguredEntries[i].DeepCopy();
			}
		}
		if (!SPClientSideWebPartCapabilityCollection.IsCapabilityModelKillSwitchActivated() && RequiredCapabilities != null)
		{
			sPClientSideWebPartManifest.RequiredCapabilities = RequiredCapabilities.DeepCopy();
		}
		if (SearchablePropertyNames != null)
		{
			sPClientSideWebPartManifest.SearchablePropertyNames = new string[SearchablePropertyNames.Length];
			SearchablePropertyNames.CopyTo(sPClientSideWebPartManifest.SearchablePropertyNames, 0);
		}
		if (LinkPropertyNames != null)
		{
			sPClientSideWebPartManifest.LinkPropertyNames = new string[LinkPropertyNames.Length];
			LinkPropertyNames.CopyTo(sPClientSideWebPartManifest.LinkPropertyNames, 0);
		}
		if (ImageLinkPropertyNames != null)
		{
			sPClientSideWebPartManifest.ImageLinkPropertyNames = new string[ImageLinkPropertyNames.Length];
			ImageLinkPropertyNames.CopyTo(sPClientSideWebPartManifest.ImageLinkPropertyNames, 0);
		}
	}
}
