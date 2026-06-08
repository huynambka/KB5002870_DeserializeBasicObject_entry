using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AsSeenBy : DropDownListLoc
{
	private UserProfile objProfile;

	protected override void OnInit(EventArgs e)
	{
		base.SelectedIndexChanged += ddlSelectedIndexChanged;
		Items.Clear();
		ListItem item = new ListItem(StringResourceManager.GetString((LocStringId)4463), 4463.ToString(NumberFormatInfo.CurrentInfo));
		Items.Add(item);
		item = new ListItem(StringResourceManager.GetString((LocStringId)4467), 4467.ToString(NumberFormatInfo.CurrentInfo));
		Items.Add(item);
		item = new ListItem(StringResourceManager.GetString((LocStringId)4465), 4465.ToString(NumberFormatInfo.CurrentInfo));
		Items.Add(item);
		item = new ListItem(StringResourceManager.GetString((LocStringId)4466), 4466.ToString(NumberFormatInfo.CurrentInfo));
		Items.Add(item);
		item = new ListItem(StringResourceManager.GetString((LocStringId)4464), 4464.ToString(NumberFormatInfo.CurrentInfo));
		Items.Add(item);
		if ((!Page.IsPostBack || Page.IsCrossPagePostBack) && !base.DesignMode)
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "privacy");
			SelectedValue = ((!string.IsNullOrEmpty(value)) ? value : 4464.ToString(NumberFormatInfo.CurrentInfo));
		}
		base.ToolTipLocId = (LocStringId)8078;
	}

	private static Privacy RetrievePrivacyFromQueryString(Page page, Privacy defaultPrivacy)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected I4, but got Unknown
		LocStringId? val = SPRequestParameterUtility.TryGetValue<LocStringId?>(page.Request, "privacy");
		if (val.HasValue)
		{
			switch (val)
			{
			case (LocStringId)0L:
				return Privacy.Private;
			case (LocStringId)4L:
				return Privacy.Manager;
			case (LocStringId)2L:
				return Privacy.Organization;
			case (LocStringId)3L:
				return Privacy.Contacts;
			case (LocStringId)1L:
				return Privacy.Public;
			}
		}
		return defaultPrivacy;
	}

	private void ddlSelectedIndexChanged(object sender, EventArgs e)
	{
		string rawUrl = HttpContext.Current.Request.RawUrl;
		string strUrl = rawUrl.Split(new char[1] { '?' }, StringSplitOptions.RemoveEmptyEntries)[0];
		string[] allKeys = Page.Request.QueryString.AllKeys;
		foreach (string text in allKeys)
		{
			if (text != "privacy")
			{
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, text, SPRequestParameterUtility.GetValue<string>(Page.Request, text));
			}
		}
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "privacy", SelectedValue);
		SPUtility.Redirect(strUrl, (SPRedirectFlags)64, HttpContext.Current);
	}

	public static Privacy GetEffectivePrivacy(Page page)
	{
		if (page == null)
		{
			return Privacy.Private;
		}
		AsSeenBy asSeenBy = null;
		if (page.Master != null && page.Master.FindControl("PlaceholderMain") is ContentPlaceHolder contentPlaceHolder)
		{
			asSeenBy = contentPlaceHolder.FindControl("ddlAsSeenBy") as AsSeenBy;
		}
		if (asSeenBy != null && !asSeenBy.IsHidden())
		{
			return RetrievePrivacyFromQueryString(page, Privacy.Public);
		}
		return Privacy.Private;
	}

	private bool IsHidden()
	{
		objProfile = ProfilePropertyLoader.GetPageProfile(Page);
		if (objProfile != null)
		{
			return !objProfile.IsSelf;
		}
		return true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (IsHidden())
		{
			Visible = false;
		}
		else
		{
			base.OnPreRender(e);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.WriteLine("<div class=\"ms-profileasseenby\">");
		writer.AddAttribute(HtmlTextWriterAttribute.For, ClientID);
		writer.RenderBeginTag(HtmlTextWriterTag.Label);
		writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)4469) + " ");
		writer.RenderEndTag();
		base.Render(writer);
		writer.WriteLine("</div>");
	}
}
