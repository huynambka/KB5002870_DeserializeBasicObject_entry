using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class OperationSuccessPage : UnsecuredLayoutsPageBase
{
	private string nextUrl;

	protected FormattedString LabelSuccessMessage;

	protected HyperLink LinkContainedInMessage;

	protected HtmlInputButton BtnSuccessOK;

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		nextUrl = contextWeb.Url;
		string text = null;
		string text2 = null;
		string text3;
		if (((Control)(object)this).Context.Items.Contains("SuccessText") || SPRequestParameterUtility.HasParameter(((Page)this).Request, "SuccessText"))
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SuccessPrm", (SPRequestParameterSource)2);
			text3 = GetStringFromContextOrQueryString("SuccessText", isID: true, value);
			if (((Control)(object)this).Context.Items.Contains("NextUrl") || SPRequestParameterUtility.HasParameter(((Page)this).Request, "NextUrl"))
			{
				nextUrl = contextWeb.Url + GetStringFromContextOrQueryString("NextUrl", isID: false, null);
			}
			text = GetStringFromContextOrQueryString("LinkText", isID: false, null);
			text2 = GetStringFromContextOrQueryString("LinkUrl", isID: false, null);
		}
		else
		{
			string text4 = "OperationSuccess";
			string text5 = null;
			if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "Msg"))
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Msg", (SPRequestParameterSource)2);
				text4 = "SuccessMsg" + value2;
				text5 = "SuccessMsgLinkText" + value2;
			}
			text3 = SPResource.GetString(text4, new object[0]);
			if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "NextUrl"))
			{
				string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "NextUrl", (SPRequestParameterSource)2);
				if (!string.IsNullOrEmpty(value3))
				{
					if (value3.StartsWith("/"))
					{
						nextUrl = contextWeb.Url + value3;
					}
					else if (SPUtility.RedirectValidate(value3, contextWeb))
					{
						nextUrl = value3;
					}
				}
			}
			if (!string.IsNullOrEmpty(text5) && SPRequestParameterUtility.HasParameter(((Page)this).Request, "LinkUrl"))
			{
				text = SPResource.GetString(text5, new object[0]);
				text2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "LinkUrl", (SPRequestParameterSource)2);
				if (SPUrlUtility.IsUrlRelative(text2))
				{
					text2 = contextWeb.Url + '/' + text2.TrimStart('/');
				}
			}
		}
		UpdateForV4UI(string.IsNullOrEmpty(GetStringFromContextOrQueryString("icon", isID: false, null)));
		if (SPContext.Current.IsPopUI)
		{
			BtnSuccessOK.Attributes.Add("onclick", "javascript:commonModalDialogClose(1, null); return false;");
		}
		else
		{
			BtnSuccessOK.Attributes.Add("onclick", SPHttpUtility.NoEncode("window.location='" + SPHttpUtility.EcmaScriptStringLiteralEncode(nextUrl) + "' "));
		}
		LabelSuccessMessage.FormatText = SPHttpUtility.NoEncode(text3);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return;
		}
		bool flag = contextWeb.UIVersion >= 15 && SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "LinkUrlType", "Document", StringComparison.OrdinalIgnoreCase);
		if (!SPUtility.RedirectValidate(text2, ((Control)(object)this).Context))
		{
			text2 = contextWeb.Url;
			LinkContainedInMessage.Enabled = false;
			flag = false;
		}
		string onClickItem = string.Empty;
		string onMouseDownItem = string.Empty;
		if (flag)
		{
			flag = DocumentLinkUtility.GetDocumentLinkAttributes(contextWeb, text2, "ele", out onClickItem, out onMouseDownItem);
		}
		LinkContainedInMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text);
		LinkContainedInMessage.NavigateUrl = SPHttpUtility.UrlPathEncode(text2, true);
		if (flag)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, ((object)this).GetType(), "SuccessLinkHandlers"))
			{
				SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "SuccessLinkHandlers", getJavascriptBlock(onClickItem, onMouseDownItem));
			}
			LinkContainedInMessage.Attributes.Add("onfocus", "OnLink(this);");
			LinkContainedInMessage.Attributes.Add("onmousedown", "OnMouseDown(this);");
			LinkContainedInMessage.Attributes.Add("onclick", "return OnClick(this);");
		}
	}

	private static string getJavascriptBlock(string strOnClickItem, string strOnMouseDownItem)
	{
		return "\r\n                function OnClick(ele)\r\n                {\r\n                " + strOnClickItem + "\r\n                }\r\n                function OnMouseDown(ele)\r\n                {\r\n                " + strOnMouseDownItem + "\r\n                }\r\n                ";
	}

	private string GetStringFromContextOrQueryString(string key, bool isID, string idParam)
	{
		string text = null;
		if (((Control)(object)this).Context.Items[key] is string result)
		{
			return result;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, key);
		if (isID)
		{
			if (string.IsNullOrEmpty(idParam))
			{
				return SPResource.GetString(value, new object[0]);
			}
			return SPResource.GetString(value, new object[1] { idParam });
		}
		return value;
	}

	private void UpdateForV4UI(bool hideImage)
	{
		if (((Page)this).Master != null)
		{
			Control control = ((Page)this).Master.FindControl("PlaceHolderGoBackLink");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = ((Page)this).Master.FindControl("PlaceHolderSimpleCloseX");
			if (control2 != null)
			{
				control2.Visible = false;
			}
			Control control3 = ((Page)this).Master.FindControl("PlaceHolderHelpButton");
			if (control3 != null)
			{
				control3.Visible = false;
			}
			Control control4 = ((Page)this).Master.FindControl("PlaceHolderSimpleIcon");
			if (control4 != null)
			{
				FixUpPageImage(control4, hideImage);
			}
		}
	}

	private static void FixUpPageImage(Control pageImageParent, bool hideImage)
	{
		if (pageImageParent == null)
		{
			return;
		}
		Control control = pageImageParent.FindControl("PlaceHolderIcon");
		if (control != null)
		{
			if (hideImage)
			{
				control.Visible = false;
			}
			else if (control.Controls.Count >= 1 && control.Controls[0] is HtmlImage)
			{
				HtmlImage htmlImage = (HtmlImage)control.Controls[0];
				htmlImage.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/save32x32.png";
			}
		}
	}
}
