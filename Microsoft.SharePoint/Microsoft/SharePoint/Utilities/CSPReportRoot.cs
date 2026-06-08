using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FDA RID: 8154
	[JsonObject(MemberSerialization.OptIn)]
	internal class CSPReportRoot
	{
		// Token: 0x0400D283 RID: 53891
		[JsonProperty(PropertyName = "csp-report")]
		public CSPReport cspReport;
	}
}
