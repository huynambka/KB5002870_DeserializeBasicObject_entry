using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.ClientSideComponent.Capability;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200106C RID: 4204
	[JsonConverter(typeof(SPClientSideWebPartCapabilityCollectionSerializer))]
	[DataContract]
	public class SPClientSideWebPartCapabilityCollection
	{
		// Token: 0x170033B5 RID: 13237
		// (get) Token: 0x0600AA37 RID: 43575 RVA: 0x004485BF File Offset: 0x004467BF
		// (set) Token: 0x0600AA38 RID: 43576 RVA: 0x004485C7 File Offset: 0x004467C7
		public Dictionary<string, ICapability> Capabilities { get; set; }

		// Token: 0x0600AA39 RID: 43577 RVA: 0x004485D0 File Offset: 0x004467D0
		internal static bool IsCapabilityModelKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPClientSideWebPartCapabilityCollection.CapabilityModelKillSwitch, "1/28/2017", "SOX_CapabilityModelKillSwitch");
		}

		// Token: 0x0600AA3A RID: 43578 RVA: 0x004485E8 File Offset: 0x004467E8
		internal SPClientSideWebPartCapabilityCollection DeepCopy()
		{
			SPClientSideWebPartCapabilityCollection spclientSideWebPartCapabilityCollection = new SPClientSideWebPartCapabilityCollection();
			if (this.Capabilities != null)
			{
				spclientSideWebPartCapabilityCollection.Capabilities = new Dictionary<string, ICapability>();
				foreach (KeyValuePair<string, ICapability> keyValuePair in this.Capabilities)
				{
					spclientSideWebPartCapabilityCollection.Capabilities.Add(keyValuePair.Key, keyValuePair.Value.DeepCopy());
				}
			}
			return spclientSideWebPartCapabilityCollection;
		}

		// Token: 0x0600AA3B RID: 43579 RVA: 0x0044866C File Offset: 0x0044686C
		internal bool CheckRequirements(SPWeb web)
		{
			foreach (KeyValuePair<string, ICapability> keyValuePair in this.Capabilities)
			{
				if (!keyValuePair.Value.CheckRequirements(web))
				{
					ULS.SendTraceTag(33576975U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("The capability {0} does not meet requirement", keyValuePair.Key));
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400619C RID: 24988
		private static readonly Guid CapabilityModelKillSwitch = new Guid("{2F91070A-8ACD-4BCC-9C62-BD472ABAF13A}");
	}
}
