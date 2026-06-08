using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("0CC5CF12-4951-458c-808C-BD3189D51DA4")]
public enum SiteHitRuleBehavior
{
	SimultaneousRequests,
	DelayBetweenRequests
}
