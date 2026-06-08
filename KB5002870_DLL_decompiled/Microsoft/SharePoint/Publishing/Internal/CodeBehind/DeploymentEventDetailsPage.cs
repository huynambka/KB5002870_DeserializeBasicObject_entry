using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DeploymentEventDetailsPage : EventDetailsPage
{
	private const string UrlFormatString = "/_admin/DeploymentEventDetails.aspx?{0}&{1}";

	protected LinksTable deploymentEventDetailsLinks;

	protected HyperLink editPathLink;

	protected HyperLink editJobLink;

	protected HyperLink viewJobHistoryLink;

	protected HyperLink viewJobReportLink;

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

	public static string GetUrl(Guid reportId, int eventIndex)
	{
		return string.Format(CultureInfo.InvariantCulture, "/_admin/DeploymentEventDetails.aspx?{0}&{1}", new object[2]
		{
			SPHttpUtility.UrlKeyValueEncode("ReportId", reportId.ToString()),
			SPHttpUtility.UrlKeyValueEncode("EventIndex", eventIndex.ToString(CultureInfo.InvariantCulture))
		});
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		LoadValues();
	}

	protected override void ShowControls()
	{
		base.ShowControls();
		pathRow.Visible = true;
		sourceUrlRow.Visible = true;
		((Control)(object)deploymentEventDetailsLinks).Visible = true;
	}

	protected override void LoadValues()
	{
		base.LoadValues();
		ContentDeploymentJobReport contentDeploymentJobReport = (ContentDeploymentJobReport)Report;
		checked
		{
			if (base.EventIndex > 0)
			{
				string url = GetUrl(contentDeploymentJobReport.ListItem.UniqueId, base.EventIndex - 1);
				previousEventLinkImage.Enabled = true;
				previousEventLinkText.Enabled = true;
				previousEventLinkImage.NavigateUrl = url;
				previousEventLinkText.NavigateUrl = url;
			}
			if (base.EventIndex < contentDeploymentJobReport.VisibleReportMessages.Count - 1)
			{
				string url2 = GetUrl(contentDeploymentJobReport.ListItem.UniqueId, base.EventIndex + 1);
				nextEventLinkImage.Enabled = true;
				nextEventLinkText.Enabled = true;
				nextEventLinkImage.NavigateUrl = url2;
				nextEventLinkText.NavigateUrl = url2;
			}
			name.Text = SPHttpUtility.HtmlEncode(contentDeploymentJobReport.Job.Name);
			jobDescription.Text = SPHttpUtility.HtmlEncode(contentDeploymentJobReport.Job.Description);
			pathName.Text = SPHttpUtility.HtmlEncode(contentDeploymentJobReport.Job.Path.Name);
			sourceUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(contentDeploymentJobReport.Job.Path.SourceSiteUrl, Resources.GetString("DeploySourceServerUrlAltText")));
			destinationUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(contentDeploymentJobReport.Job.Path.DestinationSiteUrl, Resources.GetString("DeployDestinationServerUrlAltText")));
			editJobLink.NavigateUrl = DeployJobPage.GetUrl(Job.Id);
			editPathLink.NavigateUrl = DeployPathPage.GetUrl(Job.Path.Id);
			viewJobHistoryLink.NavigateUrl = DeploymentJobHistoryPage.GetUrl(Job.Id);
			viewJobReportLink.NavigateUrl = DeploymentReportPage.GetUrl(contentDeploymentJobReport.ListItem.UniqueId);
		}
	}
}
