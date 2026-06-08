using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability
{
	// Token: 0x02001079 RID: 4217
	[DataContract]
	[JsonConverter(typeof(BingMapsKeyCapabilitySerializer))]
	public class BingMapsKeyCapability : ICapability
	{
		// Token: 0x170033D2 RID: 13266
		// (get) Token: 0x0600AA8B RID: 43659 RVA: 0x00448D22 File Offset: 0x00446F22
		// (set) Token: 0x0600AA8C RID: 43660 RVA: 0x00448D2A File Offset: 0x00446F2A
		public bool Required { get; set; }

		// Token: 0x0600AA8D RID: 43661 RVA: 0x00448D34 File Offset: 0x00446F34
		public ICapability DeepCopy()
		{
			return new BingMapsKeyCapability
			{
				Required = this.Required
			};
		}

		// Token: 0x0600AA8E RID: 43662 RVA: 0x00448D58 File Offset: 0x00446F58
		public bool CheckRequirements(SPWeb web)
		{
			if (this.Required)
			{
				string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(web);
				return !string.IsNullOrWhiteSpace(bingMapsKey);
			}
			return true;
		}
	}
}
