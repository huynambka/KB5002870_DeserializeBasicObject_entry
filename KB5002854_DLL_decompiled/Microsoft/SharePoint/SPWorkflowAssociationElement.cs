using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

internal class SPWorkflowAssociationElement : SPElementDefinition
{
	internal const string m_tagWorkflowAssociation = "WorkflowAssociation";

	internal const string m_attrName = "Name";

	internal const string m_attrDescription = "Description";

	internal const string m_attrBaseTemplateId = "BaseTemplateId";

	internal const string m_attrParentContentType = "ParentContentType";

	internal const string m_attrParentList = "ParentList";

	internal const string m_attrParentWeb = "ParentWeb";

	internal const string m_attrTaskList = "TaskList";

	internal const string m_attrTaskListTitle = "TaskListTitle";

	internal const string m_attrHistoryList = "HistoryList";

	internal const string m_attrHistoryListTitle = "HistoryListTitle";

	internal const string m_attrRequireManagePermission = "RequireManagePermission";

	internal const string m_attrConfiguration = "Configuration";

	internal const string m_attrAssociationData = "AssociationData";

	internal const string m_attrCategoryName = "CategoryName";

	internal const string s_attrContentTypeId = "ContentTypeId";

	internal const string s_attrContentTypeName = "ContentTypeName";

	internal const string s_attrStatusColumnShown = "StatusColumnShown";

	internal const string s_attrInternalNameStatusField = "InternalNameStatusField";

	internal const string s_strWorkflowFormDataNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata";

	public static string RootTag => "WorkflowAssociation";

	public string Name => GetRootAttrVal("Name");

	public string Description => GetRootAttrVal("Description");

	public bool RootWebOnly => GetRootAttrIsTrue("RootWebOnly");

	public Guid BaseTemplateId => new Guid(GetRootAttrVal("BaseTemplateId"));

	public SPWorkflowAssociationCollectionType ParentContentType
	{
		get
		{
			if (!string.IsNullOrEmpty(GetRootAttrVal("ParentContentType")))
			{
				try
				{
					return (SPWorkflowAssociationCollectionType)Enum.Parse(typeof(SPWorkflowAssociationCollectionType), GetRootAttrVal("ParentContentType"));
				}
				catch (ArgumentNullException)
				{
				}
				catch (ArgumentException)
				{
				}
			}
			return SPWorkflowAssociationCollectionType.None;
		}
	}

	public string ParentList => GetRootAttrVal("ParentList");

	public bool ParentWeb
	{
		get
		{
			if (!GetRootAttrIsTrue("ParentWeb"))
			{
				return false;
			}
			return true;
		}
	}

	public string TaskList => GetRootAttrVal("TaskList");

	public string TaskListTitle => GetRootAttrVal("TaskListTitle");

	public string HistoryList => GetRootAttrVal("HistoryList");

	public string HistoryListTitle => GetRootAttrVal("HistoryListTitle");

	public bool StatusColumnShown
	{
		get
		{
			if (!GetRootAttrIsTrue("StatusColumnShown"))
			{
				return false;
			}
			return true;
		}
	}

	public string InternalNameStatusField => GetRootAttrVal("InternalNameStatusField");

	public string RequireManagePermission => GetRootAttrVal("RequireManagePermission");

	public int Configuration => int.Parse(GetRootAttrVal("Configuration"), CultureInfo.InvariantCulture);

	public string AssociationData => GetRootAttrVal("AssociationData");

	public string CategoryName => GetRootAttrVal("CategoryName");

	public string ContentTypeId => GetRootAttrVal("ContentTypeId");

