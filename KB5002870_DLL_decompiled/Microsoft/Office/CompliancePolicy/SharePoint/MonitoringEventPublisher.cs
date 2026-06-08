using System;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal sealed class MonitoringEventPublisher : IMonitoringNotification
{
	private static readonly MonitoringEventPublisher instance = new MonitoringEventPublisher();

	public static MonitoringEventPublisher Instance => instance;

	public void PublishEvent(string componentName, string organization, string context, Exception exception)
	{
		if (string.IsNullOrEmpty(componentName))
		{
			throw new ArgumentException("componentName is null or empty");
		}
		if (string.IsNullOrEmpty(organization))
		{
			throw new ArgumentException("organization is null or empty");
		}
		string @string = ((exception != null) ? exception.ToString() : "<>");
		switch (componentName)
		{
		case "UnifiedPolicySync.PolicySyncTimeExceededError":
			ULSEvent.eventDlcUnifiedPolicySyncTimeExceededError_sss.Send(organization, context, @string);
			break;
		case "UnifiedPolicySync.PermanentError":
			ULSEvent.eventDlcUnifiedPolicySyncPermanentError_sss.Send(organization, context, @string);
			break;
		case "UnifiedPolicySync.PermanentStatusPublishError":
			ULSEvent.eventDlcUnifiedPolicySyncPermanentStatusPublishError_sss.Send(organization, context, @string);
			break;
		case "UnifiedDlpPolicyApplication.DlpGenericError":
			ULSEvent.eventDlcUnifiedDlpPolicyApplicationDlpGenericError_sss.Send(organization, context, @string);
			break;
		case "UnifiedDlpPolicyApplication.DlpPolicyLoadingError":
			ULSEvent.eventDlcUnifiedDlpPolicyApplicationDlpPolicyLoadingError_sss.Send(organization, context, @string);
			break;
		case "UnifiedDlpPolicyApplication.DlpPagedReaderQueryError":
			ULSEvent.eventDlcUnifiedDlpPolicyApplicationDlpPagedReaderQueryError_sss.Send(organization, context, @string);
			break;
		case "UnifiedDlpPolicyApplication.DlpItemProcessingError":
			ULSEvent.eventDlcUnifiedDlpPolicyApplicationDlpItemProcessingError_sss.Send(organization, context, @string);
			break;
		case "UnifiedPolicy.TaskGeneratorError":
			ULSEvent.eventDlcTaskGeneratorError_sss.Send(organization, context, @string);
			break;
		}
	}
}
