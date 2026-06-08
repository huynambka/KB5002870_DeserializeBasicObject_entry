using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability
{
	// Token: 0x02001077 RID: 4215
	[JsonConverter(typeof(AuthenticationModelCapabilitySerializer))]
	[DataContract]
	public class AuthenticationModelCapability : ICapability
	{
		// Token: 0x170033D1 RID: 13265
		// (get) Token: 0x0600AA82 RID: 43650 RVA: 0x00448C39 File Offset: 0x00446E39
		// (set) Token: 0x0600AA83 RID: 43651 RVA: 0x00448C41 File Offset: 0x00446E41
		public AuthenticationModel[] Value { get; set; }

		// Token: 0x0600AA84 RID: 43652 RVA: 0x00448C4C File Offset: 0x00446E4C
		public ICapability DeepCopy()
		{
			AuthenticationModelCapability authenticationModelCapability = new AuthenticationModelCapability();
			if (this.Value != null)
			{
				authenticationModelCapability.Value = new AuthenticationModel[this.Value.Length];
				for (int i = 0; i < this.Value.Length; i++)
				{
					authenticationModelCapability.Value[i] = this.Value[i];
				}
			}
			return authenticationModelCapability;
		}

		// Token: 0x0600AA85 RID: 43653 RVA: 0x00448C9E File Offset: 0x00446E9E
		public bool CheckRequirements(SPWeb web)
		{
			return true;
		}
	}
}
