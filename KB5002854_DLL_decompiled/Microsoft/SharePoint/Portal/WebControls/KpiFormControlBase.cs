using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class KpiFormControlBase : UserControl
{
	private SPList list;

	private SPListItem kpiItem;

	protected SPList ParentList
	{
		get
		{
			if (list == null)
			{
				list = SPContext.Current.List;
			}
			return list;
		}
	}

	protected SPListItem KpiListItem
	{
		get
		{
			if (kpiItem == null)
			{
				int? value = SPRequestParameterUtility.GetValue<int?>(Page.Request, "ID");
				if (value.HasValue && ParentList != null)
				{
					kpiItem = ParentList.GetItemById(value.Value);
				}
			}
			return kpiItem;
		}
	}

	protected internal bool IsDialogMode => SPRequestParameterUtility.GetValue<string>(Context.Request, "IsDlg") != null;

	protected override void OnLoad(EventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		DataBind();
		SaveReferrer();
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			((Control)(object)current).Visible = false;
			((Ribbon)(object)current).CommandUIVisible = false;
		}
		ScriptLink.Register(Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
		if (IsDialogMode)
		{
			CssRegistration.Register("/_layouts/styles/dlgframe.css");
		}
	}

	private void SaveReferrer()
	{
		if (!Page.IsPostBack)
		{
			string empty = string.Empty;
			string text = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(Page.Request, "Source"), false);
			empty = ((!string.IsNullOrEmpty(text) && SPUtility.RedirectValidate(text, Context)) ? text : ((!(Page.Request.UrlReferrer != null) || !SPUtility.RedirectValidate(Page.Request.UrlReferrer.AbsoluteUri, Context)) ? SPContext.Current.Web.Url : Page.Request.UrlReferrer.AbsoluteUri));
			ViewState["Referrer"] = empty;
		}
	}

	private void Redirect()
	{
		if (!SPUtility.Redirect(ViewState["Referrer"].ToString(), (SPRedirectFlags)0, Context))
		{
			ULS.SendTraceTag(930116149u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "why does redirect fail!, url: {0}", ViewState["Referrer"].ToString());
		}
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		if (IsDialogMode)
		{
			CloseDialog();
		}
		else
		{
			Redirect();
		}
	}

	private void CloseDialog()
	{
		base.Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
		base.Response.Flush();
		base.Response.End();
	}

	protected void ButtonOk_Click(object sender, EventArgs e)
	{
		if (Page.IsValid && ApplyChanges())
		{
			string text = ViewState["Referrer"].ToString();
			if (IsDialogMode)
			{
				base.Response.Write("<script type='text/javascript'>window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');</script>");
				base.Response.Flush();
				base.Response.End();
			}
			else
			{
				Redirect();
			}
		}
	}

	protected abstract bool ApplyChanges();
}
