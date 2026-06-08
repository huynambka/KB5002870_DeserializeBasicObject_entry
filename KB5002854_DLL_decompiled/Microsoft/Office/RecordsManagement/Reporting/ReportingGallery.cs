using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.DLC.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

public class ReportingGallery
{
	internal enum Fields
	{
		ReportName,
		Description,
		IconUrl,
		TemplateId,
		Category,
		Subcategory,
		Locale,
		QueryAssembly,
		QueryClass,
		QueryBuilder,
		InjectionAssembly,
		InjectionClass,
		HttpContentType,
		DefaultQuery,
		DefaultInjectionParameters,
		Max
	}

	internal const string s_strWebPropTemplateListGuid = "_ReportingGalleryTemplateID";

	internal const string s_strWebPropMetadataListGuid = "_ReportingGalleryMetadataID";

	private SPWeb m_web;

	private SPList m_listTemplates;

	private SPList m_listMetadata;

	private List<GhostExcelTemplateReport> m_ghostedReports;

	private static string[] m_rgstrInternalNames = new string[15]
	{
		"_dlc_Reporting_ReportName", "_dlc_Reporting_Description", "_dlc_Reporting_IconUrl", "_dlc_Reporting_TemplateId", "_dlc_Reporting_Category", "_dlc_Reporting_Subcategory", "_dlc_Reporting_Locale", "_dlc_Reporting_QueryAssembly", "_dlc_Reporting_QueryClass", "_dlc_Reporting_QueryBuilder",
		"_dlc_Reporting_InjectionAssembly", "_dlc_Reporting_InjectionClass", "_dlc_Reporting_HttpContentType", "_dlc_Reporting_DefaultQuery", "_dlc_Reporting_DefaultInjectionParameters"
	};

	internal static Guid[] m_rgguidFieldIds = new Guid[15]
	{
		new Guid("{D7F2AC0E-0B2B-4f27-B82F-BB3332ABC474}"),
		new Guid("{C36D6CBB-7E01-4309-89F0-FD785DA09C4F}"),
		new Guid("{23CD9814-7953-4371-A538-083C7A8F003A}"),
		new Guid("{5C2FF3F3-8D98-4879-ABD4-1CEBEECD60AA}"),
		new Guid("{E5FFC234-55EB-4bed-9780-D90DF3AA412B}"),
		new Guid("{297D020D-9F6B-4fa7-A00F-A64AD3835AAD}"),
		new Guid("{4230A3AB-CE44-4bf1-83FE-C0EB5B7FCC63}"),
		new Guid("{75E5DC59-F02F-4f65-B828-011EEC181264}"),
		new Guid("{50A36063-CB6B-4125-8093-7F9A94C2BCAA}"),
		new Guid("{8AD4593D-389A-4c63-85DD-C824A37108BC}"),
		new Guid("{9E4E189E-03C0-48b6-BA35-80C1F763B4B3}"),
		new Guid("{BD68AD6B-ECC3-4584-86F5-584F266ED080}"),
		new Guid("{36CCA51A-95E7-4b98-AB9E-46BBBDEA71A3}"),
		new Guid("{801E3340-827A-468b-8BBD-9451ED355276}"),
		new Guid("{90F75FFC-7D83-4d20-809F-B619B8308716}")
	};

	private bool Ghosted
	{
		get
		{
			if (m_listMetadata != null)
			{
				return m_listTemplates == null;
			}
			return true;
		}
	}

	internal SPWeb Web => m_web;

