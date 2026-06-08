using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListTemplateCollection", ServerTypeId = "23748d10-16a1-4946-a38b-98fdec0e0ec8", CollectionIndexerMethodClientName = "GetByName", CollectionChildItemType = typeof(SPListTemplate), SampleUrl = "{apiroot}/web/ListTemplates")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPListTemplateCollection : SPBaseCollection
{
	private SPWeb m_Web;

	private int m_iCount;

	private object[,] m_arrListTempSchema;

	private ArrayList m_Templates;

	internal override bool IsDirty => false;

	public SPWeb Web => m_Web;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_iCount;
		}
	}

	public string SchemaXml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer(8192);
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	public SPListTemplate this[int iIndex]
	{
		get
		{
			if (m_arrListTempSchema == null)
			{
				return (SPListTemplate)m_Templates[iIndex];
			}
			return GetSPListTemplate(iIndex);
		}
	}

	public SPListTemplate this[[ClientCallableParameter(Name = "name")] string strName]
	{
		[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			for (int i = 0; i < Count; i++)
			{
				string text = null;
				if (m_arrListTempSchema != null)
				{
					text = (string)m_arrListTempSchema[2, i];
				}
				else
				{
					if (m_Templates == null)
					{
						throw new ArgumentException();
					}
					SPListTemplate sPListTemplate = (SPListTemplate)m_Templates[i];
					if (sPListTemplate != null)
					{
						text = sPListTemplate.Name;
					}
				}
				if (text == strName)
				{
					return this[i];
				}
			}
			throw new ArgumentException();
		}
	}

	internal SPListTemplateCollection()
	{
	}

	internal SPListTemplateCollection(SPWeb web)
	{
		m_Web = web;
		InitTemplates();
	}

	internal SPListTemplateCollection(SPListItemCollection customTemplates, SPWeb web)
	{
		m_Web = customTemplates.List.Lists.Web;
		m_Templates = new ArrayList();
		uint language = web.Language;
		int webTemplateId = web.WebTemplateId;
		SPListTemplateCollection listTemplates = web.ListTemplates;
		HybridDictionary hybridDictionary = new HybridDictionary(listTemplates.Count);
		foreach (SPListTemplate item in listTemplates)
		{
			string key = Convert.ToString((int)item.Type, CultureInfo.InvariantCulture);
			try
			{
				if (!hybridDictionary.Contains(key))
				{
					int num = 0;
					if (item.UseRootFolderForNavigation)
					{
						num |= 0x10;
					}
					if (item.OnQuickLaunch)
					{
						num |= 8;
					}
					if (item.AllowsFolderCreation)
					{
						num |= 4;
					}
					if (item.Hidden)
					{
						num |= 2;
					}
					if (item.Unique)
					{
						num |= 1;
					}
					string value = item.ImageUrl + "|" + num.ToString(CultureInfo.InvariantCulture);
					hybridDictionary.Add(key, value);
				}
			}
			catch
			{
			}
		}
		foreach (SPListItem customTemplate in customTemplates)
		{
			try
			{
				Guid guid = Guid.Empty;
				if (language != 0 && language != Convert.ToUInt32(customTemplate.GetValue("Language")))
				{
					continue;
				}
				int num2 = Convert.ToInt32(customTemplate.GetValue("TemplateID"));
				bool flag = false;
				int num3 = 2;
				object value2 = customTemplate.GetValue("MajorVersion");
				if (value2 != null)
				{
					try
					{
						num3 = Convert.ToInt32(value2);
					}
					catch (InvalidCastException)
					{
					}
				}
				if (num3 >= 3)
				{
					string text = customTemplate.GetValue("FeatureID") as string;
					if (string.IsNullOrEmpty(text))
					{
						flag = webTemplateId == num2;
					}
					else
					{
						guid = new Guid(text);
						flag = web.Features[guid] != null || web.Site.Features[guid] != null;
					}
				}
				if (flag)
				{
					object value3 = customTemplate.GetValue("TemplateType");
					string key2 = Convert.ToString(value3, CultureInfo.InvariantCulture);
					string text2 = Convert.ToString(hybridDictionary[key2], CultureInfo.InvariantCulture);
					string[] array = text2.Split('|');
					string imageUrl = array[0];
					int num4 = int.Parse(array[1], CultureInfo.InvariantCulture);
					bool useRootFolderForNav = (num4 & 0x10) == 16;
					bool onQuickLaunch = (num4 & 8) == 8;
					bool allowsfoldercreation = (num4 & 4) == 4;
					bool hidden = (num4 & 2) == 2;
					bool unique = (num4 & 1) == 1;
					Convert.ToInt32(value3);
					SPBaseType baseType = (SPBaseType)Convert.ToInt32(customTemplate.GetValue("BaseType"));
					SPListTemplateType sPListTemplateType = (SPListTemplateType)Convert.ToInt32(value3);
					SPListCategoryType categoryType = defaultCategoryType(sPListTemplateType, baseType);
					SPListTemplate value4 = new SPListTemplate(m_Web, (string)customTemplate.GetValue("TemplateTitle"), customTemplate.File.Name, (string)customTemplate.GetValue("TemplateDescription"), baseType, guid, sPListTemplateType, imageUrl, hidden, unique, onQuickLaunch, useRootFolderForNav, allowsfoldercreation, null, null, isCustomTemplate: true, null, null, categoryType, null);
					m_Templates.Add(value4);
				}
				m_iCount = m_Templates.Count;
			}
			catch (Exception)
			{
			}
		}
	}

	internal void GetSchemaXml(XmlTextWriter xml)
	{
		if (m_arrListTempSchema != null)
		{
			xml.WriteStartElement("ListTemplates");
			for (int i = 0; i < Count; i++)
			{
				xml.WriteRaw((string)m_arrListTempSchema[17, i]);
			}
			xml.WriteEndElement();
		}
	}

	private void InitTemplates()
	{
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		m_Web.Request.GetListTemplates(m_Web.Url, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
		m_arrListTempSchema = sP2DSafeArrayWriter.DataArray;
		m_iCount = sP2DSafeArrayWriter.RowCount;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	internal SPListTemplate FindServerTemplate(Guid featureId, int templateType)
	{
		SPListTemplate result = null;
		if (m_arrListTempSchema != null)
		{
			for (int i = 0; i < Count; i++)
			{
				SPListTemplate sPListTemplate = GetSPListTemplate(i);
				if (sPListTemplate != null && sPListTemplate.FeatureId == featureId && sPListTemplate.Type == (SPListTemplateType)templateType)
				{
					result = sPListTemplate;
					break;
				}
			}
			return result;
		}
		throw new ArgumentException();
	}

	private SPListTemplate GetSPListTemplate(int iIndex)
	{
		if (iIndex < 0 || iIndex >= Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		string name = (string)m_arrListTempSchema[2, iIndex];
		string internalName = (string)m_arrListTempSchema[1, iIndex];
		string description = (string)m_arrListTempSchema[0, iIndex];
		string text = (string)m_arrListTempSchema[6, iIndex];
		SPBaseType baseType = ((text != null) ? ((SPBaseType)Convert.ToInt32(text)) : SPBaseType.UnspecifiedBaseType);
		string text2 = (string)m_arrListTempSchema[4, iIndex];
		Guid featidTemplate = ((!string.IsNullOrEmpty(text2)) ? new Guid(text2) : Guid.Empty);
		string text3 = (string)m_arrListTempSchema[5, iIndex];
		SPListTemplateType sPListTemplateType = ((text3 != null) ? ((SPListTemplateType)Convert.ToInt32(text3)) : SPListTemplateType.InvalidType);
		string imageUrl = (string)m_arrListTempSchema[3, iIndex];
		string text4 = (string)m_arrListTempSchema[7, iIndex];
		bool hidden = text4 == "TRUE";
		string text5 = (string)m_arrListTempSchema[8, iIndex];
		bool unique = text5 == "TRUE";
		string text6 = (string)m_arrListTempSchema[9, iIndex];
		bool onQuickLaunch = text6 == "TRUE";
		string text7 = (string)m_arrListTempSchema[10, iIndex];
		bool useRootFolderForNav = text7 == "TRUE";
		string text8 = (string)m_arrListTempSchema[11, iIndex];
		bool allowsfoldercreation = text8 != "FALSE";
		string newPage = (string)m_arrListTempSchema[12, iIndex];
		string editPage = (string)m_arrListTempSchema[13, iIndex];
		string fullXml = (string)m_arrListTempSchema[17, iIndex];
		string documentTemplate = (string)m_arrListTempSchema[15, iIndex];
		string categoryName = (string)m_arrListTempSchema[14, iIndex];
		SPListCategoryType categoryType = categoryTypeFromCategoryName(categoryName, sPListTemplateType, baseType);
		string syncType = (string)m_arrListTempSchema[16, iIndex];
		return new SPListTemplate(m_Web, name, internalName, description, baseType, featidTemplate, sPListTemplateType, imageUrl, hidden, unique, onQuickLaunch, useRootFolderForNav, allowsfoldercreation, fullXml, documentTemplate, isCustomTemplate: false, newPage, editPage, categoryType, syncType);
	}

	private static SPListCategoryType categoryTypeFromCategoryName(string categoryName, SPListTemplateType templateType, SPBaseType baseType)
	{
		if (string.IsNullOrEmpty(categoryName))
		{
			return defaultCategoryType(templateType, baseType);
		}
		if (categoryName.Equals("Libraries", StringComparison.OrdinalIgnoreCase))
		{
			return SPListCategoryType.Libraries;
		}
		if (categoryName.Equals("Communications", StringComparison.OrdinalIgnoreCase))
		{
			return SPListCategoryType.Communications;
		}
		if (categoryName.Equals("Tracking", StringComparison.OrdinalIgnoreCase))
		{
			return SPListCategoryType.Tracking;
		}
		return SPListCategoryType.CustomLists;
	}

	private static SPListCategoryType defaultCategoryType(SPListTemplateType templateType, SPBaseType baseType)
	{
		switch (templateType)
		{
		case SPListTemplateType.DocumentLibrary:
		case SPListTemplateType.PictureLibrary:
		case SPListTemplateType.XMLForm:
		case SPListTemplateType.WebPageLibrary:
			return SPListCategoryType.Libraries;
		case SPListTemplateType.Announcements:
		case SPListTemplateType.Contacts:
		case SPListTemplateType.DiscussionBoard:
			return SPListCategoryType.Communications;
		case SPListTemplateType.Survey:
		case SPListTemplateType.Links:
		case SPListTemplateType.Events:
		case SPListTemplateType.Tasks:
		case SPListTemplateType.WorkflowProcess:
		case SPListTemplateType.GanttTasks:
		case SPListTemplateType.TasksWithTimelineAndHierarchy:
		case SPListTemplateType.Agenda:
		case SPListTemplateType.IssueTracking:
			return SPListCategoryType.Tracking;
		default:
			return defaultCategoryType(baseType);
		}
	}

	private static SPListCategoryType defaultCategoryType(SPBaseType baseType)
	{
		switch (baseType)
		{
		case SPBaseType.DocumentLibrary:
			return SPListCategoryType.Libraries;
		case SPBaseType.DiscussionBoard:
			return SPListCategoryType.Communications;
		case SPBaseType.Survey:
		case SPBaseType.Issue:
			return SPListCategoryType.Tracking;
		default:
			return SPListCategoryType.CustomLists;
		}
	}
}
