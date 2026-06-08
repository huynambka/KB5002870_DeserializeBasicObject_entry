using System;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x0200374D RID: 14157
	internal interface IThrottlingRulesProvider
	{
		// Token: 0x06020BFF RID: 134143
		SafetyNetStruct[] GetThrottlingRules();

		// Token: 0x06020C00 RID: 134144
		void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct);

		// Token: 0x06020C01 RID: 134145
		void AddThrottlingRule(SafetyNetStruct safetyNetStruct);
	}
}
