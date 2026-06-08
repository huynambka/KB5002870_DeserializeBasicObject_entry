using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200003F RID: 63
	internal class StaticDataUploader : SPSimpleUsageEvent
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x0007535E File Offset: 0x0007355E
		public StaticDataUploader(string pDataType, Guid pContentDBId, bool pTimerJobRunningResult, int pRunningTimeInSec, int pRecordNumber, string pErrorMessage)
		{
			this.DataType = pDataType;
			this.ContentDBId = pContentDBId;
			this.TimerJobRunningResult = pTimerJobRunningResult;
			this.RunningTimeInSec = pRunningTimeInSec;
			this.RecordNumber = pRecordNumber;
			this.ErrorMessage = pErrorMessage;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00075393 File Offset: 0x00073593
		internal StaticDataUploader()
		{
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0007539C File Offset: 0x0007359C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DataType", this.DataType },
					{ "ContentDBId", this.ContentDBId },
					{ "TimerJobRunningResult", this.TimerJobRunningResult },
					{ "RunningTimeInSec", this.RunningTimeInSec },
					{ "RecordNumber", this.RecordNumber },
					{ "ErrorMessage", this.ErrorMessage }
				};
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0007542A File Offset: 0x0007362A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("StaticDataUploader", this.PropertyDictionary);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0007543C File Offset: 0x0007363C
		public static void WriteLog(string pDataType, Guid pContentDBId, bool pTimerJobRunningResult, int pRunningTimeInSec, int pRecordNumber, string pErrorMessage)
		{
			SPSimpleUsageEventLog.WriteLog("StaticDataUploader", new Dictionary<string, object>
			{
				{ "DataType", pDataType },
				{ "ContentDBId", pContentDBId },
				{ "TimerJobRunningResult", pTimerJobRunningResult },
				{ "RunningTimeInSec", pRunningTimeInSec },
				{ "RecordNumber", pRecordNumber },
				{ "ErrorMessage", pErrorMessage }
			});
		}

		// Token: 0x04000102 RID: 258
		internal string DataType;

		// Token: 0x04000103 RID: 259
		internal Guid ContentDBId;

		// Token: 0x04000104 RID: 260
		internal bool TimerJobRunningResult;

		// Token: 0x04000105 RID: 261
		internal int RunningTimeInSec;

		// Token: 0x04000106 RID: 262
		internal int RecordNumber;

		// Token: 0x04000107 RID: 263
		internal string ErrorMessage;
	}
}
