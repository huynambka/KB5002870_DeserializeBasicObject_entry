using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200006C RID: 108
	internal class LargeFileUploadCallEvent : SPSimpleUsageEvent
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x00078F57 File Offset: 0x00077157
		public LargeFileUploadCallEvent(string pMethod, Guid pUploadId, long pFileOffset, long pLength)
		{
			this.Method = pMethod;
			this.UploadId = pUploadId;
			this.FileOffset = pFileOffset;
			this.Length = pLength;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00078F7C File Offset: 0x0007717C
		internal LargeFileUploadCallEvent()
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00078F84 File Offset: 0x00077184
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Method", this.Method },
					{ "UploadId", this.UploadId },
					{ "FileOffset", this.FileOffset },
					{ "Length", this.Length }
				};
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00078FEB File Offset: 0x000771EB
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("LargeFileUploadCallEvent", this.PropertyDictionary);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00079000 File Offset: 0x00077200
		public static void WriteLog(string pMethod, Guid pUploadId, long pFileOffset, long pLength)
		{
			SPSimpleUsageEventLog.WriteLog("LargeFileUploadCallEvent", new Dictionary<string, object>
			{
				{ "Method", pMethod },
				{ "UploadId", pUploadId },
				{ "FileOffset", pFileOffset },
				{ "Length", pLength }
			});
		}

		// Token: 0x0400020E RID: 526
		internal string Method;

		// Token: 0x0400020F RID: 527
		internal Guid UploadId;

		// Token: 0x04000210 RID: 528
		internal long FileOffset;

		// Token: 0x04000211 RID: 529
		internal long Length;
	}
}
