using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ToolBarButton : Control, IPostBackEventHandler, IDesignTimeHtmlProvider
{
	private string[] m_rgstrQueryStringParams;

	private string[] m_rgstrRequiredQueryStringParams;

	private ArrayList m_aryParamsToCopy = new ArrayList();

	private string m_strRowId;

	public string Text
	{
		get
		{
			object obj = ViewState["Text"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}

	public LocStringId TextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TextLocId"] = value;
			Text = StringResourceManager.GetString(value);
		}
	}

	public int TextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLocId;
		}
		set
		{
			TextLocId = (LocStringId)value;
		}
	}

	public string ToolTip
	{
		get
		{
			object obj = ViewState["ToolTip"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ToolTip"] = value;
		}
	}

	public LocStringId ToolTipLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ToolTipLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ToolTipLocId"] = value;
			ToolTip = StringResourceManager.GetString(value);
		}
	}

	public int ToolTipLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ToolTipLocId;
		}
		set
		{
			ToolTipLocId = (LocStringId)value;
		}
	}

	public string Html
	{
		get
		{
			object obj = ViewState["Html"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Html"] = value;
		}
	}

	public LocStringId HtmlLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["HtmlLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["HtmlLocId"] = value;
			Html = StringResourceManager.GetString(value);
		}
	}

	public int HtmlLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)HtmlLocId;
		}
		set
		{
			HtmlLocId = (LocStringId)value;
		}
	}

	public string AccessKey
	{
		get
		{
			object obj = ViewState["AccessKey"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["AccessKey"] = value;
		}
	}

	public LocStringId AccessKeyLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["AccessKeyLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["AccessKeyLocId"] = value;
			AccessKey = StringResourceManager.GetString(value);
		}
	}

	public int AccessKeyLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)AccessKeyLocId;
		}
		set
		{
			AccessKeyLocId = (LocStringId)value;
		}
	}

	public ToolBarItemEditModeVisibility EditModeVisibility
	{
		get
		{
			object obj = ViewState["EditModeVisibility"];
			if (obj == null)
			{
				return ToolBarItemEditModeVisibility.Both;
			}
			return (ToolBarItemEditModeVisibility)obj;
		}
		set
		{
			ViewState["EditModeVisibility"] = value;
		}
	}

	public string NavigateUrl
	{
		get
		{
			object objValue = ViewState["NavigateUrl"];
			return LocControlsHelper.NavUrlGet(objValue);
		}
		set
		{
			ViewState["NavigateUrl"] = LocControlsHelper.GetValidUrl(value, AllowScriptInUrl);
		}
	}

	public string NavigateUrlFileName
	{
		get
		{
			object obj = ViewState["NavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["NavigateUrlFileName"] = value;
			NavigateUrlFileContext = NavigateUrlFileContext;
		}
	}

	public ResourceFileContext NavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["NavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["NavigateUrlFileContext"] = value;
			if (NavigateUrlFileName != null && NavigateUrlFileName.Length > 0)
			{
				NavigateUrl = ResourceFilePath.GetResourceFileUrl(value, NavigateUrlFileName);
			}
			else
			{
				NavigateUrl = string.Empty;
			}
		}
	}

	public string ImageUrl
	{
		get
		{
			object obj = ViewState["ImageUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ImageUrl"] = value;
		}
	}

	public string ImageUrlFileName
	{
		get
		{
			object obj = ViewState["ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrlFileName"] = value;
			ImageUrlFileContext = ImageUrlFileContext;
		}
	}

	public ResourceFileContext ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrlFileContext"] = value;
			if (ImageUrlFileName != null && ImageUrlFileName.Length > 0)
			{
				ImageUrl = ResourceFilePath.GetResourceFileUrl(value, ImageUrlFileName);
			}
			else
			{
				ImageUrl = string.Empty;
			}
		}
	}

	public ToolBarButtonImageAlignment ImageAlignment
	{
		get
		{
			object obj = ViewState["ImageAlignment"];
			if (obj == null)
			{
				return ToolBarButtonImageAlignment.Left;
			}
			return (ToolBarButtonImageAlignment)obj;
		}
		set
		{
			ViewState["ImageAlignment"] = value;
		}
	}

	public string ClientOnClickScript
	{
		get
		{
			object obj = ViewState["ClientOnClickScript"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ClientOnClickScript"] = value;
		}
	}

	public bool AllowScriptInUrl
	{
		get
		{
			object obj = ViewState["AllowScriptInUrl"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowScriptInUrl"] = value;
		}
	}

	public string RowId
	{
		get
		{
			return m_strRowId;
		}
		set
		{
			m_strRowId = value;
		}
	}

	public string CssClass { get; set; }

	public string QueryStringParamsToInclude
	{
		get
		{
			object obj = ViewState["QueryStringParamsToInclude"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["QueryStringParamsToInclude"] = value;
		}
	}

	public string RequiredQueryStringParamsToInclude
	{
		get
		{
			object obj = ViewState["RequiredQueryStringParamsToInclude"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["RequiredQueryStringParamsToInclude"] = value;
		}
	}

	public string CommandName
	{
		get
		{
			object obj = ViewState["CommandName"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["CommandName"] = value;
		}
	}

	public string CommandArgument
	{
		get
		{
			object obj = ViewState["CommandArgument"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["CommandArgument"] = value;
		}
	}

	public bool Enabled
	{
		get
		{
			object obj = ViewState["Enabled"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["Enabled"] = value;
		}
	}

	public event ToolBarButtonClickEventHandler ToolBarButtonClick;

	public event CommandEventHandler Command;

	protected override void OnPreRender(EventArgs e)
	{
		if (!Visible)
		{
			return;
		}
		if (RequiredQueryStringParamsToInclude != null && RequiredQueryStringParamsToInclude.Length > 0)
		{
			m_rgstrRequiredQueryStringParams = RequiredQueryStringParamsToInclude.Split(';');
			string[] rgstrRequiredQueryStringParams = m_rgstrRequiredQueryStringParams;
			foreach (string text in rgstrRequiredQueryStringParams)
			{
				string text2;
				if (text == "CatID")
				{
					PageInfo pageInfo = PageInfo.GetPageInfo();
					text2 = pageInfo.CategoryId.ToString();
				}
				else
				{
					text2 = SPRequestParameterUtility.GetValue<string>(Page.Request, text);
				}
				if (text2 == null)
				{
					Visible = false;
					return;
				}
			}
			m_aryParamsToCopy.AddRange(m_rgstrRequiredQueryStringParams);
		}
		if (QueryStringParamsToInclude != null && QueryStringParamsToInclude.Length > 0)
		{
			m_rgstrQueryStringParams = QueryStringParamsToInclude.Split(';');
			m_aryParamsToCopy.AddRange(m_rgstrQueryStringParams);
		}
		base.OnPreRender(e);
	}

	protected override void OnInit(EventArgs ea)
	{
		base.OnInit(ea);
		if (!((ToolBar)Parent).IsItemVisibleInCurrentEditMode(EditModeVisibility))
		{
			Visible = false;
		}
	}

	protected virtual void OnToolBarButtonClick(ToolBarButtonClickEventArgs bcea)
	{
		if (this.ToolBarButtonClick != null)
		{
			this.ToolBarButtonClick(this, bcea);
		}
		RaiseBubbleEvent(this, bcea);
	}

	protected virtual void OnCommand(CommandEventArgs cea)
	{
		if (this.Command != null)
		{
			this.Command(this, cea);
		}
		RaiseBubbleEvent(this, cea);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		OnToolBarButtonClick(new ToolBarButtonClickEventArgs(this));
		if (CommandName != null && CommandName.Length > 0 && CommandArgument != null && CommandArgument.Length > 0)
		{
			OnCommand(new CommandEventArgs(CommandName, CommandArgument));
		}
	}

	protected virtual string GetHrefString()
	{
		string empty = string.Empty;
		if (NavigateUrl != null && NavigateUrl.Length > 0)
		{
			empty = NavigateUrl;
			if (m_aryParamsToCopy.Count > 0)
			{
				string text = null;
				bool flag = empty.IndexOf("?") != -1;
				foreach (string item in m_aryParamsToCopy)
				{
					if (item == null || item.Length <= 0)
					{
						continue;
					}
					if (item == "CatID")
					{
						PageInfo pageInfo = PageInfo.GetPageInfo();
						text = pageInfo.CategoryId.ToString();
					}
					else
					{
						text = SPRequestParameterUtility.GetValue<string>(Page.Request, item);
					}
					if (text != null && text.Length > 0)
					{
						if (flag)
						{
							empty += "&";
						}
						else
						{
							empty += "?";
							flag = true;
						}
						empty = empty + item + "=" + text;
					}
				}
				empty = ((!flag) ? (empty + "?") : (empty + "&"));
				empty += SPHttpUtility.UrlKeyValueEncode("Source", PageInfo.GetPageInfo().RequestUrl);
			}
		}
		else
		{
			empty = Page.ClientScript.GetPostBackClientHyperlink(this, "");
			AllowScriptInUrl = true;
		}
		return empty;
	}

	protected virtual string GetOnClickString()
	{
		if (ClientOnClickScript.Length <= 0)
		{
			return null;
		}
		return ClientOnClickScript;
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ToolBar toolBar))
		{
			throw new InvalidOperationException("The parent control of a ToolBarButton control must be a ToolBar control.");
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (!DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			text = GetHrefString();
			text2 = GetOnClickString();
		}
		if (toolBar.Orientation == ToolBarOrientation.Vertical && ImageAlignment != ToolBarButtonImageAlignment.Left)
		{
			throw new InvalidOperationException("Right aligned toolbar button images are not supported on vertical toolbars");
		}
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			if (RowId == null)
			{
				output.Write("<tr>");
			}
			else
			{
				output.Write("<tr ");
				HttpEncodingUtility.HtmlAttributeEncode("id", RowId, output);
				output.Write(">");
			}
		}
		else
		{
			output.Write("<td><table cellspacing=1 cellpadding=0 border=0><tr>");
		}
		bool flag = Text != null && Text.Length > 0;
		bool flag2 = Html != null && Html.Length > 0;
		if (ImageAlignment == ToolBarButtonImageAlignment.Left)
		{
			RenderImage(output, toolBar, text, text2, !flag && !flag2);
		}
		if (flag || flag2)
		{
			output.Write("<td ");
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetTextCellClassName(toolBar.Orientation), output);
			if (toolBar.Orientation == ToolBarOrientation.Horizontal)
			{
				output.Write(" width=\"100%\" nowrap");
			}
			else
			{
				output.Write(" style=\"width:125px;");
				output.Write(SearchCommon.IsIE55Plus(HttpContext.Current.Request.Browser) ? "word-wrap:break-word" : "overflow:hidden");
				output.Write("\"");
			}
			output.Write(">");
			if (Enabled || SearchCommon.IsIE5Plus(HttpContext.Current.Request.Browser))
			{
				output.Write("<a");
			}
			else
			{
				output.Write("<span");
			}
			HttpEncodingUtility.HtmlAttributeEncode("id", UniqueID, output);
			string text3 = ToolBarHelper.GetTextLabelClassName(toolBar.Orientation);
			if (!string.IsNullOrEmpty(CssClass))
			{
				text3 = text3 + " " + CssClass;
			}
			HttpEncodingUtility.HtmlAttributeEncode("class", text3, output);
			if (Enabled)
			{
				if (text2 != null)
				{
					HttpEncodingUtility.HtmlAttributeEncode("onclick", text2, output);
				}
				output.Write(' ');
				output.Write("href");
				output.Write("=\"");
				if (AllowScriptInUrl)
				{
					HttpEncodingUtility.HtmlAttributeEncode(text, output);
				}
				else
				{
					SPHttpUtility.HtmlUrlAttributeEncode(text, (TextWriter)output);
				}
				output.Write('"');
			}
			if (AccessKey != null && AccessKey.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("accesskey", AccessKey, output);
			}
			if (ToolTip != null && ToolTip.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("title", ToolTip, output);
			}
			output.Write('>');
		}
		if (flag)
		{
			if (!Enabled && SearchCommon.IsIE5Plus(HttpContext.Current.Request.Browser))
			{
				output.Write("<span disabled=disabled>");
			}
			SPHttpUtility.HtmlEncode(Text, (TextWriter)output);
			if (!Enabled && SearchCommon.IsIE5Plus(HttpContext.Current.Request.Browser))
			{
				output.Write("</span>");
			}
		}
		else if (flag2)
		{
			output.Write(Html);
		}
		if (flag || flag2)
		{
			if (Enabled || SearchCommon.IsIE5Plus(HttpContext.Current.Request.Browser))
			{
				output.Write("</a>");
			}
			else
			{
				output.Write("</span>");
			}
			output.Write("</td>");
		}
		if (ImageAlignment == ToolBarButtonImageAlignment.Right)
		{
			RenderImage(output, toolBar, text, text2, !flag && !flag2);
		}
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			output.Write("</tr>");
		}
		else
		{
			output.Write("</tr></table></td>");
		}
	}

	protected void RenderImage(HtmlTextWriter output, ToolBar tbParent, string strHref, string strOnClick, bool fUseAccessKeyOnImage)
	{
		if (ImageUrl != null && ImageUrl.Length > 0)
		{
			output.Write("<td width=0 ");
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetImageCellClassName(tbParent.Orientation), output);
			output.Write(">");
			output.Write("<a ");
			HttpEncodingUtility.HtmlAttributeEncode("id", UniqueID + "_i", output);
			if (Enabled)
			{
				output.Write(' ');
				output.Write("href");
				output.Write("=\"");
				if (AllowScriptInUrl)
				{
					HttpEncodingUtility.HtmlAttributeEncode(strHref, output);
				}
				else
				{
					SPHttpUtility.HtmlUrlAttributeEncode(strHref, (TextWriter)output);
				}
				output.Write('"');
				if (strOnClick != null)
				{
					HttpEncodingUtility.HtmlAttributeEncode("onclick", strOnClick, output);
				}
			}
			if (fUseAccessKeyOnImage && AccessKey != null && AccessKey.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("accesskey", AccessKey, output);
			}
			if (ToolTip != null && ToolTip.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("title", ToolTip, output);
			}
			else if (Text != null && Text.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("title", Text, output);
			}
			output.Write("><img ");
			if (Text != null && Text.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("alt", Text, output);
			}
			else
			{
				HttpEncodingUtility.HtmlAttributeEncode("alt", "", output);
			}
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl, output);
			output.Write(" border=0 hspace=2 /></a></td>");
		}
		else if (tbParent.Orientation == ToolBarOrientation.Vertical)
		{
			output.Write("<td width=0 ");
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetImageCellClassName(tbParent.Orientation), output);
			output.Write("><img alt=\"\" ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedImageUrl("trans.gif"), output);
			output.Write(" /></td>");
		}
	}
}
