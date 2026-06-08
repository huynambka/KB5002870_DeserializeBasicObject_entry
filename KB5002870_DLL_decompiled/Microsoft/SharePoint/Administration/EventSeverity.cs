using System;

namespace Microsoft.SharePoint.Administration;

public enum EventSeverity
{
	None = 0,
	[Obsolete("Use EventSeverity.ErrorCritical")]
	ErrorServiceUnavailable = 10,
	[Obsolete("Use EventSeverity.ErrorCritical")]
	ErrorSecurityBreach = 20,
	ErrorCritical = 30,
	Error = 40,
	Warning = 50,
	[Obsolete("Use EventSeverity.Warning")]
	FailureAudit = 60,
	[Obsolete("Use EventSeverity.Information")]
	SuccessAudit = 70,
	Information = 80,
	[Obsolete("Use EventSeverity.Verbose")]
	Success = 90,
	Verbose = 100
}
