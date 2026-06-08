using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200007F RID: 127
	internal class PerfFileTransfer : SPSimpleUsageEvent
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x0007BEC2 File Offset: 0x0007A0C2
		public PerfFileTransfer(bool pIsUpload, long pFileSize, long pPutFileOptions, bool pCloneStreamNeeded, bool pCloneUnknownStream)
		{
			this.IsUpload = pIsUpload;
			this.FileSize = pFileSize;
			this.PutFileOptions = pPutFileOptions;
			this.CloneStreamNeeded = pCloneStreamNeeded;
			this.CloneUnknownStream = pCloneUnknownStream;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0007BEEF File Offset: 0x0007A0EF
		internal PerfFileTransfer()
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x0007BEF8 File Offset: 0x0007A0F8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "IsUpload", this.IsUpload },
					{ "FileSize", this.FileSize },
					{ "PutFileOptions", this.PutFileOptions },
					{ "CloneStreamNeeded", this.CloneStreamNeeded },
					{ "CloneUnknownStream", this.CloneUnknownStream }
				};
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0007BF7A File Offset: 0x0007A17A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PerfFileTransfer", this.PropertyDictionary);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0007BF8C File Offset: 0x0007A18C
		public static void WriteLog(bool pIsUpload, long pFileSize, long pPutFileOptions, bool pCloneStreamNeeded, bool pCloneUnknownStream)
		{
			SPSimpleUsageEventLog.WriteLog("PerfFileTransfer", new Dictionary<string, object>
			{
				{ "IsUpload", pIsUpload },
				{ "FileSize", pFileSize },
				{ "PutFileOptions", pPutFileOptions },
				{ "CloneStreamNeeded", pCloneStreamNeeded },
				{ "CloneUnknownStream", pCloneUnknownStream }
			});
		}

		// Token: 0x040002F7 RID: 759
		internal bool IsUpload;

		// Token: 0x040002F8 RID: 760
		internal long FileSize;

		// Token: 0x040002F9 RID: 761
		internal long PutFileOptions;

		// Token: 0x040002FA RID: 762
		internal bool CloneStreamNeeded;

		// Token: 0x040002FB RID: 763
		internal bool CloneUnknownStream;
	}
}
