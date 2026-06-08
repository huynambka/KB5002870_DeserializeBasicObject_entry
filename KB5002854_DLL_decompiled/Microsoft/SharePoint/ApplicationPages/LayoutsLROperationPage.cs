using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LayoutsLROperationPage : WebAdminPageBase
{
	private const string m_strJobIdParameterName = "JobId";

	private string pageToRedirectOnCancel;

	protected LayoutsPageHeadTags LayoutsPageHeadTags;

	protected EncodedLiteral WaitMessage;

	protected Literal pageTitle;

	protected Literal pageHeader;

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

	protected bool OperationNotCompleted;

	public static string JobIdParameterName => "JobId";

	public override string PageToRedirectOnCancel => pageToRedirectOnCancel;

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

	public LayoutsLROperationPage()
	{
		((Control)(object)this).Load += OnLoadHandler;
	}

	private void OnLoadHandler(object sender, EventArgs e)
	{
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Invalid comparison between Unknown and I4
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Invalid comparison between Unknown and I4
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Invalid comparison between Unknown and I4
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		if (!((Page)(object)this).IsPostBack)
		{
			JobId = Guid.Empty;
			Guid? value;
			try
			{
				value = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, JobIdParameterName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(964310578u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", new object[1] { ex });
				return;
			}
			if (value.HasValue)
			{
				JobId = value.Value;
			}
		}
		SPSite site = ((UnsecuredLayoutsPageBase)this).Web.Site;
		if (JobId == Guid.Empty)
		{
			LongRunningOperationStatusBucket[] allJobs = LongRunningOperationStatusBucket.GetAllJobs(site, SPContext.Current);
			if (allJobs == null || allJobs.Length <= 0)
			{
				((Literal)(object)WaitMessage).Text = SPHttpUtility.HtmlEncode(SPResource.GetString("LongRunningOper_NoActiveJobs_Text", new object[0]));
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			string text = SPHttpUtility.HtmlEncode(SPResource.GetString("LR_AllJobsTitle", new object[0]));
			pageTitle.Text = text;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				pageHeader.Text = text;
			}
			LongRunningOperationStatusBucket[] array = allJobs;
			foreach (LongRunningOperationStatusBucket val in array)
			{
				stringBuilder.Append("<div><br><a href=\"");
				stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(SPAlternateUrl.ContextUri.ToString() + "?" + JobIdParameterName + "=" + val.JobId.ToString())));
				stringBuilder.Append("\">");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("LongRunningOper_JobId_Text", new object[0]), new object[1] { SPHttpUtility.HtmlEncode(val.JobId.ToString()) }));
				stringBuilder.Append("</a></div><div>");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("LongRunningOper_Started_Text", new object[0]), new object[1] { "SPHttpUtility.HtmlEncode(SiteInfo.GetSiteInfo().FormatShortDateAndTimeFromUniversalTime(lrsb.Started))" }));
				stringBuilder.Append("StringResourceManager.GetString(LocStringId.LongRunningOper_FieldSeparator_Text)");
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("LongRunningOper_LastUpdated_Text", new object[0]), new object[1] { "SPHttpUtility.HtmlEncode(SiteInfo.GetSiteInfo().FormatShortDateAndTimeFromUniversalTime(lrsb.LastUpdated))" }));
				stringBuilder.Append("</div><div style=\"padding-left: 20px;\">");
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("LongRunningOper_Status_Text", new object[0]), new object[1] { SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val.StatusAsString) }));
				stringBuilder.Append("StringResourceManager.GetString(LocStringId.LongRunningOper_FieldSeparator_Text)");
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("LongRunningOper_UserName_Text", new object[0]), new object[1] { SPHttpUtility.HtmlEncode(val.UserName) }));
				stringBuilder.Append("StringResourceManager.GetString(LocStringId.LongRunningOper_FieldSeparator_Text)");
				stringBuilder.Append(' ');
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("LongRunningOper_Progress_Text", new object[0]), new object[2] { val.OperationsPerformed, val.TotalOperationsToBePerformed }));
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
			ULS.SendTraceTag(964310579u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", new object[1] { ex2 });
			JobId = Guid.Empty;
			return;
		}
		bool flag = false;
		string jobTitle = val2.JobTitle;
		pageTitle.Text = jobTitle;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			pageHeader.Text = jobTitle;
		}
		if ((int)val2.Status == 3)
		{
			flag = true;
			((Literal)(object)WaitMessage).Text = SPHttpUtility.HtmlEncode(SPResource.GetString("LongRunningOper_JobFailed_Error", new object[0]));
		}
		else if ((int)val2.Status == 1 && val2.HasTimedOut)
		{
			flag = true;
			((Literal)(object)WaitMessage).Text = SPHttpUtility.HtmlEncode(SPResource.GetString("LongRunningOper_JobDidNotComplete_Error", new object[0]));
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
				btnOK.Text = SPResource.GetString("BDC_ImportRetryButtonText", new object[0]);
				NavigateNextUrl = val2.RetryNavigateUrl;
				pageToRedirectOnCancel = val2.NavigateWhenDoneUrl;
				ButtonSection.ShowStandardCancelButton = true;
			}
			return;
		}
		if (SPUtility.IsMDSEnabled(((Control)(object)this).Context))
		{
			OperationNotCompleted = true;
		}
		LayoutsPageHeadTags.RefreshInterval = 4;
		btnOK.Visible = false;
		ProgressTable.Visible = true;
		ButtonSection.ShowStandardCancelButton = false;
		if ((int)val2.Status == 0)
		{
			((Literal)(object)WaitMessage).Text = SPHttpUtility.HtmlEncode(SPResource.GetString("LongRunningOper_StartingStatusMessage_Text", new object[0]));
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
		CompletedCell.Attributes["width"] = string.Format(CultureInfo.CurrentCulture, "{0}%", new object[1] { num });
		UncompletedCell.Attributes["width"] = string.Format(CultureInfo.CurrentCulture, "{0}%", new object[1] { 100 - num });
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(NavigateNextUrl))
		{
			NavigateNextUrl = "default.aspx";
		}
		SPUtility.Redirect(NavigateNextUrl, (SPRedirectFlags)81, ((Control)(object)this).Context);
	}
}
