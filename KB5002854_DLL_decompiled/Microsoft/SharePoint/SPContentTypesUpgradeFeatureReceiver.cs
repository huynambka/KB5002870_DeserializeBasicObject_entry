using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPContentTypesUpgradeFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPSite site))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotSiteScope"));
		}
		if (string.Equals(upgradeActionName, "EnsureWorkflowContentType", StringComparison.Ordinal))
		{
			EnsureWorkflowContentType(site, feature);
		}
		if (string.Equals(upgradeActionName, "ReorderTaskContentType", StringComparison.Ordinal))
		{
			ReorderTaskContentType(site, feature);
		}
		if (string.Equals(upgradeActionName, "ChangeTaskFormTemplates", StringComparison.Ordinal))
		{
			ChangeTaskFormTemplates(site, feature);
		}
	}

	private void EnsureWorkflowContentType(SPSite site, SPFeature feature)
	{
		SPWeb rootWeb = site.RootWeb;
		SPContentType sPContentType = rootWeb.ContentTypes[SPBuiltInContentTypeId.DocumentWorkflowItem];
		if (sPContentType != null)
		{
			return;
		}
		SPFeatureDefinition definition = feature.Definition;
		foreach (SPElementDefinition item in (IEnumerable)definition.GetElementDefinitions(rootWeb.UICulture))
		{
			if (item is SPContentTypeElement { ID: var iD } sPContentTypeElement && string.Equals(iD, "0x010107", StringComparison.Ordinal))
			{
				sPContentTypeElement.ElementActivated(null, null, null, site, null, fForce: false);
				rootWeb.Invalidate(SPContentTypeClass.Type);
				break;
			}
		}
	}

	private List<string> GetFieldOrderFromDisk(string leafFileName, string contentTypeId)
	{
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\ctypes\\", 15);
		string text = Path.Combine(versionedGenericSetupPath, leafFileName);
		Log.InfoTag(2459399u, "Loading content type schema file from {0}", text);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(text))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
		string xpath = string.Format(CultureInfo.InvariantCulture, "/sp:Elements/sp:ContentType[@ID = '{0}']", new object[1] { contentTypeId });
		if (xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager) is XmlElement xmlElement)
		{
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("FieldRef");
			List<string> list = new List<string>();
			{
				foreach (XmlElement item in elementsByTagName)
				{
					list.Add(item.GetAttribute("Name"));
				}
				return list;
			}
		}
		Log.Fail("Couldn't find desired content type {0} in feature elements file {1}", contentTypeId, text);
		throw new InvalidOperationException();
	}

	private void ReorderTaskContentType(SPSite site, SPFeature feature)
	{
		List<string> fieldOrderFromDisk = GetFieldOrderFromDisk("ctypeswss.xml", SPBuiltInContentTypeId.Task.ToString());
		Log.InfoTag(2459400u, "Found {0} elements in the unghosted schema for the Tasks content type", fieldOrderFromDisk.Count);
		fieldOrderFromDisk.Insert(0, "ContentType");
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			return;
		}
		SPContentType sPContentType = rootWeb.ContentTypes[SPBuiltInContentTypeId.Task];
		if (sPContentType == null)
		{
			return;
		}
		Log.InfoTag(2459401u, "Found task content type in web {0}", rootWeb.Url);
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		foreach (SPFieldLink fieldLink in sPContentType.FieldLinks)
		{
			orderedDictionary.Add(fieldLink.Name, false);
		}
		List<string> list = new List<string>();
		bool flag = false;
		foreach (string item in fieldOrderFromDisk)
		{
			if (orderedDictionary.Contains(item))
			{
				list.Add(item);
				orderedDictionary.Remove(item);
			}
			else
			{
				flag = true;
			}
		}
		foreach (DictionaryEntry item2 in orderedDictionary)
		{
			list.Add((string)item2.Key);
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		using (new SPMonitoredScope("Push down changes to task contenttypes"))
		{
			IList<Exception> list2 = new List<Exception>();
			sPContentType.FieldLinks.Reorder(list.ToArray());
			sPContentType.Update(updateChildren: true, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false, list2);
			foreach (Exception item3 in list2)
			{
				feature.HandleUpgradeException(item3, continueUpgrade: true, markAsUpgraded: false, force: false);
			}
		}
	}

	private Dictionary<string, string> GetFormTemplateNamesFromDisk(string leafFileName, string contentTypeId)
	{
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\ctypes\\", 15);
		string text = Path.Combine(versionedGenericSetupPath, leafFileName);
		Log.InfoTag(2482190u, "Loading content type schema file from {0}", text);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(text))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
		xmlNamespaceManager.AddNamespace("forms", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
		string xpath = string.Format(CultureInfo.InvariantCulture, "/sp:Elements/sp:ContentType[@ID = '{0}']", new object[1] { contentTypeId });
		if (xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager) is XmlElement xmlElement)
		{
			if (xmlElement.SelectSingleNode("sp:XmlDocuments/sp:XmlDocument/forms:FormTemplates", xmlNamespaceManager) is XmlElement xmlElement2)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				{
					foreach (XmlElement childNode in xmlElement2.ChildNodes)
					{
						dictionary[childNode.Name] = childNode.InnerText;
					}
					return dictionary;
				}
			}
			Log.Fail("Couldn't find FormTemplates node for content type {0}", contentTypeId);
			throw new InvalidOperationException();
		}
		Log.Fail("Couldn't find desired content type {0} in feature elements file {1}", contentTypeId, text);
		throw new InvalidOperationException();
	}

	private void ChangeTaskFormTemplates(SPSite site, SPFeature feature)
	{
		Dictionary<string, string> formTemplateNamesFromDisk = GetFormTemplateNamesFromDisk("ctypeswss.xml", SPBuiltInContentTypeId.Task.ToString());
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			return;
		}
		SPContentType sPContentType = rootWeb.ContentTypes[SPBuiltInContentTypeId.Task];
		if (sPContentType == null)
		{
			return;
		}
		Log.InfoTag(2482191u, "Found task content type in web {0}", rootWeb.Url);
		bool flag = false;
		if (formTemplateNamesFromDisk.ContainsKey("Display") && sPContentType.DisplayFormTemplateName != formTemplateNamesFromDisk["Display"])
		{
			sPContentType.DisplayFormTemplateName = formTemplateNamesFromDisk["Display"];
			flag = true;
		}
		if (formTemplateNamesFromDisk.ContainsKey("Edit") && sPContentType.EditFormTemplateName != formTemplateNamesFromDisk["Edit"])
		{
			sPContentType.EditFormTemplateName = formTemplateNamesFromDisk["Edit"];
			flag = true;
		}
		if (formTemplateNamesFromDisk.ContainsKey("New") && sPContentType.NewFormTemplateName != formTemplateNamesFromDisk["New"])
		{
			sPContentType.NewFormTemplateName = formTemplateNamesFromDisk["New"];
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		IList<Exception> list = new List<Exception>();
		sPContentType.Update(updateChildren: true, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false, list);
		foreach (Exception item in list)
		{
			feature.HandleUpgradeException(item, continueUpgrade: true, markAsUpgraded: false, force: false);
		}
	}
}
