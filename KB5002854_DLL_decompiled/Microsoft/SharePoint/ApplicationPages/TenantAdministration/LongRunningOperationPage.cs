using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class LongRunningOperationPage : TenantAdminPageBase
{
	private const string m_strJobIdParameterName = "JobId";

	protected TA_PageHeadTags PageHeadTags;

	protected EncodedLiteral WaitMessage;

	protected Literal pageTitle;

	protected Label StatusDescription;

	protected HtmlContainerControl AllOperationsStatus;

	protected HtmlContainerControl ProgressTable;

	protected HtmlContainerControl CompletedCell;

	protected HtmlContainerControl UncompletedCell;

	protected HtmlContainerControl WaitMessageTable;

	protected HtmlContainerControl StatusDescriptionMessageTable;

	protected Button btnOK;

	protected ButtonSection ButtonSection;

	protected string NavigateNextUrl;

	public static string JobIdParameterName => "JobId";

	protected Guid JobId
	{
		get
		{
			string text = (string)((Control)(object)this).ViewState["JobId"];
			if (text != null && text.Length > 0)
			{
				return new Guid(text);
			}
			return Guid.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["JobId"] = value.ToString();
		}
	}

	public LongRunningOperationPage()
	{
		((Control)(object)this).Load += OnLoadHandler;
	}

	private void OnLoadHandler(object sender, EventArgs e)
	{
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Invalid comparison between Unknown and I4
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Invalid comparison between Unknown and I4
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Invalid comparison between Unknown and I4
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		if (!((Page)(object)this).IsPostBack)
		{
			try
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, JobIdParameterName);
				if (value.HasValue)
				{
					JobId = value.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(962998579u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", new object[1] { ex });
				JobId = Guid.Empty;
				return;
			}
		}
		SPSite site = ((UnsecuredLayoutsPageBase)this).Web.Site;
		if (JobId == Guid.Empty)
		{
			LongRunningOperationStatusBucket[] allJobs = LongRunningOperationStatusBucket.GetAllJobs(site, SPContext.Current);
			if (allJobs == null || allJobs.Length <= 0)
			{
				((Literal)(object)WaitMessage).Text = SPHttpUtility.NoEncode(SPResource.GetString("LongRunningOper_NoActiveJobs_Text", new object[0]));
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			pageTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("LR_AllJobsTitle", new object[0]));
			LongRunningOperationStatusBucket[] array = allJobs;
			foreach (LongRunningOperationStatusBucket val in array)
			{
				stringBuilder.Append("<div><br><a href=\"");
				stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(SPAlternateUrl.ContextUri.ToString() + "?" + JobIdParameterName + "=" + val.JobId.ToString())));
				stringBuilder.Append("\">");
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("LongRunningOper_JobId_Text", new object[0]), new object[1] { SPHttpUtility.HtmlEncode(val.JobId.ToString()) }));
				stringBuilder.Append("</a></div><div>");
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("LongRunningOper_Started_Text", new object[0]), new object[1] { "SPHttpUtility.HtmlEncode(SiteInfo.GetSiteInfo().FormatShortDateAndTimeFromUniversalTime(lrsb.Started))" }));
				stringBuilder.Append("StringResourceManager.GetString(LocStringId.LongRunningOper_FieldSeparator_Text)");
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("LongRunningOper_LastUpdated_Text", new object[0]), new object[1] { "SPHttpUtility.HtmlEncode(SiteInfo.GetSiteInfo().FormatShortDateAndTimeFromUniversalTime(lrsb.LastUpdated))" }));
				stringBuilder.Append("</div><div style=\"padding-left: 20px;\">");
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("LongRunningOper_Status_Text", new object[0]), new object[1] { SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val.StatusAsString) }));
				stringBuilder.Append("StringResourceManager.GetString(LocStringId.LongRunningOper_FieldSeparator_Text)");
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("LongRunningOper_UserName_Text", new object[0]), new object[1] { SPHttpUtility.HtmlEncode(val.UserName) }));
				stringBuilder.Append("StringResourceManager.GetString(LocStringId.LongRunningOper_FieldSeparator_Text)");
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("LongRunningOper_Progress_Text", new object[0]), new object[2] { val.OperationsPerformed, val.TotalOperationsToBePerformed }));
				stringBuilder.Append("</div>");
			}
			AllOperationsStatus.Visible = true;
			AllOperationsStatus.InnerHtml = stringBuilder.ToString();
			return;
		}
		LongRunningOperationStatusBucket val2 = null;
		try
		{
			val2 = LongRunningOperationJob.GetJobStatus(site, SPContext.Current, JobId);
			if (val2 == null)
			{
				JobId = Guid.Empty;
				return;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(962998580u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", new object[1] { ex2 });
			JobId = Guid.Empty;
			return;
		}
		bool flag = false;
		pageTitle.Text = SPHttpUtility.HtmlEncode(val2.JobTitle);
		if ((int)val2.Status == 3)
		{
			flag = true;
			((Literal)(object)WaitMessage).Text = SPHttpUtility.NoEncode(SPResource.GetString("LongRunningOper_JobFailed_Error", new object[0]));
		}
		else if ((int)val2.Status == 1 && val2.HasTimedOut)
		{
			flag = true;
			((Literal)(object)WaitMessage).Text = SPHttpUtility.NoEncode(SPResource.GetString("LongRunningOper_JobDidNotComplete_Error", new object[0]));
		}
		if (flag || (int)val2.Status == 2)
		{
			StatusDescription.Text = SPHttpUtility.NoEncode(val2.StatusDescription);
			ProgressTable.Visible = false;
			WaitMessageTable.Visible = false;
			btnOK.Visible = true;
			ButtonSection.ShowStandardCancelButton = false;
			NavigateNextUrl = val2.NavigateWhenDoneUrl;
			if (val2.RetryNavigateUrl != null && val2.RetryNavigateUrl.Length > 0)
			{
				NavigateNextUrl = val2.NavigateWhenDoneUrl;
				ButtonSection.ShowStandardCancelButton = false;
			}
			return;
		}
		PageHeadTags.RefreshInterval = 4;
		btnOK.Visible = false;
		ProgressTable.Visible = true;
		ButtonSection.ShowStandardCancelButton = false;
		if ((int)val2.Status == 0)
		{
			((Literal)(object)WaitMessage).Text = SPHttpUtility.NoEncode(SPResource.GetString("LongRunningOper_StartingStatusMessage_Text", new object[0]));
		}
		else
		{
			((Literal)(object)WaitMessage).Text = SPHttpUtility.NoEncode(val2.WaitMessage);
			StatusDescription.Text = SPHttpUtility.NoEncode(val2.StatusDescription);
		}
		int num = 0;
		if (val2.OperationsPerformed > 0 && val2.TotalOperationsToBePerformed > 0)
		{
			num = ((val2.OperationsPerformed >= val2.TotalOperationsToBePerformed) ? 99 : (val2.OperationsPerformed * 100 / val2.TotalOperationsToBePerformed));
		}
		CompletedCell.Attributes["width"] = string.Format(CultureInfo.CurrentUICulture, "{0}%", new object[1] { num });
		UncompletedCell.Attributes["width"] = string.Format(CultureInfo.CurrentUICulture, "{0}%", new object[1] { 100 - num });
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(NavigateNextUrl))
		{
			NavigateNextUrl = "default.aspx";
		}
		SPUtility.Redirect(NavigateNextUrl, (SPRedirectFlags)17, ((Control)(object)this).Context);
	}
}
