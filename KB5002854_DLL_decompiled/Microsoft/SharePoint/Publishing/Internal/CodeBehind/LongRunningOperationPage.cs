using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class LongRunningOperationPage : UnsecuredLayoutsPageBase
{
	private const string JobIdParameterName = "JobId";

	private const string LongRunningOpShowError = "Error";

	private const string LongRunningOpErrorarg = "Errorarg";

	private const string DlgCancelActionParameterName = "DlgCancelAction";

	private const string DlgCancelActionRedirectValue = "redirect";

	private const string DlgCancelActionCloseValue = "close";

	private const string DlgCancelActionCloseAndRefreshValue = "refresh";

	protected Label waitMessage;

	protected Label statusDescription;

	protected HtmlContainerControl allOperationsStatus;

	protected HtmlContainerControl progressTable;

	protected HtmlContainerControl completedCell;

	protected HtmlContainerControl uncompletedCell;

	protected InputFormControl inputForm;

	protected HtmlInputButton okbutton;

	protected HtmlInputButton retryButton;

	protected HtmlTableCell waitCell;

	protected HtmlTableCell statusCell;

	protected HtmlImage gearsImage;

	protected Button cancelButton;

	protected Timer refreshTimer;

	protected ButtonSection buttonSection;

	protected bool operationStatusUpdateNeeded = true;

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

	private string retryButtonText
	{
		get
		{
			string text = ((Page)this).Request.QueryString["retbtn"];
			if (string.IsNullOrEmpty(text))
			{
				return Resources.GetString("LroRetryButtonText");
			}
			return text;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			string text = ((Page)this).Request.QueryString["JobId"];
			if (text != null && text.Length > 0)
			{
				try
				{
					JobId = new Guid(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913273966u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", ex.ToString());
					JobId = Guid.Empty;
					throw;
				}
			}
			else
			{
				string text2 = ((Page)this).Request.QueryString["Error"];
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = HttpUtility.UrlDecode(((Page)this).Request.QueryString["Errorarg"]);
					waitMessage.Text = SPHttpUtility.NoEncode(Resources.GetString("LongRunningOperJobDidNotCompleteError"));
					string text4 = SPContext.Current.Web.Url;
					if (SPUrlUtility.IsProtocolAllowed(((Page)this).Request.QueryString["Source"]))
					{
						text4 = ((Page)this).Request.QueryString["Source"];
					}
					okbutton.Attributes["onclick"] = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "','_self');";
					okbutton.Visible = true;
					okbutton.Value = "OK";
					gearsImage.Visible = false;
					cancelButton.Visible = false;
					retryButton.Visible = false;
					if (string.IsNullOrEmpty(text3))
					{
						statusDescription.Text = SPHttpUtility.HtmlEncode(Resources.GetString(text2));
						return;
					}
					statusDescription.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString(text2, text3));
					return;
				}
			}
		}
		SPSite site = SPContext.GetContext(HttpContext.Current).Site;
		SPWeb rootWeb = site.RootWeb;
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		if (((Page)this).Request.UrlReferrer != null)
		{
			okbutton.Attributes["onclick"] = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Page)this).Request.UrlReferrer.PathAndQuery) + "','_self');";
		}
		else
		{
			okbutton.Attributes["onclick"] = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(web.ServerRelativeUrl) + "','_self');";
		}
		if (JobId == Guid.Empty)
		{
			LongRunningOperationStatus[] allJobs = LongRunningOperationStatus.GetAllJobs(site);
			if (allJobs == null || allJobs.Length <= 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			string urlToEncode = CommonUtilities.CurrentUri.ToString();
			string text5 = HttpEncodingUtility.UrlPathEncode(urlToEncode) + "?";
			text5 += SPHttpUtility.UrlKeyValueEncode("JobId");
			text5 += "=";
			LongRunningOperationStatus[] array = allJobs;
			foreach (LongRunningOperationStatus longRunningOperationStatus in array)
			{
				stringBuilder.Append("<div><br><a href=\"");
				string text6 = longRunningOperationStatus.JobId.ToString();
				stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(text5 + SPHttpUtility.UrlKeyValueEncode(text6)));
				stringBuilder.Append("\">");
				stringBuilder.Append(Resources.GetFormattedString("LongRunningOperJobIdText", SPHttpUtility.HtmlEncode(longRunningOperationStatus.JobId.ToString())));
				stringBuilder.Append("</a></div><div>");
				stringBuilder.Append(Resources.GetFormattedString("LongRunningOperStartedText", SPHttpUtility.HtmlEncode(SPUtility.FormatDate(rootWeb, longRunningOperationStatus.Started, (SPDateFormat)0))));
				stringBuilder.Append(Resources.GetString("LongRunningOperFieldSeparatorText"));
				stringBuilder.Append(' ');
				stringBuilder.Append(Resources.GetFormattedString("LongRunningOperLastUpdatedText", SPHttpUtility.HtmlEncode(SPUtility.FormatDate(rootWeb, longRunningOperationStatus.LastUpdated, (SPDateFormat)0))));
				stringBuilder.Append("</div><div style=\"padding-left: 20px;\">");
				stringBuilder.Append(Resources.GetFormattedString("LongRunningOperStatusText", SPHttpUtility.HtmlEncode(longRunningOperationStatus.StatusAsString)));
				stringBuilder.Append(Resources.GetString("LongRunningOperFieldSeparatorText"));
				stringBuilder.Append(' ');
				stringBuilder.Append(Resources.GetFormattedString("LongRunningOperUserNameText", SPHttpUtility.HtmlEncode(longRunningOperationStatus.UserId)));
				stringBuilder.Append(Resources.GetString("LongRunningOperFieldSeparatorText"));
				stringBuilder.Append(' ');
				stringBuilder.Append(Resources.GetFormattedString("LongRunningOperProgressText", longRunningOperationStatus.OperationsPerformed, longRunningOperationStatus.TotalOperationsToBePerformed));
				stringBuilder.Append("</div>");
			}
			allOperationsStatus.Visible = true;
			allOperationsStatus.InnerHtml = stringBuilder.ToString();
			refreshTimer.Enabled = false;
		}
		else if (!CommonUtilities.IsAccessibilityModeEnabled)
		{
			refreshTimer.Interval = 4000;
		}
		else
		{
			refreshTimer.Interval = 30000;
		}
		operationStatusUpdateNeeded = true;
	}

	private void UpdateOperationStatus(SPSite site, SPWeb web)
	{
		LongRunningOperationStatus longRunningOperationStatus = null;
		try
		{
			longRunningOperationStatus = LongRunningOperationStatus.GetJob(site, JobId);
			if (longRunningOperationStatus == null)
			{
				JobId = Guid.Empty;
				return;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913273967u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "LongRunningOperation: Exception thrown converting job ID string into a Guid. {0}", ex.ToString());
			JobId = Guid.Empty;
			throw;
		}
		bool flag = false;
		if (longRunningOperationStatus.Status == LongRunningOperationJob.OperationStatus.Failed)
		{
			flag = true;
			if (((Page)this).Request.QueryString["IsDlg"] == "1")
			{
				string text = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "error_pagetitle");
				SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "ChangeDialogTitle", "window.frameElement.document.getElementById('dialogTitleSpan').innerHTML=\"" + text + "\";");
			}
			waitMessage.Text = SPHttpUtility.NoEncode(Resources.GetString("LongRunningOperJobFailedError"));
			ULS.SendTraceTag(830039917u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LRO: job {0} failed", JobId.ToString());
		}
		else if (longRunningOperationStatus.Status == LongRunningOperationJob.OperationStatus.Running && longRunningOperationStatus.HasTimedOut)
		{
			ULS.SendTraceTag(830039918u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LRO: job {0} timed out", JobId.ToString());
			flag = true;
			waitMessage.Text = SPHttpUtility.NoEncode(Resources.GetString("LongRunningOperJobDidNotCompleteError"));
		}
		if (flag || longRunningOperationStatus.Status == LongRunningOperationJob.OperationStatus.Successful)
		{
			if (longRunningOperationStatus.NavigateWhenDoneUrl != null && longRunningOperationStatus.RedirectWhenFinished)
			{
				SPUtility.Redirect(longRunningOperationStatus.NavigateWhenDoneUrl, (SPRedirectFlags)1, HttpContext.Current);
			}
			statusDescription.Text = SPHttpUtility.NoEncode(longRunningOperationStatus.StatusDescription);
			progressTable.Visible = false;
			gearsImage.Visible = false;
			if (!flag)
			{
				waitMessage.Text = SPHttpUtility.NoEncode(longRunningOperationStatus.WaitMessage);
			}
			if (string.IsNullOrEmpty(longRunningOperationStatus.NavigateWhenDoneUrl) || !SPUrlUtility.IsProtocolAllowed(longRunningOperationStatus.NavigateWhenDoneUrl))
			{
				okbutton.Attributes["onclick"] = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(web.ServerRelativeUrl) + "','_self');";
			}
			else
			{
				okbutton.Attributes["onclick"] = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(longRunningOperationStatus.NavigateWhenDoneUrl) + "','_self');";
			}
			if (!string.IsNullOrEmpty(longRunningOperationStatus.RetryNavigateUrl))
			{
				cancelButton.Visible = false;
				retryButton.Visible = true;
				retryButton.Attributes["onclick"] = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(longRunningOperationStatus.RetryNavigateUrl) + "','_self');";
				retryButton.Value = retryButtonText;
			}
			else
			{
				cancelButton.Visible = false;
				retryButton.Visible = false;
			}
			okbutton.Visible = true;
			okbutton.Value = "OK";
			refreshTimer.Enabled = false;
			return;
		}
		progressTable.Visible = true;
		waitMessage.Text = SPHttpUtility.NoEncode(longRunningOperationStatus.WaitMessage);
		waitCell.Align = "center";
		if (longRunningOperationStatus.Status == LongRunningOperationJob.OperationStatus.NotStarted)
		{
			statusDescription.Text = SPHttpUtility.NoEncode(Resources.GetString("LongRunningOperStartingStatusMessageText"));
		}
		else
		{
			statusDescription.Text = SPHttpUtility.NoEncode(longRunningOperationStatus.StatusDescription);
		}
		statusCell.Align = "center";
		int num = 0;
		if (longRunningOperationStatus.OperationsPerformed > 0 && longRunningOperationStatus.TotalOperationsToBePerformed > 0)
		{
			num = ((longRunningOperationStatus.OperationsPerformed >= longRunningOperationStatus.TotalOperationsToBePerformed) ? 99 : (checked(longRunningOperationStatus.OperationsPerformed * 100) / longRunningOperationStatus.TotalOperationsToBePerformed));
			gearsImage.Visible = false;
			completedCell.Visible = true;
			uncompletedCell.Visible = true;
		}
		else
		{
			gearsImage.Visible = true;
			gearsImage.Alt = Resources.GetString("LongRunningOperGearsAltText");
			if (string.IsNullOrEmpty(longRunningOperationStatus.GearsImageUrl))
			{
				gearsImage.Src = HttpEncodingUtility.UrlPathEncode("/_Layouts/Images/gears_an.gif");
			}
			else
			{
				gearsImage.Src = HttpEncodingUtility.UrlPathEncode(longRunningOperationStatus.GearsImageUrl);
			}
			completedCell.Visible = false;
			uncompletedCell.Visible = false;
		}
		cancelButton.Visible = longRunningOperationStatus.UserCanCancel;
		completedCell.Attributes["width"] = string.Format(CultureInfo.InvariantCulture, "{0}%", new object[1] { num });
		uncompletedCell.Attributes["width"] = string.Format(CultureInfo.InvariantCulture, "{0}%", new object[1] { checked(100 - num) });
	}

	protected void HandleCancel_Click(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		SPSite site = SPContext.GetContext(HttpContext.Current).Site;
		if (JobId == Guid.Empty)
		{
			return;
		}
		LongRunningOperationStatus longRunningOperationStatus = null;
		try
		{
			longRunningOperationStatus = LongRunningOperationStatus.GetJob(site, JobId);
			if (longRunningOperationStatus == null || !longRunningOperationStatus.UserCanCancel)
			{
				return;
			}
			longRunningOperationStatus.RequestCancel();
			longRunningOperationStatus.Update(site);
			if (((Page)this).Request.QueryString["IsDlg"] == "1" && !string.IsNullOrEmpty(((Page)this).Request.QueryString["DlgCancelAction"]))
			{
				if (string.Compare(((Page)this).Request.QueryString["DlgCancelAction"], "redirect", StringComparison.OrdinalIgnoreCase) == 0 && longRunningOperationStatus.NavigateWhenDoneUrl != null && longRunningOperationStatus.RedirectWhenFinished)
				{
					operationStatusUpdateNeeded = false;
					SPUtility.Redirect(longRunningOperationStatus.NavigateWhenDoneUrl, (SPRedirectFlags)1, HttpContext.Current);
				}
				else if (string.Compare(((Page)this).Request.QueryString["DlgCancelAction"], "close", StringComparison.OrdinalIgnoreCase) == 0)
				{
					operationStatusUpdateNeeded = false;
					SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "CloseOwnerDialog", "if (window.frameElement !=null) { window.frameElement.cancelPopUp(); }");
				}
				else if (string.Compare(((Page)this).Request.QueryString["DlgCancelAction"], "refresh", StringComparison.OrdinalIgnoreCase) == 0)
				{
					operationStatusUpdateNeeded = false;
					SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "CloseOwnerDialog", "if (window.frameElement !=null) { window.frameElement.commitPopup(); }");
				}
			}
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		catch (IndexOutOfRangeException)
		{
		}
		catch (ArgumentException)
		{
		}
	}

	protected void RefreshTimer_Tick(object sender, EventArgs e)
	{
		operationStatusUpdateNeeded = true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (operationStatusUpdateNeeded)
		{
			SPSite site = SPContext.GetContext(HttpContext.Current).Site;
			SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
			UpdateOperationStatus(site, web);
		}
		if (((Page)this).Request.QueryString["IsDlg"] == "1")
		{
			buttonSection.BottomSpacing = 0;
			cancelButton.OnClientClick = "CancelButtonClick(event)";
			if (((Page)this).IsPostBack)
			{
				SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "ResizeMeInDialogMode", "if (window.frameElement !=null) { window.frameElement.autoSize(); }");
			}
		}
	}
}
