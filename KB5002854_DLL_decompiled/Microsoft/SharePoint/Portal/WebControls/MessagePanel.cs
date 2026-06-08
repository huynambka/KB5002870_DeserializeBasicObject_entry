using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class MessagePanel : WebControl
{
	private struct Message
	{
		public string ShortHtml;

		public string LongHtml;

		public Message(string shortHtml, string longHtml)
		{
			ShortHtml = shortHtml;
			LongHtml = longHtml;
		}
	}

	private List<Message> errorMessages = new List<Message>();

	private List<Message> warningMessages = new List<Message>();

	private List<Message> informativeMessages = new List<Message>();

	private bool suppressNonErrorMessagesInViewMode = true;

	private uint nextMessageId;

	public bool SuppressNonErrorMessagesInViewMode
	{
		get
		{
			return suppressNonErrorMessagesInViewMode;
		}
		set
		{
			suppressNonErrorMessagesInViewMode = value;
		}
	}

	private WebPartManager WebPartManager => WebPartManager.GetCurrentWebPartManager(Page);

	public void AddMessage(MessageKind kind, bool htmlEncode, string shortMsg, string longMsg)
	{
		if (htmlEncode)
		{
			shortMsg = SPHttpUtility.HtmlEncode(shortMsg);
			if (longMsg != null)
			{
				longMsg = SPHttpUtility.HtmlEncode(longMsg);
			}
		}
		(kind switch
		{
			MessageKind.Warning => warningMessages, 
			MessageKind.Informative => informativeMessages, 
			_ => errorMessages, 
		}).Add(new Message(shortMsg, longMsg));
	}

	public void AddMessage(MessageKind kind, bool htmlEncode, string text)
	{
		AddMessage(kind, htmlEncode, text, null);
	}

	public void AddMessage(MessageKind kind, string text)
	{
		AddMessage(kind, htmlEncode: true, text, null);
	}

	internal void AddMessage(MessageKind kind, LocStringId stringId)
	{
		AddMessage(kind, htmlEncode: true, WCUtil.Text(htmlEncode: false, stringId), null);
	}

	internal void AddMessage(MessageKind kind, bool htmlEncode, LocStringId stringId)
	{
		AddMessage(kind, htmlEncode, WCUtil.Text(htmlEncode: false, stringId), null);
	}

	internal void AddMessage(MessageKind kind, LocStringId shortId, LocStringId longId)
	{
		AddMessage(kind, htmlEncode: true, shortId, longId);
	}

	internal void AddMessage(MessageKind kind, bool htmlEncode, LocStringId shortId, LocStringId longId)
	{
		AddMessage(kind, htmlEncode, WCUtil.Text(htmlEncode: false, shortId), WCUtil.Text(htmlEncode: false, longId));
	}

	protected override void OnInit(EventArgs e)
	{
		EnableViewState = false;
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssRegistration.Register("Themable/portal.css");
		string text = "\r\nfunction MessagePanel_ToggleHelpText(baseId, index)\r\n{\r\n    var span = document.getElementById(baseId+'_longSpan'+index);\r\n    var img  = document.getElementById(baseId+'_expandImg'+index);\r\n    \r\n    if(span.style.display == '')\r\n    {\r\n        span.style.display = 'none';\r\n        img.src = '/_layouts/images/plus.gif';\r\n        img.alt = '" + WCUtil.EcmaText(LocStringId.MessagePanel_Expand) + "';\r\n    }\r\n    else\r\n    {\r\n        span.style.display = '';\r\n        img.src = '/_layouts/images/minus.gif';\r\n        img.alt = '" + WCUtil.EcmaText(LocStringId.MessagePanel_Collapse) + "';\r\n    }\r\n}";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(MessagePanel), "MessagePanelScripts", text);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (errorMessages.Count > 0 || warningMessages.Count > 0 || informativeMessages.Count > 0)
		{
			base.Render(writer);
		}
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		RenderMessages(writer, MessageKind.Error, errorMessages);
		if (!suppressNonErrorMessagesInViewMode || WebPartManager == null || WebPartManager.DisplayMode.AllowPageDesign)
		{
			RenderMessages(writer, MessageKind.Warning, warningMessages);
			RenderMessages(writer, MessageKind.Informative, informativeMessages);
		}
	}

	private void RenderMessages(HtmlTextWriter output, MessageKind kind, IEnumerable<Message> messages)
	{
		foreach (Message message in messages)
		{
			RenderMessage(output, kind, message);
		}
	}

	private void RenderMessage(HtmlTextWriter output, MessageKind kind, Message message)
	{
		output.AddStyleAttribute(HtmlTextWriterStyle.Padding, "0px");
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPBody");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "4px");
		output.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "4px");
		output.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		string value = ((kind == MessageKind.Informative) ? GetLayoutsImageUrl("FilterInfo.gif", localized: true) : GetLayoutsImageUrl("FilterWarning.gif", localized: false));
		string value2 = WCUtil.Text(kind switch
		{
			MessageKind.Warning => LocStringId.MessagePanel_Warning, 
			MessageKind.Error => LocStringId.MessagePanel_Error, 
			_ => LocStringId.MessagePanel_Informative, 
		});
		output.AddAttribute(HtmlTextWriterAttribute.Src, value);
		output.AddAttribute(HtmlTextWriterAttribute.Alt, value2);
		output.RenderBeginTag(HtmlTextWriterTag.Img);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "4px");
		output.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "4px");
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		if (kind == MessageKind.Error)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-error");
		}
		if (string.IsNullOrEmpty(message.LongHtml))
		{
			if (kind == MessageKind.Error)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.Write(message.ShortHtml);
				output.RenderEndTag();
			}
			else
			{
				output.Write(message.ShortHtml);
			}
		}
		else
		{
			string text = checked(nextMessageId++).ToString(CultureInfo.InvariantCulture);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute("onClick", "MessagePanel_ToggleHelpText('" + ClientID + "', '" + text + "')", fEndode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:;", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_expandImg" + text);
			output.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/plus.gif");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, WCUtil.Text(LocStringId.MessagePanel_Expand));
			output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.Write(' ');
			output.Write(message.ShortHtml);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_longSpan" + text);
			output.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(' ');
			output.Write(message.LongHtml);
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private static string GetLayoutsImageUrl(string imageName, bool localized)
	{
		string text = SPContext.Current.Web.Url + "/_layouts/";
		string text2 = (localized ? (SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture) + "/") : string.Empty);
		string text3 = "images/" + imageName;
		return text + text2 + text3;
	}
}
