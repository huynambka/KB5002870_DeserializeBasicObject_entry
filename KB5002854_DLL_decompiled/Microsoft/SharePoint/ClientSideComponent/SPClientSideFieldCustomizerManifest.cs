using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideFieldCustomizerManifest : SPClientSideExtensionManifest
{
	[DataMember(Name = "embeddedScript")]
	public string EmbeddedScript { get; set; }

	[DataMember(Name = "legacyTemplateBased")]
	public bool LegacyTemplateBased { get; set; }

	internal override SPClientSideComponentManifest DeepCopy()
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = new SPClientSideFieldCustomizerManifest();
		DeepCopyInternal(sPClientSideComponentManifest);
		return sPClientSideComponentManifest;
	}

	protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		base.DeepCopyInternal(deepCopy);
		if (deepCopy is SPClientSideFieldCustomizerManifest sPClientSideFieldCustomizerManifest)
		{
			sPClientSideFieldCustomizerManifest.EmbeddedScript = EmbeddedScript;
			sPClientSideFieldCustomizerManifest.LegacyTemplateBased = LegacyTemplateBased;
		}
	}
}
