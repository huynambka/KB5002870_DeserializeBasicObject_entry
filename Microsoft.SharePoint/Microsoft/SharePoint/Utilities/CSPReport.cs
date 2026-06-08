using System;
using Cil;
using Cil.Events.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FDB RID: 8155
	[JsonObject(MemberSerialization.OptIn)]
	internal class CSPReport : IMetricEvent
	{
		// Token: 0x170060A0 RID: 24736
		// (get) Token: 0x0601418C RID: 82316 RVA: 0x007C7CC7 File Offset: 0x007C5EC7
		[LoggingField(FieldType = FieldType.Metric)]
		public int count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0400D284 RID: 53892
		[JsonProperty(PropertyName = "blocked-uri")]
		public string blockedUri;

		// Token: 0x0400D285 RID: 53893
		[JsonProperty]
		public string disposition;

		// Token: 0x0400D286 RID: 53894
		[JsonProperty(PropertyName = "document-uri")]
		public string documentUri;

		// Token: 0x0400D287 RID: 53895
		[JsonProperty(PropertyName = "effective-directive")]
		public string effectiveDirective;

		// Token: 0x0400D288 RID: 53896
		[JsonProperty(PropertyName = "line-number")]
		public string lineNumber;

		// Token: 0x0400D289 RID: 53897
		[JsonProperty(PropertyName = "original-policy")]
		public string originalPolicy;

		// Token: 0x0400D28A RID: 53898
		[JsonProperty]
		public string referrer;

		// Token: 0x0400D28B RID: 53899
		[JsonProperty(PropertyName = "script-sample")]
		public string scriptSample;

		// Token: 0x0400D28C RID: 53900
		[JsonProperty(PropertyName = "source-file")]
		public string sourceFile;

		// Token: 0x0400D28D RID: 53901
		[JsonProperty(PropertyName = "status-code")]
		public string statusCode;

		// Token: 0x0400D28E RID: 53902
		[JsonProperty(PropertyName = "violated-directive")]
		public string violatedDirective;
	}
}
