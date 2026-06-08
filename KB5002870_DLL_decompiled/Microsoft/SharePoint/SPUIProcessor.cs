using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint;

internal class SPUIProcessor : CUIDataSource
{
	private static string c_cmduiFilePath = "global\\xml\\cmdui.xml";

	private static string TabNodeName = "Tab";

	private static string TemplatesNodeName = "Templates";

	private static string ContextualGroupsNodeName = "ContextualTabs";

	private static string Location = "Location";

	private static string c_templateChildrenId = "Ribbon.Templates._children";

	private static string CUIPrefix = "CommandUI";

	private List<SPCustomActionElement> m_cas;

	private Dictionary<string, List<XmlNode>> m_dictCUD;

	private List<XmlNode> m_xnlCUH;

	private SPElementProvider m_ep;

	private List<SPCustomActionElement> CustomActions
	{
		get
		{
			if (m_cas == null)
			{
				m_cas = ElementProvider.QueryForCustomActions(SPContext.Current.Web, null, null, CUIPrefix + ".Ribbon", null, ignoreRights: true);
			}
			return m_cas;
		}
	}

	private Dictionary<string, List<XmlNode>> Extensions
	{
		get
		{
			if (m_dictCUD == null)
			{
				CreateExtensions();
			}
			return m_dictCUD;
		}
	}

	private List<XmlNode> Handlers
	{
		get
		{
			if (m_xnlCUH == null)
			{
				m_xnlCUH = new List<XmlNode>();
				foreach (SPCustomActionElement customAction in CustomActions)
				{
					if (customAction.RegistrationType != null || customAction.RegistrationId != null)
					{
						continue;
					}
					SPWeb web = SPContext.Current.Web;
					SPBasePermissions rights = customAction.Rights;
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(customAction.XmlDefinition.OwnerDocument.NameTable);
					xmlNamespaceManager.AddNamespace("spui", XmlNamespace);
					XmlNodeList xmlNodeList = customAction.XmlDefinition.SelectNodes(".//spui:CommandUIExtension/spui:CommandUIHandlers/*", xmlNamespaceManager);
					foreach (XmlNode item in xmlNodeList)
					{
						XmlNode xmlNode2 = item.Clone();
						XmlAttributeCollection attributes = xmlNode2.Attributes;
						XmlAttribute xmlAttribute = attributes["CommandAction"];
						if (xmlAttribute != null && web != null)
						{
							string value = xmlAttribute.Value;
							if (value != null)
							{
								if (value.StartsWith("javascript:", StringComparison.Ordinal))
								{
									xmlAttribute.Value = SPCustomActionElement.ReplaceUrlTokens(value, web, null, null);
								}
								else
								{
									xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(value, web, null, null);
								}
							}
						}
						if (SPBasePermissions.EmptyMask != rights)
						{
							SPBasePermissions_Client sPBasePermissions_Client = new SPBasePermissions_Client(rights);
							XmlAttribute xmlAttribute2 = xmlNode2.OwnerDocument.CreateAttribute("HPerms");
							xmlAttribute2.Value = sPBasePermissions_Client.High.ToString(CultureInfo.InvariantCulture);
							XmlAttribute xmlAttribute3 = xmlNode2.OwnerDocument.CreateAttribute("LPerms");
							xmlAttribute3.Value = sPBasePermissions_Client.Low.ToString(CultureInfo.InvariantCulture);
							attributes.Append(xmlAttribute2);
							attributes.Append(xmlAttribute3);
						}
						m_xnlCUH.Add(xmlNode2);
					}
				}
			}
			return m_xnlCUH;
		}
	}

	private SPElementProvider ElementProvider
	{
		get
		{
			if (m_ep == null)
			{
				m_ep = SPRequestContext.Current.ElementProvider;
			}
			return m_ep;
		}
	}

	protected override string XmlNamespace => "http://schemas.microsoft.com/sharepoint/";

	internal SPUIProcessor()
	{
	}

	protected override void Init()
	{
	}

	private void CreateExtensions()
	{
		m_dictCUD = new Dictionary<string, List<XmlNode>>();
		foreach (SPCustomActionElement customAction in CustomActions)
		{
			if (customAction.RegistrationType != null || customAction.RegistrationId != null)
			{
				continue;
			}
			XmlNodeList xmlNodeList = customAction.XmlDefinition.SelectNodes(".//spui:CommandUIExtension/spui:CommandUIDefinitions/*", base.NamespaceManager);
			foreach (XmlNode item in xmlNodeList)
			{
				XmlAttribute xmlAttribute = item.Attributes[Location];
				if (xmlAttribute == null)
				{
					continue;
				}
				string value = xmlAttribute.Value;
				if (!string.IsNullOrEmpty(value))
				{
					if (!m_dictCUD.ContainsKey(value))
					{
						m_dictCUD[value] = new List<XmlNode>();
					}
					m_dictCUD[value].Add(item);
				}
			}
		}
	}

