using System;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A75 RID: 6773
	public enum RequestStatus
	{
		// Token: 0x0400ADE8 RID: 44520
		Success,
		// Token: 0x0400ADE9 RID: 44521
		PendingApproval,
		// Token: 0x0400ADEA RID: 44522
		ApprovalDenied,
		// Token: 0x0400ADEB RID: 44523
		DuplicateAlias,
		// Token: 0x0400ADEC RID: 44524
		InvalidArgument,
		// Token: 0x0400ADED RID: 44525
		ServiceNotConfigured,
		// Token: 0x0400ADEE RID: 44526
		AccessDenied,
		// Token: 0x0400ADEF RID: 44527
		ServerUnavailable,
		// Token: 0x0400ADF0 RID: 44528
		ObjectNotFound,
		// Token: 0x0400ADF1 RID: 44529
		InvalidMember,
		// Token: 0x0400ADF2 RID: 44530
		InternalError
	}
}
