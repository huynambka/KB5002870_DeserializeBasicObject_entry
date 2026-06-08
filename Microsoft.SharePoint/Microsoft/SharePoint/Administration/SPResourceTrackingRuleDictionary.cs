using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A14 RID: 2580
	internal sealed class SPResourceTrackingRuleDictionary : Dictionary<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue>
	{
		// Token: 0x06006C20 RID: 27680 RVA: 0x0032E274 File Offset: 0x0032C474
		public SPResourceTrackingRuleDictionary()
			: base(SPResourceTrackingRuleKey.DefaultComparer)
		{
		}
	}
}
