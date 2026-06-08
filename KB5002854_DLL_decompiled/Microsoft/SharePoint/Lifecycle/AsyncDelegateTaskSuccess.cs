using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class AsyncDelegateTaskSuccess : TaskSuccess
{
	private TaskSuccessDeferralDelegate del;

	private DateTime ExpireTimeUtc;

	private Task creator;

	public AsyncDelegateTaskSuccess(TaskSuccessDeferralDelegate del, DateTime expireTimeUtc, Task creator)
	{
		this.del = del;
		ExpireTimeUtc = expireTimeUtc;
		this.creator = creator;
	}

	internal override bool? GetSuccess()
	{
		if (DateTime.UtcNow > ExpireTimeUtc)
		{
			base.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, creator.GetType(), "AppLifecycleError_Timeout");
			ULS.SendTraceTag(2885655u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Async followup for task {0} in job {1} timed out.", creator.DatabaseTaskId, creator.JobId);
			return false;
		}
		return del();
	}
}
