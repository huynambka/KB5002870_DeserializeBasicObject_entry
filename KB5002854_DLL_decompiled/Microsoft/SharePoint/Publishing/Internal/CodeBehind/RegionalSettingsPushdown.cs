using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class RegionalSettingsPushdown : UserControl, IFormDelegateControlSource
{
	private const string UserMode = "user";

	protected CheckBox chkRegionalSettingsPushdown;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = base.Request.QueryString["Type"];
		if (!string.IsNullOrEmpty(text) && string.Compare(text, "user", StringComparison.OrdinalIgnoreCase) == 0)
		{
			Visible = false;
		}
	}

	public void OnFormInit(object objOfInterest)
	{
	}

	public void OnFormSave(object objOfInterest)
	{
		SPWeb val = (SPWeb)((objOfInterest is SPWeb) ? objOfInterest : null);
		if (val != null && chkRegionalSettingsPushdown.Checked)
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val);
			string text = publishingWeb.PushdownRegionalSettings();
			SPUtility.Redirect(text, (SPRedirectFlags)0, Context);
		}
	}
}
