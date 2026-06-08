using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideExtensionManifest : SPClientSideComponentManifest
{
	[DataMember(Name = "extensionType")]
	public SPExtensionType ExtensionType { get; set; }

	internal override SPClientSideComponentManifest DeepCopy()
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = new SPClientSideExtensionManifest();
		DeepCopyInternal(sPClientSideComponentManifest);
		return sPClientSideComponentManifest;
	}

	protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		base.DeepCopyInternal(deepCopy);
		if (deepCopy is SPClientSideExtensionManifest sPClientSideExtensionManifest)
		{
			sPClientSideExtensionManifest.ExtensionType = ExtensionType;
		}
	}
}
