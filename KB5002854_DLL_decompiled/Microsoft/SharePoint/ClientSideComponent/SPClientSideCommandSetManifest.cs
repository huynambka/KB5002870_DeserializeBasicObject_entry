using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideCommandSetManifest : SPClientSideExtensionManifest
{
	[DataMember(Name = "commands")]
	[Obsolete("Use items instead")]
	public JToken Commands { get; set; }

	[DataMember(Name = "items")]
	public JToken Items { get; set; }

	internal override SPClientSideComponentManifest DeepCopy()
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = new SPClientSideCommandSetManifest();
		DeepCopyInternal(sPClientSideComponentManifest);
		return sPClientSideComponentManifest;
	}

	protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		base.DeepCopyInternal(deepCopy);
		if (deepCopy is SPClientSideCommandSetManifest sPClientSideCommandSetManifest)
		{
			if (Commands != null)
			{
				sPClientSideCommandSetManifest.Commands = Commands.DeepClone();
			}
			if (!SPKillSwitch.IsActivated(new Guid("04a82d06-ace3-423d-92ba-cd849233995a"), "8/31/2017", "Add new field items in CommandSet schema") && Items != null)
			{
				sPClientSideCommandSetManifest.Items = Items.DeepClone();
			}
		}
	}
}
