using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPResourceTrackingRuleDictionary : Dictionary<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue>
{
	public SPResourceTrackingRuleDictionary()
		: base(SPResourceTrackingRuleKey.DefaultComparer)
	{
	}
}
