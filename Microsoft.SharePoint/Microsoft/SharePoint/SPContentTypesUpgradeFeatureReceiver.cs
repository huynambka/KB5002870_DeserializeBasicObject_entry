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

namespace Microsoft.SharePoint
{
	// Token: 0x0200331C RID: 13084
	internal sealed class SPContentTypesUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EB7 RID: 40631
		// (get) Token: 0x0601EB91 RID: 125841 RVA: 0x00A8F058 File Offset: 0x00A8D258
		private SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601EB92 RID: 125842 RVA: 0x00A8F07C File Offset: 0x00A8D27C
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPSite spsite = feature.Parent as SPSite;
			if (spsite == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotSiteScope", new object[0]));
			}
			if (string.Equals(upgradeActionName, "EnsureWorkflowContentType", StringComparison.Ordinal))
			{
				this.EnsureWorkflowContentType(spsite, feature);
			}
			if (string.Equals(upgradeActionName, "ReorderTaskContentType", StringComparison.Ordinal))
			{
				this.ReorderTaskContentType(spsite, feature);
			}
			if (string.Equals(upgradeActionName, "ChangeTaskFormTemplates", StringComparison.Ordinal))
			{
				this.ChangeTaskFormTemplates(spsite, feature);
			}
		}

		// Token: 0x0601EB93 RID: 125843 RVA: 0x00A8F0F8 File Offset: 0x00A8D2F8
		private void EnsureWorkflowContentType(SPSite site, SPFeature feature)
		{
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb.ContentTypes[SPBuiltInContentTypeId.DocumentWorkflowItem] == null)
			{
				SPFeatureDefinition definition = feature.Definition;
				foreach (object obj in ((IEnumerable)definition.GetElementDefinitions(rootWeb.UICulture)))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					SPContentTypeElement spcontentTypeElement = spelementDefinition as SPContentTypeElement;
					if (spcontentTypeElement != null)
					{
						string id = spcontentTypeElement.ID;
						if (string.Equals(id, "0x010107", StringComparison.Ordinal))
						{
							spcontentTypeElement.ElementActivated(null, null, null, site, null, false);
							rootWeb.Invalidate(SPContentTypeClass.Type);
							break;
						}
					}
				}
			}
		}

		// Token: 0x0601EB94 RID: 125844 RVA: 0x00A8F1B8 File Offset: 0x00A8D3B8
		private List<string> GetFieldOrderFromDisk(string leafFileName, string contentTypeId)
		{
			string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\ctypes\\", 15);
			string text = Path.Combine(versionedGenericSetupPath, leafFileName);
			this.Log.InfoTag(2459399U, "Loading content type schema file from {0}", new object[] { text });
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(text))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
			string text2 = string.Format(CultureInfo.InvariantCulture, "/sp:Elements/sp:ContentType[@ID = '{0}']", new object[] { contentTypeId });
			XmlElement xmlElement = xmlDocument.SelectSingleNode(text2, xmlNamespaceManager) as XmlElement;
			if (xmlElement != null)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("FieldRef");
				List<string> list = new List<string>();
				foreach (object obj in elementsByTagName)
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					list.Add(xmlElement2.GetAttribute("Name"));
				}
				return list;
			}
			this.Log.Fail("Couldn't find desired content type {0} in feature elements file {1}", new object[] { contentTypeId, text });
			throw new InvalidOperationException();
		}

		// Token: 0x0601EB95 RID: 125845 RVA: 0x00A8F324 File Offset: 0x00A8D524
		private void ReorderTaskContentType(SPSite site, SPFeature feature)
		{
			List<string> fieldOrderFromDisk = this.GetFieldOrderFromDisk("ctypeswss.xml", SPBuiltInContentTypeId.Task.ToString());
			this.Log.InfoTag(2459400U, "Found {0} elements in the unghosted schema for the Tasks content type", new object[] { fieldOrderFromDisk.Count });
			fieldOrderFromDisk.Insert(0, "ContentType");
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb != null)
			{
				SPContentType spcontentType = rootWeb.ContentTypes[SPBuiltInContentTypeId.Task];
				if (spcontentType != null)
				{
					this.Log.InfoTag(2459401U, "Found task content type in web {0}", new object[] { rootWeb.Url });
					OrderedDictionary orderedDictionary = new OrderedDictionary();
					foreach (object obj in spcontentType.FieldLinks)
					{
						SPFieldLink spfieldLink = (SPFieldLink)obj;
						orderedDictionary.Add(spfieldLink.Name, false);
					}
					List<string> list = new List<string>();
					bool flag = false;
					foreach (string text in fieldOrderFromDisk)
					{
						if (orderedDictionary.Contains(text))
						{
							list.Add(text);
							orderedDictionary.Remove(text);
						}
						else
						{
							flag = true;
						}
					}
					foreach (object obj2 in orderedDictionary)
					{
						list.Add((string)((DictionaryEntry)obj2).Key);
						flag = true;
					}
					if (flag)
					{
						using (new SPMonitoredScope("Push down changes to task contenttypes"))
						{
							IList<Exception> list2 = new List<Exception>();
							spcontentType.FieldLinks.Reorder(list.ToArray());
							spcontentType.Update(true, true, false, list2);
							foreach (Exception ex in list2)
							{
								feature.HandleUpgradeException(ex, true, false, false);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601EB96 RID: 125846 RVA: 0x00A8F58C File Offset: 0x00A8D78C
		private Dictionary<string, string> GetFormTemplateNamesFromDisk(string leafFileName, string contentTypeId)
		{
			string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\ctypes\\", 15);
			string text = Path.Combine(versionedGenericSetupPath, leafFileName);
			this.Log.InfoTag(2482190U, "Loading content type schema file from {0}", new object[] { text });
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(text))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
			xmlNamespaceManager.AddNamespace("forms", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			string text2 = string.Format(CultureInfo.InvariantCulture, "/sp:Elements/sp:ContentType[@ID = '{0}']", new object[] { contentTypeId });
			XmlElement xmlElement = xmlDocument.SelectSingleNode(text2, xmlNamespaceManager) as XmlElement;
			if (xmlElement == null)
			{
				this.Log.Fail("Couldn't find desired content type {0} in feature elements file {1}", new object[] { contentTypeId, text });
				throw new InvalidOperationException();
			}
			XmlElement xmlElement2 = xmlElement.SelectSingleNode("sp:XmlDocuments/sp:XmlDocument/forms:FormTemplates", xmlNamespaceManager) as XmlElement;
			if (xmlElement2 != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (object obj in xmlElement2.ChildNodes)
				{
					XmlElement xmlElement3 = (XmlElement)obj;
					dictionary[xmlElement3.Name] = xmlElement3.InnerText;
				}
				return dictionary;
			}
			this.Log.Fail("Couldn't find FormTemplates node for content type {0}", new object[] { contentTypeId });
			throw new InvalidOperationException();
		}

		// Token: 0x0601EB97 RID: 125847 RVA: 0x00A8F740 File Offset: 0x00A8D940
		private void ChangeTaskFormTemplates(SPSite site, SPFeature feature)
		{
			Dictionary<string, string> formTemplateNamesFromDisk = this.GetFormTemplateNamesFromDisk("ctypeswss.xml", SPBuiltInContentTypeId.Task.ToString());
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb != null)
			{
				SPContentType spcontentType = rootWeb.ContentTypes[SPBuiltInContentTypeId.Task];
				if (spcontentType != null)
				{
					this.Log.InfoTag(2482191U, "Found task content type in web {0}", new object[] { rootWeb.Url });
					bool flag = false;
					if (formTemplateNamesFromDisk.ContainsKey("Display") && spcontentType.DisplayFormTemplateName != formTemplateNamesFromDisk["Display"])
					{
						spcontentType.DisplayFormTemplateName = formTemplateNamesFromDisk["Display"];
						flag = true;
					}
					if (formTemplateNamesFromDisk.ContainsKey("Edit") && spcontentType.EditFormTemplateName != formTemplateNamesFromDisk["Edit"])
					{
						spcontentType.EditFormTemplateName = formTemplateNamesFromDisk["Edit"];
						flag = true;
					}
					if (formTemplateNamesFromDisk.ContainsKey("New") && spcontentType.NewFormTemplateName != formTemplateNamesFromDisk["New"])
					{
						spcontentType.NewFormTemplateName = formTemplateNamesFromDisk["New"];
						flag = true;
					}
					if (flag)
					{
						IList<Exception> list = new List<Exception>();
						spcontentType.Update(true, true, false, list);
						foreach (Exception ex in list)
						{
							feature.HandleUpgradeException(ex, true, false, false);
						}
					}
				}
			}
		}

		// Token: 0x040193A4 RID: 103332
		private SPLog m_log;
	}
}
