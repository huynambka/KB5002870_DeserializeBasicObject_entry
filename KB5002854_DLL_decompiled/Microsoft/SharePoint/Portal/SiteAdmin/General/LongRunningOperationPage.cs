using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.SiteAdmin.General;

[Obsolete("This class is obsolete.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LongRunningOperationPage : SiteAdminPage
{
	private const string m_strJobIdParameterName = "JobId";

	protected PageHeadTags PageHeadTags;

	protected PageLevelError PageLevelError;

	protected LabelLoc WaitMessage;

	protected Literal pageTitle;

	protected Literal pageTitleInTitleArea;

	protected Label StatusDescription;

	protected HtmlContainerControl AllOperationsStatus;

	protected HtmlContainerControl ProgressTable;

	protected HtmlContainerControl CompletedCell;

	protected HtmlContainerControl UncompletedCell;

	protected HtmlContainerControl WaitMessageTable;

	protected HtmlContainerControl StatusDescriptionMessageTable;

	protected InputForm InputForm;

	protected InputFormClientButtonAtBottom RetryButton;

	protected InputFormClientButtonAtBottom OkButton;

	public static string JobIdParameterName => "JobId";

	protected Guid JobId
	{
		get
		{
			string text = (string)ViewState["JobId"];
			if (text != null && text.Length > 0)
			{
				return new Guid(text);
			}
			return Guid.Empty;
		}
		set
		{
			ViewState["JobId"] = value.ToString();
		}
	}

	public LongRunningOperationPage()
	{
		base.Load += OnLoadHandler;
	}

	private void OnLoadHandler(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			try
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, JobIdParameterName);
				if (value.HasValue)
				{
					JobId = value.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930115174u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.High, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", ex);
				PageLevelError.ErrorTextLocId = (LocStringId)1808;
				JobId = Guid.Empty;
				return;
			}
		}
		OkButton.ClientOnClickScript = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.SiteAdminPageUrl("default.aspx")) + "');";
		SPSite site = SiteInfo.CurrentWeb().Site;
		_ = site.RootWeb;
		if (JobId == Guid.Empty)
		{
			LongRunningOperationStatusBucket[] allJobs = LongRunningOperationStatusBucket.GetAllJobs(site, PortalContext.Current);
			if (allJobs == null || allJobs.Length <= 0)
			{
				WaitMessage.TextLocId = (LocStringId)1812;
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7119));
			pageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7119));
			LongRunningOperationStatusBucket[] array = allJobs;
			foreach (LongRunningOperationStatusBucket longRunningOperationStatusBucket in array)
			{
				stringBuilder.Append("<div><br><a href=\"");
				stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(SPAlternateUrl.ContextUri.ToString() + "?" + JobIdParameterName + "=" + longRunningOperationStatusBucket.JobId.ToString())));
				stringBuilder.Append("\">");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1800), new object[1] { SPHttpUtility.HtmlEncode(longRunningOperationStatusBucket.JobId.ToString()) }));
				stringBuilder.Append("</a></div><div>");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1803), new object[1] { SPHttpUtility.HtmlEncode(SiteInfo.GetSiteInfo().FormatShortDateAndTimeFromUniversalTime(longRunningOperationStatusBucket.Started)) }));
				stringBuilder.Append(StringResourceManager.GetString((LocStringId)1799));
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1804), new object[1] { SPHttpUtility.HtmlEncode(SiteInfo.GetSiteInfo().FormatShortDateAndTimeFromUniversalTime(longRunningOperationStatusBucket.LastUpdated)) }));
				stringBuilder.Append("</div><div style=\"padding-left: 20px;\">");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1802), new object[1] { SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(longRunningOperationStatusBucket.StatusAsString) }));
				stringBuilder.Append(StringResourceManager.GetString((LocStringId)1799));
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1801), new object[1] { SPHttpUtility.HtmlEncode(longRunningOperationStatusBucket.UserName) }));
				stringBuilder.Append(StringResourceManager.GetString((LocStringId)1799));
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1805), new object[2] { longRunningOperationStatusBucket.OperationsPerformed, longRunningOperationStatusBucket.TotalOperationsToBePerformed }));
				stringBuilder.Append("</div>");
			}
			AllOperationsStatus.Visible = true;
			AllOperationsStatus.InnerHtml = stringBuilder.ToString();
			return;
		}
		LongRunningOperationStatusBucket longRunningOperationStatusBucket2 = null;
		try
		{
			longRunningOperationStatusBucket2 = LongRunningOperationJob.GetJobStatus(site, PortalContext.Current, JobId);
			if (longRunningOperationStatusBucket2 == null)
			{
				PageLevelError.ErrorTextLocId = (LocStringId)1809;
				JobId = Guid.Empty;
				return;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930115175u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.High, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", ex2);
			PageLevelError.ErrorTextLocId = (LocStringId)1809;
			JobId = Guid.Empty;
			return;
		}
		bool flag = false;
		pageTitle.Text = SPHttpUtility.HtmlEncode(longRunningOperationStatusBucket2.JobTitle);
		pageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(longRunningOperationStatusBucket2.JobTitle);
		if (longRunningOperationStatusBucket2.Status == LongRunningOperationStatus.Failed)
		{
			flag = true;
			WaitMessage.TextLocId = (LocStringId)1810;
		}
		else if (longRunningOperationStatusBucket2.Status == LongRunningOperationStatus.Running && longRunningOperationStatusBucket2.HasTimedOut)
		{
			flag = true;
			WaitMessage.TextLocId = (LocStringId)1811;
		}
		if (flag || longRunningOperationStatusBucket2.Status == LongRunningOperationStatus.Successful)
		{
			StatusDescription.Text = SPHttpUtility.NoEncode(longRunningOperationStatusBucket2.StatusDescription);
			ProgressTable.Visible = false;
			WaitMessageTable.Visible = false;
			InputForm.Visible = true;
			OkButton.ClientOnClickScript = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(longRunningOperationStatusBucket2.NavigateWhenDoneUrl) + "');";
			if (longRunningOperationStatusBucket2.RetryNavigateUrl != null && longRunningOperationStatusBucket2.RetryNavigateUrl.Length > 0)
			{
				RetryButton.Visible = true;
				RetryButton.ClientOnClickScript = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(longRunningOperationStatusBucket2.RetryNavigateUrl) + "');";
			}
			return;
		}
		PageHeadTags.RefreshInterval = 4;
		ProgressTable.Visible = true;
		InputForm.Visible = false;
		if (longRunningOperationStatusBucket2.Status == LongRunningOperationStatus.NotStarted)
		{
			WaitMessage.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1813));
		}
		else
		{
			WaitMessage.Text = SPHttpUtility.NoEncode(longRunningOperationStatusBucket2.WaitMessage);
			StatusDescription.Text = SPHttpUtility.NoEncode(longRunningOperationStatusBucket2.StatusDescription);
		}
		int num = 0;
		if (longRunningOperationStatusBucket2.OperationsPerformed > 0 && longRunningOperationStatusBucket2.TotalOperationsToBePerformed > 0)
		{
			num = ((longRunningOperationStatusBucket2.OperationsPerformed >= longRunningOperationStatusBucket2.TotalOperationsToBePerformed) ? 99 : (checked(longRunningOperationStatusBucket2.OperationsPerformed * 100) / longRunningOperationStatusBucket2.TotalOperationsToBePerformed));
		}
		CompletedCell.Attributes["width"] = string.Format(CultureInfo.CurrentCulture, "{0}%", new object[1] { num });
		UncompletedCell.Attributes["width"] = string.Format(CultureInfo.CurrentCulture, "{0}%", new object[1] { checked(100 - num) });
	}
}
