using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200105B RID: 4187
	[DataContract]
	internal class SPClientSideCommandSetManifest : SPClientSideExtensionManifest
	{
		// Token: 0x1700337A RID: 13178
		// (get) Token: 0x0600A9A6 RID: 43430 RVA: 0x004475DE File Offset: 0x004457DE
		// (set) Token: 0x0600A9A7 RID: 43431 RVA: 0x004475E6 File Offset: 0x004457E6
		[Obsolete("Use items instead")]
		[DataMember(Name = "commands")]
		public JToken Commands { get; set; }

		// Token: 0x1700337B RID: 13179
		// (get) Token: 0x0600A9A8 RID: 43432 RVA: 0x004475EF File Offset: 0x004457EF
		// (set) Token: 0x0600A9A9 RID: 43433 RVA: 0x004475F7 File Offset: 0x004457F7
		[DataMember(Name = "items")]
		public JToken Items { get; set; }

		// Token: 0x0600A9AA RID: 43434 RVA: 0x00447600 File Offset: 0x00445800
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideComponentManifest spclientSideComponentManifest = new SPClientSideCommandSetManifest();
			this.DeepCopyInternal(spclientSideComponentManifest);
			return spclientSideComponentManifest;
		}

		// Token: 0x0600A9AB RID: 43435 RVA: 0x0044761C File Offset: 0x0044581C
		protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			base.DeepCopyInternal(deepCopy);
			SPClientSideCommandSetManifest spclientSideCommandSetManifest = deepCopy as SPClientSideCommandSetManifest;
			if (spclientSideCommandSetManifest != null)
			{
				if (this.Commands != null)
				{
					spclientSideCommandSetManifest.Commands = this.Commands.DeepClone();
				}
				if (!SPKillSwitch.IsActivated(new Guid("04a82d06-ace3-423d-92ba-cd849233995a"), "8/31/2017", "Add new field items in CommandSet schema") && this.Items != null)
				{
					spclientSideCommandSetManifest.Items = this.Items.DeepClone();
				}
			}
		}
	}
}
