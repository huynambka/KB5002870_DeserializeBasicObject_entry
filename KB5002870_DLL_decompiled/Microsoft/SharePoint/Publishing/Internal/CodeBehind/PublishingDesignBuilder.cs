using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[MdsCompliant(IsCompliant = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PublishingDesignBuilder : UserControl, IFormDelegateControlSource
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack && PublishingThemingUtilities.ContextWebIsInheritingTheme)
		{
			PublishingThemingUtilities.AddThemeInheritanceWarningStatusBarToPage(this);
		}
	}

	public void OnFormInit(object objOfInterest)
	{
		HttpContext.Current.Items["ShareThemedCss"] = true;
	}

	public void OnFormSave(object objOfInterest)
	{
	}
}
