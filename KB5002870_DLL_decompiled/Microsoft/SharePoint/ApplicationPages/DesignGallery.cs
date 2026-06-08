using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class DesignGallery : WebPartPage
{
	protected XsltListViewWebPart designGalleryWebPart;

	protected DelegateControl designGalleryDelegate;

	protected DelegateControl designGalleryPackageActionsDelegate;

	private SPWeb m_web;

	public string DynamicMasterPageFile { get; set; }

	protected override void OnPreInit(EventArgs e)
	{
		((DeltaPage)this).OnPreInit(e);
		m_web = SPContext.Current.Web;
		if (!((SPSecurableObject)m_web).DoesUserHavePermissions((SPBasePermissions)1769505))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPUtility.RedirectToIsolatedDomainForAppWeb();
		((Control)(object)this).Page.MasterPageFile = m_web.MasterUrl;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		((WebPartPage)this).OnInit(e);
		SPList catalog = m_web.GetCatalog((SPListTemplateType)124);
		if (catalog == null)
		{
			ULS.SendTraceTag(1127508u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Could not find Composed Looks list (_catalogs/design)");
			throw new SPException();
		}
		((DataFormWebPart)designGalleryWebPart).ListName = catalog.ID.ToString();
		foreach (SPView item in (SPBaseCollection)catalog.Views)
		{
			SPView val = item;
			if (val.BaseViewID == "2")
			{
				((BaseXsltListWebPart)designGalleryWebPart).ViewGuid = val.ID.ToString();
				break;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		designGalleryDelegate.CallFormInitForChildren((object)m_web);
		designGalleryPackageActionsDelegate.CallFormInitForChildren((object)Tuple.Create<SPWeb, StateBag>(m_web, ((Control)(object)this).ViewState));
	}

	protected override void OnPreRender(EventArgs e)
	{
		((WebPartPage)this).OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "inplview.js", false);
		ThemingUtils.HideRibbonForPage(((Control)(object)this).Page);
		SiteActions current = SiteActions.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			MenuItemTemplate menuItem = ((ToolBarMenuButton)current).GetMenuItem("MenuItem_EditPage");
			if (menuItem != null)
			{
				((Control)(object)menuItem).Visible = false;
			}
		}
		string text = null;
		bool flag = false;
		if (!m_web.IsRootWeb)
		{
			if (!((SPSecurableObject)m_web.Site.RootWeb).DoesUserHavePermissions((SPBasePermissions)65536))
			{
				flag = true;
			}
			else
			{
				SPList catalog = m_web.Site.GetCatalog((SPListTemplateType)123);
				flag = catalog == null || !((SPSecurableObject)catalog).DoesUserHavePermissions((SPBasePermissions)65569);
			}
			if (flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("var desGalRootWebPermStatusId = addStatus(\"\", \"{0}\", false);", SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "DesignGalleryNoRootWebPermissions", new object[1] { m_web.Site.RootWeb.Url })));
				stringBuilder.Append("setStatusPriColor(desGalRootWebPermStatusId, \"red\");");
				SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "DesignGalleryRootWebPermissionsErrorStatusBar", stringBuilder.ToString());
				text = "\r\n                    function GetDesignDataHashUrl()\r\n                    {\r\n                        return null;\r\n                    }\r\n                    ";
			}
		}
		if (!flag)
		{
			text = ThemingUtils.GetDesignDataUrlScript(m_web, ((Control)(object)this).ViewState);
		}
		SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "DesignGalleryHashCode", text);
	}
}
