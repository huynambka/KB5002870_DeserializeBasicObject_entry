using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006E0 RID: 1760
	internal sealed class AsyncDelegateTaskSuccess : TaskSuccess
	{
		// Token: 0x060044C1 RID: 17601 RVA: 0x0021DEC6 File Offset: 0x0021C0C6
		public AsyncDelegateTaskSuccess(TaskSuccessDeferralDelegate del, DateTime expireTimeUtc, Task creator)
		{
			this.del = del;
			this.ExpireTimeUtc = expireTimeUtc;
			this.creator = creator;
		}

		// Token: 0x060044C2 RID: 17602 RVA: 0x0021DEE4 File Offset: 0x0021C0E4
		internal override bool? GetSuccess()
		{
			if (DateTime.UtcNow > this.ExpireTimeUtc)
			{
				base.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, this.creator.GetType(), "AppLifecycleError_Timeout");
				ULS.SendTraceTag(2885655U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Async followup for task {0} in job {1} timed out.", new object[]
				{
					this.creator.DatabaseTaskId,
					this.creator.JobId
				});
				return new bool?(false);
			}
			return this.del();
		}

		// Token: 0x04002B9F RID: 11167
		private TaskSuccessDeferralDelegate del;

		// Token: 0x04002BA0 RID: 11168
		private DateTime ExpireTimeUtc;

		// Token: 0x04002BA1 RID: 11169
		private Task creator;
	}
}
