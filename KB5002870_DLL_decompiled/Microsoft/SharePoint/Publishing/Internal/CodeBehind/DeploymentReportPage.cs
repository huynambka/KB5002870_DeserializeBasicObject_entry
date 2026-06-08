using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DeploymentReportPage : JobReportPage
{
	private const string UrlFormatString = "/_admin/DeploymentReport.aspx?{0}";

	private const string SCRIPTID = "DeployReportPageJobCancelErrorJavaScriptID";

	private bool errorMessageScriptRegistered;

	protected LinksTable deploymentReportLinks;

	protected HyperLink editPathLink;

	protected HyperLink editJobLink;

	protected HyperLink viewJobHistoryLink;

	protected LinksTable exportImportLogLinks;

	protected Literal exportLogLocation;

	protected Literal importLogLocation;

	private ContentDeploymentJobReport report;

	private ContentDeploymentJob job;

	protected override JobReportBase Report
	{
		get
		{
			if (report == null)
			{
				string text = ((Page)(object)this).Request.QueryString["ReportId"];
				if (string.IsNullOrEmpty(text))
				{
					throw new ContentDeploymentException(Resources.GetString("DeployJobReportReportIdRequired"));
				}
				ContentDeploymentJobReport instance = ContentDeploymentJobReport.GetInstance(new Guid(text));
				report = instance;
			}
			return report;
		}
	}

	private ContentDeploymentJob Job
	{
		get
		{
			if (job == null)
			{
				job = ContentDeploymentJob.GetInstance(Report.JobId);
			}
			return job;
		}
	}

	public static string GetUrl(Guid reportId)
	{
		return string.Format(CultureInfo.InvariantCulture, "/_admin/DeploymentReport.aspx?{0}", new object[1] { SPHttpUtility.UrlKeyValueEncode("ReportId", reportId.ToString()) });
	}

	public static string GetFullUrl(Guid reportId)
	{
		Uri responseUri = ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0);
		Uri uri = new Uri(responseUri, GetUrl(reportId));
		return HttpEncodingUtility.UrlPathEncode(uri.ToString());
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		LoadValues();
	}

	protected override void ShowControls()
	{
		base.ShowControls();
		ContentDeploymentJobReport contentDeploymentJobReport = (ContentDeploymentJobReport)Report;
		pathRow.Visible = true;
		sourceUrlRow.Visible = true;
		((Control)(object)exportImportLogLinks).Visible = true;
		exportLogLocation.Visible = !string.IsNullOrEmpty(contentDeploymentJobReport.ExportLogServerName) || !string.IsNullOrEmpty(contentDeploymentJobReport.ExportLogFileLocation);
		importLogLocation.Visible = !string.IsNullOrEmpty(contentDeploymentJobReport.ImportLogServerName) || !string.IsNullOrEmpty(contentDeploymentJobReport.ImportLogFileLocation);
		((Control)(object)deploymentReportLinks).Visible = true;
		switch (contentDeploymentJobReport.Status)
		{
		case ContentDeploymentJobStatus.Success:
			objectsDeployedMigratedRow.Visible = true;
			endTimeRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.Failure:
			objectsExportedRow.Visible = true;
			objectsImportedRow.Visible = true;
			endTimeRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.ExportInProgress:
		case ContentDeploymentJobStatus.TransferInProgress:
			editJobLink.Visible = false;
			editPathLink.Visible = false;
			cancelJobButtonRow.Visible = true;
			cancelJobButton.Visible = true;
			GenerateRefreshScript(30);
			phaseRow.Visible = true;
			objectsExportedRow.Visible = true;
			objectsImportedRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.ImportInProgress:
		case ContentDeploymentJobStatus.CancelInProgress:
			editJobLink.Visible = false;
			editPathLink.Visible = false;
			GenerateRefreshScript(30);
			phaseRow.Visible = true;
			objectsExportedRow.Visible = true;
			objectsImportedRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.Cancelled:
			objectsExportedRow.Visible = true;
			objectsImportedRow.Visible = true;
			endTimeRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.TestSuccess:
			testStatusDescriptionRow.Visible = true;
			objectsDeployedMigratedRow.Visible = true;
			endTimeRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.TestFailure:
			testStatusDescriptionRow.Visible = true;
			objectsExportedRow.Visible = true;
			endTimeRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.TestExporting:
			GenerateRefreshScript(30);
			editJobLink.Visible = false;
			editPathLink.Visible = false;
			phaseRow.Visible = true;
			testStatusDescriptionRow.Visible = true;
			objectsExportedRow.Visible = true;
			break;
		case ContentDeploymentJobStatus.ImportTimedOut:
			objectsExportedRow.Visible = true;
			objectsImportedRow.Visible = true;
			endTimeRow.Visible = true;
			break;
		default:
			throw new ContentDeploymentException(Resources.GetFormattedString("DeployReportInvalidJobStatus", contentDeploymentJobReport.Status));
		}
	}

	protected override string GetEventDetailLink(string title)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" alt=\"{1}\">{2}</a>", new object[3]
		{
			SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(DeploymentEventDetailsPage.GetUrl(Report.ListItem.UniqueId, base.MessageIndex))),
			HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployReportEventDetailLinkAltText")),
			SPHttpUtility.HtmlEncode(title)
		});
	}

	protected override void OnCancelJobButtonClick(object sender, CommandEventArgs e)
	{
		if (new Guid(((Page)(object)this).Request.QueryString["ReportId"]).Equals(Job.LastReportId))
		{
			ContentDeploymentJobReport instance = ContentDeploymentJobReport.GetInstance(Job.LastReportId);
			if (!Job.IsJobRunning())
			{
				RegisterClientErrorMessage(Resources.GetString("CDJobCannotCancelCompleted"));
			}
			else if (instance.Status == ContentDeploymentJobStatus.ImportInProgress)
			{
				RegisterClientErrorMessage(Resources.GetString("CDJobCannotCancelImporting"));
			}
			else
			{
				Job.Cancel();
			}
		}
		else
		{
			RegisterClientErrorMessage(Resources.GetString("CDJobCannotCancelCompletedAnotherRunning"));
		}
		if (!errorMessageScriptRegistered)
		{
			SPUtility.Redirect(GetUrl(new Guid(((Page)(object)this).Request.QueryString["ReportId"])), (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}

	protected override void LoadValues()
	{
		ContentDeploymentJobReport contentDeploymentJobReport = (ContentDeploymentJobReport)Report;
		name.Text = SPHttpUtility.HtmlEncode(contentDeploymentJobReport.Job.Name);
		description.Text = SPHttpUtility.HtmlEncode(contentDeploymentJobReport.Job.Description);
		pathName.Text = SPHttpUtility.HtmlEncode(contentDeploymentJobReport.Job.Path.Name);
		sourceUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(contentDeploymentJobReport.Job.Path.SourceSiteUrl, Resources.GetString("DeploySourceServerUrlAltText")));
		destinationUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(contentDeploymentJobReport.Job.Path.DestinationSiteUrl, Resources.GetString("DeployDestinationServerUrlAltText")));
		objectsDeployedMigratedLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployReportObjectsDeployedLabel"));
		durationLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployReportDurationLabel"));
		runStatus.Text = SPHttpUtility.HtmlEncode(DeployUtilities.GetStringFromStatus(contentDeploymentJobReport.Status));
		switch (contentDeploymentJobReport.Status)
		{
		case ContentDeploymentJobStatus.ExportInProgress:
			phase.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployReportPhaseExporting"));
			break;
		case ContentDeploymentJobStatus.ImportInProgress:
			phase.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployReportPhaseImporting"));
			break;
		case ContentDeploymentJobStatus.TransferInProgress:
			phase.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployReportPhaseTransporting"));
			break;
		}
		editJobLink.NavigateUrl = DeployJobPage.GetUrl(Job.Id);
		editPathLink.NavigateUrl = DeployPathPage.GetUrl(Job.Path.Id);
		viewJobHistoryLink.NavigateUrl = DeploymentJobHistoryPage.GetUrl(Job.Id);
		exportLogLocation.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("DeployReportExportLogLocation15", contentDeploymentJobReport.ExportLogServerName, contentDeploymentJobReport.ExportLogFileLocation));
		importLogLocation.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("DeployReportImportLogLocation15", contentDeploymentJobReport.ImportLogServerName, contentDeploymentJobReport.ImportLogFileLocation));
		base.LoadValues();
	}

	private void RegisterClientErrorMessage(string message)
	{
		string text = string.Format(CultureInfo.InvariantCulture, DeployUtilities.clientErrorMessageTemplate, new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(message),
			SPHttpUtility.EcmaScriptStringLiteralEncode(GetUrl(new Guid(((Page)(object)this).Request.QueryString["ReportId"])))
		});
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "DeployReportPageJobCancelErrorJavaScriptID", text);
		errorMessageScriptRegistered = true;
	}
}
