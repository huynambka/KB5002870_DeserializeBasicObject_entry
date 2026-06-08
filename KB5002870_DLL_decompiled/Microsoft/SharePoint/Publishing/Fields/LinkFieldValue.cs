using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LinkFieldValue : HtmlTagValue
{
	private const char QueryStringIndicator = '?';

	private const int IndexNotFound = -1;

	public string IconUrl
	{
		get
		{
			if (UseDefaultIcon && string.IsNullOrEmpty(base[HtmlTextWriterAttribute.Src]))
			{
				return GetDefaultIconUrl(NavigateUrl, null);
			}
			return base[HtmlTextWriterAttribute.Src];
		}
		set
		{
			base[HtmlTextWriterAttribute.Src] = value;
		}
	}

	public bool UseDefaultIcon
	{
		get
		{
			return true.ToString().ToLowerInvariant() == base["UseDefaultIcon"];
		}
		set
		{
			base["UseDefaultIcon"] = value.ToString().ToLowerInvariant();
		}
	}

	public string NavigateUrl
	{
		get
		{
			return base[HtmlTextWriterAttribute.Href];
		}
		set
		{
			base[HtmlTextWriterAttribute.Href] = value;
		}
	}

	public string Target
	{
		get
		{
			return base[HtmlTextWriterAttribute.Target];
		}
		set
		{
			base[HtmlTextWriterAttribute.Target] = value;
		}
	}

	public string Text
	{
		get
		{
			string text = base["HtmlTagText"];
			if (string.IsNullOrEmpty(text.Trim()))
			{
				return GetDefaultDisplayText(NavigateUrl);
			}
			return text;
		}
		set
		{
			base["HtmlTagText"] = value;
		}
	}

	public string ToolTip
	{
		get
		{
			return base[HtmlTextWriterAttribute.Title];
		}
		set
		{
			base[HtmlTextWriterAttribute.Title] = value;
		}
	}

	public LinkFieldValue()
		: base(HtmlTextWriterTag.A)
	{
	}

	public LinkFieldValue(string inputHtml)
		: base(inputHtml, HtmlTextWriterTag.A)
	{
	}

	internal override HtmlControl getHtmlControl()
	{
		HtmlControl htmlControl = base.getHtmlControl();
		if (!string.IsNullOrEmpty(IconUrl))
		{
			HtmlControl htmlControl2 = new HtmlGenericControl(HtmlTextWriterTag.Img.ToString());
			htmlControl2.Attributes[HtmlTextWriterAttribute.Class.ToString()] = base[HtmlTextWriterAttribute.Class];
			htmlControl2.Attributes[HtmlTextWriterAttribute.Src.ToString()] = IconUrl;
			htmlControl2.Attributes[HtmlTextWriterAttribute.Border.ToString()] = "0";
			htmlControl.Controls.AddAt(0, htmlControl2);
		}
		return htmlControl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		if (string.IsNullOrEmpty(NavigateUrl))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(IconUrl))
		{
			return base.ToString();
		}
		HtmlTagValue htmlTagValue = new HtmlTagValue(HtmlTextWriterTag.Img);
		htmlTagValue[HtmlTextWriterAttribute.Class] = base[HtmlTextWriterAttribute.Class];
		htmlTagValue[HtmlTextWriterAttribute.Src] = IconUrl;
		htmlTagValue[HtmlTextWriterAttribute.Border] = "0";
		string text = htmlTagValue.ToString();
		return ToStringInternal(text + Text);
	}

	public static string GetDefaultDisplayText(string inputUrl)
	{
		string text = removeQueryString(inputUrl);
		string text2 = string.Empty;
		try
		{
			text2 = Path.GetFileName(text);
		}
		catch (ArgumentException)
		{
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text = text2;
		}
		return text;
	}

	public static string GetDefaultIconUrl(string inputUrl, SPWeb web)
	{
		string text = removeQueryString(inputUrl);
		string layoutsFileUrl = SiteAdminUrls.GetLayoutsFileUrl("IMAGES/ICGEN.gif", localized: false, relativeToCurrentWeb: false);
		if (web != null)
		{
			string text2 = SPUtility.MapToIcon(web, text, string.Empty);
			layoutsFileUrl = SiteAdminUrls.GetLayoutsFileUrl("IMAGES/" + text2, localized: false, relativeToCurrentWeb: false);
		}
		return layoutsFileUrl;
	}

	private static string removeQueryString(string inputUrl)
	{
		string result = inputUrl;
		int num = inputUrl.IndexOf('?');
		if (num != -1)
		{
			result = inputUrl.Substring(0, num);
		}
		return result;
	}
}
