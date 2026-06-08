using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLink
{
	private string sipAddress = "";

	private string loginName = "";

	private string title = "";

	private string description = "";

	private string imageUrl = "";

	private string imageUrlAltText = "";

	private string linkUrl = "";

	private string linkToolTip = "";

	private string group = "";

	private string style = "";

	private bool openInNewWindow;

	internal string groupStyle = "";

	internal int order;

	internal bool beginColumn;

	private bool isGroupHeader;

	public string SipAddress
	{
		get
		{
			return sipAddress;
		}
		set
		{
			sipAddress = value;
		}
	}

	public string LoginName
	{
		get
		{
			return loginName;
		}
		set
		{
			loginName = value;
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			SummaryLinkInputValidator.TrimAndValidateTitle(value);
			title = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			SummaryLinkInputValidator.TrimAndValidateDescription(value);
			description = value;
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
			SummaryLinkInputValidator.TrimAndValidateImageUrl(value);
			imageUrl = value;
		}
	}

	public string ImageUrlAltText
	{
		get
		{
			return imageUrlAltText;
		}
		set
		{
			SummaryLinkInputValidator.TrimAndValidateImageUrlAltText(value);
			imageUrlAltText = value;
		}
	}

	public string LinkUrl
	{
		get
		{
			return linkUrl;
		}
		set
		{
			SummaryLinkInputValidator.TrimAndValidateLinkUrl(value);
			linkUrl = value;
		}
	}

	public string LinkToolTip
	{
		get
		{
			return linkToolTip;
		}
		set
		{
			SummaryLinkInputValidator.TrimAndValidateLinkToolTip(value);
			linkToolTip = value;
		}
	}

	public string Group
	{
		get
		{
			return group;
		}
		set
		{
			SummaryLinkInputValidator.TrimAndValidateGroupName(value);
			group = value;
		}
	}

	public string Style
	{
		get
		{
			return style;
		}
		set
		{
			style = value;
		}
	}

	public bool OpenInNewWindow
	{
		get
		{
			return openInNewWindow;
		}
		set
		{
			openInNewWindow = value;
		}
	}

	public string GroupStyle => groupStyle;

	public int Order => order;

	public bool BeginColumn => beginColumn;

	public bool IsGroupHeader
	{
		get
		{
			return isGroupHeader;
		}
		set
		{
			isGroupHeader = value;
		}
	}

	public bool IsPeopleLink => !string.IsNullOrEmpty(LoginName);

	internal SummaryLink(XmlReader reader, int deserializedSchemaVersion)
	{
		reader.ReadToDescendant("span");
		SPSite val = CommonUtility.TryGetCurrentContextSite();
		do
		{
			if (!reader.IsStartElement() || !(reader.LocalName == "span"))
			{
				continue;
			}
			switch (reader.GetAttribute("title"))
			{
			case "_title":
				title = reader.ReadString();
				break;
			case "_linkurl":
			{
				reader.ReadToDescendant("a");
				string text = reader.GetAttribute("href");
				if (string.IsNullOrEmpty(text))
				{
					string text2 = reader.ReadString();
					if (!string.IsNullOrEmpty(text2) && text2.StartsWith("mms://", StringComparison.OrdinalIgnoreCase))
					{
						text = text2;
					}
				}
				if (val != null)
				{
					text = TaxonomyNavUrlFixup.DecodeFixupUrl(val, text);
				}
				linkUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
				reader.ReadToNextSibling("span");
				break;
			}
			case "_order":
				order = Convert.ToInt32(reader.ReadString(), CultureInfo.InvariantCulture);
				break;
			case "_group":
				group = reader.ReadString();
				break;
			case "_style":
				style = reader.ReadString();
				break;
			case "_begincolumn":
				beginColumn = Convert.ToBoolean(reader.ReadString(), CultureInfo.InvariantCulture);
				break;
			case "_isgroupheader":
				isGroupHeader = Convert.ToBoolean(reader.ReadString(), CultureInfo.InvariantCulture);
				break;
			case "_description":
				description = reader.ReadString();
				break;
			case "_imageurl":
				switch (deserializedSchemaVersion)
				{
				case 1:
					reader.ReadToDescendant("img");
					imageUrl = reader.GetAttribute("src");
					break;
				case 2:
				case 3:
					reader.ReadToDescendant("a");
					imageUrl = reader.GetAttribute("href");
					break;
				}
				imageUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl(imageUrl);
				reader.ReadToNextSibling("span");
				break;
			case "_imageurlalttext":
				imageUrlAltText = reader.ReadString();
				break;
			case "_linktooltip":
				linkToolTip = reader.ReadString();
				break;
			case "_openinnewwindow":
				openInNewWindow = Convert.ToBoolean(reader.ReadString(), CultureInfo.InvariantCulture);
				break;
			case "_groupstyle":
				groupStyle = reader.ReadString();
				break;
			case "_loginname":
				loginName = reader.ReadString();
				break;
			case "_sipaddress":
				sipAddress = reader.ReadString();
				break;
			}
		}
		while (reader.ReadToNextSibling("span"));
	}

	public SummaryLink(string title)
	{
		this.title = title;
	}

	internal void Serialize(XmlWriter writer)
	{
		writer.WriteStartElement("div");
		writer.WriteAttributeString("title", "_link");
		serializeCoreProperties(writer);
		if (IsGroupHeader)
		{
			serializeGroupHeaderProperties(writer);
		}
		else
		{
			if (IsPeopleLink)
			{
				serializePeopleLinkProperties(writer);
			}
			serializeSummaryLinkProperties(writer);
		}
		writer.WriteEndElement();
	}

	private void serializeCoreProperties(XmlWriter writer)
	{
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_title");
		writer.WriteString(Title);
		writer.WriteEndElement();
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_order");
		writer.WriteString(Order.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_begincolumn");
		writer.WriteString(BeginColumn.ToString());
		writer.WriteEndElement();
	}

	private void serializeGroupHeaderProperties(XmlWriter writer)
	{
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_isgroupheader");
		writer.WriteString("True");
		writer.WriteEndElement();
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_groupstyle");
		writer.WriteString(GroupStyle);
		writer.WriteEndElement();
	}

	private void serializeSummaryLinkProperties(XmlWriter writer)
	{
		SummaryLink summaryLink = new SummaryLink(string.Empty);
		if (string.CompareOrdinal(Description, summaryLink.Description) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_description");
			writer.WriteString(Description);
			writer.WriteEndElement();
		}
		if (string.CompareOrdinal(Group, summaryLink.Group) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_group");
			writer.WriteString(Group);
			writer.WriteEndElement();
		}
		if (string.CompareOrdinal(LinkUrl, summaryLink.LinkUrl) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_linkurl");
			writer.WriteStartElement("a");
			string text = TaxonomyNavUrlFixup.EncodeFixupUrlForContextSite(LinkUrl);
			writer.WriteAttributeString("href", text);
			writer.WriteString(text);
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
		if (string.CompareOrdinal(LinkToolTip, summaryLink.LinkToolTip) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_linktooltip");
			writer.WriteString(LinkToolTip);
			writer.WriteEndElement();
		}
		if (string.CompareOrdinal(ImageUrl, summaryLink.ImageUrl) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_imageurl");
			writer.WriteStartElement("a");
			writer.WriteAttributeString("href", ImageUrl);
			writer.WriteString(ImageUrl);
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
		if (string.CompareOrdinal(imageUrlAltText, summaryLink.ImageUrlAltText) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_imageurlalttext");
			writer.WriteString(ImageUrlAltText);
			writer.WriteEndElement();
		}
		if (string.CompareOrdinal(Style, summaryLink.Style) != 0)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_style");
			writer.WriteString(Style);
			writer.WriteEndElement();
		}
		if (OpenInNewWindow != summaryLink.OpenInNewWindow)
		{
			writer.WriteStartElement("span");
			writer.WriteAttributeString("title", "_openinnewwindow");
			writer.WriteString(OpenInNewWindow.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
		}
	}

	private void serializePeopleLinkProperties(XmlWriter writer)
	{
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_loginname");
		writer.WriteString(LoginName);
		writer.WriteEndElement();
		writer.WriteStartElement("span");
		writer.WriteAttributeString("title", "_sipaddress");
		writer.WriteString(SipAddress);
		writer.WriteEndElement();
	}
}
