using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024AF RID: 9391
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPDeclarativeWorkflowProvisioningFeatureReceiverCommon
	{
		// Token: 0x06016F19 RID: 93977 RVA: 0x008BFA6C File Offset: 0x008BDC6C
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
			SPWeb spweb = (SPWeb)properties.Feature.Parent;
			SPElementDefinitionCollection elementDefinitions = definition.GetElementDefinitions(CultureInfo.CurrentUICulture);
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (string.Compare(spelementDefinition.ElementType, "Module", StringComparison.OrdinalIgnoreCase) == 0)
				{
					SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.HandleOneModuleElement(spweb, spelementDefinition as SPModuleElement);
				}
			}
		}

		// Token: 0x06016F1A RID: 93978 RVA: 0x008BFB30 File Offset: 0x008BDD30
		private static void HandleOneModuleElement(SPWeb parentWeb, SPModuleElement singleElement)
		{
			try
			{
				if (singleElement != null)
				{
					string url = singleElement.Url;
					XmlNodeList xmlNodeList = singleElement.XmlDefinition.SelectNodes(SPFeatureDefinition.WssPrefix + "File", singleElement.FeatureDefinition.NamespaceManager);
					if (xmlNodeList != null)
					{
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode = (XmlNode)obj;
							XmlElement xmlElement = xmlNode as XmlElement;
							if (xmlElement != null)
							{
								string attribute = xmlElement.GetAttribute("Url");
								if (!string.IsNullOrEmpty(attribute) && attribute.EndsWith(".wfconfig.xml", StringComparison.OrdinalIgnoreCase))
								{
									SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.HandleOneConfigFile(parentWeb, url + "/" + attribute);
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06016F1B RID: 93979 RVA: 0x008BFC14 File Offset: 0x008BDE14
		private static void HandleOneConfigFile(SPWeb parentWeb, string configFilePath)
		{
			XmlDocument xmlDocument = new XmlDocument();
			SPFile spfile = new SPFile(parentWeb, configFilePath);
			if (spfile == null || !spfile.Exists)
			{
				return;
			}
			try
			{
				SPListItem listItem = spfile.GetListItem(new string[] { "ParentList" });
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
			byte[] array = spfile.OpenBinary();
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					XmlReader xmlReader = XmlReader.Create(streamReader);
					xmlDocument.Load(xmlReader);
				}
			}
			bool flag = false;
			flag |= SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.HandleOneConfigFilePath(xmlDocument, parentWeb, "/WorkflowConfig/Template", "XomlHref", "XomlVersion");
			flag |= SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.HandleOneConfigFilePath(xmlDocument, parentWeb, "/WorkflowConfig/Template", "RulesHref", "RulesVersion");
			flag |= SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.HandleOneConfigFilePath(xmlDocument, parentWeb, "/WorkflowConfig/Template", "PreviewHref", "PreviewVersion");
			if (flag)
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					using (StreamWriter streamWriter = new StreamWriter(memoryStream2))
					{
						xmlDocument.Save(streamWriter);
						spfile.SaveBinary(memoryStream2);
					}
				}
			}
		}

		// Token: 0x06016F1C RID: 93980 RVA: 0x008BFDA8 File Offset: 0x008BDFA8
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
			XmlElement xmlElement = configDocument.SelectSingleNode(parentElementPath) as XmlElement;
			if (xmlElement == null)
			{
				return false;
			}
			string attribute = xmlElement.GetAttribute(filePathAttribute);
			if (string.IsNullOrEmpty(attribute))
			{
				return false;
			}
			SPFile spfile = new SPFile(parentWeb, attribute);
			string text = "V" + spfile.UIVersionLabel;
			string attribute2 = xmlElement.GetAttribute(fileVersionAttribute);
			if (!text.Equals(attribute2, StringComparison.OrdinalIgnoreCase))
			{
				xmlElement.SetAttribute(fileVersionAttribute, text);
				return true;
			}
			return false;
		}
	}
}
