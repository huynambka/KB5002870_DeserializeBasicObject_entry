using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AuthenticationButton : Control, INamingContainer, IDesignTimeHtmlProvider
{
	private const string _anonymousAccessLogInFieldName = "MSOWebPartPage_AnonymousAccessLogIn";

	private Button _authBtn;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (HttpContext.Current != null && !SPUtilityInternal.IsUserAuthenticated && "1" == SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOWebPartPage_AnonymousAccessLogIn", SPRequestParameterSource.Form))
		{
			SPUtility.EnsureAuthentication();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (HttpContext.Current != null && !SPUtilityInternal.IsUserAuthenticated)
		{
			_authBtn = new Button();
			_authBtn.CssClass = "UserButton";
			_authBtn.Text = WebPartPageResource.GetString("SignInButton");
			_authBtn.Attributes["onclick"] = "MSOWebPartPage_SignIn();";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (_authBtn != null)
		{
			_authBtn.RenderControl(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return "<input type='button' class='UserButton' value='" + WebPartPageResource.GetString("SignInButton") + "' />";
	}
}
