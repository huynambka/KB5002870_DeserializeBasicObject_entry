using System;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x0200375C RID: 14172
	internal class SharePointThrottlingRulesProvider : IThrottlingRulesProvider
	{
		// Token: 0x06020D27 RID: 134439 RVA: 0x00B5DEFF File Offset: 0x00B5C0FF
		public SharePointThrottlingRulesProvider(BdcServiceApplicationProxy proxy)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy");
			}
			this.proxy = proxy;
		}

		// Token: 0x06020D28 RID: 134440 RVA: 0x00B5DF22 File Offset: 0x00B5C122
		SafetyNetStruct[] IThrottlingRulesProvider.GetThrottlingRules()
		{
			return this.proxy.GetThrottlingRules();
		}

		// Token: 0x06020D29 RID: 134441 RVA: 0x00B5DF2F File Offset: 0x00B5C12F
		void IThrottlingRulesProvider.RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			this.proxy.RemoveThrottlingRule(safetyNetStruct);
		}

		// Token: 0x06020D2A RID: 134442 RVA: 0x00B5DF3D File Offset: 0x00B5C13D
		void IThrottlingRulesProvider.AddThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			this.proxy.AddThrottlingRule(safetyNetStruct);
		}

		// Token: 0x0401AAE3 RID: 109283
		private BdcServiceApplicationProxy proxy;
	}
}