	public string ContentTypeName => GetRootAttrVal("ContentTypeName");

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		Verify.ArgumentNotNullTag(1717908535u, ULSCat.msoulscat_WSS_General, web, "web");
		if (RootWebOnly && !web.IsRootWeb)
		{
			ULS.SendTraceTag(1718513716u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowAssociation {0} in Feature '{1}' was not activated because current web is not the root web.", Name, base.FeatureDefinition.Id.ToString("B"));
			return;
		}
		SPWorkflowTemplate sPWorkflowTemplate = web.WorkflowTemplates.GetTemplateByBaseID(BaseTemplateId);
		if (sPWorkflowTemplate == null)
		{
			sPWorkflowTemplate = GetPrivateTemplateByBaseID(web);
			if (sPWorkflowTemplate == null)
			{
				ULS.SendTraceTag(963993954u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "baseTemplate in activating WorkflowAssociationElement is null. It is not declarative workflow neither code based associate it to list");
				return;
			}
		}
		SPList sPList = web.GetList(GetRelativeListUrl(web, TaskList));
		SPList sPList2 = web.GetList(GetRelativeListUrl(web, HistoryList));
		SPList list = web.GetList(GetRelativeListUrl(web, ParentList));
		SPWorkflowAssociation sPWorkflowAssociation = null;
		string empty = string.Empty;
		if (sPList == null)
		{
			sPList = SPWorkflowAssociation.EnsureTaskList(web, Name, TaskListTitle, Guid.Empty, forceListCreation: true);
		}
		if (sPList != null)
		{
			FixNamespacePrefixes(sPList);
		}
		if (sPList2 == null)
		{
			sPList2 = SPWorkflowAssociation.EnsureHistoryList(web, Name, HistoryListTitle, Guid.Empty, forceListCreation: true);
		}
		switch (ParentContentType)
		{
		case SPWorkflowAssociationCollectionType.List:
			sPWorkflowAssociation = SPWorkflowAssociation.CreateListAssociation(sPWorkflowTemplate, Name, sPList, sPList2, suppressCheckForPrivateBaseTemplate: true);
			if (sPWorkflowAssociation == null)
			{
				empty = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_List"), new object[1] { BaseTemplateId.ToString() });
				ULS.SendTraceTag(963993956u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
				throw new InvalidOperationException(empty);
			}
			ApplyProperties(sPWorkflowAssociation);
			list.WorkflowAssociations.Add(sPWorkflowAssociation);
			break;
		case SPWorkflowAssociationCollectionType.ContentType:
			if (list == null)
			{
				if (!GetAssociationName(web.ContentTypes[ContentTypeName].WorkflowAssociations))
				{
					sPWorkflowAssociation = SPWorkflowAssociation.CreateWebContentTypeAssociation(sPWorkflowTemplate, Name, sPList, sPList2, suppressCheckForPrivateBaseTemplate: true);
					if (sPWorkflowAssociation == null)
					{
						empty = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_List"), new object[1] { BaseTemplateId.ToString() });
						ULS.SendTraceTag(1718777136u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
					}
					else
					{
						ApplyProperties(sPWorkflowAssociation);
						web.ContentTypes[ContentTypeName].WorkflowAssociations.Add(sPWorkflowAssociation);
					}
				}
			}
			else
			{
				if (sPList2 == null || GetAssociationName(list.ContentTypes[ContentTypeName].WorkflowAssociations))
				{
					break;
				}
				sPWorkflowAssociation = SPWorkflowAssociation.CreateListContentTypeAssociation(sPWorkflowTemplate, Name, sPList, sPList2, suppressCheckForPrivateBaseTemplate: true);
				try
				{
					if (ContentTypeName != null && list.ContentTypes[ContentTypeName] != null)
					{
						ApplyProperties(sPWorkflowAssociation);
						list.ContentTypes[ContentTypeName].WorkflowAssociations.Add(sPWorkflowAssociation);
					}
					break;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1718580536u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, ex.ToString());
					break;
				}
			}
			break;
		case SPWorkflowAssociationCollectionType.Web:
			sPWorkflowAssociation = SPWorkflowAssociation.CreateWebAssociation(sPWorkflowTemplate, Name, sPList, sPList2, suppressCheckForPrivateBaseTemplate: true);
			if (sPWorkflowAssociation != null)
			{
				ApplyProperties(sPWorkflowAssociation);
				web.WorkflowAssociations.Add(sPWorkflowAssociation);
			}
			break;
		default:
			empty = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_InvalidContentType"), new object[1] { ParentContentType.ToString() });
			ULS.SendTraceTag(963993957u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
			throw new InvalidOperationException(empty);
		}
	}

	private SPWorkflowTemplate GetPrivateTemplateByBaseID(SPWeb web)
	{
		SPWorkflowTemplate template = null;
		SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.NoCodeWorkflows);
		foreach (SPList item in listsOfTemplate)
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = string.Concat("<Where><Eq><FieldRef Name=\"BaseAssociationGuid\"/><Value Type=\"Text\">{", BaseTemplateId, "}</Value></Eq></Where>");
			sPQuery.MeetingInstanceId = -1;
			sPQuery.ViewAttributes = "Scope=\"Recursive\"";
			sPQuery.RowLimit = 1u;
			SPListItemCollection items = item.GetItems(sPQuery);
			if (items.Count > 0)
			{
				string url = items[0].Url;
				if (string.IsNullOrEmpty(url))
				{
					string text = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_EmptyConfigUrl"), new object[1] { BaseTemplateId.ToString() });
					ULS.SendTraceTag(963993958u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
					throw new InvalidOperationException(text);
				}
				if (items[0][SPBuiltInFieldId.NoCodeVisibility] != null && ((string)items[0][SPBuiltInFieldId.NoCodeVisibility]).Contains("Public"))
				{
					return null;
				}
				if (!SPWorkflowNoCodeSupport.CreateAndAddWorkflowTemplate(web, null, url, out template))
				{
					return null;
				}
				break;
			}
		}
		return template;
	}

	private SPWorkflowTemplate GetTemplateByBaseID(Guid baseTemplateId, SPWorkflowTemplateCollection m_templates)
	{
		HybridDictionary hybridDictionary = new HybridDictionary();
		foreach (SPWorkflowTemplate m_template in m_templates)
		{
			if (hybridDictionary.Contains(m_template.TemplateIdSet.BaseId))
			{
				hybridDictionary.Remove(m_template.TemplateIdSet.BaseId);
			}
			hybridDictionary.Add(m_template.TemplateIdSet.BaseId, m_template);
		}
		return (SPWorkflowTemplate)hybridDictionary[baseTemplateId];
	}

	private string GetRelativeListUrl(SPWeb web, string webrelativeListUrl)
	{
		if (web.ServerRelativeUrl == "/")
		{
			return web.ServerRelativeUrl + webrelativeListUrl;
		}
		return web.ServerRelativeUrl + "/" + webrelativeListUrl;
	}

	private void ApplyProperties(SPWorkflowAssociation workAssoc)
	{
		workAssoc.ConfigurationForWSP = Configuration;
		workAssoc.StatusColumnShown = StatusColumnShown;
		workAssoc.InternalNameStatusField = InternalNameStatusField;
		workAssoc.AssociationData = AssociationData;
		try
		{
			workAssoc.PermissionsManual = (SPBasePermissions)Enum.Parse(typeof(SPBasePermissions), RequireManagePermission);
		}
		catch (ArgumentNullException)
		{
		}
		catch (ArgumentException)
		{
		}
		workAssoc.Update();
	}

	private bool GetAssociationName(SPWorkflowAssociationCollection workflowAssociationCollection)
	{
		foreach (SPWorkflowAssociation item in workflowAssociationCollection)
		{
			if (item.Name == Name)
			{
				return true;
			}
		}
		return false;
	}

	private void FixNamespacePrefixes(SPList list)
	{
		if (list == null)
		{
			return;
		}
		foreach (SPContentType contentType in list.ContentTypes)
		{
			if (!contentType.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				continue;
			}
			string text = contentType.XmlDocuments["http://schemas.microsoft.com/sharepoint/v4/workflow/formdata"];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wfd", "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/wfd:WorkflowFormData", xmlNamespaceManager);
			if (xmlNode == null || xmlNode.SelectSingleNode("wfd:myFields", xmlNamespaceManager) == null)
			{
				continue;
			}
			using StringReader input = new StringReader(text);
			using XmlTextReader xmlTextReader2 = new XmlTextReader(input);
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			using StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			try
			{
				while (xmlTextReader2.Read())
				{
					if (xmlTextReader2.Depth == 0)
					{
						continue;
					}
					switch (xmlTextReader2.NodeType)
					{
					case XmlNodeType.Element:
					{
						string text2 = string.Empty;
						if (xmlTextReader2.Depth <= 2)
						{
							text2 = "dfs:";
						}
						else if (xmlTextReader2.Depth <= 4)
						{
							text2 = "d:";
						}
						xmlTextWriter.WriteStartElement(text2 + xmlTextReader2.Name);
						xmlTextWriter.WriteAttributes(xmlTextReader2, defattr: false);
						if (xmlTextReader2.IsEmptyElement)
						{
							xmlTextWriter.WriteEndElement();
						}
						break;
					}
					case XmlNodeType.Text:
						xmlTextWriter.WriteRaw(xmlTextReader2.Value);
						break;
					case XmlNodeType.EndElement:
						xmlTextWriter.WriteEndElement();
						break;
					}
				}
			}
			finally
			{
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
			}
			contentType.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v4/workflow/formdata");
			xmlNode.InnerXml = stringWriter.ToString();
			contentType.XmlDocuments.Add(xmlDocument);
			contentType.Update();
		}
	}
}
