using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000636 RID: 1590
	public enum EventSeverity
	{
		// Token: 0x04002763 RID: 10083
		None,
		// Token: 0x04002764 RID: 10084
		[Obsolete("Use EventSeverity.ErrorCritical")]
		ErrorServiceUnavailable = 10,
		// Token: 0x04002765 RID: 10085
		[Obsolete("Use EventSeverity.ErrorCritical")]
		ErrorSecurityBreach = 20,
		// Token: 0x04002766 RID: 10086
		ErrorCritical = 30,
		// Token: 0x04002767 RID: 10087
		Error = 40,
		// Token: 0x04002768 RID: 10088
		Warning = 50,
		// Token: 0x04002769 RID: 10089
		[Obsolete("Use EventSeverity.Warning")]
		FailureAudit = 60,
		// Token: 0x0400276A RID: 10090
		[Obsolete("Use EventSeverity.Information")]
		SuccessAudit = 70,
		// Token: 0x0400276B RID: 10091
		Information = 80,
		// Token: 0x0400276C RID: 10092
		[Obsolete("Use EventSeverity.Verbose")]
		Success = 90,
		// Token: 0x0400276D RID: 10093
		Verbose = 100
	}
}
