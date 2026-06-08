using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities.Geneva
{
	// Token: 0x020020BB RID: 8379
	internal class GenevaTag : IGenevaTag
	{
		// Token: 0x1700627D RID: 25213
		// (get) Token: 0x0601491D RID: 84253 RVA: 0x007F5CE0 File Offset: 0x007F3EE0
		// (set) Token: 0x0601491E RID: 84254 RVA: 0x007F5CE8 File Offset: 0x007F3EE8
		public SPComponentId Component { get; private set; }

		// Token: 0x1700627E RID: 25214
		// (get) Token: 0x0601491F RID: 84255 RVA: 0x007F5CF1 File Offset: 0x007F3EF1
		// (set) Token: 0x06014920 RID: 84256 RVA: 0x007F5CF9 File Offset: 0x007F3EF9
		public SPFeatureId Feature { get; private set; }

		// Token: 0x1700627F RID: 25215
		// (get) Token: 0x06014921 RID: 84257 RVA: 0x007F5D02 File Offset: 0x007F3F02
		// (set) Token: 0x06014922 RID: 84258 RVA: 0x007F5D0A File Offset: 0x007F3F0A
		public SPOperationId Operation { get; private set; }

		// Token: 0x06014923 RID: 84259 RVA: 0x007F5D13 File Offset: 0x007F3F13
		public GenevaTag(string operationIdStr)
		{
			this.Operation = GenevaTag.TryParseGenevaEnumId<SPOperationId>(operationIdStr);
			this.SetProperitesByOperationStr(operationIdStr);
		}

		// Token: 0x06014924 RID: 84260 RVA: 0x007F5D2E File Offset: 0x007F3F2E
		public GenevaTag(SPOperationId operationId)
		{
			this.Operation = operationId;
			this.SetProperitesByOperationStr(operationId.ToString());
		}

		// Token: 0x06014925 RID: 84261 RVA: 0x007F5D50 File Offset: 0x007F3F50
		private void SetProperitesByOperationStr(string operationIdStr)
		{
			int num = -1;
			int num2 = -1;
			if (!string.IsNullOrWhiteSpace(operationIdStr))
			{
				num = operationIdStr.IndexOf('_');
				num2 = operationIdStr.IndexOf('_', num + 1);
			}
			string text = ((num > 0) ? operationIdStr.Substring(0, num) : null);
			string text2 = ((num2 > 0) ? operationIdStr.Substring(0, num2) : null);
			this.Component = GenevaTag.TryParseGenevaEnumId<SPComponentId>(text);
			this.Feature = GenevaTag.TryParseGenevaEnumId<SPFeatureId>(text2);
		}

		// Token: 0x06014926 RID: 84262 RVA: 0x007F5DB8 File Offset: 0x007F3FB8
		private static T TryParseGenevaEnumId<T>(string input)
		{
			T t2;
			try
			{
				T t = (string.IsNullOrWhiteSpace(input) ? default(T) : ((T)((object)Enum.Parse(typeof(T), input, true))));
				t2 = t;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24916510U, GenevaLogger.GetULSCat(), ULSTraceLevel.Unexpected, "Parse '{0}' to GenevaId failed for {1}", new object[] { input, ex });
				t2 = default(T);
			}
			return t2;
		}
	}
}
