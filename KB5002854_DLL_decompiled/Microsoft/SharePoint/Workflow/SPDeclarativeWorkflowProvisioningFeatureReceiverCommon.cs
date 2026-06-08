using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDeclarativeWorkflowProvisioningFeatureReceiverCommon
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static void FeatureActivatedCommon(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeatureDefinition definition = properties.Definition;
		if (definition == null)
		{
			throw new ArgumentNullException("properties.Definition");
		}
		if (definition.Scope != SPFeatureScope.Web)
		{
			return;
		}
		SPWeb parentWeb = (SPWeb)properties.Feature.Parent;
		SPElementDefinitionCollection elementDefinitions = definition.GetElementDefinitions(CultureInfo.CurrentUICulture);
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			if (string.Compare(item.ElementType, "Module", StringComparison.OrdinalIgnoreCase) == 0)
			{
				HandleOneModuleElement(parentWeb, item as SPModuleElement);
			}
		}
	}

	private static void HandleOneModuleElement(SPWeb parentWeb, SPModuleElement singleElement)
	{
		try
		{
			if (singleElement == null)
			{
				return;
			}
			string url = singleElement.Url;
			XmlNodeList xmlNodeList = singleElement.XmlDefinition.SelectNodes(SPFeatureDefinition.WssPrefix + "File", singleElement.FeatureDefinition.NamespaceManager);
			if (xmlNodeList == null)
			{
				return;
			}
			foreach (XmlNode item in xmlNodeList)
			{
				if (item is XmlElement xmlElement)
				{
					string attribute = xmlElement.GetAttribute("Url");
					if (!string.IsNullOrEmpty(attribute) && attribute.EndsWith(".wfconfig.xml", StringComparison.OrdinalIgnoreCase))
					{
						HandleOneConfigFile(parentWeb, url + "/" + attribute);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static void HandleOneConfigFile(SPWeb parentWeb, string configFilePath)
	{
		XmlDocument xmlDocument = new XmlDocument();
		SPFile sPFile = new SPFile(parentWeb, configFilePath);
		if (sPFile == null || !sPFile.Exists)
		{
			return;
		}
		try
		{
			SPListItem listItem = sPFile.GetListItem("ParentList");
			SPListTemplateType baseTemplate = listItem.ParentList.BaseTemplate;
			if (baseTemplate != SPListTemplateType.NoCodeWorkflows && baseTemplate != SPListTemplateType.NoCodePublic)
			{
				return;
			}
		}
		catch (SPException)
		{
			return;
		}
		catch (NullReferenceException)
		{
			return;
		}
		byte[] buffer = sPFile.OpenBinary();
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			using StreamReader input = new StreamReader(stream);
			XmlReader reader = XmlReader.Create(input);
			xmlDocument.Load(reader);
		}
		bool flag = false;
		flag |= HandleOneConfigFilePath(xmlDocument, parentWeb, "/WorkflowConfig/Template", "XomlHref", "XomlVersion");
		flag |= HandleOneConfigFilePath(xmlDocument, parentWeb, "/WorkflowConfig/Template", "RulesHref", "RulesVersion");
		if (!(flag | HandleOneConfigFilePath(xmlDocument, parentWeb, "/WorkflowConfig/Template", "PreviewHref", "PreviewVersion")))
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter writer = new StreamWriter(memoryStream);
		xmlDocument.Save(writer);
		sPFile.SaveBinary(memoryStream);
	}

	private static bool HandleOneConfigFilePath(XmlDocument configDocument, SPWeb parentWeb, string parentElementPath, string filePathAttribute, string fileVersionAttribute)
	{
		if (configDocument == null || parentWeb == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(parentElementPath) || string.IsNullOrEmpty(filePathAttribute) || string.IsNullOrEmpty(fileVersionAttribute))
		{
			return false;
		}
		if (!(configDocument.SelectSingleNode(parentElementPath) is XmlElement xmlElement))
		{
			return false;
		}
		string attribute = xmlElement.GetAttribute(filePathAttribute);
		if (string.IsNullOrEmpty(attribute))
		{
			return false;
		}
		SPFile sPFile = new SPFile(parentWeb, attribute);
		string text = "V" + sPFile.UIVersionLabel;
		string attribute2 = xmlElement.GetAttribute(fileVersionAttribute);
		if (!text.Equals(attribute2, StringComparison.OrdinalIgnoreCase))
		{
			xmlElement.SetAttribute(fileVersionAttribute, text);
			return true;
		}
		return false;
	}
}
