using System;

namespace Microsoft.SharePoint.Publishing.Administration;

[Flags]
public enum ContentDeploymentNotificationSettings
{
	None = 0,
	SendEmailOnFailure = 1,
	SendEmailOnSuccess = 2,
	SendEmailOnAlways = 3
}
