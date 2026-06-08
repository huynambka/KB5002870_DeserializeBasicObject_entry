using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EvaluateSiteUpgradePage : LayoutsPageBase
{
	protected EncodedLiteral PageTitle;

	protected Label RequestReceivedDescription;

	protected PlaceHolder PlaceHolderCreate;

	protected PlaceHolder PlaceHolderReceived;

	protected PlaceHolder PlaceHolderCloseButton;

	protected Button BtnCreateEvaluateSiteCollection;

	protected CheckBox CheckBoxUpgrade;

	protected override bool RequireSiteAdministrator => true;

	protected override void OnPreRender(EventArgs e)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		if (SPContext.Current.Site.IsEvalSite || SPContext.Current.Site.CompatibilityLevel == SPContext.Current.Site.ContentDatabase.SchemaVersion.Major || !SPContext.Current.Site.AllowSelfServiceUpgrade || !SPContext.Current.Site.AllowSelfServiceUpgradeEvaluation)
		{
			ShowResultPanel(((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_pagetitleNotAvailable", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_sectionbodyNotAvailable", new object[0]));
		}
		else if (SPContext.Current.Site.HasEvalSite())
		{
			SPSite val = new SPSite(SPContext.Current.Site.EvalSiteId);
			string resourceString;
			try
			{
				resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_sectionbodyExists", new object[3]
				{
					"<a href='" + val.Url + "'>",
					"</a>",
					val.ExpirationDate.ToLocalTime()
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ShowResultPanel(((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_pagetitleExists", new object[0]), resourceString);
		}
		else if (EvalSiteRequestQueued())
		{
			ShowResultPanel(((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_pagetitleReceived", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_sectionbodyReceived", new object[0]));
		}
		else if (SiteUpgradeHelper.MissingLanguagePack(((UnsecuredLayoutsPageBase)this).Site))
		{
			ShowResultPanel(((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_pagetitleMissingLanguage", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("evaluateupgrade_sectionbodyMissingLanguage", new object[0]));
		}
		else if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			CheckBoxUpgrade.Visible = false;
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	public void BtnCreateEvaluateSiteCollection_Click(object sender, EventArgs e)
	{
		bool flag = CheckBoxUpgrade.Checked;
		SPPreviewSitesManager.RequestNewPreviewSite(((UnsecuredLayoutsPageBase)this).Site, flag, true);
	}

	private bool EvalSiteRequestQueued()
	{
		SPPreviewSiteRequest pendingRequestStatus = SPPreviewSitesManager.GetPendingRequestStatus(SPContext.Current.Site);
		return pendingRequestStatus != null;
	}

	private void ShowResultPanel(string title, string description)
	{
		((Literal)(object)PageTitle).Text = SPHttpUtility.NoEncode(title);
		RequestReceivedDescription.Text = SPHttpUtility.NoEncode(description);
		PlaceHolderCreate.Visible = false;
		PlaceHolderReceived.Visible = true;
		PlaceHolderCloseButton.Visible = true;
	}
}