	private static SPFieldType[] GetFieldTypeInformation()
	{
		return (SPFieldType[])(object)new SPFieldType[15]
		{
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)14,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)1,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)2,
			(SPFieldType)3,
			(SPFieldType)3
		};
	}

	private static bool[] GetFieldRequiredInformation()
	{
		return new bool[15]
		{
			true, true, false, true, true, true, true, true, true, false,
			true, true, true, false, false
		};
	}

	private static string[] GetFieldNames()
	{
		return new string[15]
		{
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_ReportName),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_Description),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_IconUrl),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_TemplateId),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_Category),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_Subcategory),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_Locale),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_QueryAssembly),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_QueryClass),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_QueryBuilder),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_InjectionAssembly),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_InjectionClass),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_HttpContentType),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_DefaultQuery),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnName_DefaultInjectionParameters)
		};
	}

	private static string[] GetFieldDescriptions()
	{
		return new string[15]
		{
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_ReportName),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_Description),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_IconUrl),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_TemplateId),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_Category),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_Subcategory),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_Locale),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_QueryAssembly),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_QueryClass),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_QueryBuilder),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_InjectionAssembly),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_InjectionClass),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_HttpContentType),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_DefaultQuery),
			Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_MetadataListColumnDescription_DefaultInjectionParameters)
		};
	}

	private void ReportingGalleryConstructor(SPWeb web)
	{
		m_web = web;
		if (m_web.Site.CompatibilityLevel < 15)
		{
			GetSupportingLists(m_web, fThrowIfNotFound: false, out m_listMetadata, out m_listTemplates);
			if (Ghosted)
			{
				m_listMetadata = (m_listTemplates = null);
			}
		}
		m_ghostedReports = new List<GhostExcelTemplateReport>();
		ReportingFeatureReceiver.AddOOBReports(this);
	}

	private static void GetSupportingLists(SPWeb web, bool fThrowIfNotFound, out SPList listMetadata, out SPList listTemplates)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		web.Lists.IncludeRootFolder = true;
		listMetadata = Utility.UniqueListManager.GetList("_ReportingGalleryMetadataID", web, fThrowIfNotFound, PolicyResourceManager.Ids.Reporting_MetadataListErrorNotFound);
		listTemplates = Utility.UniqueListManager.GetList("_ReportingGalleryTemplateID", web, fThrowIfNotFound, PolicyResourceManager.Ids.Reporting_TemplateListErrorNotFound);
	}

	public static bool HasReportingGallery(SPWeb web)
	{
		GetSupportingLists(web, fThrowIfNotFound: false, out var listMetadata, out var listTemplates);
		if (listMetadata != null)
		{
			return listTemplates != null;
		}
		return false;
	}

	internal ReportingGallery(SPWeb web)
	{
		ReportingGalleryConstructor(web);
	}

	public ReportingGallery(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		ReportingGalleryConstructor(site.RootWeb);
	}

	public static ReportingGallery ProvisionGallery(SPWeb web)
	{
		ReportingGallery reportingGallery = new ReportingGallery(web);
		reportingGallery.ProvisionGallery();
		return reportingGallery;
	}

	private void ProvisionGallery()
	{
		SPWeb web = m_web;
		CultureUtility.RunWithWebCulture(web, delegate
		{
			Utility.UniqueListManager.EnsureSetupList("_ReportingGalleryTemplateID", web, "$Resources:dlccore, Reporting_TemplateListTitle;", "$Resources:dlccore, Reporting_TemplateListDescription;", EcmCommonUrls.Id.ReportTemplatesLib, (SPListTemplateType)101, fOnQuickLaunch: false, fHidden: true);
			SPList val = Utility.UniqueListManager.EnsureSetupList("_ReportingGalleryMetadataID", web, "$Resources:dlccore, Reporting_MetadataListTitle;", "$Resources:dlccore, Reporting_MetadataListDescription;", EcmCommonUrls.Id.ReportMetadata, (SPListTemplateType)100, fOnQuickLaunch: false, fHidden: true);
			string[] fieldNames = GetFieldNames();
			string[] fieldDescriptions = GetFieldDescriptions();
			bool[] fieldRequiredInformation = GetFieldRequiredInformation();
			SPFieldType[] fieldTypeInformation = GetFieldTypeInformation();
			SPContentType ct = val.ContentTypes[0];
			for (int i = 0; i < 15; i++)
			{
				Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(ct, fieldNames[i], m_rgstrInternalNames[i], m_rgguidFieldIds[i], fieldDescriptions[i], fieldTypeInformation[i], fieldRequiredInformation[i], fReadOnly: false, fSealed: true);
			}
			Utility.EnsureSetupListDefaultView(val, m_rgguidFieldIds);
		});
		GetSupportingLists(m_web, fThrowIfNotFound: true, out m_listMetadata, out m_listTemplates);
	}

	public void Delete()
	{
		SPWeb parentWeb = m_listTemplates.ParentWeb;
		Delete(parentWeb, fThrowIfNotFound: false);
		m_listTemplates = null;
		m_listMetadata = null;
	}

	public static void Delete(SPWeb web, bool fThrowIfNotFound)
	{
		Utility.UniqueListManager.DeleteList("_ReportingGalleryMetadataID", web, fThrowIfNotFound, PolicyResourceManager.Ids.Reporting_MetadataListErrorNotFound);
		Utility.UniqueListManager.DeleteList("_ReportingGalleryTemplateID", web, fThrowIfNotFound, PolicyResourceManager.Ids.Reporting_TemplateListErrorNotFound);
	}

	public void RemoveGalleryItem(string name, string category, string subcategory, CultureInfo locale, bool fRemoveTemplate)
	{
		SPListItem val = null;
		try
		{
			val = GetGalleryItem(name, category, subcategory, locale);
		}
		catch
		{
		}
		if (val == null)
		{
			return;
		}
		if (fRemoveTemplate)
		{
			try
			{
				SPListItem template = GetTemplate(new Guid(val[m_rgguidFieldIds[3]].ToString()));
				if (template != null)
				{
					((SPItem)template).Delete();
				}
			}
			catch
			{
			}
		}
		((SPItem)val).Delete();
	}

	public Report AddGalleryConfiguration(string name, string category, string subcategory, CultureInfo locale, string queryAssembly, string queryClass, Hashtable defaultQuery, string queryBuilder, string injectionAssembly, string injectionClass, Hashtable defaultInjectionParameters, string iconUrl, string httpContentType, string description, Guid templateId)
	{
		SPFile file = m_listTemplates.GetItemByUniqueId(templateId).File;
		return AddGalleryConfiguration(name, category, subcategory, locale, queryAssembly, queryClass, defaultQuery, queryBuilder, injectionAssembly, injectionClass, defaultInjectionParameters, iconUrl, httpContentType, description, file);
	}

	public Report AddGalleryItem(string name, string category, string subcategory, CultureInfo locale, string queryAssembly, string queryClass, Hashtable defaultQuery, string queryBuilder, string injectionAssembly, string injectionClass, Hashtable defaultInjectionParameters, string iconUrl, string httpContentType, string description, string templateName, byte[] template)
	{
		if (string.IsNullOrEmpty(templateName) || template == null)
		{
			throw new ArgumentException();
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(templateName);
		string extension = Path.GetExtension(templateName);
		string text = Path.GetFileName(templateName);
		int num = 1;
		bool flag = true;
		do
		{
			flag = true;
			SPFile fileInFolder = GetFileInFolder(m_listTemplates.RootFolder, text);
			if (fileInFolder != null && fileInFolder.Exists)
			{
				text = fileNameWithoutExtension + num.ToString(CultureInfo.InvariantCulture) + extension;
				num++;
				flag = false;
			}
		}
		while (!flag && (long)num <= 200L);
		if (flag)
		{
			SPFile val = GetFileInFolder(m_listTemplates.RootFolder, text);
			if (val == null)
			{
				val = m_listTemplates.RootFolder.Files.Add(text, template, false);
				ULS.SendTraceTag(930444655u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "AddGalleryItem Succeeded: Template was created at {0}", val.Url);
			}
			return AddGalleryConfiguration(name, category, subcategory, locale, queryAssembly, queryClass, defaultQuery, queryBuilder, injectionAssembly, injectionClass, defaultInjectionParameters, iconUrl, httpContentType, description, val);
		}
		ULS.SendTraceTag(930444656u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "AddGalleryItem failed: Could not find a unique template name starting with {0}", fileNameWithoutExtension);
		return null;
	}

	protected Report AddGalleryConfiguration(string name, string category, string subcategory, CultureInfo locale, string queryAssembly, string queryClass, Hashtable defaultQuery, string queryBuilder, string injectionAssembly, string injectionClass, Hashtable defaultInjectionParameters, string iconUrl, string httpContentType, string description, SPFile fileTemplate)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(category))
		{
			throw new ArgumentNullException("category");
		}
		if (string.IsNullOrEmpty(subcategory))
		{
			throw new ArgumentNullException("subcategory");
		}
		if (locale == null)
		{
			throw new ArgumentNullException("locale");
		}
		if (string.IsNullOrEmpty(queryAssembly))
		{
			throw new ArgumentNullException("queryClass");
		}
		if (string.IsNullOrEmpty(queryClass))
		{
			throw new ArgumentNullException("queryClass");
		}
		if (string.IsNullOrEmpty(injectionAssembly))
		{
			throw new ArgumentNullException("injectionAssembly");
		}
		if (string.IsNullOrEmpty(injectionClass))
		{
			throw new ArgumentNullException("injectionClass");
		}
		if (!string.IsNullOrEmpty(iconUrl) && !SPUrlUtility.IsUrlRelative(iconUrl))
		{
			throw new ArgumentException("iconUrl should be a relative URL.");
		}
		if (fileTemplate == null)
		{
			throw new ArgumentNullException("fileTemplate");
		}
		SPListItem val = m_listMetadata.AddItem();
		val[m_rgguidFieldIds[0]] = name;
		val[m_rgguidFieldIds[1]] = description;
		val[m_rgguidFieldIds[2]] = ((!string.IsNullOrEmpty(iconUrl)) ? iconUrl : fileTemplate.IconUrl);
		val[m_rgguidFieldIds[3]] = fileTemplate.Item.UniqueId;
		val[m_rgguidFieldIds[4]] = category;
		val[m_rgguidFieldIds[5]] = subcategory;
		val[m_rgguidFieldIds[6]] = locale.LCID;
		val[m_rgguidFieldIds[13]] = SerializeQuery(defaultQuery);
		val[m_rgguidFieldIds[7]] = queryAssembly;
		val[m_rgguidFieldIds[8]] = queryClass;
		val[m_rgguidFieldIds[9]] = queryBuilder;
		val[m_rgguidFieldIds[14]] = SerializeInjectionParameters(defaultInjectionParameters);
		val[m_rgguidFieldIds[10]] = injectionAssembly;
		val[m_rgguidFieldIds[11]] = injectionClass;
		val[m_rgguidFieldIds[12]] = ((!string.IsNullOrEmpty(httpContentType)) ? httpContentType : "text/html");
		((SPItem)val).Update();
		return new Report(this, val);
	}

	internal ReportBase AddGhostedGalleryItem(Guid id, string name, string category, string subcategory, string description, string queryClass, Hashtable defaultQuery, string queryBuilder, string injectionClass, Hashtable defaultInjectionParams, string templateName)
	{
		GhostExcelTemplateReport ghostExcelTemplateReport = new GhostExcelTemplateReport(this, id, name, category, subcategory, description, templateName, queryClass, injectionClass, queryBuilder, defaultQuery, defaultInjectionParams);
		m_ghostedReports.Add(ghostExcelTemplateReport);
		return ghostExcelTemplateReport;
	}

	public static string SerializeQuery(Hashtable query)
	{
		return SerializeHashtable(query);
	}

	public static Hashtable DeserializeQuery(string strQuery)
	{
		return DeserializeHashtable(strQuery);
	}

	internal static string SerializeInjectionParameters(Hashtable injectionParameters)
	{
		return SerializeHashtable(injectionParameters);
	}

	internal static Hashtable DeserializeInjectionParameters(string strInjectionParameters)
	{
		return DeserializeHashtable(strInjectionParameters);
	}

	private static SPFile GetFileInFolder(SPFolder folder, string fileUrl)
	{
		SPFile val = null;
		try
		{
			return ContentIterator.GetFileInFolder(folder, fileUrl);
		}
		catch (SPException)
		{
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	private static string SerializeHashtable(Hashtable ht)
	{
		string result = "";
		if (ht != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			try
			{
				binaryFormatter.Serialize(memoryStream, ht);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1952608623u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Can not serialize the hashtable. Error:\n\n{0}", ex.Message);
			}
			xmlTextWriter.WriteBase64(memoryStream.GetBuffer(), 0, (int)memoryStream.Position);
			memoryStream.Close();
			xmlTextWriter.Close();
			result = stringBuilder.ToString();
		}
		return result;
	}

	private static Hashtable DeserializeHashtable(string strHt)
	{
		Hashtable result = null;
		if (!string.IsNullOrEmpty(strHt))
		{
			MemoryStream memoryStream = new MemoryStream(5000);
			int num = 100;
			byte[] array = new byte[num];
			strHt = string.Format(CultureInfo.InvariantCulture, "<QueryRoot>{0}</QueryRoot>", new object[1] { strHt });
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strHt));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.Read();
			if (xmlTextReader.Name == "QueryRoot")
			{
				for (int num2 = xmlTextReader.ReadBase64(array, 0, num); num2 != 0; num2 = xmlTextReader.ReadBase64(array, 0, num))
				{
					memoryStream.Write(array, 0, num2);
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				Type[] array2 = new Type[16]
				{
					typeof(Hashtable),
					typeof(bool),
					typeof(byte),
					typeof(sbyte),
					typeof(char),
					typeof(decimal),
					typeof(double),
					typeof(float),
					typeof(int),
					typeof(uint),
					typeof(long),
					typeof(ulong),
					typeof(short),
					typeof(ushort),
					typeof(string),
					typeof(Guid)
				};
				if (SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(memoryStream, array2, allowAllEnums: true, null, "DeserializeHashtable"))
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<Hashtable>("Deserialize hash table", array2);
					try
					{
						result = (Hashtable)binaryFormatter.Deserialize(memoryStream);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1952608624u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Can not deserialize the hashtable. Error:\n\n{0}", ex.Message);
					}
				}
				else
				{
					ULS.SendTraceTag(4468808u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Unexpected types found in serialized blob, so will not attempt deserialization.");
				}
				memoryStream.Close();
				xmlTextReader.Close();
			}
		}
		return result;
	}

	public bool ReportExists(string name, string category, string subcategory, CultureInfo locale)
	{
		ReportBase reportByCategoryAndName = GetReportByCategoryAndName(name, category, subcategory, locale);
		return reportByCategoryAndName != null;
	}

	internal ReportBase GetReportById(Guid reportId)
	{
		SPListItem galleryItem = GetGalleryItem(reportId);
		if (galleryItem != null)
		{
			return new Report(this, galleryItem);
		}
		return GetGhostedReportById(reportId);
	}

	internal GhostExcelTemplateReport GetGhostedReportById(Guid reportId)
	{
		foreach (GhostExcelTemplateReport ghostedReport in m_ghostedReports)
		{
			if (ghostedReport.Id == reportId)
			{
				return ghostedReport;
			}
		}
		return null;
	}

	internal SPListItem GetGalleryItem(Guid reportId)
	{
		if (Ghosted)
		{
			return null;
		}
		try
		{
			return m_listMetadata.GetItemByUniqueId(reportId);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal ReportBase GetReportByCategoryAndName(string name, string category, string subcategory, CultureInfo locale)
	{
		SPListItem galleryItem = GetGalleryItem(name, category, subcategory, locale);
		if (galleryItem != null)
		{
			return new Report(this, galleryItem);
		}
		return GetGhostedReportByCategoryAndName(name, category, subcategory);
	}

	internal GhostExcelTemplateReport GetGhostedReportByCategoryAndName(string name, string category, string subcategory)
	{
		foreach (GhostExcelTemplateReport ghostedReport in m_ghostedReports)
		{
			if (string.Equals(ghostedReport.Category, category, StringComparison.Ordinal) && string.Equals(ghostedReport.Subcategory, subcategory, StringComparison.Ordinal) && string.Equals(ghostedReport.ReportName, name, StringComparison.Ordinal))
			{
				return ghostedReport;
			}
		}
		return null;
	}

	internal SPListItem GetGalleryItem(string name, string category, string subcategory, CultureInfo locale)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (Ghosted)
		{
			return null;
		}
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><And><And><Eq><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Eq><Eq><FieldRef Name=\"{2}\"/><Value Type=\"Text\">{3}</Value></Eq></And><Eq><FieldRef Name=\"{4}\"/><Value Type=\"Text\">{5}</Value></Eq></And><Or><Eq><FieldRef Name=\"{6}\"/><Value Type=\"Integer\">{7}</Value></Eq><Eq><FieldRef Name=\"{8}\"/><Value Type=\"Integer\">{9}</Value></Eq></Or></And></Where>", m_rgguidFieldIds[0], name, m_rgguidFieldIds[4], category, m_rgguidFieldIds[5], subcategory, m_rgguidFieldIds[6], locale.LCID, m_rgguidFieldIds[6], CultureInfo.InvariantCulture.LCID);
		val.RowLimit = 1u;
		SPListItemCollection items = m_listMetadata.GetItems(val);
		if (items == null || ((SPBaseCollection)items).Count <= 0)
		{
			return null;
		}
		return items[0];
	}

	internal SPListItem GetTemplate(Guid templateId)
	{
		if (Ghosted)
		{
			throw new InvalidOperationException();
		}
		return m_listTemplates.GetItemByUniqueId(templateId);
	}

	public SortedList GetReportsByCategory(string category, CultureInfo locale)
	{
		SortedList sortedList = GetReportsByCategoryUnghosted(category, locale);
		if (sortedList == null || sortedList.Count == 0)
		{
			sortedList = GetGhostedReportsByCategory(category);
		}
		return sortedList;
	}

	private SortedList GetGhostedReportsByCategory(string category)
	{
		SortedList sortedList = new SortedList();
		foreach (GhostExcelTemplateReport ghostedReport in m_ghostedReports)
		{
			if (string.Equals(ghostedReport.Category, category, StringComparison.Ordinal))
			{
				SortedList sortedList2 = (SortedList)sortedList[ghostedReport.Subcategory];
				if (sortedList2 == null)
				{
					sortedList2 = new SortedList();
					sortedList[ghostedReport.Subcategory] = sortedList2;
				}
				sortedList2[ghostedReport.ReportName] = new Report(ghostedReport);
			}
		}
		return sortedList;
	}

	internal SortedList GetReportsByCategoryUnghosted(string category, CultureInfo locale)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (Ghosted)
		{
			return null;
		}
		if (string.IsNullOrEmpty(category))
		{
			throw new ArgumentNullException("caetgory");
		}
		if (locale == null)
		{
			throw new ArgumentNullException("locale");
		}
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><Eq><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Eq><Or><Eq><FieldRef Name=\"{2}\"/><Value Type=\"Integer\">{3}</Value></Eq><Eq><FieldRef Name=\"{4}\"/><Value Type=\"Integer\">{5}</Value></Eq></Or></And></Where>", m_rgguidFieldIds[4], category, m_rgguidFieldIds[6], locale.LCID, m_rgguidFieldIds[6], CultureInfo.InvariantCulture.LCID);
		SortedList slReturn = null;
		ContentIterator ci = new ContentIterator();
		ci.ProcessListItems(m_listMetadata, val, delegate(SPListItemCollection items)
		{
			if (((SPBaseCollection)items).Count > 0)
			{
				if (slReturn == null)
				{
					slReturn = new SortedList();
				}
				SortedList slCurSubcategory = null;
				Report reportCur = null;
				string strCurReportName = null;
				string strCurSubcategory = null;
				ci.ProcessItems(items, delegate(SPListItem item)
				{
					reportCur = new Report(this, item);
					strCurReportName = reportCur.ReportName;
					strCurSubcategory = reportCur.Subcategory;
					if (slReturn.Contains(strCurSubcategory))
					{
						slCurSubcategory = slReturn[strCurSubcategory] as SortedList;
					}
					else
					{
						slCurSubcategory = new SortedList();
						slReturn.Add(strCurSubcategory, slCurSubcategory);
					}
					slCurSubcategory[strCurReportName] = reportCur;
				}, delegate(SPListItem item, Exception e)
				{
					ULS.SendTraceTag(930444657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "ReportingGallery: Failed to get report for {0} with Exception {1}: {2}", item.Url, e.Message, e.StackTrace);
					return false;
				});
			}
		}, (SPListItemCollection items, Exception e) => false);
		return slReturn;
	}

	internal void GetReportsByCategoryForUI(string category, CultureInfo locale, out SortedList slCategory, out IList<Report> reports, out IList<string> subCategories)
	{
		slCategory = GetReportsByCategoryUnghosted(category, locale);
		if (slCategory == null || slCategory.Count == 0)
		{
			slCategory = GetGhostedReportsByCategory(category);
			reports = new List<Report>();
			subCategories = new List<string>();
			{
				foreach (GhostExcelTemplateReport ghostedReport in m_ghostedReports)
				{
					if (string.Equals(ghostedReport.Category, category, StringComparison.Ordinal))
					{
						if (!subCategories.Contains(ghostedReport.Subcategory))
						{
							subCategories.Add(ghostedReport.Subcategory);
						}
						reports.Add(new Report(ghostedReport));
					}
				}
				return;
			}
		}
		reports = GetFlatReportsFromCategorizedReports(slCategory, out subCategories);
	}

	internal static IList<Report> GetFlatReportsFromCategorizedReports(SortedList slCategory, out IList<string> subcategories)
	{
		subcategories = new List<string>();
		List<Report> list = new List<Report>();
		foreach (DictionaryEntry item3 in slCategory)
		{
			string item = (string)item3.Key;
			SortedList sortedList = (SortedList)item3.Value;
			subcategories.Add(item);
			foreach (Report value in sortedList.Values)
			{
				list.Add(value);
			}
		}
		return list;
	}
}
