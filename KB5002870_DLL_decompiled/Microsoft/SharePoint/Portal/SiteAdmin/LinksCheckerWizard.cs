using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LinksCheckerWizard : SiteAdminPage
{
	protected DropDownList dropDownViews;

	protected Button BtnSave;

	protected Button BtnCancel;

	protected override void OnLoad(EventArgs e)
	{
		SPSite contextSite = SPControl.GetContextSite(Context);
		if (!contextSite.RootWeb.CurrentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		string text = "\r\n\t\t        AttachEvent('submit', Sharepoint_CheckForExistingPost, document.forms[0]);\r\n\t\t        var PostInProgress = false;\r\n\t\t        function Sharepoint_CheckForExistingPost()\r\n\t\t        {\t\t\t\r\n                    if (PostInProgress) \r\n\t\t\t        {\r\n\t\t\t\t        event.returnValue = false;\r\n\t\t\t\t        window.status = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5505)) + "';\r\n\t\t\t        }\r\n\t\t\t        else \r\n\t\t\t        {\r\n\t\t\t\t        PostInProgress = true;\r\n\t\t\t        }\r\n\t\t        }\r\n\t\t        ";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "PageBaseCheckPostCheck", text);
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			PopulateViewDropDown();
			string urlReferer = PageInfo.GetPageInfo().UrlReferer;
			if (urlReferer != null && urlReferer.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlReferer))
			{
				ViewState["Referrer"] = urlReferer;
			}
			else
			{
				ViewState["Referrer"] = "/";
			}
			Page.SetFocus(BtnSave);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		BtnCancel.UseSubmitBehavior = false;
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		if (Page.IsValid)
		{
			string text = SPControl.GetContextWeb(HttpContext.Current).Url + "/" + dropDownViews.SelectedValue;
			SPUtility.Redirect("LinksChecker.aspx", (SPRedirectFlags)5, HttpContext.Current, "v=" + SPHttpUtility.UrlKeyValueEncode(text));
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		RedirectToReferrer();
	}

	private void RedirectToReferrer()
	{
		if (ViewState["Referrer"] != null)
		{
			SPUtility.Redirect(ViewState["Referrer"].ToString(), (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	private void PopulateViewDropDown()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb != null)
		{
			SPList siteDirectoryList = SiteDirectoryUtil.GetSiteDirectoryList(contextWeb);
			if (siteDirectoryList == null)
			{
				throw new LinksCheckerException(StringResourceManager.GetString((LocStringId)7155));
			}
			SPViewCollection views = siteDirectoryList.Views;
			string text = null;
			StringCollection stringCollection = new StringCollection();
			StringCollection stringCollection2 = new StringCollection();
			foreach (SPView item in (SPBaseCollection)views)
			{
				SPView val = item;
				if (!val.Hidden && !string.IsNullOrEmpty(val.Title) && !string.IsNullOrEmpty(val.Url))
				{
					stringCollection.Add(val.Title);
					stringCollection2.Add(val.Url);
					if (val.DefaultView)
					{
						text = val.Url;
					}
				}
			}
			string[] array = new string[stringCollection.Count];
			string[] array2 = new string[stringCollection2.Count];
			stringCollection.CopyTo(array, 0);
			stringCollection2.CopyTo(array2, 0);
			Array.Sort(array, array2);
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				if (!string.IsNullOrEmpty(array[i]) && !string.IsNullOrEmpty(array2[i]))
				{
					dropDownViews.Items.Add(new ListItem(array[i], array2[i]));
				}
			}
			if (text != null)
			{
				dropDownViews.SelectedValue = text;
			}
			return;
		}
		throw new LinksCheckerException(StringResourceManager.GetString((LocStringId)7156));
	}
}
