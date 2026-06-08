using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DeploymentJobHistoryPage : JobHistoryPage
{
	private const string UrlFormatString = "/_admin/DeploymentJobHistory.aspx?{0}";

	protected LinksTable deploymentJobHistoryLinks;

	protected HyperLink editPathLink;

	protected HyperLink editJobLink;

	private ContentDeploymentJob job;

	protected override string ListName => DeploymentFeatureHandler.GetReportsListName();

	protected override string SelectQuery
	{
		get
		{
			SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "JobId_Guid", (SPFieldType)14, Job.Id.ToString(), "StartTime", sortAscending: false);
			return camlQuery.Query;
		}
	}

	private ContentDeploymentJob Job
	{
		get
		{
			if (job == null)
			{
				string text = ((Page)(object)this).Request.QueryString["JobId"];
				if (string.IsNullOrEmpty(text))
				{
					throw new ContentDeploymentException(Resources.GetString("CDJobHistoryJobIdRequired"));
				}
				job = ContentDeploymentJob.GetInstance(new Guid(text));
			}
			return job;
		}
	}

	public static string GetUrl(Guid jobId)
	{
		return string.Format(CultureInfo.InvariantCulture, "/_admin/DeploymentJobHistory.aspx?{0}", new object[1] { SPHttpUtility.UrlKeyValueEncode("JobId", jobId.ToString()) });
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ULS.SendTraceTag(862616117u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeploymentJobHistoryPage.OnInit", null);
	}

	protected override void ShowControls()
	{
		base.ShowControls();
		jobPathRow.Visible = true;
		jobSourceUrlRow.Visible = true;
		((Control)(object)deploymentJobHistoryLinks).Visible = true;
	}

	protected override void LoadValues()
	{
		base.LoadValues();
		editJobLink.NavigateUrl = DeployJobPage.GetUrl(Job.Id);
		editPathLink.NavigateUrl = DeployPathPage.GetUrl(Job.Path.Id);
		jobDetailsTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("CDJobHistoryJobDetailsTitle", Job.Name));
		name.Text = SPHttpUtility.HtmlEncode(Job.Name);
		description.Text = SPHttpUtility.HtmlEncode(Job.Description);
		jobPathName.Text = SPHttpUtility.HtmlEncode(Job.Path.Name);
		jobSourceUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(Job.Path.SourceSiteUrl, Resources.GetString("DeploySourceServerUrlAltText")));
		jobDestinationUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(Job.Path.DestinationSiteUrl, Resources.GetString("DeployDestinationServerUrlAltText")));
		historyGridViewHeaderLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("CDJobHistoryGridViewHeader", Job.Name));
	}

	protected override string CalculateReportLink(string listItemId, int status)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(listItemId, "listItemId");
		string text = string.Empty;
		if (ContentDeploymentJob.HasReport((ContentDeploymentJobStatus)status))
		{
			text = "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(DeploymentReportPage.GetUrl(new Guid(listItemId)))) + "\">";
		}
		text += SPHttpUtility.HtmlEncode(DeployUtilities.GetStringFromStatus((ContentDeploymentJobStatus)status));
		if (ContentDeploymentJob.HasReport((ContentDeploymentJobStatus)status))
		{
			text += "</a>";
		}
		return text;
	}
}
