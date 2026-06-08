using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class WebConfigurationSettings : IisWebSiteAction
{
	protected XmlDocument m_WebConfigurationXml;

	protected bool m_WebConfigurationModified;

	protected XmlDocument WebConfigurationXml
	{
		get
		{
			if (m_WebConfigurationXml == null)
			{
				m_WebConfigurationXml = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(base.ApplicationWebConfigurationPath);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_WebConfigurationXml.Load(xmlTextReader);
			}
			return m_WebConfigurationXml;
		}
	}

	protected XmlNode SafeControlsNode
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/SharePoint/SafeControls");
			if (xmlNode == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get SafeControls node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
			}
			return xmlNode;
		}
	}

	protected XmlNode RuntimeAssemblyBindingNode
	{
		get
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(WebConfigurationXml.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/runtime/msasm:assemblyBinding", xmlNamespaceManager);
			if (xmlNode == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get RuntimeAssemblyBinding node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
			}
			return xmlNode;
		}
	}

	protected XmlNode MergedActionsNode
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/SharePoint/MergedActions");
			if (xmlNode == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get MargedActions node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
			}
			return xmlNode;
		}
	}

	protected XmlNode ProvidersNode
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/system.web/siteMap/providers");
			if (xmlNode == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get providers node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
			}
			return xmlNode;
		}
	}

	protected XmlNode HandlersNode
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/system.webServer/handlers");
			if (xmlNode == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get handlers node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
			}
			return xmlNode;
		}
	}

	protected XmlNode ModulesNode
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/system.webServer/modules");
			if (xmlNode == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get modules node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
			}
			return xmlNode;
		}
	}

	protected bool EnsureSafeControlNode(XmlNode safeControls, string safeAssembly, string safeNamespace, string safeType)
	{
		return EnsureSafeControlNode(safeControls, safeAssembly, safeNamespace, safeType, addSafeAgainstScript: false, addAllowRemoteDesigner: false);
	}

	protected bool EnsureSafeControlNode(XmlNode safeControls, string safeAssembly, string safeNamespace, string safeType, bool addSafeAgainstScript)
	{
		return EnsureSafeControlNode(safeControls, safeAssembly, safeNamespace, safeType, addSafeAgainstScript, addAllowRemoteDesigner: false);
	}

	protected bool EnsureSafeControlNode(XmlNode safeControls, string safeAssembly, string safeNamespace, string safeType, bool addSafeAgainstScript, bool addAllowRemoteDesigner)
	{
		bool result = false;
		string text = string.Format(CultureInfo.InvariantCulture, "SafeControl[@Assembly='{0}' and @Namespace='{1}' and @TypeName='{2}']", new object[3] { safeAssembly, safeNamespace, safeType });
		((SPAction)this).Log.InfoTag(2467525u, string.Format(CultureInfo.InvariantCulture, "Looking for node {0} in web.config", new object[1] { text }));
		XmlNode xmlNode = safeControls.SelectSingleNode(text);
		if (xmlNode == null)
		{
			((SPAction)this).Log.InfoTag(2467526u, string.Format(CultureInfo.InvariantCulture, "Node {0} not found under safe controls. Creating it...", new object[1] { text }));
			xmlNode = WebConfigurationXml.CreateElement("SafeControl");
			XmlAttribute xmlAttribute = WebConfigurationXml.CreateAttribute("Assembly");
			xmlAttribute.Value = safeAssembly;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = WebConfigurationXml.CreateAttribute("Namespace");
			xmlAttribute.Value = safeNamespace;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = WebConfigurationXml.CreateAttribute("TypeName");
			xmlAttribute.Value = safeType;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = WebConfigurationXml.CreateAttribute("Safe");
			xmlAttribute.Value = "True";
			xmlNode.Attributes.Append(xmlAttribute);
			safeControls.AppendChild(xmlNode);
			((SPAction)this).Log.InfoTag(2467527u, string.Format(CultureInfo.InvariantCulture, "Node {0} created under safe controls.", new object[1] { text }));
			result = true;
		}
		else if (xmlNode.Attributes["Safe"] == null)
		{
			((SPAction)this).Log.InfoTag(2467528u, string.Format(CultureInfo.InvariantCulture, "Making sure node {0} has Safe attribute...", new object[1] { text }));
			XmlAttribute xmlAttribute2 = WebConfigurationXml.CreateAttribute("Safe");
			xmlAttribute2.Value = "True";
			xmlNode.Attributes.Append(xmlAttribute2);
			result = true;
		}
		if (addSafeAgainstScript && xmlNode != null)
		{
			XmlAttribute xmlAttribute3 = WebConfigurationXml.CreateAttribute("SafeAgainstScript");
			xmlAttribute3.Value = "True";
			xmlNode.Attributes.Append(xmlAttribute3);
		}
		if (addAllowRemoteDesigner && xmlNode != null)
		{
			XmlAttribute xmlAttribute4 = WebConfigurationXml.CreateAttribute("AllowRemoteDesigner");
			xmlAttribute4.Value = "True";
			xmlNode.Attributes.Append(xmlAttribute4);
		}
		return result;
	}

	protected bool EnsureModuleNode(XmlNode modulesNode, string moduleName, string moduleAssembly)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "add[@name='{0}' and @type='{1}']", new object[2] { moduleName, moduleAssembly });
		((SPAction)this).Log.InfoTag(2467529u, string.Format(CultureInfo.InvariantCulture, "Looking for node {0} in web.config", new object[1] { text }));
		XmlNode xmlNode = modulesNode.SelectSingleNode(text);
		if (xmlNode == null)
		{
			((SPAction)this).Log.InfoTag(2467530u, string.Format(CultureInfo.InvariantCulture, "Node {0} not found under modules. Creating it...", new object[1] { text }));
			xmlNode = WebConfigurationXml.CreateElement("add");
			XmlAttribute xmlAttribute = WebConfigurationXml.CreateAttribute("name");
			xmlAttribute.Value = moduleName;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = WebConfigurationXml.CreateAttribute("type");
			xmlAttribute.Value = moduleAssembly;
			xmlNode.Attributes.Append(xmlAttribute);
			modulesNode.AppendChild(xmlNode);
			((SPAction)this).Log.InfoTag(2467531u, string.Format(CultureInfo.InvariantCulture, "Node {0} created under system.webServer/modules.", new object[1] { xmlNode }));
			return true;
		}
		return false;
	}

	protected bool EnsureRedirectionEntry(XmlNode runTimeAssemblyBindingNode, string assemblyName, string publicKeyToken, string culture, string oldVersion, string newVersion)
	{
		bool result = false;
		bool flag = true;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(WebConfigurationXml.NameTable);
		string text = "urn:schemas-microsoft-com:asm.v1";
		xmlNamespaceManager.AddNamespace("msasm", text);
		XmlNodeList xmlNodeList = runTimeAssemblyBindingNode.SelectNodes("msasm:dependentAssembly", xmlNamespaceManager);
		string xpath = "msasm:assemblyIdentity[@name='" + assemblyName + "']";
		string xpath2 = "msasm:bindingRedirect";
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode xmlNode2 = item.SelectSingleNode(xpath, xmlNamespaceManager);
			if (xmlNode2 == null || xmlNode2.ParentNode == null)
			{
				continue;
			}
			XmlNode xmlNode3 = xmlNode2.ParentNode.SelectSingleNode(xpath2, xmlNamespaceManager);
			if (xmlNode3 != null)
			{
				XmlAttribute xmlAttribute = xmlNode3.Attributes["newVersion"];
				XmlAttribute xmlAttribute2 = xmlNode3.Attributes["oldVersion"];
				if (xmlAttribute2 != null && xmlAttribute2.Value == "11.0.0.0" && xmlAttribute != null && xmlAttribute.Value == oldVersion)
				{
					xmlAttribute.Value = newVersion;
					result = true;
				}
				if (xmlAttribute2 != null && xmlAttribute2.Value == oldVersion && xmlAttribute != null && xmlAttribute.Value == newVersion)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			XmlNode xmlNode4 = WebConfigurationXml.CreateElement("dependentAssembly", text);
			XmlAttribute xmlAttribute3 = WebConfigurationXml.CreateAttribute("xmlns");
			xmlAttribute3.Value = text;
			xmlNode4.Attributes.Append(xmlAttribute3);
			XmlNode xmlNode5 = WebConfigurationXml.CreateElement("assemblyIdentity", text);
			XmlAttribute xmlAttribute4 = WebConfigurationXml.CreateAttribute("name");
			xmlAttribute4.Value = assemblyName;
			XmlAttribute xmlAttribute5 = WebConfigurationXml.CreateAttribute("publicKeyToken");
			xmlAttribute5.Value = publicKeyToken;
			XmlAttribute xmlAttribute6 = WebConfigurationXml.CreateAttribute("culture");
			xmlAttribute6.Value = culture;
			xmlNode5.Attributes.Append(xmlAttribute4);
			xmlNode5.Attributes.Append(xmlAttribute5);
			xmlNode5.Attributes.Append(xmlAttribute6);
			XmlNode xmlNode6 = WebConfigurationXml.CreateElement("bindingRedirect", text);
			XmlAttribute xmlAttribute7 = WebConfigurationXml.CreateAttribute("oldVersion");
			xmlAttribute7.Value = oldVersion;
			XmlAttribute xmlAttribute8 = WebConfigurationXml.CreateAttribute("newVersion");
			xmlAttribute8.Value = newVersion;
			xmlNode6.Attributes.Append(xmlAttribute7);
			xmlNode6.Attributes.Append(xmlAttribute8);
			xmlNode4.AppendChild(xmlNode5);
			xmlNode4.AppendChild(xmlNode6);
			runTimeAssemblyBindingNode.AppendChild(xmlNode4);
			result = true;
		}
		return result;
	}

	protected bool EnsureMergedActionId(XmlNode mergedActionsNode, string mergedActionId, string sourceFile, bool forceUpdate)
	{
		mergedActionId = mergedActionId.ToLowerInvariant();
		((SPAction)this).Log.InfoTag(2467532u, string.Format(CultureInfo.InvariantCulture, "Looking for {0} under merged actions", new object[1] { mergedActionId }));
		bool flag = false;
		XmlNode xmlNode = mergedActionsNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "Action[@id='{0}']", new object[1] { mergedActionId }));
		if (xmlNode == null)
		{
			((SPAction)this).Log.InfoTag(2467533u, string.Format(CultureInfo.InvariantCulture, "{0} not found. Creating it...", new object[1] { mergedActionId }));
			xmlNode = WebConfigurationXml.CreateNode(XmlNodeType.Element, "Action", null);
			flag = true;
		}
		XmlAttribute xmlAttribute = WebConfigurationXml.CreateAttribute("id");
		xmlAttribute.Value = mergedActionId;
		xmlNode.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = WebConfigurationXml.CreateAttribute("sourceFile");
		xmlAttribute2.Value = sourceFile;
		xmlNode.Attributes.Append(xmlAttribute2);
		if (flag)
		{
			mergedActionsNode.AppendChild(xmlNode);
			((SPAction)this).Log.InfoTag(2467534u, string.Format(CultureInfo.InstalledUICulture, "Node {0} created under merged actions", new object[1] { mergedActionId }));
		}
		else if (forceUpdate)
		{
			((SPAction)this).Log.InfoTag(2467535u, string.Format(CultureInfo.InstalledUICulture, "Node {0} under merged actions was updated", new object[1] { mergedActionId }));
		}
		if (!flag)
		{
			return forceUpdate;
		}
		return true;
	}

	protected bool EnsureJavaScriptConverter(string converterName, string converterType, int maximumJsonLength)
	{
		bool result = false;
		XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration");
		if (xmlNode == null)
		{
			((SPAction)this).Log.WarningTag(2467536u, "Upgrade cannot proceed because <configuration> node is not found");
			return result;
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("system.web.extensions");
		if (xmlNode2 == null)
		{
			xmlNode2 = WebConfigurationXml.CreateNode(XmlNodeType.Element, "system.web.extensions", null);
			xmlNode.AppendChild(xmlNode2);
			result = true;
			if (xmlNode2 == null)
			{
				((SPAction)this).Log.WarningTag(2467537u, "Failed to create <system.web.extensions> node.");
				return result;
			}
			((SPAction)this).Log.InfoTag(2467538u, "Created <system.web.extensions> node.");
		}
		XmlNode xmlNode3 = xmlNode2.SelectSingleNode("scripting");
		if (xmlNode3 == null)
		{
			xmlNode3 = WebConfigurationXml.CreateNode(XmlNodeType.Element, "scripting", null);
			xmlNode2.AppendChild(xmlNode3);
			result = true;
			if (xmlNode3 == null)
			{
				((SPAction)this).Log.WarningTag(2467539u, "Failed to create <scripting> node.");
				return result;
			}
			((SPAction)this).Log.InfoTag(2467540u, "Created <scripting> node.");
		}
		XmlNode xmlNode4 = xmlNode3.SelectSingleNode("webServices");
		if (xmlNode4 == null)
		{
			xmlNode4 = WebConfigurationXml.CreateNode(XmlNodeType.Element, "webServices", null);
			xmlNode3.AppendChild(xmlNode4);
			result = true;
			if (xmlNode4 == null)
			{
				((SPAction)this).Log.WarningTag(2467541u, "Failed to create <webServices> node.");
				return result;
			}
			((SPAction)this).Log.InfoTag(2467542u, "Created <webServices> node.");
		}
		XmlNode xmlNode5 = xmlNode4.SelectSingleNode("jsonSerialization");
		if (xmlNode5 == null)
		{
			xmlNode5 = WebConfigurationXml.CreateNode(XmlNodeType.Element, "jsonSerialization", null);
			if (maximumJsonLength > 0)
			{
				XmlAttribute xmlAttribute = WebConfigurationXml.CreateAttribute("maxJsonLength");
				xmlAttribute.Value = maximumJsonLength.ToString();
				xmlNode5.Attributes.Append(xmlAttribute);
			}
			xmlNode4.AppendChild(xmlNode5);
			result = true;
			if (xmlNode5 == null)
			{
				((SPAction)this).Log.WarningTag(2467543u, "Failed to create <jsonSerialization> node.");
				return result;
			}
			((SPAction)this).Log.InfoTag(2467544u, "Created <jsonSerialization> node.");
		}
		XmlNode xmlNode6 = xmlNode5.SelectSingleNode("converters");
		if (xmlNode6 == null)
		{
			xmlNode6 = WebConfigurationXml.CreateNode(XmlNodeType.Element, "converters", null);
			xmlNode5.AppendChild(xmlNode6);
			result = true;
			((SPAction)this).Log.InfoTag(2467545u, "Created <converters> node.");
		}
		if (xmlNode6 == null)
		{
			string text = "Failed to create <converters> web.config element.";
			((SPAction)this).Log.WarningTag(2467546u, text);
		}
		else
		{
			XmlNode xmlNode7 = WebConfigurationXml.CreateElement("add");
			XmlAttribute xmlAttribute2 = WebConfigurationXml.CreateAttribute("name");
			xmlAttribute2.Value = converterName;
			xmlNode7.Attributes.Append(xmlAttribute2);
			xmlAttribute2 = WebConfigurationXml.CreateAttribute("type");
			xmlAttribute2.Value = converterType;
			xmlNode7.Attributes.Append(xmlAttribute2);
			xmlNode6.AppendChild(xmlNode7);
			result = true;
			((SPAction)this).Log.InfoTag(2467547u, string.Format(CultureInfo.InvariantCulture, "Converter {0} created successfully.", new object[1] { converterName }));
		}
		return result;
	}

	protected bool FixAssemblyVersion(string element, string attribute, string assembly, string oldVersion, string newVersion)
	{
		string text = "71e9bce111e9429c";
		string text2 = "71e9bce111e9429c";
		bool result = false;
		XmlNodeList xmlNodeList = WebConfigurationXml.SelectNodes(element);
		if (xmlNodeList == null)
		{
			((SPAction)this).Log.DebugTag(2467548u, string.Format(CultureInfo.InvariantCulture, "No element found at {0} in the xml document", new object[1] { element }));
			return false;
		}
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}, Version={1}, Culture=neutral, PublicKeyToken={2}", new object[3] { assembly, oldVersion, text });
		string newValue = string.Format(CultureInfo.InvariantCulture, "{0}, Version={1}, Culture=neutral, PublicKeyToken={2}", new object[3] { assembly, newVersion, text2 });
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes[attribute];
			if (xmlAttribute != null && xmlAttribute.Value.IndexOf(text3, StringComparison.InvariantCulture) != -1)
			{
				((SPAction)this).Log.InfoTag(2467549u, string.Format(CultureInfo.InvariantCulture, "Updating Assembly {0}, {1}, {2}, Version {3} -> {4}", element, attribute, assembly, oldVersion, newVersion));
				xmlAttribute.Value = xmlAttribute.Value.Replace(text3, newValue);
				result = true;
			}
		}
		return result;
	}

	protected bool EnsureProviderNode(XmlNode providers, string providerName, string providerType, IEnumerable<KeyValuePair<string, string>> providerAttributes)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "add[@name='{0}']", new object[1] { providerName });
		((SPAction)this).Log.InfoTag(2467550u, string.Format(CultureInfo.InvariantCulture, "Looking for node {0} in web.config", new object[1] { text }));
		XmlNode xmlNode = providers.SelectSingleNode(text);
		if (xmlNode == null)
		{
			((SPAction)this).Log.InfoTag(2467551u, string.Format(CultureInfo.InvariantCulture, "Node {0} not found under safe controls. Creating it...", new object[1] { text }));
			xmlNode = WebConfigurationXml.CreateElement("add");
			XmlAttribute xmlAttribute = WebConfigurationXml.CreateAttribute("name");
			xmlAttribute.Value = providerName;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = WebConfigurationXml.CreateAttribute("type");
			xmlAttribute.Value = providerType;
			xmlNode.Attributes.Append(xmlAttribute);
			foreach (KeyValuePair<string, string> providerAttribute in providerAttributes)
			{
				xmlAttribute = WebConfigurationXml.CreateAttribute(providerAttribute.Key);
				xmlAttribute.Value = providerAttribute.Value;
				xmlNode.Attributes.Append(xmlAttribute);
			}
			providers.AppendChild(xmlNode);
			((SPAction)this).Log.InfoTag(2467552u, string.Format(CultureInfo.InvariantCulture, "Node {0} created under safe controls.", new object[1] { text }));
			return true;
		}
		return false;
	}

	protected bool SetDefaultProvider(string defaultProviderName)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		XmlNode xmlNode = WebConfigurationXml.SelectSingleNode("configuration/system.web/siteMap");
		if (xmlNode == null)
		{
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Unable to get siteMap node in {0}", new object[1] { base.ApplicationWebConfigurationPath }));
		}
		XmlAttribute xmlAttribute = xmlNode.Attributes["defaultProvider"];
		if (!xmlAttribute.Value.Equals(defaultProviderName, StringComparison.Ordinal))
		{
			xmlAttribute.Value = defaultProviderName;
			return true;
		}
		return false;
	}

	public override void Commit()
	{
		if (m_WebConfigurationModified)
		{
			WebConfigurationXml.Save(base.ApplicationWebConfigurationPath);
		}
	}

	public override void Rollback()
	{
	}
}
