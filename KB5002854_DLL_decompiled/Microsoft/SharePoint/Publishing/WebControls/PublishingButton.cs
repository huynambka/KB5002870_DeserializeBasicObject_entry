using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingButton : WebControl
{
	internal const string AnchorSuffix = "_anchor";

	internal const string HoverStyles = "\r\n\r\nfunction getParentButtonElement(element) {\r\nif (element.parent) {\r\nreturn element.parentElement.parentElement.parentElement.parentElement;\r\n} else {\r\nreturn element.parentNode.parentNode.parentNode.parentNode;\r\n}\r\n}\r\n\r\nfunction updateQAButtonUIStyles(button, doHover) \r\n{\r\n\r\ntry \r\n{\r\n    var hclass = 'ms-consoleqaborderh';\r\n    var vclass = 'ms-consoleqaborderv';\r\n    var cclass = 'ms-consoleqacorner';\r\n\r\n    if (doHover) {\r\n        hclass += 'hover';\r\n        vclass += 'hover';\r\n        cclass += 'hover';\r\n    }\r\n\r\n    if (button.firstChild && button.firstChild.firstChild) {\r\n        button.firstChild.childNodes[0].childNodes[2].className = hclass;\r\n        button.firstChild.childNodes[1].childNodes[1].className = cclass;\r\n        button.firstChild.childNodes[1].childNodes[3].className = cclass;\r\n        button.firstChild.childNodes[2].childNodes[0].className = vclass;\r\n        button.firstChild.childNodes[2].childNodes[4].className = vclass;\r\n        button.firstChild.childNodes[3].childNodes[1].className = cclass;\r\n        button.firstChild.childNodes[3].childNodes[3].className = cclass;\r\n        button.firstChild.childNodes[4].childNodes[2].className = hclass;\r\n    } else {\r\n        var buttonName = button.id;\r\n        var buttonAll = button.getElementsByTagName('*');\r\n        buttonAll[buttonName + '_t'].className = hclass;\r\n        buttonAll[buttonName + '_tl'].className = cclass;\r\n        buttonAll[buttonName + '_tr'].className = cclass;\r\n        buttonAll[buttonName + '_l'].className = vclass;\r\n        buttonAll[buttonName + '_r'].className = vclass;\r\n        buttonAll[buttonName + '_bl'].className = cclass;\r\n        buttonAll[buttonName + '_br'].className = cclass;\r\n        buttonAll[buttonName + '_b'].className = hclass;\r\n    }\r\n}\r\ncatch (e)\r\n{\r\n}\r\n}\r\n\r\nfunction updateQAButtonCursor(buttonName, doHover)\r\n{\r\nDeferCall('updateQAButtonCursorDeferCall', buttonName, doHover);\r\n}\r\n\r\nfunction updateQAButtonCursorDeferCall(buttonName, doHover)\r\n{\r\ntry \r\n{\r\n    var button = document.getElementById(buttonName);\r\n    buttonAll = button.getElementsByTagName('*');\r\n    for (var i=0; i<buttonAll.length; i++) {\r\n        if (doHover) { buttonAll[i].style.cursor = 'pointer'; } else { buttonAll[i].style.cursor = 'default'; }\r\n    }\r\n}\r\ncatch(e)\r\n{\r\n}\r\n}\r\n\r\nfunction showQAButtonHover(element, doHover) {\r\ntry {\r\n    var button = DeferCall('getParentButtonElement',element);\r\n    DeferCall('updateQAButtonUIStyles',button, doHover);\r\n    window.setTimeout('updateQAButtonCursor(\"' + button.id + '\",' + doHover + ')', 10);\r\n}\r\ncatch (e){\r\n}\r\n}\r\n";

	private string displayText = "";

	private string imageUrl = "";

	private string clientOnClickScript = "";

	private string navigateUrl = "";

	private bool allowMultipleClicks;

	public string DisplayText
	{
		get
		{
			return displayText;
		}
		set
		{
			displayText = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			imageUrl = value;
		}
	}

	public string ClientOnClickScript
	{
		get
		{
			return clientOnClickScript;
		}
		set
		{
			clientOnClickScript = value;
		}
	}

	public string NavigateUrl
	{
		get
		{
			return navigateUrl;
		}
		set
		{
			navigateUrl = value;
		}
	}

	public bool AllowMultipleClicks
	{
		get
		{
			return allowMultipleClicks;
		}
		set
		{
			allowMultipleClicks = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PublishingButton), "hoverStyles", "\r\n\r\nfunction getParentButtonElement(element) {\r\nif (element.parent) {\r\nreturn element.parentElement.parentElement.parentElement.parentElement;\r\n} else {\r\nreturn element.parentNode.parentNode.parentNode.parentNode;\r\n}\r\n}\r\n\r\nfunction updateQAButtonUIStyles(button, doHover) \r\n{\r\n\r\ntry \r\n{\r\n    var hclass = 'ms-consoleqaborderh';\r\n    var vclass = 'ms-consoleqaborderv';\r\n    var cclass = 'ms-consoleqacorner';\r\n\r\n    if (doHover) {\r\n        hclass += 'hover';\r\n        vclass += 'hover';\r\n        cclass += 'hover';\r\n    }\r\n\r\n    if (button.firstChild && button.firstChild.firstChild) {\r\n        button.firstChild.childNodes[0].childNodes[2].className = hclass;\r\n        button.firstChild.childNodes[1].childNodes[1].className = cclass;\r\n        button.firstChild.childNodes[1].childNodes[3].className = cclass;\r\n        button.firstChild.childNodes[2].childNodes[0].className = vclass;\r\n        button.firstChild.childNodes[2].childNodes[4].className = vclass;\r\n        button.firstChild.childNodes[3].childNodes[1].className = cclass;\r\n        button.firstChild.childNodes[3].childNodes[3].className = cclass;\r\n        button.firstChild.childNodes[4].childNodes[2].className = hclass;\r\n    } else {\r\n        var buttonName = button.id;\r\n        var buttonAll = button.getElementsByTagName('*');\r\n        buttonAll[buttonName + '_t'].className = hclass;\r\n        buttonAll[buttonName + '_tl'].className = cclass;\r\n        buttonAll[buttonName + '_tr'].className = cclass;\r\n        buttonAll[buttonName + '_l'].className = vclass;\r\n        buttonAll[buttonName + '_r'].className = vclass;\r\n        buttonAll[buttonName + '_bl'].className = cclass;\r\n        buttonAll[buttonName + '_br'].className = cclass;\r\n        buttonAll[buttonName + '_b'].className = hclass;\r\n    }\r\n}\r\ncatch (e)\r\n{\r\n}\r\n}\r\n\r\nfunction updateQAButtonCursor(buttonName, doHover)\r\n{\r\nDeferCall('updateQAButtonCursorDeferCall', buttonName, doHover);\r\n}\r\n\r\nfunction updateQAButtonCursorDeferCall(buttonName, doHover)\r\n{\r\ntry \r\n{\r\n    var button = document.getElementById(buttonName);\r\n    buttonAll = button.getElementsByTagName('*');\r\n    for (var i=0; i<buttonAll.length; i++) {\r\n        if (doHover) { buttonAll[i].style.cursor = 'pointer'; } else { buttonAll[i].style.cursor = 'default'; }\r\n    }\r\n}\r\ncatch(e)\r\n{\r\n}\r\n}\r\n\r\nfunction showQAButtonHover(element, doHover) {\r\ntry {\r\n    var button = DeferCall('getParentButtonElement',element);\r\n    DeferCall('updateQAButtonUIStyles',button, doHover);\r\n    window.setTimeout('updateQAButtonCursor(\"' + button.id + '\",' + doHover + ')', 10);\r\n}\r\ncatch (e){\r\n}\r\n}\r\n");
		base.OnLoad(e);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write(ActionButtonHtml(ID, DisplayText, ImageUrl, ClientOnClickScript, NavigateUrl, AllowMultipleClicks));
	}

	internal static string ActionButtonHtml(string id, string displayText, string imageUrl, string clientOnClickScript, string navigateUrl)
	{
		return ActionButtonHtml(id, displayText, imageUrl, clientOnClickScript, navigateUrl, allowMultipleClicks: false);
	}

	internal static string ActionButtonHtml(string id, string displayText, string imageUrl, string clientOnClickScript, string navigateUrl, bool allowMultipleClicks)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table cellpadding=0 cellspacing=0 border=0 id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "\" ");
		if (clientOnClickScript.Length != 0)
		{
			stringBuilder.Append("onclick=\"" + HttpEncodingUtility.HtmlAttributeEncode(clientOnClickScript));
			if (!allowMultipleClicks)
			{
				stringBuilder.Append(";this.onclick='return false'");
			}
			stringBuilder.Append("\" ");
		}
		else
		{
			try
			{
				stringBuilder.Append("onclick=\"window.navigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(navigateUrl))) + "')\" ");
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(943289656u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingButton: Could not encode invalid URL: \"{0}\"", navigateUrl);
				stringBuilder.Append("onclick=\"return false;\" ");
			}
		}
		stringBuilder.Append(">");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaborderh\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_t\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqacorner\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_tl\"></td>");
		stringBuilder.Append("<td>");
		stringBuilder.Append("<table cellspacing=0 border=0 cellpadding=0 width=100%><tr><td class=\"ms-consoleqaemptyborderh\"></td></tr></table>");
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-consoleqacorner\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_tr\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td class=\"ms-consoleqaborderv\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_l\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptyborderv\"></td>");
		stringBuilder.Append("<td>");
		stringBuilder.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" onmouseover=\"this.className='ms-consoleqabackhover';try{DeferCall('showQAButtonHover', this, true);}catch(e){}\" onmouseout=\"this.className='ms-consoleqaback';try{DeferCall('showQAButtonHover', this, false);}catch(e){}\" class=\"ms-consoleqaback\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_m\">");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td valign=\"middle\" class=\"ms-consoletoolbar\" nowrap>");
		if (!string.IsNullOrEmpty(imageUrl))
		{
			stringBuilder.Append("<img src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(imageUrl)) + "\" ID=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_image\" alt=\"\" border=0 width=16 height=16>");
		}
		else
		{
			stringBuilder.Append("<img src=\"/_layouts/images/blank.gif\" ID=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_image\" alt=\"\" border=0 width=1 height=16>");
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td valign=\"middle\" nowrap>");
		stringBuilder.Append("<a class=\"ms-consoletoolbar\" ID=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_anchor\" href=\"#\" >");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(displayText));
		stringBuilder.Append("</a>");
		stringBuilder.Append("</td>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("</table>");
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptyborderv\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaborderv\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_r\"></td>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqacorner\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_bl\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptyborderh\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqacorner\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_br\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaborderh\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(id) + "_b\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("<td class=\"ms-consoleqaemptycorner\"></td>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}
}
