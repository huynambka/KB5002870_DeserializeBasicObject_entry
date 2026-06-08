using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ThoughtItemListTemplate : ITemplate
{
	private const int C_DISPLAY_LENGTH = 25;

	private ListItemType templateType;

	private EventHandler _delEventHdler;

	private EventHandler _privEventHdler;

	private bool _isFilteredByTag;

	internal bool IsFilteredByTag
	{
		get
		{
			return _isFilteredByTag;
		}
		set
		{
			_isFilteredByTag = value;
		}
	}

	internal event EventHandler DeleteEventHandler
	{
		add
		{
			_delEventHdler = (EventHandler)Delegate.Combine(_delEventHdler, value);
		}
		remove
		{
			_delEventHdler = (EventHandler)Delegate.Remove(_delEventHdler, value);
		}
	}

	internal event EventHandler VisbleScopeChangeEventHandler
	{
		add
		{
			_privEventHdler = (EventHandler)Delegate.Combine(_privEventHdler, value);
		}
		remove
		{
			_privEventHdler = (EventHandler)Delegate.Remove(_privEventHdler, value);
		}
	}

	public ThoughtItemListTemplate(ListItemType type)
	{
		templateType = type;
	}

	public void InstantiateIn(Control repItem)
	{
		PlaceHolder placeHolder = new PlaceHolder();
		switch (templateType)
		{
		case ListItemType.Header:
			placeHolder.Controls.Add(new LiteralControl("<div>"));
			break;
		case ListItemType.Item:
		{
			placeHolder.Controls.Add(new LiteralControl("<div class=\"itembox\">"));
			LiteralControl literalControl = new LiteralControl();
			literalControl.ID = "icon";
			placeHolder.Controls.Add(literalControl);
			placeHolder.Controls.Add(new LiteralControl("&nbsp;"));
			LiteralControl literalControl2 = new LiteralControl();
			literalControl2.ID = "itemHeader";
			placeHolder.Controls.Add(literalControl2);
			placeHolder.Controls.Add(new LiteralControl("<br/>"));
			placeHolder.Controls.Add(new LiteralControl("<div class=\"commentbox\">"));
			Label label = new Label();
			label.ID = "note";
			placeHolder.Controls.Add(label);
			placeHolder.Controls.Add(new LiteralControl("</div>"));
			HyperLink hyperLink = new HyperLink();
			hyperLink.CssClass = "viewactivities";
			hyperLink.ID = "lnkFTN";
			hyperLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7777));
			hyperLink.ToolTip = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7803));
			placeHolder.Controls.Add(hyperLink);
			if (_privEventHdler != null)
			{
				CheckBox checkBox = new CheckBox();
				checkBox.CssClass = "private";
				checkBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7787));
				checkBox.ToolTip = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7802));
				checkBox.AutoPostBack = true;
				checkBox.CheckedChanged += _privEventHdler;
				checkBox.ID = "chkPrivate";
				placeHolder.Controls.Add(checkBox);
			}
			if (_delEventHdler != null)
			{
				LinkButton linkButton = new LinkButton();
				linkButton.CssClass = "delete";
				linkButton.ID = "lnkDel";
				linkButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7788));
				linkButton.Click += _delEventHdler;
				linkButton.OnClientClick = "return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5837)) + "');";
				placeHolder.Controls.Add(linkButton);
			}
			placeHolder.Controls.Add(new LiteralControl("</div>"));
			placeHolder.DataBinding += Item_DataBinding;
			break;
		}
		case ListItemType.Footer:
			placeHolder.Controls.Add(new LiteralControl("</div>"));
			break;
		}
		repItem.Controls.Add(placeHolder);
	}

	private void Item_DataBinding(object sender, EventArgs e)
	{
		PlaceHolder placeHolder = (PlaceHolder)sender;
		RepeaterItem repeaterItem = (RepeaterItem)placeHolder.NamingContainer;
		SocialItemKind socialItemKind = (SocialItemKind)DataBinder.Eval(repeaterItem.DataItem, "Kind");
		string text = (string)DataBinder.Eval(repeaterItem.DataItem, "Title");
		string text2 = (string)DataBinder.Eval(repeaterItem.DataItem, "URL");
		DateTime dateTime = (DateTime)DataBinder.Eval(repeaterItem.DataItem, "LastModified");
		string text3 = (string)DataBinder.Eval(repeaterItem.DataItem, "Note");
		string text4 = (string)DataBinder.Eval(repeaterItem.DataItem, "Tag");
		string text5 = (string)DataBinder.Eval(repeaterItem.DataItem, "TagID");
		LiteralControl literalControl = (LiteralControl)placeHolder.FindControl("itemHeader");
		LiteralControl literalControl2 = (LiteralControl)placeHolder.FindControl("icon");
		string text6 = "";
		string text7 = "";
		switch (socialItemKind)
		{
		case SocialItemKind.Tag:
		{
			if (SocialUIHelper.GetImageFromTermLabel(text4) != null)
			{
				string text10 = HttpEncodingUtility.HtmlAttributeEncode(SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)7800)));
				text7 = "<img alt='{0}' title='{0}' src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode("/_layouts/images/" + SocialUIHelper.GetImageFromTermLabel(text4))) + "\" align=\"middle\" width=\"16px\" height=\"16px\"/>";
				text7 = string.Format(CultureInfo.InvariantCulture, text7, new object[1] { text10 });
			}
			text6 = StringResourceManager.GetString((LocStringId)7785);
			string text11 = SocialDataGlobal.GetTagProfileUrl(SPServiceContext.Current).AbsoluteUri + "?" + SPHttpUtility.UrlKeyValueEncode("TermID", text5);
			string text12 = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.NoEncode("<a href=\"{0}\" title=\"{1}\">{2}</a>"), new object[3]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(text2),
				SPHttpUtility.HtmlEncode(text),
				SPHttpUtility.HtmlEncode(CutStr(text))
			});
			string text13 = "<a href=\"{0}\" title=\"{1}\">{2}</a>";
			string text14 = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.NoEncode(text13), new object[3]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(text11),
				SPHttpUtility.HtmlEncode(text4),
				SPHttpUtility.HtmlEncode(CutStr(text4))
			});
			text6 = string.Format(CultureInfo.CurrentCulture, text6, new object[3]
			{
				text12,
				text14,
				SPHttpUtility.HtmlEncode(SPUtility.FormatDate(SPContext.Current.Web, dateTime, (SPDateFormat)1))
			});
			break;
		}
		case SocialItemKind.Note:
		{
			string text8 = HttpEncodingUtility.HtmlAttributeEncode(SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)7801)));
			text7 = string.Format(CultureInfo.InvariantCulture, "<img alt='{0}' title='{0}' src=\"/_layouts/images/noteboard_16x16.png\"  align=\"middle\" width=\"16\" height=\"16\"/>", new object[1] { text8 });
			text6 = StringResourceManager.GetString((LocStringId)7786);
			string text9 = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.NoEncode("<a href=\"{0}\" title=\"{1}\">{2}</a>"), new object[3]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(text2),
				SPHttpUtility.HtmlEncode(text),
				SPHttpUtility.HtmlEncode(CutStr(text))
			});
			text6 = string.Format(CultureInfo.CurrentCulture, text6, new object[2]
			{
				text9,
				SPHttpUtility.HtmlEncode(SPUtility.FormatDate(SPContext.Current.Web, dateTime, (SPDateFormat)1))
			});
			if (!string.IsNullOrEmpty(text3))
			{
				Label label = (Label)placeHolder.FindControl("note");
				label.Text = SPHttpUtility.NoEncode(text3) + "<br/>";
			}
			break;
		}
		}
		literalControl.Text = SPHttpUtility.NoEncode(text6);
		literalControl2.Text = SPHttpUtility.NoEncode(text7);
		CheckBox checkBox = (CheckBox)placeHolder.FindControl("chkPrivate");
		if (checkBox != null)
		{
			if (socialItemKind != SocialItemKind.Note)
			{
				bool flag = (bool)DataBinder.Eval(repeaterItem.DataItem, "IsPrivate");
				checkBox.Visible = true;
				if (flag)
				{
					checkBox.Checked = true;
				}
				else
				{
					checkBox.Checked = false;
				}
			}
			else
			{
				checkBox.Visible = false;
			}
		}
		HyperLink hyperLink = (HyperLink)placeHolder.FindControl("lnkFTN");
		string text15 = ((socialItemKind == SocialItemKind.Tag) ? "0" : "1");
		string text16 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
		string text17 = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
		string function = "function(){OpenTRC('" + text16 + "', '" + text17 + "', " + text15 + ");}";
		string scriptFile = "SocialData.js";
		string type = "OpenTRC";
		string text18 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(function, scriptFile, type);
		hyperLink.NavigateUrl = "javascript:" + text18;
	}

	private static string CutStr(string str)
	{
		if (str.Length < 25)
		{
			return str;
		}
		return str.Substring(0, 25) + "...";
	}
}
