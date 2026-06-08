using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PageBase : Page
{
	public bool IsPostBackIgnoreCrossPost
	{
		get
		{
			bool flag = Page.IsPostBack;
			if (flag && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "__VIEWSTATE", (SPRequestParameterSource)1)))
			{
				flag = false;
			}
			return flag;
		}
	}

	public bool IsPageValidDoValidation
	{
		get
		{
			try
			{
				return base.IsValid;
			}
			catch
			{
				base.Validate();
				return base.IsValid;
			}
		}
	}

	public PageBase()
	{
		base.Error += ErrorHandler;
	}

	private void ErrorHandler(object sender, EventArgs e)
	{
		Exception lastError = base.Server.GetLastError();
		ErrorUtils.ReportUnhandledPageLevelException(lastError, "Microsoft.SharePoint.Portal.PageBase::ErrorHandler()");
	}

	protected void StopProcessingRequestIfNotNeeded()
	{
		SPSCommon.StopProcessingRequestIfNotNeeded(Page);
	}

	protected override void OnInit(EventArgs e)
	{
		StopProcessingRequestIfNotNeeded();
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		string disableButtonsOnPostScript = StringUtils.GetDisableButtonsOnPostScript();
		SPPageContentManager.RegisterClientScriptBlock((Page)this, GetType(), "SiteAdminDisableButtonScript", disableButtonsOnPostScript);
		StopProcessingRequestIfNotNeeded();
		disableButtonsOnPostScript = "\r\n\t\t\tAttachEvent('submit', Sharepoint_CheckForExistingPost, document.forms[0]);\r\n\t\t\tvar PostInProgress = false;\r\n\t\t\tvar bDisable=true;\r\n\t\t\tfunction Sharepoint_CheckForExistingPost()\r\n\t\t\t{\r\n\t\t\t\tif(!bDisable)\t//Used for buttons that submit, but don't redraw page\r\n\t\t\t\t\treturn;\r\n\r\n\t\t\t\tif (PostInProgress) \r\n\t\t\t\t{\r\n\t\t\t\t\tevent.returnValue = false;\r\n\t\t\t\t\twindow.status = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5505)) + "';\r\n\t\t\t\t}\r\n\t\t\t\telse \r\n\t\t\t\t{\r\n\t\t\t\t\tPostInProgress = true;\r\n\t\t\t\t}\r\n\t\t\t}\r\n\t\t\t";
		SPPageContentManager.RegisterClientScriptBlock((Page)this, GetType(), "PageBaseCheckPostCheck", disableButtonsOnPostScript);
		base.OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		StopProcessingRequestIfNotNeeded();
		base.CreateChildControls();
	}

	protected override void OnPreRender(EventArgs e)
	{
		StopProcessingRequestIfNotNeeded();
		base.OnPreRender(e);
	}

	protected override void RenderChildren(HtmlTextWriter writer)
	{
		StopProcessingRequestIfNotNeeded();
		base.RenderChildren(writer);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		StopProcessingRequestIfNotNeeded();
		base.Render(writer);
	}
}
