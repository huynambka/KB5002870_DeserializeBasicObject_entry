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

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200308F RID: 12431
	[SubsetCallableType]
	[ClientCallableType(Name = "SiteHealthResult", ServerTypeId = "3ba0823b-9b49-433b-a8a6-65a5139f06ec", ValueObject = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteHealthResult
	{
		// Token: 0x0601E15A RID: 123226 RVA: 0x00A66B3B File Offset: 0x00A64D3B
		public SPSiteHealthResult(SPSiteHealthStatusType status, string message)
		{
			this.Status = status;
			this.Message = message;
			this.TimeStamp = DateTime.Now;
		}

		// Token: 0x17009AB1 RID: 39601
		// (get) Token: 0x0601E15B RID: 123227 RVA: 0x00A66B5C File Offset: 0x00A64D5C
		// (set) Token: 0x0601E15C RID: 123228 RVA: 0x00A66B64 File Offset: 0x00A64D64
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSiteHealthRule Rule
		{
			get
			{
				return this.m_spSiteHealthRule;
			}
			internal set
			{
				this.m_spSiteHealthRule = value;
			}
		}

		// Token: 0x17009AB2 RID: 39602
		// (get) Token: 0x0601E15D RID: 123229 RVA: 0x00A66B6D File Offset: 0x00A64D6D
		// (set) Token: 0x0601E15E RID: 123230 RVA: 0x00A66B75 File Offset: 0x00A64D75
		[ClientCallableProperty]
		public DateTime TimeStamp
		{
			get
			{
				return this.m_TimeStamp;
			}
			internal set
			{
				this.m_TimeStamp = value;
			}
		}

		// Token: 0x17009AB3 RID: 39603
		// (get) Token: 0x0601E15F RID: 123231 RVA: 0x00A66B7E File Offset: 0x00A64D7E
		// (set) Token: 0x0601E160 RID: 123232 RVA: 0x00A66B86 File Offset: 0x00A64D86
		[ClientCallableProperty]
		public SPSiteHealthStatusType Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				this.m_Status = value;
			}
		}

		// Token: 0x17009AB4 RID: 39604
		// (get) Token: 0x0601E161 RID: 123233 RVA: 0x00A66B8F File Offset: 0x00A64D8F
		// (set) Token: 0x0601E162 RID: 123234 RVA: 0x00A66B97 File Offset: 0x00A64D97
		public string Message
		{
			get
			{
				return this.m_Message;
			}
			internal set
			{
				this.m_Message = value;
			}
		}

		// Token: 0x17009AB5 RID: 39605
		// (get) Token: 0x0601E163 RID: 123235 RVA: 0x00A66BA0 File Offset: 0x00A64DA0
		public string MessageAsHTML
		{
			get
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (StringReader stringReader = new StringReader(this.Message))
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
				}
				return this.NodeToHTML(xmlDocument.DocumentElement);
			}
		}

		// Token: 0x17009AB6 RID: 39606
		// (get) Token: 0x0601E164 RID: 123236 RVA: 0x00A66C14 File Offset: 0x00A64E14
		[ClientCallableProperty]
		public string MessageAsText
		{
			get
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (StringReader stringReader = new StringReader(this.Message))
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
				}
				return this.NodeToText(xmlDocument.DocumentElement, 0);
			}
		}

		// Token: 0x17009AB7 RID: 39607
		// (get) Token: 0x0601E165 RID: 123237 RVA: 0x00A66C8C File Offset: 0x00A64E8C
		[ClientCallableProperty]
		public string RuleName
		{
			get
			{
				return this.Rule.Name;
			}
		}

		// Token: 0x17009AB8 RID: 39608
		// (get) Token: 0x0601E166 RID: 123238 RVA: 0x00A66C99 File Offset: 0x00A64E99
		[ClientCallableProperty]
		public Guid RuleId
		{
			get
			{
				return this.Rule.Id;
			}
		}

		// Token: 0x17009AB9 RID: 39609
		// (get) Token: 0x0601E167 RID: 123239 RVA: 0x00A66CA6 File Offset: 0x00A64EA6
		[ClientCallableProperty]
		public string RuleHelpLink
		{
			get
			{
				return this.Rule.HelpLink.ToString();
			}
		}

		// Token: 0x17009ABA RID: 39610
		// (get) Token: 0x0601E168 RID: 123240 RVA: 0x00A66CB8 File Offset: 0x00A64EB8
		[ClientCallableProperty]
		public bool RuleIsRepairable
		{
			get
			{
				return this.Rule.IsRepairable;
			}
		}

		// Token: 0x0601E169 RID: 123241 RVA: 0x00A66CC8 File Offset: 0x00A64EC8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\nSPSiteHealthResult Status={0}", new object[] { this.Status }));
			if (this.Rule != null)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " RuleName=\"{0}\" RuleId={1}", new object[]
				{
					this.Rule.Name,
					this.Rule.Id
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601E16A RID: 123242 RVA: 0x00A66D54 File Offset: 0x00A64F54
		private string NodeToHTML(XmlNode node)
		{
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
				if (node.Name.Equals(SiteHealthStrings.Tag_Children))
				{
					return this.ConcatenateChildrenHtml("<ul>", node, "</ul>");
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_Child))
				{
					return this.ConcatenateChildrenHtml("<li>", node, "</li>");
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_Hyperlink))
				{
					return this.ConcatenateChildrenHtml("<a href=\"" + SPHttpUtility.HtmlEncode(node.Attributes[SiteHealthStrings.Attribute_Url].Value) + "\">", node, "</a>");
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_String))
				{
					return node.Attributes[SiteHealthStrings.Attribute_Value].Value;
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_Resource))
				{
					return this.Resource(node.Attributes[SiteHealthStrings.Attribute_Name].Value);
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_Format))
				{
					return this.FormatChildrenHtml(node);
				}
				return this.ConcatenateChildrenHtml(string.Empty, node, string.Empty);
			case XmlNodeType.Text:
				return SPHttpUtility.HtmlEncode(node.Value);
			}
			return string.Empty;
		}

		// Token: 0x0601E16B RID: 123243 RVA: 0x00A66EA4 File Offset: 0x00A650A4
		private string NodeToText(XmlNode node, int indent)
		{
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
				if (node.Name.Equals(SiteHealthStrings.Tag_Children))
				{
					return this.ConcatenateChildrenText(indent + 1, "\n", node, string.Empty);
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_Child))
				{
					return this.ConcatenateChildrenText(indent, string.Empty.PadLeft(indent * 4) + "- ", node, "\n");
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
					return this.Resource(node.Attributes[SiteHealthStrings.Attribute_Name].Value);
				}
				if (node.Name.Equals(SiteHealthStrings.Tag_Format))
				{
					return this.FormatChildrenText(node, indent);
				}
				return this.ConcatenateChildrenText(indent, string.Empty, node, string.Empty);
			case XmlNodeType.Text:
				return node.Value;
			}
			return string.Empty;
		}

		// Token: 0x0601E16C RID: 123244 RVA: 0x00A66FF8 File Offset: 0x00A651F8
		private string ConcatenateChildrenHtml(string prefix, XmlNode node, string suffix)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(prefix);
			foreach (object obj in node)
			{
				XmlNode xmlNode = (XmlNode)obj;
				stringBuilder.Append(this.NodeToHTML(xmlNode));
			}
			stringBuilder.Append(suffix);
			return stringBuilder.ToString();
		}

		// Token: 0x0601E16D RID: 123245 RVA: 0x00A67070 File Offset: 0x00A65270
		private string FormatChildrenHtml(XmlNode node)
		{
			string text = null;
			List<string> list = new List<string>();
			foreach (object obj in node)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (text == null)
				{
					text = this.NodeToHTML(xmlNode);
				}
				else
				{
					list.Add(this.NodeToHTML(xmlNode));
				}
			}
			return this.Format(text, list.ToArray());
		}

		// Token: 0x0601E16E RID: 123246 RVA: 0x00A670F0 File Offset: 0x00A652F0
		private string ConcatenateChildrenText(int indent, string prefix, XmlNode node, string suffix)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(prefix);
			foreach (object obj in node)
			{
				XmlNode xmlNode = (XmlNode)obj;
				stringBuilder.Append(this.NodeToText(xmlNode, indent));
			}
			stringBuilder.Append(suffix);
			return stringBuilder.ToString();
		}

		// Token: 0x0601E16F RID: 123247 RVA: 0x00A6716C File Offset: 0x00A6536C
		private string FormatChildrenText(XmlNode node, int indent)
		{
			string text = null;
			List<string> list = new List<string>();
			foreach (object obj in node)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (text == null)
				{
					text = this.NodeToText(xmlNode, indent);
				}
				else
				{
					list.Add(this.NodeToHTML(xmlNode));
				}
			}
			return this.Format(text, list.ToArray());
		}

		// Token: 0x0601E170 RID: 123248 RVA: 0x00A671EC File Offset: 0x00A653EC
		private string Resource(string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("$Resources:core,");
			stringBuilder.Append(name);
			stringBuilder.Append(";");
			return SPUtility.GetLocalizedString(stringBuilder.ToString(), "core", (uint)CultureInfo.CurrentUICulture.LCID);
		}

		// Token: 0x0601E171 RID: 123249 RVA: 0x00A6723C File Offset: 0x00A6543C
		private string Format(string _format, params object[] parameters)
		{
			return string.Format(CultureInfo.CurrentCulture, _format, parameters);
		}

		// Token: 0x040191E7 RID: 102887
		private SPSiteHealthRule m_spSiteHealthRule;

		// Token: 0x040191E8 RID: 102888
		private DateTime m_TimeStamp;

		// Token: 0x040191E9 RID: 102889
		private SPSiteHealthStatusType m_Status;

		// Token: 0x040191EA RID: 102890
		private string m_Message;
	}
}
