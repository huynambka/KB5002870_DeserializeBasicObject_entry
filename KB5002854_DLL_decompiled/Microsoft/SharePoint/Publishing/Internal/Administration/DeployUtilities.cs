using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal static class DeployUtilities
{
	internal static string selectedWebExcludeChildrenTrue = "true";

	internal static string selectedWebExcludeChildrentFalse = "false";

	internal static string selectedWebKeyPrefix = "CDSelWebs";

	internal static string newJobSelectedWebKeyPrefix = "CDSelWebsNewJob";

	internal static string clientErrorMessageTemplate = "\talert('{0}');\n\twindow.location.href = '{1}';\n";

	internal static string GetSelectedWebsPropertyKey(string jobId)
	{
		if (jobId == null)
		{
			return newJobSelectedWebKeyPrefix;
		}
		return selectedWebKeyPrefix + jobId;
	}

	internal static string GetStringFromStatus(ContentDeploymentJobStatus status)
	{
		switch (status)
		{
		case ContentDeploymentJobStatus.Success:
			return Resources.GetString("DeployReportJobStatusSuccess");
		case ContentDeploymentJobStatus.Failure:
			return Resources.GetString("DeployReportJobStatusFailure");
		case ContentDeploymentJobStatus.ExportInProgress:
			return Resources.GetString("DeployReportJobStatusRunning");
		case ContentDeploymentJobStatus.ImportInProgress:
		case ContentDeploymentJobStatus.ImportPreparing:
			return Resources.GetString("DeployReportJobStatusRunning");
		case ContentDeploymentJobStatus.ImportTimedOut:
			return Resources.GetString("DeployReportJobStatusTimedOut");
		case ContentDeploymentJobStatus.TransferInProgress:
			return Resources.GetString("DeployReportJobStatusRunning");
		case ContentDeploymentJobStatus.CancelInProgress:
			return Resources.GetString("DeployReportJobStatusCancelInProgress");
		case ContentDeploymentJobStatus.Cancelled:
			return Resources.GetString("DeployReportJobStatusCancelled");
		case ContentDeploymentJobStatus.Preparing:
			return Resources.GetString("DeployReportJobStatusPreparting");
		case ContentDeploymentJobStatus.TestExporting:
			return Resources.GetString("DeployReportJobStatusTestRunning");
		case ContentDeploymentJobStatus.TestFailure:
			return Resources.GetString("DeployReportJobStatusTestFailure");
		case ContentDeploymentJobStatus.TestSuccess:
			return Resources.GetString("DeployReportJobStatusTestSuccess");
		case ContentDeploymentJobStatus.NotAvailable:
			ULS.SendTraceTag(926442342u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "Content Deployment Status is not available");
			return Resources.GetString("DeployReportJobStatusNotAvailable");
		default:
			throw new ContentDeploymentException(Resources.GetFormattedString("DeployReportInvalidJobStatus", status));
		}
	}

	internal static string GetJobStatusMessageFromStatusCode(ContentDeploymentJobStatus jobStatus, string jobName)
	{
		string empty = string.Empty;
		switch (jobStatus)
		{
		case ContentDeploymentJobStatus.Success:
			return Resources.GetFormattedString("CDJobStatusSuccess", jobName);
		case ContentDeploymentJobStatus.Failure:
			return Resources.GetFormattedString("CDJobStatusFailed", jobName);
		case ContentDeploymentJobStatus.CancelInProgress:
			return Resources.GetFormattedString("CDJobStatusCancelInProgress", jobName);
		case ContentDeploymentJobStatus.Cancelled:
			return Resources.GetFormattedString("CDJobStatusCancelled", jobName);
		case ContentDeploymentJobStatus.ExportInProgress:
			return Resources.GetFormattedString("CDJobStatusExportInProgress", jobName);
		case ContentDeploymentJobStatus.ImportInProgress:
		case ContentDeploymentJobStatus.ImportPreparing:
			return Resources.GetFormattedString("CDJobStatusImportInProgress", jobName);
		case ContentDeploymentJobStatus.ImportTimedOut:
			return Resources.GetFormattedString("CDJobStatusImportTimedOut", jobName);
		case ContentDeploymentJobStatus.TransferInProgress:
			return Resources.GetFormattedString("CDJobStatusTransferInProgress", jobName);
		case ContentDeploymentJobStatus.Preparing:
			return Resources.GetFormattedString("CDJobStatusPreparing", jobName);
		case ContentDeploymentJobStatus.TestExporting:
			return Resources.GetFormattedString("CDJobStatusTestExportInProgress", jobName);
		case ContentDeploymentJobStatus.TestFailure:
			return Resources.GetFormattedString("CDJobStatusTestFailed", jobName);
		case ContentDeploymentJobStatus.TestSuccess:
			return Resources.GetFormattedString("CDJobStatusTestSuccess", jobName);
		default:
			return Resources.GetFormattedString("CDJobStatusNotAvailable", jobName);
		}
	}

	internal static string GetStringFromSeverity(MessageSeverity severity)
	{
		string format = "<div class=\"{1}\">{0}</div>";
		return severity switch
		{
			MessageSeverity.Error => string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				SPHttpUtility.HtmlEncode(Resources.GetString("DeployEventSeverityError")),
				HttpEncodingUtility.HtmlAttributeEncode("")
			}), 
			MessageSeverity.Informational => string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				SPHttpUtility.HtmlEncode(Resources.GetString("DeployEventSeverityInformational")),
				HttpEncodingUtility.HtmlAttributeEncode("")
			}), 
			MessageSeverity.Warning => string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				SPHttpUtility.HtmlEncode(Resources.GetString("DeployEventSeverityWarning")),
				HttpEncodingUtility.HtmlAttributeEncode("")
			}), 
			_ => throw new ContentDeploymentException(Resources.GetFormattedString("DeployEventUnknownSeverity", severity)), 
		};
	}

	internal static string UTCDateTimeToLocalTimeZone(DateTime dt)
	{
		string result = string.Empty;
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
		{
			result = SPUtility.FormatDate(context.Web, dt, (SPDateFormat)0);
		}
		return result;
	}
}