	internal void WriteCommandHandlerResult(UIQueryResultFormat format, TextWriter writer)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "CommandHandlers", XmlNamespace);
		xmlDocument.AppendChild(xmlNode);
		foreach (XmlNode handler in Handlers)
		{
			XmlAttribute xmlAttribute = handler.Attributes["Command"];
			if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
			{
				xmlNode.AppendChild(xmlDocument.ImportNode(handler.CloneNode(deep: true), deep: true));
			}
		}
		if (format == UIQueryResultFormat.JSON)
		{
			XMLToJSONConverter.Write(xmlDocument, writer);
		}
		else
		{
			xmlDocument.Save(writer);
		}
	}

	internal List<XmlNode> GetCommandHandlers()
	{
		return Handlers;
	}

	protected override void EnsureDocument()
	{
		if (CurrentQuery.Lcid != 0)
		{
			base.Document = SPXmlDocCache.GetLocalizedXmlDocument(c_cmduiFilePath, SPUtility.ContextCompatibilityLevel, new CultureInfo((int)CurrentQuery.Lcid));
		}
		else
		{
			base.Document = SPXmlDocCache.GetGlobalXmlDocument(c_cmduiFilePath, SPUtility.ContextCompatibilityLevel);
		}
	}

	protected override void ApplyExtensions()
	{
		DataNode ribbonNode = ApplyNodeCustomizations(base.Document.DocumentElement, Extensions);
		base.ResultDocument.AppendChild(ribbonNode, bClone: false);
	}

	protected override DataNode GetTemplateExtension(string templateId)
	{
		XmlNode node = null;
		if (Extensions.ContainsKey(c_templateChildrenId))
		{
			List<XmlNode> list = Extensions[c_templateChildrenId];
			foreach (XmlNode item in list)
			{
				XmlNode commandUIExtensionFromCUD = GetCommandUIExtensionFromCUD(item);
				XmlAttribute xmlAttribute = commandUIExtensionFromCUD.Attributes["Id"];
				if (xmlAttribute != null && xmlAttribute.Value == templateId)
				{
					node = GetCommandUIExtensionFromCUD(item);
					break;
				}
			}
		}
		return new DataNode(node);
	}

	private DataNode ApplyNodeCustomizations(XmlNode xn, Dictionary<string, List<XmlNode>> cuds)
	{
		xn = ApplyNodeOverrides(xn, cuds);
		if (xn == null)
		{
			return null;
		}
		if (xn.Name == TabNodeName && !ShouldCopy(new DataNode(xn)))
		{
			return null;
		}
		DataNode dataNode = new DataNode(xn);
		if (DoShallowCopy(xn))
		{
			return dataNode;
		}
		ArrayList arrayList = ApplyNodeChildExtensions(xn, dataNode, cuds);
		ArrayList arrayList2 = new ArrayList();
		foreach (XmlNode item in arrayList)
		{
			DataNode dataNode2 = ApplyNodeCustomizations(item, cuds);
			if (dataNode2 != null)
			{
				arrayList2.Add(dataNode2);
			}
		}
		arrayList2.Sort(SequenceComparer.Instance);
		foreach (DataNode item2 in arrayList2)
		{
			dataNode.AppendChild(item2, bClone: false);
		}
		if (!ShouldCopy(dataNode))
		{
			return null;
		}
		return dataNode;
	}

	private XmlNode ApplyNodeOverrides(XmlNode xn, Dictionary<string, List<XmlNode>> cuds)
	{
		string text = null;
		XmlAttribute xmlAttribute = xn.Attributes["Id"];
		if (xmlAttribute == null)
		{
			return xn;
		}
		text = xmlAttribute.Value;
		XmlNode winningCUD = GetWinningCUD(cuds, text);
		if (winningCUD == null)
		{
			return xn;
		}
		if (winningCUD.ChildNodes.Count <= 1)
		{
			return GetCommandUIExtensionFromCUD(winningCUD);
		}
		return xn;
	}

	private XmlNode GetWinningCUD(Dictionary<string, List<XmlNode>> cuds, string id)
	{
		if (!cuds.ContainsKey(id))
		{
			return null;
		}
		List<XmlNode> list = cuds[id];
		if (list == null || list.Count == 0)
		{
			return null;
		}
		return list[0];
	}

	private XmlNode GetCommandUIExtensionFromCUD(XmlNode cud)
	{
		if (cud.ChildNodes.Count == 0)
		{
			return null;
		}
		return cud.ChildNodes[0];
	}

	private ArrayList ApplyNodeChildExtensions(XmlNode xn, DataNode xnNew, Dictionary<string, List<XmlNode>> cuds)
	{
		ArrayList arrayList = new ArrayList();
		foreach (XmlNode childNode in xn.ChildNodes)
		{
			arrayList.Add(childNode);
		}
		string text = null;
		XmlAttribute xmlAttribute = xnNew.Attributes["Id"];
		if (xmlAttribute != null)
		{
			text = xmlAttribute.Value;
		}
		if (text != null)
		{
			string key = text + "._children";
			if (cuds.ContainsKey(key))
			{
				List<XmlNode> list = cuds[key];
				foreach (XmlNode item in list)
				{
					XmlNode commandUIExtensionFromCUD = GetCommandUIExtensionFromCUD(item);
					if (commandUIExtensionFromCUD == null)
					{
						string text2 = "";
						SPWeb sPWeb = null;
						if (SPContext.Current != null)
						{
							sPWeb = SPContext.Current.Web;
						}
						if (sPWeb != null)
						{
							text2 = sPWeb.Url;
						}
						ULS.SendTraceTag(1681077305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get CommandUI extension XML from Custom Action.\nSPWeb: {0}\nCustom Action XML:\n\n{1}", text2, item.OuterXml);
					}
					else if (ShouldCopy(commandUIExtensionFromCUD) || commandUIExtensionFromCUD.Name != TabNodeName)
					{
						arrayList.Add(commandUIExtensionFromCUD);
					}
				}
			}
		}
		return arrayList;
	}

	private bool DoShallowCopy(XmlNode xn)
	{
		XmlAttribute xmlAttribute = xn.Attributes["Id"];
		if (xn.Name == TemplatesNodeName)
		{
			return true;
		}
		if (xmlAttribute == null || xmlAttribute.Value == null)
		{
			return false;
		}
		return xn.Name == TabNodeName && ((CurrentQuery.Type == UIQueryType.RibbonVisibleTabDeep && xmlAttribute.Value != CurrentQuery.Id) || CurrentQuery.Type == UIQueryType.RibbonShallow);
	}

	private bool ShouldCopy(XmlNode xn)
	{
		if (CurrentQuery.Type == UIQueryType.RibbonVisibleTabDeep)
		{
			return true;
		}
		if (CurrentQuery.Type == UIQueryType.RibbonTab)
		{
			string id = CurrentQuery.Id;
			string text = null;
			XmlAttribute xmlAttribute = xn.Attributes["Id"];
			if (xmlAttribute == null)
			{
				return true;
			}
			text = xmlAttribute.Value;
			if (xn.Name == TabNodeName)
			{
				return id == text;
			}
			if (xn.Name == ContextualGroupsNodeName)
			{
				foreach (XmlNode childNode in xn.ChildNodes)
				{
					if (ContainsSoughtTab(childNode, id))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private bool ShouldCopy(DataNode xn)
	{
		if (CurrentQuery.Type == UIQueryType.RibbonVisibleTabDeep)
		{
			return true;
		}
		if (CurrentQuery.Type == UIQueryType.RibbonTab)
		{
			string id = CurrentQuery.Id;
			string text = null;
			XmlAttribute xmlAttribute = xn.Attributes["Id"];
			if (xmlAttribute == null)
			{
				return true;
			}
			text = xmlAttribute.Value;
			if (xn.Name == TabNodeName)
			{
				return id == text;
			}
			if (xn.Name == ContextualGroupsNodeName)
			{
				foreach (DataNode childNode in xn.ChildNodes)
				{
					if (ContainsSoughtTab(childNode, id))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private bool ContainsSoughtTab(XmlNode xnParent, string tabId)
	{
		foreach (XmlNode childNode in xnParent.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode.Attributes["Id"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (value != null && value == tabId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool ContainsSoughtTab(DataNode xnParent, string tabId)
	{
		foreach (DataNode childNode in xnParent.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode.Attributes["Id"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (value != null && value == tabId)
				{
					return true;
				}
			}
		}
		return false;
	}
}
