using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteUpgradeStatusPage : LayoutsPageBase
{
	private const string queryParamNoAutoRefresh = "NoAutoRefresh";

	private const string upgradeStatusPage = "siteupgradestatus.aspx";

	private const string upgradeStatusPageNoAutoRefresh = "siteupgradestatus.aspx?NoAutoRefresh=1";

	protected CheckBox CbAutoRefresh;

	protected Literal LbUpgradeStatus;

	protected Literal LbUpgradeStatus_Waiting;

	protected Literal LbUpgradeStatus_Waiting_Cancel;

	protected Button BtnRefreshNow;

	protected Button BtnResumeUpgrade;

	protected Button BtnCancelUpgrade;

	protected Button BtnWhatNew;

	protected Button BtnGoHome;

	protected PlaceHolder PlaceHolderNextStep;

	protected PlaceHolder PlaceHolderUpgradeInfo;

	protected PlaceHolder PlaceHolderUpgradeInfoCompleted;

	protected PlaceHolder PlaceHolderUpgradeLogFile;

	protected PlaceHolder PlaceHolderUpgradeErrorFile;

	protected Literal LiteralUpgradeInfo_Status;

	protected Literal LiteralUpgradeInfo_Errors;

	protected Literal LiteralUpgradeInfo_Warnings;

	protected Literal LiteralUpgradeInfo_Started;

	protected Literal LiteralUpgradeInfo_Updated;

	protected Literal LiteralUpgradeInfo_Completed;

	protected HyperLink LinkUpgradeInfo_LogFile;

	protected HyperLink LinkUpgradeInfo_ErrorFile;

	protected override bool RequireSiteAdministrator => true;

	private void HideControl(WebControl control)
	{
		control.Enabled = false;
		control.Visible = false;
	}

	private void EnableControl(WebControl control)
	{
		control.Enabled = true;
		control.Visible = true;
	}

	private void PopulateUpgradeInfoList(SPSiteUpgradeInfo upgradeInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Invalid comparison between Unknown and I4
		string text = "upgradeStatus_none";
		SPSiteUpgradeStatus status = upgradeInfo.Status;
		switch (status - 1)
		{
		case 0:
			text = "upgradeStatus_inprogress";
			break;
		case 1:
			text = "upgradeStatus_failed";
			break;
		case 2:
			text = "upgradeStatus_completed";
			break;
		}
		LiteralUpgradeInfo_Status.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString(text, new object[0]));
		LiteralUpgradeInfo_Errors.Text = SPHttpUtility.HtmlEncode(upgradeInfo.Errors);
		LiteralUpgradeInfo_Warnings.Text = SPHttpUtility.HtmlEncode(upgradeInfo.Warnings);
		LiteralUpgradeInfo_Started.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, upgradeInfo.StartTime, (SPDateFormat)0, true));
		LiteralUpgradeInfo_Updated.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, upgradeInfo.LastUpdated, (SPDateFormat)0, true));
		if ((int)upgradeInfo.Status == 3)
		{
			PlaceHolderUpgradeInfoCompleted.Visible = true;
			LiteralUpgradeInfo_Completed.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, upgradeInfo.LastUpdated, (SPDateFormat)0, true));
		}
		else if ((int)upgradeInfo.Status == 2 && !string.IsNullOrEmpty(upgradeInfo.ErrorFile))
		{
			PlaceHolderUpgradeErrorFile.Visible = true;
			LinkUpgradeInfo_ErrorFile.NavigateUrl = SPHttpUtility.HtmlEncode(SPUrlUtility.CombineUrl(((UnsecuredLayoutsPageBase)this).Site.ServerRelativeUrl, upgradeInfo.ErrorFile));
			LinkUpgradeInfo_ErrorFile.Text = SPHttpUtility.HtmlEncode(Path.GetFileName(upgradeInfo.ErrorFile));
		}
		if (!string.IsNullOrEmpty(upgradeInfo.LogFile))
		{
			PlaceHolderUpgradeLogFile.Visible = true;
			LinkUpgradeInfo_LogFile.NavigateUrl = SPHttpUtility.HtmlEncode(SPUrlUtility.CombineUrl(((UnsecuredLayoutsPageBase)this).Site.ServerRelativeUrl, upgradeInfo.LogFile));
			LinkUpgradeInfo_LogFile.Text = SPHttpUtility.HtmlEncode(Path.GetFileName(upgradeInfo.LogFile));
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (((Page)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected I4, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		SPSiteUpgradeInfo upgradeInfo = ((UnsecuredLayoutsPageBase)this).Site.UpgradeInfo;
		CbAutoRefresh.Checked = !SPRequestParameterUtility.HasParameter(((Control)(object)this).Page.Request, "NoAutoRefresh");
		HideControl(CbAutoRefresh);
		HideControl(BtnRefreshNow);
		HideControl(BtnResumeUpgrade);
		HideControl(BtnCancelUpgrade);
		HideControl(BtnWhatNew);
		HideControl(BtnGoHome);
		string text = "";
		if (upgradeInfo == null)
		{
			text = "UpgradeStatus_NoInfo";
			PlaceHolderUpgradeInfo.Visible = false;
		}
		else
		{
			SPSiteUpgradeStatus val = upgradeInfo.Status;
			if ((int)val == 0 && SPInProcSiteUpgradeSession.ContainsSite(((UnsecuredLayoutsPageBase)this).Site))
			{
				val = (SPSiteUpgradeStatus)1;
			}
			SPSiteUpgradeStatus val2 = val;
			switch ((int)val2)
			{
			case 0:
				text = "UpgradeStatus_NotStarted";
				LbUpgradeStatus_Waiting.Visible = true;
				PlaceHolderUpgradeInfo.Visible = false;
				EnableControl(CbAutoRefresh);
				EnableControl(BtnRefreshNow);
				if (!((UnsecuredLayoutsPageBase)this).Site.UpgradeScheduled)
				{
					LbUpgradeStatus_Waiting_Cancel.Visible = true;
					EnableControl(BtnCancelUpgrade);
				}
				break;
			case 1:
				text = "UpgradeStatus_InProgress";
				EnableControl(CbAutoRefresh);
				EnableControl(BtnRefreshNow);
				break;
			case 3:
				text = "UpgradeStatus_Completed";
				EnableControl(BtnWhatNew);
				EnableControl(BtnGoHome);
				break;
			case 2:
				text = "UpgradeStatus_Failed";
				PlaceHolderNextStep.Visible = true;
				EnableControl(BtnResumeUpgrade);
				break;
			}
			if (PlaceHolderUpgradeInfo.Visible)
			{
				PopulateUpgradeInfoList(upgradeInfo);
			}
		}
		LbUpgradeStatus.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString(text, new object[0]));
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected void BtnRefresh_Click(object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SPSiteUpgradeInfo upgradeInfo = ((UnsecuredLayoutsPageBase)this).Site.UpgradeInfo;
		if (upgradeInfo != null && (int)upgradeInfo.Status == 0 && ((UnsecuredLayoutsPageBase)this).Site.WebApplication.SiteUpgradeThrottleSettings.CanUpgradeInProcess(((UnsecuredLayoutsPageBase)this).Site))
		{
			SPInProcSiteUpgradeSession.TryUpgradeSiteInProc(((UnsecuredLayoutsPageBase)this).Site, upgradeInfo.UpgradeType);
		}
		SPUtility.Redirect(CbAutoRefresh.Checked ? "siteupgradestatus.aspx" : "siteupgradestatus.aspx?NoAutoRefresh=1", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void BtnCancelUpgrade_Click(object sender, EventArgs e)
	{
		SPSiteUpgradeManager.RemoveSiteFromUpgradeQueue(((UnsecuredLayoutsPageBase)this).Site.ContentDatabase, ((UnsecuredLayoutsPageBase)this).Site.ID);
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void BtnResumeUpgrade_Click(object sender, EventArgs e)
	{
		SiteUpgradeHelper.PerformPreUpgradeSiteHealthCheck(((UnsecuredLayoutsPageBase)this).Site);
	}

	protected void BtnWhatNew_Click(object sender, EventArgs e)
	{
	}

	protected void BtnGoHome_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.Url, (SPRedirectFlags)16, ((Control)(object)this).Context);
	}
}
