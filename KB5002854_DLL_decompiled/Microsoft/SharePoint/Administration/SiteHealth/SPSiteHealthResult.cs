using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[ClientCallableType(Name = "SiteHealthResult", ServerTypeId = "3ba0823b-9b49-433b-a8a6-65a5139f06ec", ValueObject = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPSiteHealthResult
{
	private SPSiteHealthRule m_spSiteHealthRule;

	private DateTime m_TimeStamp;

	private SPSiteHealthStatusType m_Status;

	private string m_Message;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSiteHealthRule Rule
	{
		get
		{
			return m_spSiteHealthRule;
		}
		internal set
		{
			m_spSiteHealthRule = value;
		}
	}

	[ClientCallableProperty]
	public DateTime TimeStamp
	{
		get
		{
			return m_TimeStamp;
		}
		internal set
		{
			m_TimeStamp = value;
		}
	}

	[ClientCallableProperty]
	public SPSiteHealthStatusType Status
	{
		get
		{
			return m_Status;
		}
		set
		{
			m_Status = value;
		}
	}

	public string Message
	{
		get
		{
			return m_Message;
		}
		internal set
		{
			m_Message = value;
		}
	}

	public string MessageAsHTML
	{
		get
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (StringReader input = new StringReader(Message))
			{
				using XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return NodeToHTML(xmlDocument.DocumentElement);
		}
	}

	[ClientCallableProperty]
	public string MessageAsText
	{
		get
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (StringReader input = new StringReader(Message))
			{
				using XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return NodeToText(xmlDocument.DocumentElement, 0);
		}
	}

	[ClientCallableProperty]
	public string RuleName => Rule.Name;

	[ClientCallableProperty]
	public Guid RuleId => Rule.Id;

	[ClientCallableProperty]
	public string RuleHelpLink => Rule.HelpLink.ToString();

	[ClientCallableProperty]
	public bool RuleIsRepairable => Rule.IsRepairable;

	public SPSiteHealthResult(SPSiteHealthStatusType status, string message)
	{
		Status = status;
		Message = message;
		TimeStamp = DateTime.Now;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\nSPSiteHealthResult Status={0}", new object[1] { Status }));
		if (Rule != null)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " RuleName=\"{0}\" RuleId={1}", new object[2] { Rule.Name, Rule.Id }));
		}
		return stringBuilder.ToString();
	}

	private string NodeToHTML(XmlNode node)
	{
		switch (node.NodeType)
		{
		case XmlNodeType.Element:
			if (node.Name.Equals(SiteHealthStrings.Tag_Children))
			{
				return ConcatenateChildrenHtml("<ul>", node, "</ul>");
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Child))
			{
				return ConcatenateChildrenHtml("<li>", node, "</li>");
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Hyperlink))
			{
				return ConcatenateChildrenHtml("<a href=\"" + SPHttpUtility.HtmlEncode(node.Attributes[SiteHealthStrings.Attribute_Url].Value) + "\">", node, "</a>");
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_String))
			{
				return node.Attributes[SiteHealthStrings.Attribute_Value].Value;
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Resource))
			{
				return Resource(node.Attributes[SiteHealthStrings.Attribute_Name].Value);
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Format))
			{
				return FormatChildrenHtml(node);
			}
			return ConcatenateChildrenHtml(string.Empty, node, string.Empty);
		case XmlNodeType.Text:
			return SPHttpUtility.HtmlEncode(node.Value);
		default:
			return string.Empty;
		}
	}

	private string NodeToText(XmlNode node, int indent)
	{
		switch (node.NodeType)
		{
		case XmlNodeType.Element:
			if (node.Name.Equals(SiteHealthStrings.Tag_Children))
			{
				return ConcatenateChildrenText(indent + 1, "\n", node, string.Empty);
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Child))
			{
				return ConcatenateChildrenText(indent, string.Empty.PadLeft(indent * 4) + "- ", node, "\n");
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Hyperlink))
			{
				return "\"" + node.Attributes[SiteHealthStrings.Attribute_Url].Value + "\"";
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_String))
			{
				return node.Attributes[SiteHealthStrings.Attribute_Value].Value;
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Resource))
			{
				return Resource(node.Attributes[SiteHealthStrings.Attribute_Name].Value);
			}
			if (node.Name.Equals(SiteHealthStrings.Tag_Format))
			{
				return FormatChildrenText(node, indent);
			}
			return ConcatenateChildrenText(indent, string.Empty, node, string.Empty);
		case XmlNodeType.Text:
			return node.Value;
		default:
			return string.Empty;
		}
	}

	private string ConcatenateChildrenHtml(string prefix, XmlNode node, string suffix)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(prefix);
		foreach (XmlNode item in node)
		{
			stringBuilder.Append(NodeToHTML(item));
		}
		stringBuilder.Append(suffix);
		return stringBuilder.ToString();
	}

	private string FormatChildrenHtml(XmlNode node)
	{
		string text = null;
		List<string> list = new List<string>();
		foreach (XmlNode item in node)
		{
			if (text == null)
			{
				text = NodeToHTML(item);
			}
			else
			{
				list.Add(NodeToHTML(item));
			}
		}
		return Format(text, list.ToArray());
	}

	private string ConcatenateChildrenText(int indent, string prefix, XmlNode node, string suffix)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(prefix);
		foreach (XmlNode item in node)
		{
			stringBuilder.Append(NodeToText(item, indent));
		}
		stringBuilder.Append(suffix);
		return stringBuilder.ToString();
	}

	private string FormatChildrenText(XmlNode node, int indent)
	{
		string text = null;
		List<string> list = new List<string>();
		foreach (XmlNode item in node)
		{
			if (text == null)
			{
				text = NodeToText(item, indent);
			}
			else
			{
				list.Add(NodeToHTML(item));
			}
		}
		return Format(text, list.ToArray());
	}

	private string Resource(string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("$Resources:core,");
		stringBuilder.Append(name);
		stringBuilder.Append(";");
		return SPUtility.GetLocalizedString(stringBuilder.ToString(), "core", (uint)CultureInfo.CurrentUICulture.LCID);
	}

	private string Format(string _format, params object[] parameters)
	{
		return string.Format(CultureInfo.CurrentCulture, _format, parameters);
	}
}
