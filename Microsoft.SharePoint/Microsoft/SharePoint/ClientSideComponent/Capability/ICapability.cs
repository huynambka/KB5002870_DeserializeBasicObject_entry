using System;

namespace Microsoft.SharePoint.ClientSideComponent.Capability
{
	// Token: 0x02001076 RID: 4214
	public interface ICapability
	{
		// Token: 0x0600AA80 RID: 43648
		ICapability DeepCopy();

		// Token: 0x0600AA81 RID: 43649
		bool CheckRequirements(SPWeb web);
	}
}
