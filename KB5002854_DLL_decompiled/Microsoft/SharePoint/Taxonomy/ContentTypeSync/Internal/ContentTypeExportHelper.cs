using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class ContentTypeExportHelper
{
	internal const string WorkflowAssociationFileName = "workflowassociation.xml";

	internal const string WorkflowAssociationNodeName = "WorkflowAssociation";

	private const string AttributeNameParentWebId = "ParentWebId";

	private const string AttributeNameScope = "Scope";

	private const string AttributeNameNextChildByte = "NextChildByte";

	private const string LookupListMapFile = "LookupListMap.xml";

	internal const string RequirementsFile = "Requirements.xml";

	internal const string RequirementsNamespace = "urn:deployment-requirements-schema";

	private SPContentType contentTypeToExport;

	private ExportHelper exportHelper;

	private SPWeb RootWeb => contentTypeToExport.ParentWeb;

	internal ContentTypeExportHelper(ExportHelper exportHelper, SPContentType contentType)
	{
		this.exportHelper = exportHelper;
		contentTypeToExport = contentType;
	}

	internal string Export()
	{
		return ExportContentTypeWithDependency();
	}

	private string ExportContentTypeWithDependency()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		Policy policy = PolicyHelper.GetPolicy(contentTypeToExport.ParentWeb.Site, contentTypeToExport);
		bool flag = false;
		string xml = null;
		string text = null;
		if (policy != null && !policy.IsLocal)
		{
			xml = policy.Xml.OuterXml;
			PolicyDirtyCollection policyDirtyCollection = PolicyHelper.GetPolicyDirtyCollection(contentTypeToExport.ParentWeb.Site, policy, createIfEmpty: false);
			if (policyDirtyCollection != null)
			{
				text = policyDirtyCollection.Xml.OuterXml;
			}
			flag = PolicyHelper.TempUpdateSiteCollectionPolicyChanges(policy);
		}
		string text2 = Guid.NewGuid().ToString("N") + "sp.cab";
		string result = Path.Combine(exportHelper.TargetFolder, text2);
		SPExportSettings val = new SPExportSettings(new Uri(exportHelper.HubSite.Url), exportHelper.TargetFolder, text2);
		val.ExportMethod = (SPExportMethodType)0;
		((SPDeploymentSettings)val).IncludeSecurity = (SPIncludeSecurity)0;
		SPExportObject val2 = new SPExportObject(contentTypeToExport.ResourceFolder.UniqueId, (SPDeploymentObjectType)2, contentTypeToExport.ResourceFolder.ParentFolder.UniqueId, (SPIncludeDescendants)2);
		val.ExportObjects.Add(val2);
		SPExport val3 = new SPExport(val);
		try
		{
			val3.Compressing += export_Compressing;
			((SPDeployment)val3).Run();
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		if (flag)
		{
			XmlDocument policyXml = CommonUtilities.LoadXml(xml);
			XmlDocument dirtyBagXml = null;
			if (text != null)
			{
				dirtyBagXml = CommonUtilities.LoadXml(text);
			}
			PolicyHelper.UpdateContentType(contentTypeToExport, policyXml, dirtyBagXml);
		}
		return result;
	}

	private void export_Compressing(object sender, SPDeploymentEventArgs e)
	{
		ExportContentType(e.TempDirectoryPath);
	}

	private void ExportContentType(string tempPath)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		string nextManifestName = GetNextManifestName(tempPath);
		Dictionary<Guid, string> lookupListMap = new Dictionary<Guid, string>();
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(Path.Combine(tempPath, nextManifestName), Encoding.UTF8))
		{
			xmlTextWriter.WriteStartDocument();
			ExportHelper.StartObjectsEnvelope(xmlTextWriter);
			ExportResources(tempPath, xmlTextWriter);
			foreach (SPField item in (SPBaseCollection)contentTypeToExport.Fields)
			{
				SPField val = item;
				SPField field = RootWeb.Fields[val.Id];
				ProcessLookupField(field, lookupListMap);
				ExportField(xmlTextWriter, field);
			}
			ExportHelper.StartObjectEnvelope(xmlTextWriter, Guid.NewGuid().ToString(), typeof(SPContentType), RootWeb.ID, RootWeb.ID, "/", "/");
			xmlTextWriter.WriteRaw(FixUpContentType(contentTypeToExport));
			ExportHelper.EndEnvelope(xmlTextWriter);
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Flush();
		}
		ModifySettingsFile(tempPath, nextManifestName);
		CreateLookupListMap(tempPath, lookupListMap);
		CreateRequirements(tempPath);
		ExportWorkflowAssociation(tempPath);
	}

	private void ExportResources(string tempPath, XmlTextWriter xmlWriter)
	{
		if (!RootWeb.IsMultilingual || ((SPBaseCollection)RootWeb.RegionalSettings.InstalledLanguages).Count <= 1)
		{
			return;
		}
		List<SPUserResource> allUserResourceValues = GetAllUserResourceValues();
		if (allUserResourceValues.Count <= 0)
		{
			return;
		}
		ModifyRootObjectMap(tempPath);
		ExportHelper.StartObjectEnvelope(xmlWriter, XmlConvert.ToString(RootWeb.ID), typeof(SPWeb), RootWeb.ID, RootWeb.ID, RootWeb.ServerRelativeUrl, RootWeb.ServerRelativeUrl);
		xmlWriter.WriteStartElement("Web");
		xmlWriter.WriteAttributeString("Id", RootWeb.ID.ToString());
		xmlWriter.WriteAttributeString("ParentId", Guid.Empty.ToString());
		xmlWriter.WriteAttributeString("IsRootWeb", XmlConvert.ToString(RootWeb.IsRootWeb));
		xmlWriter.WriteAttributeString("ServerRelativeUrl", RootWeb.ServerRelativeUrl);
		xmlWriter.WriteElementString("Properties", "");
		xmlWriter.WriteStartElement("Resources");
		foreach (SPUserResource item in allUserResourceValues)
		{
			ExportUserResource(xmlWriter, item);
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		ExportHelper.EndEnvelope(xmlWriter);
	}

	private void ModifyRootObjectMap(string tempPath)
	{
		string text = Path.Combine(tempPath, "RootObjectMap.xml");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(text))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement xmlElement = xmlDocument.CreateElement("RootObject", "urn:deployment-rootobjectmap-schema");
		xmlElement.SetAttribute("Id", XmlConvert.ToString(RootWeb.ID));
		xmlElement.SetAttribute("Type", "Web");
		xmlElement.SetAttribute("ParentId", XmlConvert.ToString(Guid.Empty));
		xmlElement.SetAttribute("WebUrl", RootWeb.ServerRelativeUrl);
		xmlElement.SetAttribute("Url", RootWeb.ServerRelativeUrl);
		xmlElement.SetAttribute("IsDependency", "false");
		xmlDocument.DocumentElement.AppendChild(xmlElement);
		xmlDocument.Save(text);
	}

	private void ExportUserResource(XmlTextWriter xmlWriter, SPUserResource userResource)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected I4, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> userResourceValues = GetUserResourceValues(RootWeb, userResource);
		if (userResourceValues.Count <= 1)
		{
			return;
		}
		xmlWriter.WriteStartElement("Resource");
		xmlWriter.WriteAttributeString("Name", userResource.Name);
		xmlWriter.WriteAttributeString("Type", XmlConvert.ToString((int)userResource.Type));
		foreach (KeyValuePair<int, string> item in userResourceValues)
		{
			if (!item.Value.Equals(((object)contentTypeToExport.Id/*cast due to .constrained prefix*/).ToString()))
			{
				xmlWriter.WriteStartElement("Data");
				xmlWriter.WriteAttributeString("Language", XmlConvert.ToString(item.Key));
				xmlWriter.WriteAttributeString("Dirty", XmlConvert.ToString(0));
				xmlWriter.WriteAttributeString("Value", item.Value);
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}

	private List<SPUserResource> GetAllUserResourceValues()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		List<SPUserResource> list = new List<SPUserResource>();
		foreach (SPField item in (SPBaseCollection)contentTypeToExport.Fields)
		{
			SPField val = item;
			if (ShouldAddUserResource(val.TitleResource))
			{
				list.Add(val.TitleResource);
			}
			if (ShouldAddUserResource(val.DescriptionResource))
			{
				list.Add(val.DescriptionResource);
			}
		}
		if (ShouldAddUserResource(contentTypeToExport.NameResource))
		{
			list.Add(contentTypeToExport.NameResource);
		}
		if (ShouldAddUserResource(contentTypeToExport.DescriptionResource))
		{
			list.Add(contentTypeToExport.DescriptionResource);
		}
		return list;
	}

	private bool ShouldAddUserResource(SPUserResource userResource)
	{
		bool result = false;
		Dictionary<int, string> dictionary = null;
		if (userResource != null && RootWeb.UserResources[userResource.Name] != null)
		{
			dictionary = GetUserResourceValues(RootWeb, userResource);
			if (dictionary.Count > 1)
			{
				result = true;
			}
		}
		return result;
	}

	private static Dictionary<int, string> GetUserResourceValues(SPWeb rootWeb, SPUserResource userResource)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		SPLanguageCollection installedLanguages = rootWeb.RegionalSettings.InstalledLanguages;
		checked
		{
			string valueForUICulture = userResource.GetValueForUICulture(new CultureInfo((int)rootWeb.Language));
			dictionary.Add((int)rootWeb.Language, valueForUICulture);
			foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
			{
				SPLanguage val = item;
				string valueForUICulture2 = userResource.GetValueForUICulture(new CultureInfo(val.LCID));
				if (!string.IsNullOrEmpty(valueForUICulture2) && !valueForUICulture2.Equals(valueForUICulture, StringComparison.Ordinal) && !dictionary.ContainsKey(val.LCID))
				{
					dictionary.Add(val.LCID, valueForUICulture2);
				}
			}
			return dictionary;
		}
	}

	private static string GetNextManifestName(string tempPath)
	{
		ULS.ShipAssertTag(947482743u, ULSCat.msoulscat_OSRV_Taxonomy, !string.IsNullOrEmpty(tempPath));
		DirectoryInfo directoryInfo = new DirectoryInfo(tempPath);
		ULS.ShipAssertTag(947482744u, ULSCat.msoulscat_OSRV_Taxonomy, directoryInfo.Exists);
		FileInfo[] files = directoryInfo.GetFiles("manifest*.xml");
		string result = "manifest.xml";
		int num = files.Length;
		if (num > 0)
		{
			result = string.Format(CultureInfo.InvariantCulture, "manifest{0}.xml", new object[1] { num });
		}
		return result;
	}

	private static void ModifySettingsFile(string tempPath, string extraManifestName)
	{
		string text = Path.Combine(tempPath, "SystemData.xml");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(text))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement xmlElement = xmlDocument.CreateElement("ManifestFile", "urn:deployment-systemdata-schema");
		xmlElement.SetAttribute("Name", extraManifestName);
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("ManifestFiles");
		elementsByTagName[0].AppendChild(xmlElement);
		using XmlTextWriter w = new XmlTextWriter(text, Encoding.UTF8);
		xmlDocument.Save(w);
	}

	private static void CreateLookupListMap(string tempPath, Dictionary<Guid, string> lookupListMap)
	{
		if (lookupListMap.Count == 0)
		{
			return;
		}
		string filename = Path.Combine(tempPath, "LookupListMap.xml");
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(filename, Encoding.UTF8);
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("LookupLists");
		foreach (KeyValuePair<Guid, string> item in lookupListMap)
		{
			xmlTextWriter.WriteStartElement("LookupList");
			xmlTextWriter.WriteAttributeString("Id", item.Key.ToString());
			xmlTextWriter.WriteAttributeString("Url", item.Value);
			xmlTextWriter.WriteAttributeString("Included", XmlConvert.ToString(value: false));
			xmlTextWriter.WriteStartElement("LookupItems");
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndDocument();
	}

	private static string FixUpContentType(SPContentType contentType)
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentType.SchemaXmlWithResourceTokens)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("ParentWebId");
		xmlAttribute.Value = contentType.ParentWeb.ID.ToString("D");
		xmlDocument.DocumentElement.SetAttributeNode(xmlAttribute);
		XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Scope");
		xmlAttribute2.Value = contentType.Scope;
		xmlDocument.DocumentElement.SetAttributeNode(xmlAttribute2);
		XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("NextChildByte");
		xmlAttribute3.Value = "0";
		xmlDocument.DocumentElement.SetAttributeNode(xmlAttribute3);
		XmlNodeList elementsByTagName = xmlDocument.DocumentElement.GetElementsByTagName("XmlDocument");
		foreach (XmlNode item in elementsByTagName)
		{
			XmlAttribute xmlAttribute4 = item.Attributes["NamespaceURI"];
			if (xmlAttribute4 != null && xmlAttribute4.Value != null && xmlAttribute4.Value.Equals("Microsoft.SharePoint.Taxonomy.ContentTypeSync", StringComparison.Ordinal))
			{
				item.ParentNode.RemoveChild(item);
				break;
			}
		}
		XmlElement xmlElement = xmlDocument.CreateElement("EventReceivers", "urn:deployment-manifest-schema");
		foreach (SPEventReceiverDefinition item2 in (SPBaseCollection)contentType.EventReceivers)
		{
			SPEventReceiverDefinition val = item2;
			XmlElement xmlElement2 = xmlDocument.CreateElement("EventReceiver", "urn:deployment-manifest-schema");
			xmlElement2.SetAttribute("Id", val.Id.ToString());
			xmlElement2.SetAttribute("Name", val.Name);
			xmlElement2.SetAttribute("WebId", val.WebId.ToString());
			xmlElement2.SetAttribute("HostId", val.HostId.ToString());
			xmlElement2.SetAttribute("HostType", ((object)val.HostType).ToString());
			xmlElement2.SetAttribute("Synchronization", ((object)val.Synchronization).ToString());
			xmlElement2.SetAttribute("Type", ((object)val.Type).ToString());
			xmlElement2.SetAttribute("SequenceNumber", val.SequenceNumber.ToString(CultureInfo.InvariantCulture));
			xmlElement2.SetAttribute("Url", val.Url);
			xmlElement2.SetAttribute("Assembly", val.Assembly);
			xmlElement2.SetAttribute("Class", val.Class);
			xmlElement2.SetAttribute("Data", val.Data);
			xmlElement2.SetAttribute("Filter", val.Filter);
			xmlElement2.SetAttribute("Credential", val.Credential.ToString(CultureInfo.InvariantCulture));
			xmlElement.AppendChild(xmlElement2);
		}
		xmlDocument.DocumentElement.AppendChild(xmlElement);
		return xmlDocument.InnerXml;
	}

	private void ProcessLookupField(SPField field, Dictionary<Guid, string> lookupListMap)
	{
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val == null)
		{
			return;
		}
		string lookupList = val.LookupList;
		Guid guid = Guid.Empty;
		if (!string.IsNullOrEmpty(lookupList))
		{
			try
			{
				guid = new Guid(lookupList);
			}
			catch (FormatException)
			{
				guid = Guid.Empty;
			}
		}
		if (guid != Guid.Empty && !lookupListMap.ContainsKey(guid))
		{
			SPList val2 = exportHelper.HubSite.RootWeb.Lists[guid];
			lookupListMap[guid] = val2.RootFolder.ServerRelativePath.DecodedUrl;
		}
	}

	private void ExportField(XmlTextWriter writer, SPField field)
	{
		SPSite hubSite = exportHelper.HubSite;
		ExportHelper.StartObjectEnvelope(writer, XmlConvert.ToString(field.Id), typeof(SPField), hubSite.RootWeb.ID, hubSite.RootWeb.ID, "/", "/");
		StartFieldTemplateEnvelope(writer, field.Id, hubSite.RootWeb.ID, hubSite.ServerRelativeUrl, field.InternalName, field.Scope, field.Description, exportHelper.Proxy.IsContentTypePushdownEnabled);
		writer.WriteRaw(field.SchemaXmlWithResourceTokens);
		ExportHelper.EndEnvelope(writer);
		ExportHelper.EndEnvelope(writer);
	}

	private static void StartFieldTemplateEnvelope(XmlTextWriter writer, Guid fieldId, Guid parentWebId, string scope, string internalName, string group, string description, bool pushChangesToList)
	{
		writer.WriteStartElement("FieldTemplate");
		writer.WriteAttributeString("Id", fieldId.ToString());
		writer.WriteAttributeString("ParentWebId", parentWebId.ToString());
		writer.WriteAttributeString("Scope", scope);
		writer.WriteAttributeString("Name", internalName);
		writer.WriteAttributeString("Group", group);
		writer.WriteAttributeString("Description", description);
		writer.WriteAttributeString("PushChangesToList", XmlConvert.ToString(pushChangesToList));
	}

	private void ExportWorkflowAssociation(string tempPath)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		if (((SPBaseCollection)contentTypeToExport.WorkflowAssociations).Count <= 0)
		{
			return;
		}
		string filename = Path.Combine(tempPath, "workflowassociation.xml");
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(filename, Encoding.UTF8);
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("WorkflowAssociations");
		foreach (SPWorkflowAssociation item in (SPBaseCollection)contentTypeToExport.WorkflowAssociations)
		{
			SPWorkflowAssociation val = item;
			xmlTextWriter.WriteStartElement("WorkflowAssociation");
			xmlTextWriter.WriteRaw(val.ExportToXml());
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndDocument();
		xmlTextWriter.Flush();
	}

	private void CreateRequirements(string tempPath)
	{
		Dictionary<string, RequirementObject> requirements = GetRequirements();
		if (requirements.Count <= 0)
		{
			return;
		}
		string filename = Path.Combine(tempPath, "Requirements.xml");
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(filename, Encoding.UTF8);
		xmlTextWriter.Indentation = 4;
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("Requirements", "urn:deployment-requirements-schema");
		foreach (RequirementObject value in requirements.Values)
		{
			xmlTextWriter.WriteStartElement("Requirement");
			xmlTextWriter.WriteAttributeString("Type", "FeatureDefinition");
			xmlTextWriter.WriteAttributeString("Id", value.Id);
			xmlTextWriter.WriteAttributeString("Name", value.Name);
			xmlTextWriter.WriteAttributeString("Data", value.Data);
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndDocument();
	}

	private Dictionary<string, RequirementObject> GetRequirements()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, RequirementObject> dictionary = new Dictionary<string, RequirementObject>();
		SPContentType parent = contentTypeToExport.Parent;
		while (parent != null && parent.Id != SPBuiltInContentTypeId.System)
		{
			Guid featureId = parent.FeatureId;
			if (featureId != Guid.Empty)
			{
				RequirementObject requirementObject = CreateRequirementObject(featureId);
				if (requirementObject != null && !dictionary.ContainsKey(requirementObject.Id))
				{
					dictionary[requirementObject.Id] = requirementObject;
				}
			}
			parent = parent.Parent;
		}
		return dictionary;
	}

	private static RequirementObject CreateRequirementObject(Guid featureId)
	{
		RequirementObject result = null;
		SPFeatureDefinition val = null;
		try
		{
			val = SPFarm.Local.FeatureDefinitions[featureId];
		}
		catch (ArgumentException)
		{
		}
		catch (IndexOutOfRangeException)
		{
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			string text = val.RootDirectory;
			int num = checked(text.LastIndexOf("\\", StringComparison.OrdinalIgnoreCase) + 1);
			if (num >= 0)
			{
				text = text.Substring(num);
			}
			result = new RequirementObject(featureId.ToString(), text, val.Version.ToString(4));
		}
		return result;
	}
}
