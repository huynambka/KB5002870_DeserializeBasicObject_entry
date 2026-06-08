using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
		if (List == null || SharePointContext == null)
		{
			return;
		}
		Controls.Clear();
		MobileControl mobileControl = null;
		string text = Text;
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		if (Linkable)
		{
			string urlToEncode = SPMobileUtility.AppendMobileQueryString(base.MobileDefaultViewUrl, redirectToMobilePage: true);
			if (List.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				string text2 = List.RootFolderUrl + '/' + List.RootFolder.WelcomePage;
				if (List.RootFolder.Files.GetFileByUrlNoThrow(text2) != null)
				{
					urlToEncode = SPMobileUtility.AppendMobileQueryString(text2, redirectToMobilePage: true);
				}
			}
			Link link = new Link();
			link.Text = text;
			link.NavigateUrl = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
			link.StyleReference = "MobileListTitleLinkStyle";
			link.BreakAfter = BreakAfter;
			mobileControl = link;
		}
		else
		{
			Label label = new Label();
			label.Text = text;
			label.BreakAfter = BreakAfter;
			mobileControl = label;
		}
		Controls.Add(mobileControl);
	}
}
