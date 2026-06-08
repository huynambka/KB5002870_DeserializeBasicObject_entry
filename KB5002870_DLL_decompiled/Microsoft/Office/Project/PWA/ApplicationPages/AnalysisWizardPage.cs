using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class AnalysisWizardPage : PJWebPage
{
	protected enum ButtonDirection
	{
		Previous,
		Next
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
	}

	protected string GetButtonContentsHtml(ButtonDirection direction, string stepNameToken)
	{
		string text = ((direction == ButtonDirection.Previous) ? PJUtility.PWAImagePath(PJContext.Current.IsLanguageCultureRightToLeft ? "NextPagehs.png" : "PreviousPagehs.png") : PJUtility.PWAImagePath(PJContext.Current.IsLanguageCultureRightToLeft ? "PreviousPagehs.png" : "NextPagehs.png"));
		return PJUtility.FormatString("<img src=\"{0}\"/><span>{1}</span>", text, GetButtonText(direction, stepNameToken));
	}

	protected virtual string GetButtonText(ButtonDirection direction, string stepNameToken)
	{
		string stringID = ((direction == ButtonDirection.Previous) ? "PORTFOLIO_ANALYSIS_SHARED_PREVIOUS" : "PORTFOLIO_ANALYSIS_SHARED_NEXT");
		return PJUtility.GetLocalizedString("SHARED_A_COLON_B", PJUtility.GetLocalizedString(stringID), PJUtility.FormatString("<strong>{0}</strong>", PJUtility.GetLocalizedString(stepNameToken)));
	}
}
