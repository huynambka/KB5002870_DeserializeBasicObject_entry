using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyLabel : IPolicyFeature
{
	public enum ConfigurationSegmentType
	{
		Literal,
		Metadata
	}

	public enum FontStyle
	{
		Regular,
		Bold,
		Italic,
		Bold_Italic
	}

	public enum Justification
	{
		Center,
		Right,
		Left
	}

	internal class ConfigurationSegment
	{
		public string content;

		public ConfigurationSegmentType type;
	}

	internal class Configuration
	{
		public ConfigurationSegment[] segments;

		public string fontName;

		public int fontSize;

		public FontStyle fontStyle;

		public Justification justification;

		public double width;

		public double height;

		public bool events;

		public bool forcelock;
	}

	private const string strXmlRootNode = "label";

	private const string strXmlPropertiesNode = "properties";

	private const string strXmlWidthNode = "width";

	private const string strXmlHeightNode = "height";

	private const string strXmlJustificationNode = "justification";

	private const string strXmlJustificationCenter = "center";

	private const string strXmlJustificationLeft = "left";

	private const string strXmlJustificationRight = "right";

	private const string strXmlFontStyleNode = "fontstyle";

	private const string strXmlFontStyleRegular = "regular";

	private const string strXmlFontStyleBold = "bold";

	private const string strXmlFontStyleItalic = "italic";

	private const string strXmlFontStyleBoldItalic = "bold italic";

	private const string strXmlFontNameNode = "font";

	private const string strXmlFontSizeNode = "fontsize";

	private const string strXmlLockNode = "lock";

	private const string strXmlEventNode = "event";

	private const string strXmlEventTypeAttr = "type";

	private const string strXmlEventTypeSave = "save";

	private const string strXmlEventTypePrint = "print";

	private const string strXmlSegmentNode = "segment";

	private const string strXmlSegmentTypeAttr = "type";

	private const string strXmlSegmentTypeMetadata = "metadata";

	private const string strXmlSegmentTypeLiteral = "literal";

	private const string strNamespace = "Microsoft.Office.RecordsManagement.PolicyFeatures";

	private const string strHandlerName = "Policy Label Generator";

	private const int defaultWidth = 3;

	private const int defaultHeight = 1;

	private const int defaultFontSize = 10;

	private const FontStyle defaultFontStyle = FontStyle.Regular;

	private const Justification defaultJustification = Justification.Center;

	private const string strFieldValueInternalName = "DLCPolicyLabelValue";

	private const string strFieldClientValueInternalName = "DLCPolicyLabelClientValue";

	private const string strFieldLockInternalName = "DLCPolicyLabelLock";

	internal const string s_guidLabelValueField = "{460AF194-A8C5-456F-861B-514EF371143B}";

	internal const string s_guidLabelClientValueField = "{CA3198F5-C843-41c7-B355-F4025E09CDF6}";

	internal const string s_guidLabelLockField = "{BAC6E4DF-78C0-4F47-9EA3-92678C4A319F}";

	private static Guid guidLabelValueField = new Guid("{460AF194-A8C5-456F-861B-514EF371143B}");

	private static Guid guidLabelClientValueField = new Guid("{CA3198F5-C843-41c7-B355-F4025E09CDF6}");

	private static Guid guidLabelLockField = new Guid("{BAC6E4DF-78C0-4F47-9EA3-92678C4A319F}");

	public static string PolicyId => "Microsoft.Office.RecordsManagement.PolicyFeatures.PolicyLabel";

	public void OnGlobalCustomDataChange(PolicyFeature feature)
	{
	}

	public void OnCustomDataChange(PolicyItem policyItem, SPContentType ct)
	{
	}

	public bool ProcessListItem(SPSite site, PolicyItem policyItem, SPListItem listItem)
	{
		ValidateItemInternal(policyItem, listItem);
		return true;
	}

	public bool ProcessListItemOnRemove(SPSite site, SPListItem listItem)
	{
		return false;
	}

	public void Register(SPContentType ct)
	{
		CommonUtility.AddEventHandler(ct, "Policy Label Generator", typeof(LabelHandler), (SPEventReceiverType)10001, 1000, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Label Generator", typeof(LabelHandler), (SPEventReceiverType)10002, 1001, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Label Generator", typeof(LabelHandler), (SPEventReceiverType)10004, 1002, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Label Generator", typeof(LabelHandler), (SPEventReceiverType)10006, 1003, (SPEventReceiverSynchronization)1);
		CommonUtility.EnsureSetupListField(ct, "$Resources:dlccore,LabelColumn_DisplayName;", "DLCPolicyLabelValue", guidLabelValueField, "$Resources:dlccore,LabelColumn_Description;", (SPFieldType)3, fRequired: false, fReadOnly: true, fSealed: true, fHidden: false, fClientHidden: false, "ShowInDisplayForm=\"TRUE\"");
		CommonUtility.EnsureSetupListField(ct, Utility.GetResourceString(PolicyResourceManager.Ids.Label_ColumnName_Client), "DLCPolicyLabelClientValue", guidLabelClientValueField, Utility.GetResourceString(PolicyResourceManager.Ids.Label_ColumnDescription_Client), (SPFieldType)3, fRequired: false, fReadOnly: false, fSealed: false, fHidden: true, fClientHidden: false, "");
		CommonUtility.EnsureSetupListField(ct, Utility.GetResourceString(PolicyResourceManager.Ids.Label_ColumnName_Lock), "DLCPolicyLabelLock", guidLabelLockField, Utility.GetResourceString(PolicyResourceManager.Ids.Label_ColumnDescription_Lock), (SPFieldType)2, fRequired: false, fReadOnly: false, fSealed: false, fHidden: true, fClientHidden: false, "");
	}

	public void UnRegister(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentException();
		}
		CommonUtility.RemoveEventHandler(ct, "Policy Label Generator", (SPEventReceiverType)10001);
		CommonUtility.RemoveEventHandler(ct, "Policy Label Generator", (SPEventReceiverType)10002);
		CommonUtility.RemoveEventHandler(ct, "Policy Label Generator", (SPEventReceiverType)10004);
		CommonUtility.RemoveEventHandler(ct, "Policy Label Generator", (SPEventReceiverType)10006);
	}

	internal static Configuration GetDefaultConfiguration()
	{
		Configuration configuration = new Configuration();
		configuration.segments = null;
		configuration.fontName = null;
		configuration.fontSize = 10;
		configuration.fontStyle = FontStyle.Regular;
		configuration.justification = Justification.Center;
		configuration.width = 3.0;
		configuration.height = 1.0;
		configuration.events = false;
		configuration.forcelock = false;
		return configuration;
	}

	internal static Configuration ConfigurationFromPolicy(string strPolicy)
	{
		Configuration defaultConfiguration = GetDefaultConfiguration();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strPolicy)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("label/properties");
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("width");
			if (xmlNode2 != null)
			{
				defaultConfiguration.width = double.Parse(xmlNode2.InnerXml, CultureInfo.InvariantCulture);
			}
			xmlNode2 = xmlNode.SelectSingleNode("height");
			if (xmlNode2 != null)
			{
				defaultConfiguration.height = double.Parse(xmlNode2.InnerXml, CultureInfo.InvariantCulture);
			}
			xmlNode2 = xmlNode.SelectSingleNode("justification");
			if (xmlNode2 != null && FJustificationFromString(xmlNode2.InnerXml, out var justification))
			{
				defaultConfiguration.justification = justification;
			}
			xmlNode2 = xmlNode.SelectSingleNode("fontstyle");
			if (xmlNode2 != null && FFontStyleFromString(xmlNode2.InnerXml, out var fontStyle))
			{
				defaultConfiguration.fontStyle = fontStyle;
			}
			xmlNode2 = xmlNode.SelectSingleNode("font");
			if (xmlNode2 != null)
			{
				defaultConfiguration.fontName = xmlNode2.InnerXml;
			}
			xmlNode2 = xmlNode.SelectSingleNode("fontsize");
			if (xmlNode2 != null)
			{
				defaultConfiguration.fontSize = int.Parse(xmlNode2.InnerXml, CultureInfo.InvariantCulture);
			}
			xmlNode2 = xmlNode.SelectSingleNode("lock");
			if (xmlNode2 != null)
			{
				defaultConfiguration.forcelock = true;
			}
		}
		XmlNode xmlNode3 = xmlDocument.SelectSingleNode("label/event");
		if (xmlNode3 != null)
		{
			defaultConfiguration.events = true;
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("label/segment");
		if (xmlNodeList != null && xmlNodeList.Count > 0)
		{
			string text = null;
			defaultConfiguration.segments = new ConfigurationSegment[xmlNodeList.Count];
			for (int i = 0; i < xmlNodeList.Count; i++)
			{
				defaultConfiguration.segments[i] = new ConfigurationSegment();
				text = ((xmlNodeList[i].Attributes != null && xmlNodeList[i].Attributes["type"] != null) ? xmlNodeList[i].Attributes["type"].Value : null);
				defaultConfiguration.segments[i].content = xmlNodeList[i].InnerXml;
				defaultConfiguration.segments[i].type = ((text == "metadata") ? ConfigurationSegmentType.Metadata : ConfigurationSegmentType.Literal);
			}
		}
		return defaultConfiguration;
	}

	public static bool FJustificationFromString(string strJustification, out Justification justification)
	{
		bool result = false;
		justification = Justification.Center;
		if (string.IsNullOrEmpty(strJustification))
		{
			return false;
		}
		switch (strJustification.ToLower(CultureInfo.InvariantCulture))
		{
		case "center":
			justification = Justification.Center;
			result = true;
			break;
		case "left":
			justification = Justification.Left;
			result = true;
			break;
		case "right":
			justification = Justification.Right;
			result = true;
			break;
		}
		return result;
	}

	public static bool FFontStyleFromString(string strFontStyle, out FontStyle fontStyle)
	{
		bool result = false;
		fontStyle = FontStyle.Regular;
		if (string.IsNullOrEmpty(strFontStyle))
		{
			return false;
		}
		switch (strFontStyle.ToLower(CultureInfo.InvariantCulture))
		{
		case "regular":
			fontStyle = FontStyle.Regular;
			result = true;
			break;
		case "bold":
			fontStyle = FontStyle.Bold;
			result = true;
			break;
		case "italic":
			fontStyle = FontStyle.Italic;
			result = true;
			break;
		case "bold italic":
			fontStyle = FontStyle.Bold_Italic;
			result = true;
			break;
		}
		return result;
	}

	internal static string PolicyFromConfiguration(Configuration config)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "label", "");
		xmlDocument.AppendChild(xmlNode);
		if (config.width != 3.0 || config.height != 1.0 || config.justification != Justification.Center || config.fontStyle != FontStyle.Regular || config.fontName != null || config.fontSize != 10 || config.forcelock)
		{
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "properties", "");
			if (config.width != 3.0)
			{
				XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "width", "");
				xmlNode3.InnerXml = config.width.ToString(CultureInfo.InvariantCulture);
				xmlNode2.AppendChild(xmlNode3);
			}
			if (config.height != 1.0)
			{
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "height", "");
				xmlNode4.InnerXml = config.height.ToString(CultureInfo.InvariantCulture);
				xmlNode2.AppendChild(xmlNode4);
			}
			if (config.justification != Justification.Center)
			{
				XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "justification", "");
				xmlNode5.InnerXml = config.justification.ToString();
				xmlNode2.AppendChild(xmlNode5);
			}
			if (config.fontStyle != FontStyle.Regular)
			{
				XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "fontstyle", "");
				xmlNode6.InnerXml = config.fontStyle.ToString().Replace("_", " ");
				xmlNode2.AppendChild(xmlNode6);
			}
			if (config.fontName != null)
			{
				XmlNode xmlNode7 = xmlDocument.CreateNode(XmlNodeType.Element, "font", "");
				xmlNode7.InnerXml = config.fontName.ToString();
				xmlNode2.AppendChild(xmlNode7);
			}
			if (config.fontSize != 10)
			{
				XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "fontsize", "");
				xmlNode8.InnerXml = config.fontSize.ToString(CultureInfo.InvariantCulture);
				xmlNode2.AppendChild(xmlNode8);
			}
			if (config.forcelock)
			{
				XmlNode xmlNode9 = xmlDocument.CreateNode(XmlNodeType.Element, "lock", "");
				xmlNode9.InnerXml = config.forcelock.ToString();
				xmlNode2.AppendChild(xmlNode9);
			}
			xmlNode.AppendChild(xmlNode2);
		}
		if (config.events)
		{
			XmlNode xmlNode10 = xmlDocument.CreateNode(XmlNodeType.Element, "event", "");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("type");
			xmlAttribute.Value = "save";
			xmlNode10.Attributes.Append(xmlAttribute);
			xmlNode.AppendChild(xmlNode10);
			xmlNode10 = xmlDocument.CreateNode(XmlNodeType.Element, "event", "");
			xmlAttribute = xmlDocument.CreateAttribute("type");
			xmlAttribute.Value = "print";
			xmlNode10.Attributes.Append(xmlAttribute);
			xmlNode.AppendChild(xmlNode10);
		}
		if (config.segments != null)
		{
			for (int i = 0; i < config.segments.Length; i++)
			{
				XmlNode xmlNode11 = xmlDocument.CreateNode(XmlNodeType.Element, "segment", "");
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("type");
				xmlAttribute2.Value = ((config.segments[i].type == ConfigurationSegmentType.Metadata) ? "metadata" : "literal");
				xmlNode11.Attributes.Append(xmlAttribute2);
				xmlNode.AppendChild(xmlNode11);
				xmlNode11.InnerXml = config.segments[i].content;
				xmlNode.AppendChild(xmlNode11);
			}
		}
		return xmlDocument.InnerXml;
	}

	internal static string GetLabelValue(SPListItem spListItem)
	{
		string text = null;
		try
		{
			return (string)spListItem[guidLabelValueField];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static void SetLabelValue(SPListItem spListItem, string labelString)
	{
		spListItem[guidLabelValueField] = labelString;
		spListItem.SystemUpdate(false);
		ULS.SendTraceTag(4035486u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully generated label for item {0} on web {1}.", spListItem.Url, spListItem.Web.Url);
	}

	internal static bool GetLabelLockValue(SPListItem spListItem)
	{
		try
		{
			return bool.Parse((string)spListItem[guidLabelLockField]);
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static string GenerateLabelValueString(SPListItem item, string strPolicy)
	{
		if (item == null)
		{
			throw new ArgumentException();
		}
		ULS.SendTraceTag(4208093u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Generating label for item {0}, policy {1}.", item.Url, strPolicy);
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(strPolicy))
		{
			Configuration configuration = ConfigurationFromPolicy(strPolicy);
			if (configuration.segments != null)
			{
				int num = 0;
				for (int i = 0; i < configuration.segments.Length; i++)
				{
					if (configuration.segments[i].type == ConfigurationSegmentType.Metadata)
					{
						string value = null;
						string text = null;
						try
						{
							text = HttpUtility.HtmlDecode(configuration.segments[i].content);
							SPFieldCollection fields = item.ParentList.Fields;
							SPFieldCollection val = ((item.ContentType != null) ? item.ContentType.Fields : null);
							SPField val2 = null;
							try
							{
								val2 = fields.GetFieldByInternalName(text);
							}
							catch
							{
							}
							if (val2 == null)
							{
								try
								{
									val2 = val.GetFieldByInternalName(text);
								}
								catch
								{
								}
							}
							if (val2 == null)
							{
								val2 = fields[text];
							}
							text = val2.Title;
							Guid id = val2.Id;
							object obj3 = item[id];
							if (val2 is SPFieldDateTime && obj3 is DateTime)
							{
								DateTime dateTime = DateTime.SpecifyKind((DateTime)obj3, DateTimeKind.Local);
								value = SPUtility.FormatDate(item.Web, dateTime.ToUniversalTime(), (SPDateFormat)1);
							}
							if (string.IsNullOrEmpty(value))
							{
								value = val2.GetFieldValueAsText(obj3);
							}
						}
						catch
						{
						}
						if (string.IsNullOrEmpty(value))
						{
							stringBuilder.Append("{");
							stringBuilder.Append(text);
							stringBuilder.Append("}");
						}
						else
						{
							stringBuilder.Append(value);
						}
					}
					else
					{
						num = stringBuilder.Length;
						stringBuilder.Append(HttpUtility.HtmlDecode(configuration.segments[i].content));
						stringBuilder.Replace("\\n", "\n", num, stringBuilder.Length - num);
						stringBuilder.Replace("\\t", "    ", num, stringBuilder.Length - num);
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static void ValidateItemInternal(PolicyItem policyLabels, SPListItem item)
	{
		if (item == null)
		{
			return;
		}
		string labelValue = GetLabelValue(item);
		if (!GetLabelLockValue(item))
		{
			string text = GenerateLabelValueString(item, policyLabels.CustomData);
			if (labelValue != text)
			{
				SetLabelValue(item, text);
			}
		}
	}
}
