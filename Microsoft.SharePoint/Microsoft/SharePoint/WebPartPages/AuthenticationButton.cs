using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F5B RID: 12123
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AuthenticationButton : Control, INamingContainer, IDesignTimeHtmlProvider
	{
		// Token: 0x0601D660 RID: 120416 RVA: 0x00A1C4E8 File Offset: 0x00A1A6E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (HttpContext.Current != null && !SPUtilityInternal.IsUserAuthenticated && "1" == SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOWebPartPage_AnonymousAccessLogIn", SPRequestParameterSource.Form))
			{
				SPUtility.EnsureAuthentication();
			}
		}

		// Token: 0x0601D661 RID: 120417 RVA: 0x00A1C520 File Offset: 0x00A1A720
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (HttpContext.Current != null && !SPUtilityInternal.IsUserAuthenticated)
			{
				this._authBtn = new Button();
				this._authBtn.CssClass = "UserButton";
				this._authBtn.Text = WebPartPageResource.GetString("SignInButton");
				this._authBtn.Attributes["onclick"] = "MSOWebPartPage_SignIn();";
			}
		}

		// Token: 0x0601D662 RID: 120418 RVA: 0x00A1C585 File Offset: 0x00A1A785
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this._authBtn != null)
			{
				this._authBtn.RenderControl(output);
			}
		}

		// Token: 0x0601D663 RID: 120419 RVA: 0x00A1C59B File Offset: 0x00A1A79B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return "<input type='button' class='UserButton' value='" + WebPartPageResource.GetString("SignInButton") + "' />";
		}

		// Token: 0x04018A2A RID: 100906
		private const string _anonymousAccessLogInFieldName = "MSOWebPartPage_AnonymousAccessLogIn";

		// Token: 0x04018A2B RID: 100907
		private Button _authBtn;
	}
}
