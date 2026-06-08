using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileListTitleControl : SPMobileComponent
{
	protected override string TextLengthLimitKey => "mobile_listtitlelimit";

	protected virtual string Text
	{
		get
		{
			SPList list = List;
			if (list != null)
			{
				return list.Title;
			}
			if (base.AlternateText != null)
			{
				return base.AlternateText;
			}
			return string.Empty;
		}
	}

	protected override bool IsEllipsisRenderingText
	{
		get
		{
			string text = Text;
			return !string.IsNullOrEmpty(text) && TextLengthLimit > 0 && text.Length > TextLengthLimit;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if ((List == null && base.AlternateText == null) || SharePointContext == null)
		{
			return;
		}
		Controls.Clear();
		Control control = null;
		string text = Text;
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		if (Linkable)
		{
			string urlToEncode = SPMobileUtility.AppendMobileQueryString(base.MobileDefaultViewUrl, redirectToMobilePage: true);
			SPList list = List;
			if (list != null && list.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				string text2 = List.RootFolderUrl + '/' + List.RootFolder.WelcomePage;
				if (List.RootFolder.Files.GetFileByUrlNoThrow(text2) != null)
				{
					urlToEncode = SPMobileUtility.AppendMobileQueryString(text2, redirectToMobilePage: true);
				}
			}
			SPMobileStripLink sPMobileStripLink = new SPMobileStripLink();
			sPMobileStripLink.Text = text;
			sPMobileStripLink.NavigateUrl = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
			control = sPMobileStripLink;
		}
		else
		{
			Label label = new Label();
			label.Text = text;
			label.BreakAfter = BreakAfter;
			control = label;
		}
		Controls.Add(control);
	}
}
