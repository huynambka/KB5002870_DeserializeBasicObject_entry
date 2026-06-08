using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Fields;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableColumnsStorage
{
	private class StorageEntry
	{
		internal bool InheritSettings { get; set; }

		internal List<Guid> Fields { get; set; }

		internal StorageEntry()
		{
			Fields = new List<Guid>();
			InheritSettings = false;
		}
	}

	private const string XmlNamespace = "urn:tanslatablecolumnsstorage-schema";

	private const string TranslatableColumnsStorageElement = "TranslatableColumnsStorage";

	private const string InheritanceSourceElement = "InheritanceSource";

	private const string BlockedFieldsElement = "BlockedFields";

	private const string TranslatableCollectionElement = "TranslatableCollection";

	private const string FieldElement = "Field";

	private const string InheritanceSourceIdAttribute = "id";

	private const string TranslatableCollectionIdAttribute = "id";

	private const string TranslatableCollectionInheritanceAttribute = "inherit";

	private const string FieldIdAttribute = "id";

	private const string TranslationPackagesPropertiesKey = "{00888AA8-0AEA-49B9-8A7B-09ABE0D5A9BF}";

	private const string XmlSchemaString = "<xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"\r\n    xmlns=\"urn:tanslatablecolumnsstorage-schema\"\r\n    elementFormDefault=\"qualified\"\r\n    targetNamespace=\"urn:tanslatablecolumnsstorage-schema\">\r\n\r\n <xsd:element name=\"TranslatableColumnsStorage\" type=\"storageType\"/>\r\n\r\n <xsd:complexType name=\"storageType\">\r\n  <xsd:sequence>\r\n   <xsd:element name=\"BlockedFields\"  type=\"blockedType\"/>\r\n   <xsd:element name=\"InheritanceSource\"  type=\"sourceType\"/>\r\n   <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n    <xsd:element name=\"TranslatableCollection\"  type=\"collectionType\"/>\r\n   </xsd:sequence>\r\n  </xsd:sequence>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"blockedType\">\r\n  <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n   <xsd:element name=\"Field\"  type=\"fieldType\"/>\r\n  </xsd:sequence>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"sourceType\">\r\n  <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n   <xsd:element name=\"Field\"  type=\"fieldType\"/>\r\n  </xsd:sequence>\r\n  <xsd:attribute name=\"id\" type=\"guid\" use=\"required\"/>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"collectionType\">\r\n  <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n   <xsd:element name=\"Field\"  type=\"fieldType\"/>\r\n  </xsd:sequence>\r\n  <xsd:attribute name=\"id\" type=\"guid\"  use=\"required\"/>\r\n  <xsd:attribute name=\"inherit\" type=\"xsd:boolean\" default=\"false\"/>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"fieldType\">\r\n  <xsd:attribute name=\"id\" type=\"guid\" use=\"required\"/>\r\n </xsd:complexType>\r\n\r\n <xsd:simpleType name=\"guid\">\r\n  <xsd:annotation>\r\n   <xsd:documentation xml:lang=\"en\">\r\n    The representation of a GUID, generally the id of an element.\r\n   </xsd:documentation>\r\n  </xsd:annotation>\r\n  <xsd:restriction base=\"xsd:string\">\r\n   <xsd:pattern value=\"\\{[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}\\}\"/>\r\n  </xsd:restriction>\r\n </xsd:simpleType>\r\n</xsd:schema>";

	private static string defaultColumnXml;

	private static XmlSchemaSet Schemas { get; set; }

	private static List<Guid> SpecialCaseIds { get; set; }

	private Dictionary<Guid, StorageEntry> internalStorage { get; set; }

	private Guid sourceId { get; set; }

	private SortedSet<Guid> sourceColumns { get; set; }

	private SortedSet<Guid> blockedColumns { get; set; }

	private TranslatableSite sourceSite { get; set; }

	private static ReadOnlyCollection<Guid> DefaultBlockedFieldIds
	{
		get
		{
			List<Guid> list = new List<Guid>();
			list.Add(TranslationFieldIds.TranslatorName);
			list.Add(TranslationFieldIds.TranslationStatus);
			list.Add(TranslationFieldIds.TranslationLanguage);
			list.Add(Guid.ParseExact("{ED095CF7-534E-460b-965F-F14269E70F5A}", "B"));
			list.Add(Guid.ParseExact("{9F927425-78E9-49c3-B03B-65E1211394E1}", "B"));
			list.Add(Guid.ParseExact("{DF8BD7E5-B3DB-4a94-AFB4-7296397D829D}", "B"));
			return new ReadOnlyCollection<Guid>(list);
		}
	}

	private static ReadOnlyCollection<Guid> DefaultInheritanceSourceFieldIds
	{
		get
		{
			List<Guid> list = new List<Guid>();
			list.Add(SPBuiltInFieldId.Title);
			list.Add(SPBuiltInFieldId.Body);
			list.Add(FieldId.BrowserTitle);
			list.Add(FieldId.MetaDescription);
			list.Add(FieldId.PublishingImageCaption);
			list.Add(FieldId.PublishingPageContent);
			list.Add(Guid.ParseExact("{B66E9B50-A28E-469b-B1A0-AF0E45486874}", "B"));
			list.Add(Guid.ParseExact("{E6F528FB-2E22-483d-9C80-F2536ACDC6DE}", "B"));
			return new ReadOnlyCollection<Guid>(list);
		}
	}

	private static string DefaultXmlFile
	{
		get
		{
			if (string.IsNullOrWhiteSpace(defaultColumnXml))
			{
				using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				Write(stringWriter, DefaultBlockedFieldIds, DefaultInheritanceSourceFieldIds, Guid.Empty, null);
				defaultColumnXml = stringWriter.ToString();
			}
			return defaultColumnXml;
		}
	}

	static TranslatableColumnsStorage()
	{
		ULS.SendTraceTag(1639130u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.class ctor: Initializing.");
		Schemas = new XmlSchemaSet();
		try
		{
			XmlReaderSettings settings = new XmlReaderSettings
			{
				CloseInput = true,
				XmlResolver = null
			};
			using XmlReader schemaDocument = XmlReader.Create(new StringReader("<xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"\r\n    xmlns=\"urn:tanslatablecolumnsstorage-schema\"\r\n    elementFormDefault=\"qualified\"\r\n    targetNamespace=\"urn:tanslatablecolumnsstorage-schema\">\r\n\r\n <xsd:element name=\"TranslatableColumnsStorage\" type=\"storageType\"/>\r\n\r\n <xsd:complexType name=\"storageType\">\r\n  <xsd:sequence>\r\n   <xsd:element name=\"BlockedFields\"  type=\"blockedType\"/>\r\n   <xsd:element name=\"InheritanceSource\"  type=\"sourceType\"/>\r\n   <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n    <xsd:element name=\"TranslatableCollection\"  type=\"collectionType\"/>\r\n   </xsd:sequence>\r\n  </xsd:sequence>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"blockedType\">\r\n  <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n   <xsd:element name=\"Field\"  type=\"fieldType\"/>\r\n  </xsd:sequence>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"sourceType\">\r\n  <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n   <xsd:element name=\"Field\"  type=\"fieldType\"/>\r\n  </xsd:sequence>\r\n  <xsd:attribute name=\"id\" type=\"guid\" use=\"required\"/>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"collectionType\">\r\n  <xsd:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n   <xsd:element name=\"Field\"  type=\"fieldType\"/>\r\n  </xsd:sequence>\r\n  <xsd:attribute name=\"id\" type=\"guid\"  use=\"required\"/>\r\n  <xsd:attribute name=\"inherit\" type=\"xsd:boolean\" default=\"false\"/>\r\n </xsd:complexType>\r\n\r\n <xsd:complexType name=\"fieldType\">\r\n  <xsd:attribute name=\"id\" type=\"guid\" use=\"required\"/>\r\n </xsd:complexType>\r\n\r\n <xsd:simpleType name=\"guid\">\r\n  <xsd:annotation>\r\n   <xsd:documentation xml:lang=\"en\">\r\n    The representation of a GUID, generally the id of an element.\r\n   </xsd:documentation>\r\n  </xsd:annotation>\r\n  <xsd:restriction base=\"xsd:string\">\r\n   <xsd:pattern value=\"\\{[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}\\}\"/>\r\n  </xsd:restriction>\r\n </xsd:simpleType>\r\n</xsd:schema>"), settings);
			Schemas.Add("urn:tanslatablecolumnsstorage-schema", schemaDocument);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(1639131u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.class ctor: Argument was null. Class is not initialized. Exception: {0}", ex);
			throw;
		}
		catch (XmlSchemaException ex2)
		{
			ULS.SendTraceTag(1639132u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.class ctor:Schema is invalid. Class is not initialized. Exception: {0}", ex2);
			throw;
		}
		ULS.SendTraceTag(1639133u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.class ctor: Creating special cases list.");
		SpecialCaseIds = new List<Guid>();
		SpecialCaseIds.Add(Guid.ParseExact("{7662cd2c-f069-4dba-9e35-082cf976e170}", "B"));
		SpecialCaseIds.Add(Guid.ParseExact("{fa564e0f-0c70-4ab9-b863-0177e6ddd247}", "B"));
		ULS.SendTraceTag(1639134u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.class ctor: Class initialized.");
	}

	protected TranslatableColumnsStorage()
	{
		internalStorage = new Dictionary<Guid, StorageEntry>();
		sourceColumns = new SortedSet<Guid>();
		blockedColumns = new SortedSet<Guid>();
		sourceId = Guid.Empty;
	}

	internal bool IsSupportedField(SPField fld)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull((object)fld, "fld");
		bool result = true;
		foreach (Guid specialCaseId in SpecialCaseIds)
		{
			if (specialCaseId == fld.Id)
			{
				return true;
			}
		}
		if (fld.Hidden || fld.ReadOnlyField || fld.Group.Equals("_Hidden", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
		}
		else if ((int)fld.Type == 2 || (int)fld.Type == 3 || fld is HtmlField)
		{
			if (blockedColumns.Contains(fld.Id))
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	internal Dictionary<SPField, bool> GetSiteFieldsInfo()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		Dictionary<SPField, bool> dictionary = new Dictionary<SPField, bool>();
		List<Guid> list = sourceColumns.ToList();
		foreach (SPField item in (SPBaseCollection)sourceSite.Site.RootWeb.AvailableFields)
		{
			SPField val = item;
			if (IsSupportedField(val))
			{
				dictionary.Add(val, sourceColumns.Contains(val.Id));
				if (sourceColumns.Contains(val.Id))
				{
					list.Remove(val.Id);
				}
			}
		}
		if (list.Count > 0)
		{
			ULS.SendTraceTag(1639135u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.GetSiteFieldsInfo: Some columns from xml are not present in the site collection any more. Will remove from xml.");
			foreach (Guid item2 in list)
			{
				sourceColumns.Remove(item2);
			}
			try
			{
				Update();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1639136u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetSiteFieldsInfo: Could not update the xml. Will remain in inconsistent state. User will have correct view (Exception: {0})", ex);
			}
		}
		return dictionary;
	}

	internal void SetSiteFields(List<SPField> fields)
	{
		CommonUtilities.ConfirmNotNull((object)fields, "fields");
		SortedSet<Guid> sortedSet = sourceColumns;
		sourceColumns = new SortedSet<Guid>();
		foreach (SPField field in fields)
		{
			if (!IsSupportedField(field) || !sourceSite.Site.RootWeb.AvailableFields.Contains(field.Id))
			{
				sourceColumns = sortedSet;
				ULS.SendTraceTag(1639137u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "Field is not supported or RootWeb does not contain field. (Field: {0}, Root Web: {1})", field.Title, sourceSite.Site.RootWeb.Name);
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableColumnsColumnTranslationIsNotSupported"), field.StaticName);
			}
			sourceColumns.Add(field.Id);
		}
	}

	internal List<Guid> GetBlockedFields()
	{
		return blockedColumns.ToList();
	}

	internal void SetBlockedFields(List<SPField> blocked)
	{
		CommonUtilities.ConfirmNotNull((object)blocked, "blocked");
		blockedColumns.Clear();
		foreach (SPField item in blocked)
		{
			blockedColumns.Add(item.Id);
		}
	}

	internal List<SPField> GetListFields(TranslatableList transList)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)transList, "transList");
		SPList list = transList.List;
		if (list.ParentWeb.Site.RootWeb.ID != sourceId)
		{
			ULS.SendTraceTag(1639138u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetListFields: List is not in the hierarchy. Could not fetch data for it.");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListNotInHierarchy"), "transList");
		}
		List<SPField> list2 = new List<SPField>();
		if (!internalStorage.ContainsKey(list.ID))
		{
			foreach (SPField item in (SPBaseCollection)list.Fields)
			{
				SPField val = item;
				if (sourceColumns.Contains(val.Id) && IsSupportedField(val))
				{
					list2.Add(val);
				}
			}
		}
		else
		{
			StorageEntry storageEntry = internalStorage[list.ID];
			foreach (SPField item2 in (SPBaseCollection)list.Fields)
			{
				SPField val2 = item2;
				if ((storageEntry.Fields.Contains(val2.Id) || (storageEntry.InheritSettings && sourceColumns.Contains(val2.Id))) && IsSupportedField(val2))
				{
					list2.Add(val2);
				}
			}
		}
		return list2;
	}

	internal void SetListFields(TranslatableList transList, bool inherit, List<SPField> fields)
	{
		CommonUtilities.ConfirmNotNull((object)transList, "transList");
		CommonUtilities.ConfirmNotNull((object)fields, "fields");
		SPList list = transList.List;
		if (list.ParentWeb.Site.RootWeb.ID != sourceId)
		{
			ULS.SendTraceTag(1639139u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.SetListFields: List is not in the hierarchy. Could not set data for it.");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListNotInHierarchy"), "transList");
		}
		StorageEntry storageEntry = new StorageEntry();
		storageEntry.InheritSettings = inherit;
		StorageEntry storageEntry2 = storageEntry;
		foreach (SPField field in fields)
		{
			if (!IsSupportedField(field) || !list.Fields.Contains(field.Id) || (storageEntry2.InheritSettings && list.ParentWeb.Site.RootWeb.AvailableFields.Contains(field.Id)))
			{
				ULS.SendTraceTag(1639168u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.SetListFields: Field {0} (ID: {1}) is rejected. Could not accept user input.", field.Title, field.Id.ToString("B"));
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableColumnsColumnTranslationIsNotSupported"), field.StaticName);
			}
			storageEntry2.Fields.Add(field.Id);
		}
		if (internalStorage.ContainsKey(list.ID))
		{
			internalStorage[list.ID] = storageEntry2;
		}
		else
		{
			internalStorage.Add(list.ID, storageEntry2);
		}
	}

	internal ListTranslatableColumns GetListFieldsInfo(TranslatableList translList)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)translList, "translList");
		SPList list = translList.List;
		if (list.ParentWeb.Site.RootWeb.ID != sourceId)
		{
			ULS.SendTraceTag(1639169u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetListFieldsInfo: List is not in the hierarchy. Could not fetch data for it.");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListNotInHierarchy"), "translList");
		}
		ListTranslatableColumns listTranslatableColumns = new ListTranslatableColumns();
		listTranslatableColumns.ListId = list.ID;
		ListTranslatableColumns listTranslatableColumns2 = listTranslatableColumns;
		StorageEntry storageEntry = null;
		bool flag = false;
		bool flag2 = false;
		if (internalStorage.ContainsKey(list.ID))
		{
			storageEntry = internalStorage[list.ID];
			listTranslatableColumns2.InheritSite = storageEntry.InheritSettings;
		}
		else
		{
			listTranslatableColumns2.InheritSite = true;
		}
		foreach (SPField item in (SPBaseCollection)list.Fields)
		{
			SPField val = item;
			if (!IsSupportedField(val))
			{
				continue;
			}
			if (storageEntry != null)
			{
				bool flag3 = storageEntry.Fields.Contains(val.Id);
				bool flag4 = list.ParentWeb.Site.RootWeb.AvailableFields.Contains(val.Id);
				if (storageEntry.InheritSettings)
				{
					bool value = flag4 && sourceColumns.Contains(val.Id);
					if (flag4)
					{
						if (flag3)
						{
							ULS.SendTraceTag(1639170u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetListFieldsInfo: Field {0} {1} was copied from child to parent.", val.Title, val.Id.ToString("B"));
							flag = true;
							listTranslatableColumns2.SiteColumnState.Add(val, value: true);
							storageEntry.Fields.Remove(val.Id);
						}
						else
						{
							listTranslatableColumns2.SiteColumnState.Add(val, value);
						}
					}
					else
					{
						if (!flag3 && sourceColumns.Contains(val.Id))
						{
							ULS.SendTraceTag(1639171u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetListFieldsInfo: Field {0} {1} was moved from site to list. Need .update() but not seriously", val.Title, val.Id.ToString("B"));
							sourceColumns.Remove(val.Id);
							flag2 = true;
						}
						listTranslatableColumns2.ListColumnState.Add(val, flag3);
					}
				}
				else if (flag4)
				{
					listTranslatableColumns2.SiteColumnState.Add(val, flag3);
				}
				else
				{
					listTranslatableColumns2.ListColumnState.Add(val, flag3);
				}
			}
			else if (list.ParentWeb.Site.RootWeb.AvailableFields.Contains(val.Id))
			{
				listTranslatableColumns2.SiteColumnState.Add(val, sourceColumns.Contains(val.Id));
			}
			else
			{
				listTranslatableColumns2.ListColumnState.Add(val, value: false);
			}
		}
		if (flag)
		{
			storageEntry.InheritSettings = false;
			listTranslatableColumns2.InheritSite = false;
		}
		if (flag || flag2)
		{
			try
			{
				Update();
				flag = (flag2 = false);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1639172u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetListFieldsInfo: Could not update xml. We are to fail = {0}. (Exception: {1})", ex, flag);
				if (flag)
				{
					throw;
				}
			}
		}
		return listTranslatableColumns2;
	}

	internal Dictionary<SPField, bool> GetFilteredSiteFieldsInfo(TranslatableList list)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)list, "list");
		if (list.List.ParentWeb.Site.RootWeb.ID != sourceId)
		{
			ULS.SendTraceTag(1639173u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.GetFilteredSiteFieldsInfo: List is not in the hierarchy. Could not fetch data for it.");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListNotInHierarchy"), "list");
		}
		Dictionary<SPField, bool> dictionary = new Dictionary<SPField, bool>();
		foreach (SPField item in (SPBaseCollection)list.List.Fields)
		{
			SPField val = item;
			if (IsSupportedField(val) && list.TranslatableSite.Site.RootWeb.AvailableFields.Contains(val.Id))
			{
				dictionary.Add(val, sourceColumns.Contains(val.Id));
			}
		}
		return dictionary;
	}

	internal static TranslatableColumnsStorage Create(TranslatableSite site)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)site, "site");
		ULS.SendTraceTag(1639174u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.Create: Will instanciate storage for site {0}", site.Site.ID);
		TranslatableColumnsStorage result = null;
		CommonUtilities.RunWithElevatedSite(site.Site, false, (ElevatedSiteProcessor)delegate(SPSite siteElev)
		{
			TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(siteElev);
			if (translatableSite.TranslationPackagesLibrary.RootFolder.Properties.ContainsKey("{00888AA8-0AEA-49B9-8A7B-09ABE0D5A9BF}"))
			{
				ULS.SendTraceTag(1639175u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.Create: Xml found");
				try
				{
					string s = translatableSite.TranslationPackagesLibrary.RootFolder.Properties["{00888AA8-0AEA-49B9-8A7B-09ABE0D5A9BF}"].ToString();
					using TextReader textReader = new StringReader(s);
					result = Read(textReader);
				}
				catch (XmlSchemaValidationException ex)
				{
					ULS.SendTraceTag(1639176u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableColumnsStorage.Create: XML is not schema complaint. Falling to defaults (Exception: {0})", ex);
					using TextReader textReader2 = new StringReader(DefaultXmlFile);
					result = Read(textReader2);
				}
				catch (XmlException ex2)
				{
					ULS.SendTraceTag(1639177u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableColumnsStorage.Create: XML reading error. Falling to defaults (Exception: {0})", ex2);
					using TextReader textReader3 = new StringReader(DefaultXmlFile);
					result = Read(textReader3);
				}
			}
			else
			{
				ULS.SendTraceTag(1639178u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableColumnsStorage.Create: No xml found. Going to defaults");
				using TextReader textReader4 = new StringReader(DefaultXmlFile);
				result = Read(textReader4);
			}
			result.sourceId = siteElev.RootWeb.ID;
		});
		result.sourceSite = site;
		return result;
	}

	internal void Update()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		string result = null;
		try
		{
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			Write(stringWriter, blockedColumns, sourceColumns, sourceId, internalStorage);
			result = stringWriter.ToString();
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1639179u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslatableColumnsStorage.Update: Failed to serialize an xml blob. Will throw InvalidOperationException to give a chanse to recover. (Exception: {0})", ex);
			throw new InvalidOperationException(string.Empty, ex);
		}
		CommonUtilities.RunWithElevatedSite(sourceSite.Site, false, (ElevatedSiteProcessor)delegate(SPSite siteElev)
		{
			TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(siteElev);
			if (translatableSite.TranslationPackagesLibrary.RootFolder.Properties.ContainsKey("{00888AA8-0AEA-49B9-8A7B-09ABE0D5A9BF}"))
			{
				translatableSite.TranslationPackagesLibrary.RootFolder.Properties["{00888AA8-0AEA-49B9-8A7B-09ABE0D5A9BF}"] = result;
			}
			else
			{
				translatableSite.TranslationPackagesLibrary.RootFolder.Properties.Add("{00888AA8-0AEA-49B9-8A7B-09ABE0D5A9BF}", result);
			}
			bool allowUnsafeUpdates = translatableSite.Site.RootWeb.AllowUnsafeUpdates;
			translatableSite.Site.RootWeb.AllowUnsafeUpdates = true;
			translatableSite.TranslationPackagesLibrary.RootFolder.Update();
			translatableSite.Site.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		});
	}

	private static TranslatableColumnsStorage Read(TextReader textReader)
	{
		CommonUtilities.ConfirmNotNull((object)textReader, "textReader");
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.Schemas = Schemas;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.XmlResolver = null;
		TranslatableColumnsStorage translatableColumnsStorage = new TranslatableColumnsStorage();
		using XmlReader xmlReader = XmlReader.Create(textReader, xmlReaderSettings);
		string text = null;
		xmlReader.Read();
		xmlReader.Read();
		xmlReader.Read();
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement())
				{
					text = xmlReader.GetAttribute("id");
					translatableColumnsStorage.blockedColumns.Add(Guid.Parse(text));
				}
				else if (string.CompareOrdinal(xmlReader.Name, "BlockedFields") == 0)
				{
					break;
				}
			}
		}
		xmlReader.Read();
		text = xmlReader.GetAttribute("id");
		translatableColumnsStorage.sourceId = Guid.Parse(text);
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement())
				{
					text = xmlReader.GetAttribute("id");
					translatableColumnsStorage.sourceColumns.Add(Guid.Parse(text));
				}
				else if (string.CompareOrdinal(xmlReader.Name, "InheritanceSource") == 0)
				{
					break;
				}
			}
		}
		StorageEntry storageEntry = null;
		Guid key = Guid.Empty;
		string text2 = null;
		while (xmlReader.Read())
		{
			if (xmlReader.IsStartElement())
			{
				if (storageEntry == null)
				{
					text = xmlReader.GetAttribute("id");
					key = Guid.Parse(text);
					text2 = xmlReader.GetAttribute("inherit");
					StorageEntry storageEntry2 = new StorageEntry();
					storageEntry2.InheritSettings = bool.Parse(text2);
					storageEntry = storageEntry2;
					if (xmlReader.IsEmptyElement)
					{
						translatableColumnsStorage.internalStorage.Add(key, storageEntry);
						key = Guid.Empty;
						storageEntry = null;
					}
				}
				else
				{
					text = xmlReader.GetAttribute("id");
					storageEntry.Fields.Add(Guid.Parse(text));
				}
			}
			else if (storageEntry != null && string.CompareOrdinal(xmlReader.Name, "TranslatableCollection") == 0)
			{
				translatableColumnsStorage.internalStorage.Add(key, storageEntry);
				key = Guid.Empty;
				storageEntry = null;
			}
		}
		return translatableColumnsStorage;
	}

	private static void Write(TextWriter textWriter, IEnumerable<Guid> blockedColumns, IEnumerable<Guid> sourceColumns, Guid sourceId, Dictionary<Guid, StorageEntry> internalStorage)
	{
		CommonUtilities.ConfirmNotNull((object)textWriter, "textWriter");
		try
		{
			using XmlWriter xmlWriter = XmlWriter.Create(textWriter);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("TranslatableColumnsStorage", "urn:tanslatablecolumnsstorage-schema");
			xmlWriter.WriteStartElement("BlockedFields");
			foreach (Guid blockedColumn in blockedColumns)
			{
				xmlWriter.WriteStartElement("Field");
				xmlWriter.WriteAttributeString("id", blockedColumn.ToString("B"));
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("InheritanceSource");
			xmlWriter.WriteAttributeString("id", sourceId.ToString("B"));
			foreach (Guid sourceColumn in sourceColumns)
			{
				xmlWriter.WriteStartElement("Field");
				xmlWriter.WriteAttributeString("id", sourceColumn.ToString("B"));
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			if (internalStorage != null)
			{
				foreach (KeyValuePair<Guid, StorageEntry> item in internalStorage)
				{
					xmlWriter.WriteStartElement("TranslatableCollection");
					xmlWriter.WriteAttributeString("id", item.Key.ToString("B"));
					if (item.Value.InheritSettings)
					{
						xmlWriter.WriteAttributeString("inherit", "true");
					}
					foreach (Guid field in item.Value.Fields)
					{
						xmlWriter.WriteStartElement("Field");
						xmlWriter.WriteAttributeString("id", field.ToString("B"));
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		catch (EncoderFallbackException ex)
		{
			ULS.SendTraceTag(1639180u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableColumnsStorage.Write: Xml writing failed. (Exception: {0})", ex);
			throw new XmlException(string.Empty, ex);
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(1639181u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableColumnsStorage.Write: Xml writing failed. (Exception: {0})", ex2);
			throw new XmlException(string.Empty, ex2);
		}
		catch (InvalidOperationException ex3)
		{
			ULS.SendTraceTag(1639182u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableColumnsStorage.Write: Xml writing failed. (Exception: {0})", ex3);
			throw;
		}
	}
}
