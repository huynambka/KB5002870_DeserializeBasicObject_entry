using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldCollection", CollectionChildItemType = typeof(SPField), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{D449D756-E113-4d27-A5E7-609CBC3EBA7E}", SampleUrl = "{apiroot}/web/lists({listid})/fields")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldCollection : SPBaseCollection
{
	private struct ProjectedField
	{
		public string strName;

		public string strList;

		public string strWebId;

		public string strShowField;
	}

	public delegate SPField CreateSPFieldCallback(string fieldClassName, SPFieldCollection collection, string fieldName);

	private const string JoinElement = "Join";

	private const string FieldElement = "Field";

	private const string AliasAttribute = "Alias";

	private const string NameAttribute = "Name";

	private const string ListAttribute = "List";

	private const string ShowFieldAttribute = "ShowField";

	private const string WebAttribute = "WebId";

	private static readonly Guid BcsSiteColumnBugFix = new Guid("4e1d988b-a23e-42be-b6a9-94695a0aec5d");

	private SPList m_List;

	private SPWeb m_web;

	private SPListItemCollection m_itemcoll;

	private bool m_bAll;

	private int m_iCount = -1;

	private SPChunked2DObjectArray m_arrFieldSchema;

	private bool m_arrFieldSchemaInited;

	private object[] m_arrFieldSchemaFull;

	private bool m_arrFieldSchemaFullInited;

	private SPChunkedStringBuffer m_strExtendedFieldsXml = new SPChunkedStringBuffer();

	private SPChunkedStringBuffer m_strLocalizedFieldsXml = new SPChunkedStringBuffer();

	private Hashtable m_htIdx2Fld;

	private Hashtable m_htInternalNameDict;

	private Hashtable m_htInternalNameWithPrefixDict;

	private Hashtable m_htDisplayNameDict;

	private Hashtable m_htStaticNameDict;

	private Hashtable m_htIdDict;

	private string m_strScope;

	private bool m_FromContentType;

	private List<string> m_Scopes;

	private IFieldCollection m_fldcollEntity;

	private bool m_fEntityFieldsInited;

	private int[] m_rgifldViableSPFields;

	internal int m_cfldViableSPFields;

	private AssociationManager m_assocmgr;

	private List<ProjectedField> projectedFields;

	private static List<CreateSPFieldCallback> s_SPFieldCreatorDelegates = new List<CreateSPFieldCallback>();

	private static ReaderWriterLock s_fieldMutex = new ReaderWriterLock();

	private Hashtable IdDict
	{
		get
		{
			if (m_htIdDict == null)
			{
				EnsureFieldsData(bGetFullXML: false);
				Hashtable hashtable = new Hashtable();
				if (!HasExternalDataSource)
				{
					for (int i = 0; i < Count; i++)
					{
						string g = (string)FieldsSafeArray[1, i];
						Guid guid = new Guid(g);
						if (!hashtable.Contains(guid))
						{
							hashtable[guid] = i;
						}
					}
				}
				m_htIdDict = hashtable;
			}
			return m_htIdDict;
		}
		set
		{
			m_htIdDict = value;
		}
	}

	private Hashtable DisplayNameDict
	{
		get
		{
			if (m_htDisplayNameDict == null)
			{
				Hashtable hashtable = null;
				EnsureFieldsData(bGetFullXML: false);
				if (HasExternalDataSource)
				{
					hashtable = SPExternalList.BuildFieldsNameDict(this, fBuildDisplayNameDict: true);
				}
				else
				{
					hashtable = new Hashtable();
					for (int i = 0; i < Count; i++)
					{
						string text = (string)FieldsSafeArray[3, i];
						if (!string.IsNullOrEmpty(text))
						{
							if (text.StartsWith("$Resources"))
							{
								text = SPUtility.GetLocalizedString(text, "core", (uint)Web.UICulture.LCID);
							}
							if (!hashtable.Contains(text))
							{
								hashtable[text] = i;
							}
						}
					}
				}
				m_htDisplayNameDict = hashtable;
			}
			return m_htDisplayNameDict;
		}
		set
		{
			m_htDisplayNameDict = value;
		}
	}

	internal bool HasNameDict
	{
		get
		{
			if (m_itemcoll != null)
			{
				return m_itemcoll.XmlDataSchema != null;
			}
			return false;
		}
	}

	private Hashtable StaticNameDict
	{
		get
		{
			if (m_htStaticNameDict == null)
			{
				Hashtable hashtable = null;
				EnsureFieldsData(bGetFullXML: false);
				if (HasExternalDataSource)
				{
					hashtable = InternalNameDict;
				}
				else
				{
					hashtable = new Hashtable();
					for (int i = 0; i < Count; i++)
					{
						string text = (string)FieldsSafeArray[33, i];
						if (!string.IsNullOrEmpty(text) && !hashtable.Contains(text))
						{
							hashtable[text] = i;
						}
					}
				}
				m_htStaticNameDict = hashtable;
			}
			return m_htStaticNameDict;
		}
		set
		{
			m_htStaticNameDict = value;
		}
	}

	internal Hashtable InternalNameDict
	{
		get
		{
			if (m_htInternalNameDict == null)
			{
				Hashtable hashtable = null;
				EnsureFieldsData(bGetFullXML: false);
				if (HasExternalDataSource)
				{
					hashtable = SPExternalList.BuildFieldsNameDict(this, fBuildDisplayNameDict: false);
				}
				else
				{
					hashtable = new Hashtable();
					for (int i = 0; i < Count; i++)
					{
						string key = (string)FieldsSafeArray[0, i];
						hashtable[key] = i;
					}
				}
				m_htInternalNameDict = hashtable;
			}
			return m_htInternalNameDict;
		}
		set
		{
			m_htInternalNameDict = value;
		}
	}

	private Hashtable InternalNameWithPrefixDict
	{
		get
		{
			if (m_htInternalNameWithPrefixDict == null)
			{
				Hashtable hashtable = new Hashtable();
				foreach (DictionaryEntry item in InternalNameDict)
				{
					string text = (string)item.Key;
					int num = (int)item.Value;
					hashtable["ows_" + text] = num;
				}
				m_htInternalNameWithPrefixDict = hashtable;
			}
			return m_htInternalNameWithPrefixDict;
		}
		set
		{
			m_htInternalNameWithPrefixDict = value;
		}
	}

	internal IFieldCollection EntityFieldCollection => m_fldcollEntity;

	internal int[] ViableSPFieldsIndex => m_rgifldViableSPFields;

	internal bool ReadOnly
	{
		get
		{
			if (!m_bAll && (m_List != null || m_web != null))
			{
				if (m_List != null)
				{
					return m_List.HasExternalDataSource;
				}
				return false;
			}
			return true;
		}
	}

	internal override bool IsDirty
	{
		get
		{
			if (HasExternalDataSource)
			{
				return !m_fEntityFieldsInited;
			}
			return !m_arrFieldSchemaInited;
		}
	}

	internal bool FromContentType
	{
		get
		{
			return m_FromContentType;
		}
		set
		{
			m_FromContentType = value;
		}
	}

	internal SPChunked2DObjectArray FieldsSafeArray
	{
		get
		{
			return m_arrFieldSchema;
		}
		set
		{
			m_arrFieldSchema = value;
		}
	}

	internal object[] FieldsSafeArrayFullXML
	{
		get
		{
			return m_arrFieldSchemaFull;
		}
		set
		{
			m_arrFieldSchemaFull = value;
		}
	}

	public SPList List
	{
		get
		{
			EnsureFieldsData(bGetFullXML: false);
			return m_List;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_web != null)
			{
				return m_web;
			}
			if (m_List != null)
			{
				return m_List.Lists.Web;
			}
			return null;
		}
	}

	public override int Count
	{
		get
		{
			EnsureFieldsData(bGetFullXML: false);
			return m_iCount;
		}
	}

	internal AssociationManager AssociationManager => m_assocmgr;

	[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "It MUST be an XML document that conforms to the FieldDefinitions type as defined in [MS-WSSCAML] document")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string SchemaXml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	public string SchemaXmlWithResourceTokens
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter, bLocalizeUsingWebUICulture: true, bWithResourceToken: true);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	public SPField this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			EnsureFieldsData(bGetFullXML: false);
			return EnsureSPField(iIndex);
		}
	}

	public SPField this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(Name = "title")] string displayName]
	{
		[ClientCallableMethod(Name = "GetByTitle", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentOutOfRangeException("displayName");
			}
			return GetFieldByDisplayName(displayName, bThrowException: true);
		}
	}

	internal bool HasAllAvailableFields => m_bAll;

	public SPField this[Guid id]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			return GetFieldById(id, bThrowException: true);
		}
	}

	internal bool HasExternalDataSource
	{
		get
		{
			if (m_List != null)
			{
				return m_List.HasExternalDataSource;
			}
			return false;
		}
	}

	internal bool IgnoreCustomFieldTypeErrors { get; set; }

	private List<ProjectedField> ProjectedFields
	{
		get
		{
			if (projectedFields == null)
			{
				projectedFields = new List<ProjectedField>();
			}
			return projectedFields;
		}
	}

	internal SPFieldCollection(SPList list)
	{
		m_List = list;
		m_FromContentType = false;
	}

	internal SPFieldCollection(SPListItemCollection itemcoll)
	{
		m_itemcoll = itemcoll;
		m_List = itemcoll.List;
		m_FromContentType = false;
	}

	public SPFieldCollection(SPWeb web, string strXml)
	{
		m_web = web;
		m_bAll = true;
		m_strExtendedFieldsXml.Append(strXml);
	}

	internal SPFieldCollection(SPWeb web, SPChunkedStringBuffer csbXml)
	{
		m_web = web;
		m_bAll = true;
		m_strExtendedFieldsXml.Append(csbXml);
	}

	internal SPFieldCollection(SPWeb web, bool bAll)
	{
		m_web = web;
		m_bAll = bAll;
	}

	internal void SetWeb(SPWeb web)
	{
		if (Web == null)
		{
			m_web = web;
		}
	}

	internal void SetList(SPList list)
	{
		if (List == null)
		{
			m_List = list;
		}
	}

	internal void GetSchemaXmlInCurrentUICulture(XmlTextWriter xmltw)
	{
		GetSchemaXml(xmltw, bLocalizeUsingWebUICulture: false, bWithResourceToken: false);
	}

	internal void GetSchemaXml(XmlTextWriter xmltw)
	{
		GetSchemaXml(xmltw, bLocalizeUsingWebUICulture: true, bWithResourceToken: false);
	}

	private void GetSchemaXml(XmlTextWriter xmltw, bool bLocalizeUsingWebUICulture, bool bWithResourceToken)
	{
		if (HasExternalDataSource)
		{
			SPExternalList.GenerateFieldsSchemaXml(this, xmltw);
			return;
		}
		EnsureFieldsData(bGetFullXML: false);
		SPList sPList = null;
		if (m_List != null)
		{
			sPList = m_List;
		}
		else if (m_itemcoll != null)
		{
			sPList = m_itemcoll.List;
		}
		if (m_strExtendedFieldsXml.Length == 0)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, sPList.InternalName);
			SPChunkedStringCallback pXMLCallback = new SPChunkedStringCallback(m_strExtendedFieldsXml);
			sPList.Lists.Web.Request.GetSchemaXML(sPList.Lists.Web.Url, sPList.InternalName, 0u, bOnlyViewAttributes: false, bExtendedFieldsProperties: true, bNeedInitAll: true, (ISPDataCallback)(object)pXMLCallback);
		}
		if (bWithResourceToken)
		{
			m_strExtendedFieldsXml.WriteRaw(xmltw);
		}
		using SPBstrPtr sPBstrPtr = m_strExtendedFieldsXml.ToSPBstrPtr();
		if (bLocalizeUsingWebUICulture)
		{
			if (m_strLocalizedFieldsXml.Length == 0)
			{
				SPChunkedStringCallback pLocalizedTextCallback = new SPChunkedStringCallback(m_strLocalizedFieldsXml);
				Web.Request.LocalizeTextWithCallback(sPBstrPtr.ToInt64(), (uint)Web.UICulture.LCID, "core", fIsXml: true, (ISPDataCallback)(object)pLocalizedTextCallback);
			}
			m_strLocalizedFieldsXml.WriteRaw(xmltw);
			return;
		}
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		SPChunkedStringCallback pLocalizedTextCallback2 = new SPChunkedStringCallback(sPChunkedStringBuffer);
		Web.Request.LocalizeTextWithCallback(sPBstrPtr.ToInt64(), (uint)CultureInfo.CurrentUICulture.LCID, "core", fIsXml: true, (ISPDataCallback)(object)pLocalizedTextCallback2);
		sPChunkedStringBuffer.WriteRaw(xmltw);
	}

	internal SPField GetFieldByDisplayName(string strDisplayName, bool bThrowException)
	{
		object obj = DisplayNameDict[strDisplayName];
		if (obj != null)
		{
			return this[(int)obj];
		}
		if (bThrowException)
		{
			string message = SPResource.GetString(Web.LanguageCulture, "FieldNotFound", strDisplayName);
			throw new ArgumentException(message);
		}
		return null;
	}

	public SPField TryGetFieldByStaticName(string staticName)
	{
		if (string.IsNullOrEmpty(staticName))
		{
			throw new ArgumentNullException("staticName");
		}
		object obj = StaticNameDict[staticName];
		if (obj != null)
		{
			return this[(int)obj];
		}
		return null;
	}

	internal string GetScope(int i)
	{
		if (m_Scopes != null)
		{
			return m_Scopes[i];
		}
		if (m_strScope == null)
		{
			m_strScope = "/" + SPContentType.GetScope(List, Web);
		}
		return m_strScope;
	}

	private void FetchFieldsFromWeb()
	{
		m_web.CheckAccessContentTypesPermission(update: false);
		SPSite site = m_web.Site;
		SqlSession sqlSession = site.SqlSession;
		string scope = SPUtility.ServerRelativeUrlForStore(m_web.ServerRelativeUrl);
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, m_web))
		{
			SPSqlCommand sPSqlCommand;
			if (m_bAll)
			{
				m_Scopes = new List<string>();
				sPSqlCommand = SPStoredProceduresContent.proc_ListContentTypesInWebRecursive(site.ID, 0, scope);
			}
			else
			{
				sPSqlCommand = SPStoredProceduresContent.proc_ListContentTypesInWeb(site.ID, 0, scope);
			}
			using (sPSqlCommand)
			{
				m_strExtendedFieldsXml.Clear();
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				m_strExtendedFieldsXml.Append("<Fields>");
				while (sqlDataReader.Read())
				{
					if (sqlDataReader.IsDBNull(2))
					{
						byte[] array = (byte[])sqlDataReader.GetSqlBinary(0);
						try
						{
							m_strExtendedFieldsXml.Append(m_web.Request.GetGlobalContentTypeXml(m_web.ServerRelativeUrl, 0, 0u, array));
						}
						catch (SPException ex)
						{
							Guid guid = Guid.Empty;
							try
							{
								guid = new Guid(array);
							}
							catch (ArgumentException)
							{
							}
							ULS.SendTraceTag(947155060u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Unable to locate the xml-definition for FieldName with FieldId '{0}', exception: {1}", (guid == Guid.Empty) ? "(unknown)" : guid.ToString("D"), ex.ToString());
							continue;
						}
					}
					else
					{
						string str = sqlDataReader.GetString(2);
						m_strExtendedFieldsXml.Append(str);
					}
					if (m_bAll)
					{
						m_Scopes.Add("/" + sqlDataReader.GetString(1));
					}
				}
				m_strExtendedFieldsXml.Append("</Fields>");
			}
		}
	}

	private void PopulateFieldsSafeArrayFromXml(SPChunkedStringBuffer fieldsSchema)
	{
		m_iCount = 0;
		int num = 0;
		int num2 = -4;
		while ((num2 = fieldsSchema.IndexOf("Field", num2 + 5)) > 0)
		{
			if (num2 > 0 && fieldsSchema[num2 - 1] != '/')
			{
				num++;
			}
		}
		FieldsSafeArray = new SPChunked2DObjectArray(50, num);
		FieldsSafeArrayFullXML = new object[num];
		using SPXmlTextReader sPXmlTextReader = new SPXmlTextReader(fieldsSchema);
		sPXmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		sPXmlTextReader.MoveToContent();
		StringBuilder stringBuilder = new StringBuilder(fieldsSchema.Length);
		while (sPXmlTextReader.Read())
		{
			if (sPXmlTextReader.NodeType != XmlNodeType.Element || !(sPXmlTextReader.Name == "Field") || sPXmlTextReader.Depth != 1)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			StringBuilder stringBuilder2 = new StringBuilder();
			FieldsSafeArray[0, m_iCount] = sPXmlTextReader.GetAttribute("Name");
			FieldsSafeArray[1, m_iCount] = sPXmlTextReader.GetAttribute("ID");
			FieldsSafeArray[2, m_iCount] = sPXmlTextReader.GetAttribute("Type");
			FieldsSafeArray[3, m_iCount] = sPXmlTextReader.GetAttribute("DisplayName");
			FieldsSafeArray[4, m_iCount] = sPXmlTextReader.GetAttribute("Hidden");
			FieldsSafeArray[5, m_iCount] = sPXmlTextReader.GetAttribute("ReadOnly");
			FieldsSafeArray[6, m_iCount] = sPXmlTextReader.GetAttribute("DisplaySize");
			FieldsSafeArray[7, m_iCount] = sPXmlTextReader.GetAttribute("Required");
			FieldsSafeArray[8, m_iCount] = sPXmlTextReader.GetAttribute("AppendOnly");
			FieldsSafeArray[9, m_iCount] = sPXmlTextReader.GetAttribute("ShowAddressBookButton");
			FieldsSafeArray[10, m_iCount] = sPXmlTextReader.GetAttribute("RichText");
			FieldsSafeArray[11, m_iCount] = sPXmlTextReader.GetAttribute("ShowInDisplayForm");
			FieldsSafeArray[12, m_iCount] = sPXmlTextReader.GetAttribute("ShowInNewForm");
			FieldsSafeArray[13, m_iCount] = sPXmlTextReader.GetAttribute("ShowInEditForm");
			FieldsSafeArray[14, m_iCount] = sPXmlTextReader.GetAttribute("WikiLinking");
			FieldsSafeArray[15, m_iCount] = sPXmlTextReader.GetAttribute("Mult");
			FieldsSafeArray[16, m_iCount] = sPXmlTextReader.GetAttribute("Format");
			FieldsSafeArray[17, m_iCount] = sPXmlTextReader.GetAttribute("ShowInListSettings");
			FieldsSafeArray[18, m_iCount] = sPXmlTextReader.GetAttribute("AllowDeletion");
			FieldsSafeArray[19, m_iCount] = sPXmlTextReader.GetAttribute("ShowInViewForms");
			FieldsSafeArray[20, m_iCount] = sPXmlTextReader.GetAttribute("Sortable");
			FieldsSafeArray[21, m_iCount] = sPXmlTextReader.GetAttribute("ClassInfo");
			FieldsSafeArray[22, m_iCount] = sPXmlTextReader.GetAttribute("DisplayNameSrcField");
			FieldsSafeArray[23, m_iCount] = sPXmlTextReader.GetAttribute("Filterable");
			FieldsSafeArray[24, m_iCount] = sPXmlTextReader.GetAttribute("Presence");
			FieldsSafeArray[25, m_iCount] = sPXmlTextReader.GetAttribute("ResultType");
			FieldsSafeArray[26, m_iCount] = sPXmlTextReader.GetAttribute("Direction");
			FieldsSafeArray[27, m_iCount] = sPXmlTextReader.GetAttribute("FieldRef");
			FieldsSafeArray[28, m_iCount] = sPXmlTextReader.GetAttribute("ListItemMenu");
			FieldsSafeArray[29, m_iCount] = sPXmlTextReader.GetAttribute("LinkToItem");
			FieldsSafeArray[30, m_iCount] = sPXmlTextReader.GetAttribute("ListItemMenuAllowed");
			FieldsSafeArray[31, m_iCount] = sPXmlTextReader.GetAttribute("LinkToItemAllowed");
			FieldsSafeArray[32, m_iCount] = sPXmlTextReader.GetAttribute("ShowField");
			FieldsSafeArray[33, m_iCount] = sPXmlTextReader.GetAttribute("StaticName");
			FieldsSafeArray[34, m_iCount] = sPXmlTextReader.GetAttribute("CAMLRendering");
			FieldsSafeArray[35, m_iCount] = sPXmlTextReader.GetAttribute("RichTextMode");
			FieldsSafeArray[36, m_iCount] = sPXmlTextReader.GetAttribute("CountRelated");
			FieldsSafeArray[37, m_iCount] = sPXmlTextReader.GetAttribute("JSLink");
			FieldsSafeArray[38, m_iCount] = sPXmlTextReader.GetAttribute("ServerRender");
			FieldsSafeArray[39, m_iCount] = sPXmlTextReader.GetAttribute("UserSelectionScope");
			FieldsSafeArray[40, m_iCount] = sPXmlTextReader.GetAttribute("CalloutMenu");
			FieldsSafeArray[41, m_iCount] = sPXmlTextReader.GetAttribute("CalloutMenuAllowed");
			FieldsSafeArray[42, m_iCount] = sPXmlTextReader.GetAttribute("FriendlyDisplayFormat");
			FieldsSafeArray[43, m_iCount] = sPXmlTextReader.GetAttribute("Json");
			FieldsSafeArray[44, m_iCount] = sPXmlTextReader.GetAttribute("ClientSideComponentId");
			FieldsSafeArray[45, m_iCount] = sPXmlTextReader.GetAttribute("PinnedToFiltersPane");
			FieldsSafeArray[46, m_iCount] = sPXmlTextReader.GetAttribute("ClientSideComponentProperties");
			FieldsSafeArray[47, m_iCount] = sPXmlTextReader.GetAttribute("ShowInFiltersPane");
			FieldsSafeArray[48, m_iCount] = sPXmlTextReader.GetAttribute("CustomFormatter");
			SPFieldType fieldType = SPField.GetFieldType((string)FieldsSafeArray[2, m_iCount]);
			if (fieldType == SPFieldType.Computed || fieldType == SPFieldType.Calculated)
			{
				flag3 = true;
			}
			stringBuilder.Length = 0;
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
			{
				xmlTextWriter.WriteStartElement("Field");
				xmlTextWriter.WriteAttributes(sPXmlTextReader, defattr: false);
				if (sPXmlTextReader.IsEmptyElement)
				{
					xmlTextWriter.WriteEndElement();
				}
				else
				{
					sPXmlTextReader.Read();
					while (sPXmlTextReader.Depth > 1)
					{
						if (sPXmlTextReader.NodeType == XmlNodeType.Element)
						{
							if (flag3 && !flag && sPXmlTextReader.Name == "FieldRefs")
							{
								flag = true;
							}
							if (flag && sPXmlTextReader.Name == "FieldRef")
							{
								string attribute = sPXmlTextReader.GetAttribute("Name");
								if (!string.IsNullOrEmpty(attribute))
								{
									if (flag2)
									{
										stringBuilder2.Append(';');
									}
									stringBuilder2.Append(attribute);
								}
								flag2 = true;
							}
							xmlTextWriter.WriteStartElement(sPXmlTextReader.Prefix, sPXmlTextReader.Name, sPXmlTextReader.NamespaceURI);
							xmlTextWriter.WriteAttributes(sPXmlTextReader, defattr: false);
							if (sPXmlTextReader.IsEmptyElement)
							{
								xmlTextWriter.WriteEndElement();
							}
						}
						else if (sPXmlTextReader.NodeType == XmlNodeType.Text)
						{
							xmlTextWriter.WriteString(sPXmlTextReader.Value);
						}
						else if (sPXmlTextReader.NodeType == XmlNodeType.Whitespace || sPXmlTextReader.NodeType == XmlNodeType.SignificantWhitespace)
						{
							xmlTextWriter.WriteWhitespace(sPXmlTextReader.Value);
						}
						else if (sPXmlTextReader.NodeType == XmlNodeType.CDATA)
						{
							xmlTextWriter.WriteCData(sPXmlTextReader.Value);
						}
						else if (sPXmlTextReader.NodeType == XmlNodeType.Comment)
						{
							xmlTextWriter.WriteComment(sPXmlTextReader.Value);
						}
						else if (sPXmlTextReader.NodeType == XmlNodeType.EndElement)
						{
							xmlTextWriter.WriteFullEndElement();
						}
						sPXmlTextReader.Read();
					}
					xmlTextWriter.WriteFullEndElement();
				}
			}
			string value = stringBuilder2.ToString();
			if (!string.IsNullOrEmpty(value))
			{
				FieldsSafeArray[49, m_iCount] = value;
			}
			FieldsSafeArrayFullXML[m_iCount] = stringBuilder.ToString();
			m_iCount++;
		}
	}

	private void EnsureFieldsFromEntity()
	{
		if (!m_fEntityFieldsInited)
		{
			SPListDataSource dataSource = m_List.DataSource;
			dataSource.ScoutEntityFieldCollectionForViableSPFields(this, out m_fldcollEntity, out m_rgifldViableSPFields, out m_cfldViableSPFields, out m_assocmgr);
			m_iCount = m_cfldViableSPFields + m_assocmgr.NumSPFieldsRequired;
			m_fEntityFieldsInited = true;
		}
	}

	private void EnsureFieldsData(bool bGetFullXML)
	{
		if (HasExternalDataSource)
		{
			EnsureFieldsFromEntity();
		}
		else
		{
			EnsureFieldsSafeArray(bGetFullXML);
		}
	}

	private void EnsureFieldsSafeArray(bool bGetFullXML)
	{
		if (m_arrFieldSchemaInited && (!bGetFullXML || m_arrFieldSchemaFullInited))
		{
			return;
		}
		if (m_strExtendedFieldsXml.Length == 0 && m_web != null)
		{
			FetchFieldsFromWeb();
		}
		if (m_itemcoll != null)
		{
			PopulateReturnedFieldsSafeArray();
			m_arrFieldSchemaInited = true;
			return;
		}
		if (m_strExtendedFieldsXml.Length == 0)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, m_List.InternalName);
			SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
			SP1DSafeArrayWriter sP1DSafeArrayWriter = null;
			if (bGetFullXML)
			{
				sP1DSafeArrayWriter = new SP1DSafeArrayWriter();
			}
			SPWeb sPWeb = (m_List.IsUserInformationList ? m_List.Lists.Web : m_List.ParentWeb);
			sPWeb.Request.GetFieldsSchemaXml(sPWeb.Url, m_List.InternalName, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, (ISP1DSafeArrayWriter)(object)sP1DSafeArrayWriter);
			FieldsSafeArray = sP2DSafeArrayWriter.ChunkedDataArray;
			m_iCount = sP2DSafeArrayWriter.RowCount;
			if (sP1DSafeArrayWriter != null)
			{
				FieldsSafeArrayFullXML = sP1DSafeArrayWriter.DataArray;
				m_arrFieldSchemaFullInited = true;
				InitializeProjectedFields();
				FixFieldsHashTable();
			}
			else
			{
				InitializeProjectedFields();
			}
		}
		else
		{
			PopulateFieldsSafeArrayFromXml(m_strExtendedFieldsXml);
			m_arrFieldSchemaFullInited = true;
			InitializeProjectedFields();
		}
		m_arrFieldSchemaInited = true;
	}

	private void GatherListAlias(Dictionary<string, string> listAliasDict, string joinsString)
	{
		if (string.IsNullOrEmpty(joinsString))
		{
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(joinsString, XmlNodeType.Element, null);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.Name == "Join" && xmlTextReader.NodeType == XmlNodeType.Element)
			{
				string attribute = xmlTextReader.GetAttribute("Alias");
				string attribute2 = xmlTextReader.GetAttribute("List");
				if (!string.IsNullOrEmpty(attribute) && !string.IsNullOrEmpty(attribute2))
				{
					listAliasDict.Add(attribute, attribute2);
				}
			}
		}
	}

	private void InitializeProjectedFields()
	{
		if (m_List == null || string.IsNullOrEmpty(m_List.projectFieldsString) || string.IsNullOrEmpty(m_List.joinsString))
		{
			return;
		}
		if (ProjectedFields.Count == 0)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			GatherListAlias(dictionary, m_List.joinsString);
			XmlTextReader xmlTextReader = new XmlTextReader(m_List.projectFieldsString, XmlNodeType.Element, null);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (!(xmlTextReader.Name == "Field") || xmlTextReader.NodeType != XmlNodeType.Element)
				{
					continue;
				}
				string attribute = xmlTextReader.GetAttribute("Name");
				string attribute2 = xmlTextReader.GetAttribute("List");
				string attribute3 = xmlTextReader.GetAttribute("ShowField");
				string attribute4 = xmlTextReader.GetAttribute("WebId");
				if (!string.IsNullOrEmpty(attribute) && !string.IsNullOrEmpty(attribute2) && !string.IsNullOrEmpty(attribute3))
				{
					ProjectedField item = new ProjectedField
					{
						strName = attribute
					};
					if (dictionary.ContainsKey(attribute2))
					{
						item.strList = dictionary[attribute2];
					}
					else
					{
						item.strList = attribute;
					}
					item.strShowField = attribute3;
					item.strWebId = attribute4;
					ProjectedFields.Add(item);
				}
			}
		}
		if (ProjectedFields.Count <= 0)
		{
			return;
		}
		if (FieldsSafeArray.Dimension1Length < m_iCount + ProjectedFields.Count)
		{
			FieldsSafeArray.Resize(m_iCount + projectedFields.Count);
		}
		for (int i = 0; i < FieldsSafeArray.Dimension0Length; i++)
		{
			for (int j = m_iCount; j < m_iCount + ProjectedFields.Count; j++)
			{
				switch (i)
				{
				case 0:
				case 3:
					FieldsSafeArray[i, j] = projectedFields[j - m_iCount].strName;
					break;
				case 2:
					FieldsSafeArray[i, j] = "Lookup";
					break;
				case 1:
					FieldsSafeArray[i, j] = Guid.Empty.ToString();
					break;
				case 5:
					FieldsSafeArray[i, j] = "TRUE";
					break;
				default:
					FieldsSafeArray[i, j] = null;
					break;
				}
			}
		}
		if (m_arrFieldSchemaFullInited)
		{
			if (FieldsSafeArrayFullXML.Length < m_iCount + ProjectedFields.Count)
			{
				object[] array = new object[m_iCount + ProjectedFields.Count];
				for (int k = 0; k < FieldsSafeArrayFullXML.Length; k++)
				{
					array[k] = FieldsSafeArrayFullXML[k];
				}
				FieldsSafeArrayFullXML = array;
			}
			for (int l = m_iCount; l < m_iCount + ProjectedFields.Count; l++)
			{
				string xml = "<Field/>";
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNode documentElement = xmlDocument.DocumentElement;
				SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "Type", "Lookup");
				SPGlobal.SetNamedBoolItem(documentElement.OwnerDocument, documentElement, "ReadOnly", bValue: true);
				SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "DisplayName", projectedFields[l - m_iCount].strName);
				SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "ID", Guid.Empty.ToString());
				FieldsSafeArrayFullXML[l] = documentElement;
			}
		}
		m_iCount += ProjectedFields.Count;
	}

	private void PopulateReturnedFieldsSafeArray()
	{
		FieldsSafeArray = new SPChunked2DObjectArray(50, m_itemcoll.NumberOfFields);
		m_iCount = m_itemcoll.NumberOfFields;
		using StringReader input = new StringReader(m_itemcoll.XmlDataSchema);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		xmlTextReader.MoveToContent();
		Hashtable internalNameWithPrefixDict = m_itemcoll.List.Fields.InternalNameWithPrefixDict;
		SPChunked2DObjectArray fieldsSafeArray = m_itemcoll.List.Fields.FieldsSafeArray;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "s:AttributeType"))
			{
				continue;
			}
			string attribute = xmlTextReader.GetAttribute("name");
			int index = int.Parse(xmlTextReader.GetAttribute("rs:number"), NumberFormatInfo.InvariantInfo) - 1;
			if (internalNameWithPrefixDict.ContainsKey(attribute))
			{
				int index2 = (int)internalNameWithPrefixDict[attribute];
				for (int i = 0; i < 50; i++)
				{
					FieldsSafeArray[i, index] = fieldsSafeArray[i, index2];
				}
			}
			else
			{
				string value = attribute.Substring("ows_".Length);
				FieldsSafeArray[0, index] = value;
				FieldsSafeArray[3, index] = xmlTextReader.GetAttribute("rs:name");
				FieldsSafeArray[5, index] = "TRUE";
				FieldsSafeArray[2, index] = "Lookup";
			}
		}
	}

	private void FixFieldsHashTable()
	{
		if (m_htIdx2Fld == null)
		{
			return;
		}
		int dimension1Length = FieldsSafeArray.Dimension1Length;
		foreach (int key in m_htIdx2Fld.Keys)
		{
			if (m_htIdx2Fld[key] is SPField sPField && key < dimension1Length)
			{
				Guid id = sPField.Id;
				Guid guid = new Guid((string)FieldsSafeArray[1, key]);
				if (id != guid)
				{
					NukeHashTables();
					return;
				}
			}
		}
		if (m_htInternalNameDict != null)
		{
			foreach (string key2 in m_htInternalNameDict.Keys)
			{
				int num2 = (int)m_htInternalNameDict[key2];
				if (num2 < dimension1Length && key2 != (string)FieldsSafeArray[0, num2])
				{
					NukeHashTables();
					return;
				}
			}
		}
		if (m_htDisplayNameDict != null)
		{
			foreach (string key3 in m_htDisplayNameDict.Keys)
			{
				int num2 = (int)m_htDisplayNameDict[key3];
				if (num2 < dimension1Length)
				{
					string text3 = (string)FieldsSafeArray[3, num2];
					if (!string.IsNullOrEmpty(text3) && text3.StartsWith("$Resources"))
					{
						text3 = SPUtility.GetLocalizedString(text3, "core", (uint)Web.UICulture.LCID);
					}
					if (key3 != text3)
					{
						NukeHashTables();
						return;
					}
				}
			}
		}
		if (m_htStaticNameDict != null)
		{
			foreach (string key4 in m_htStaticNameDict.Keys)
			{
				int num2 = (int)m_htStaticNameDict[key4];
				if (num2 < dimension1Length && key4 != (string)FieldsSafeArray[33, num2])
				{
					NukeHashTables();
					return;
				}
			}
		}
		if (m_htInternalNameWithPrefixDict != null)
		{
			foreach (string key5 in m_htInternalNameWithPrefixDict.Keys)
			{
				int num2 = (int)m_htInternalNameWithPrefixDict[key5];
				if (num2 < dimension1Length)
				{
					string text6 = (string)FieldsSafeArray[0, num2];
					if (string.Compare(key5, "ows_".Length, text6, 0, text6.Length) != 0)
					{
						NukeHashTables();
						return;
					}
				}
			}
		}
		if (m_htIdDict == null)
		{
			return;
		}
		foreach (Guid key6 in m_htIdDict.Keys)
		{
			int num2 = (int)m_htIdDict[key6];
			if (num2 < dimension1Length)
			{
				Guid guid = new Guid((string)FieldsSafeArray[1, num2]);
				if (key6 != guid)
				{
					NukeHashTables();
					break;
				}
			}
		}
	}

	private SPField EnsureSPField(int index)
	{
		if (m_htIdx2Fld == null)
		{
			m_htIdx2Fld = new Hashtable(Count);
		}
		if (m_htIdx2Fld[index] == null)
		{
			m_htIdx2Fld[index] = CreateSPField(index);
		}
		return m_htIdx2Fld[index] as SPField;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Delegate)]
	public static void AddSPFieldCreatorDelegate(CreateSPFieldCallback callback)
	{
		try
		{
			s_fieldMutex.AcquireWriterLock(-1);
			s_SPFieldCreatorDelegates.Add(callback);
		}
		finally
		{
			s_fieldMutex.ReleaseWriterLock();
		}
	}

	private SPField CreateSPField(int ifld)
	{
		SPField sPField = null;
		if (HasExternalDataSource)
		{
			return SPExternalList.CreateSPFieldFromEntityField(this, ifld);
		}
		if (ifld >= Count - ProjectedFields.Count)
		{
			return CreateProjectedField(ifld);
		}
		return CreateSPFieldFromSafeArray(ifld);
	}

	private SPField CreateProjectedField(int index)
	{
		ProjectedField projectedField = projectedFields[index - (Count - ProjectedFields.Count)];
		SPFieldLookup sPFieldLookup = new SPFieldLookup(this, index);
		sPFieldLookup.m_strShowField = projectedField.strShowField;
		sPFieldLookup.bShowFieldSet = true;
		if (!string.IsNullOrEmpty(projectedField.strWebId))
		{
			sPFieldLookup.lookupWebIdSet = true;
			sPFieldLookup.lookupWebId = new Guid(projectedField.strWebId);
		}
		sPFieldLookup.lookupListSet = true;
		sPFieldLookup.lookupList = projectedField.strList;
		sPFieldLookup.isProjectedField = true;
		return sPFieldLookup;
	}

	private SPField CreateSPFieldFromSafeArray(int index)
	{
		string text = (string)FieldsSafeArray[2, index];
		switch (SPField.GetFieldType(text))
		{
		case SPFieldType.Integer:
			return new SPFieldNumber(this, index);
		case SPFieldType.Text:
			return new SPFieldText(this, index);
		case SPFieldType.Note:
			return new SPFieldMultiLineText(this, index);
		case SPFieldType.DateTime:
			return new SPFieldDateTime(this, index);
		case SPFieldType.Choice:
			return new SPFieldChoice(this, index);
		case SPFieldType.Lookup:
			return new SPFieldLookup(this, index);
		case SPFieldType.Number:
			return new SPFieldNumber(this, index);
		case SPFieldType.Boolean:
			return new SPFieldBoolean(this, index);
		case SPFieldType.Currency:
			return new SPFieldCurrency(this, index);
		case SPFieldType.URL:
			return new SPFieldUrl(this, index);
		case SPFieldType.MultiChoice:
			return new SPFieldMultiChoice(this, index);
		case SPFieldType.GridChoice:
			return new SPFieldRatingScale(this, index);
		case SPFieldType.Calculated:
			return new SPFieldCalculated(this, index);
		case SPFieldType.Attachments:
			return new SPFieldAttachments(this, index);
		case SPFieldType.File:
			return new SPFieldFile(this, index);
		case SPFieldType.User:
			return new SPFieldUser(this, index);
		case SPFieldType.Computed:
			return new SPFieldComputed(this, index);
		case SPFieldType.PageSeparator:
			return new SPFieldPageSeparator(this, index);
		case SPFieldType.Recurrence:
			return new SPFieldRecurrence(this, index);
		case SPFieldType.CrossProjectLink:
			return new SPFieldCrossProjectLink(this, index);
		case SPFieldType.ModStat:
			return new SPFieldModStat(this, index);
		case SPFieldType.WorkflowStatus:
			return new SPFieldWorkflowStatus(this, index);
		case SPFieldType.AllDayEvent:
			return new SPFieldAllDayEvent(this, index);
		case SPFieldType.WorkflowEventType:
			return new SPFieldNumber(this, index);
		case SPFieldType.Guid:
			return new SPFieldGuid(this, index);
		case SPFieldType.Geolocation:
			return new SPFieldGeolocation(this, index);
		case SPFieldType.OutcomeChoice:
			return new OutcomeChoiceField(this, index);
		case SPFieldType.Invalid:
		{
			Dictionary<string, string> minimalFieldTypeDefinitionCollection = Web.MinimalFieldTypeDefinitionCollection;
			string text2 = (string)FieldsSafeArray[0, index];
			if (!minimalFieldTypeDefinitionCollection.ContainsKey(text))
			{
				string text3 = SPResource.GetString("CannotCreateFieldOfGivenType", text);
				ULS.SendTraceTag(946614636u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to create field: {0}.", text3);
				if (IgnoreCustomFieldTypeErrors)
				{
					SPField sPField = new SPField(this, index);
					sPField.IsInstalledProperly = false;
					return sPField;
				}
				throw new SPException(text3);
			}
			try
			{
				s_fieldMutex.AcquireWriterLock(-1);
				foreach (CreateSPFieldCallback s_SPFieldCreatorDelegate in s_SPFieldCreatorDelegates)
				{
					SPField sPField2 = s_SPFieldCreatorDelegate(minimalFieldTypeDefinitionCollection[text], this, text2);
					if (sPField2 != null)
					{
						return sPField2;
					}
				}
			}
			finally
			{
				s_fieldMutex.ReleaseWriterLock();
			}
			string sTypeName = minimalFieldTypeDefinitionCollection[text];
			Type dotNetFieldType = GetDotNetFieldType(sTypeName);
			if (dotNetFieldType == null)
			{
				string text4 = SPResource.GetString("CannotCreateFieldOfGivenType", text);
				ULS.SendTraceTag(946614637u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to create field: {0}.", text4);
				if (IgnoreCustomFieldTypeErrors)
				{
					SPField sPField3 = new SPField(this, index);
					sPField3.IsInstalledProperly = false;
					return sPField3;
				}
				throw new SPException(text4);
			}
			return (SPField)Activator.CreateInstance(dotNetFieldType, this, text2);
		}
		default:
			return new SPField(this, index);
		}
	}

	private string AddInternal(string strDisplayName, SPFieldType type, bool bRequired, bool bCompactName, Guid lookupListId, Guid lookupWebId, StringCollection choices)
	{
		string value = strDisplayName;
		switch (type)
		{
		case SPFieldType.Computed:
		case SPFieldType.File:
		case SPFieldType.Attachments:
		case SPFieldType.Recurrence:
		case SPFieldType.CrossProjectLink:
		case SPFieldType.AllDayEvent:
			throw new InvalidOperationException();
		case SPFieldType.GridChoice:
			if (List != null && List.BaseType != SPBaseType.Survey)
			{
				throw new InvalidOperationException();
			}
			break;
		}
		string value2 = (bRequired ? "TRUE" : "FALSE");
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("Field");
		if (bCompactName)
		{
			value = SPUtility.MakeAlphaDigit(strDisplayName, 8);
			if (string.IsNullOrEmpty(value))
			{
				value = SPUtility.MakeAlphaDigit(SPResource.GetString("NoTitle"), 8);
				if (string.IsNullOrEmpty(value))
				{
					value = "X";
				}
			}
		}
		xmlTextWriter.WriteAttributeString("DisplayName", value);
		xmlTextWriter.WriteAttributeString("Type", type.ToString());
		xmlTextWriter.WriteAttributeString("Required", value2);
		switch (type)
		{
		case SPFieldType.Calculated:
			xmlTextWriter.WriteAttributeString("ResultType", "Text");
			xmlTextWriter.WriteStartElement("Formula");
			xmlTextWriter.WriteString("=\"\"");
			xmlTextWriter.WriteEndElement();
			break;
		case SPFieldType.User:
			xmlTextWriter.WriteAttributeString("List", "UserInfo");
			break;
		case SPFieldType.Lookup:
			if (lookupListId == Guid.Empty)
			{
				throw new ArgumentException();
			}
			if (lookupWebId != Guid.Empty)
			{
				SPWeb sPWeb = null;
				if (Web != null && Web.ID != lookupWebId && Web.Site != null)
				{
					sPWeb = Web.Site.AllWebs[lookupWebId];
					sPWeb.Close();
				}
			}
			xmlTextWriter.WriteAttributeString("List", lookupListId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			if (lookupWebId != Guid.Empty)
			{
				xmlTextWriter.WriteAttributeString("WebId", lookupWebId.ToString());
			}
			else if (m_List == null)
			{
				xmlTextWriter.WriteAttributeString("WebId", Web.ID.ToString());
			}
			break;
		}
		if (choices != null)
		{
			xmlTextWriter.WriteStartElement("CHOICES");
			StringEnumerator enumerator = choices.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					xmlTextWriter.WriteStartElement("CHOICE");
					xmlTextWriter.WriteString(current);
					xmlTextWriter.WriteEndElement();
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		stringWriter.Flush();
		stringWriter.Close();
		value = AddFieldAsXml(stringBuilder.ToString());
		if (bCompactName)
		{
			try
			{
				SPField fieldByInternalName = GetFieldByInternalName(value, bThrowException: false);
				if (fieldByInternalName != null)
				{
					fieldByInternalName.Title = strDisplayName;
					fieldByInternalName.Update();
				}
			}
			catch
			{
			}
		}
		return value;
	}

	private void RemoveJSLinkIfNecessary(XmlElement xroot)
	{
		if (!SPWebPartManager.CanUserScript(Web))
		{
			XmlAttribute xmlAttribute = xroot.Attributes["JSLink"];
			if (xmlAttribute != null)
			{
				ULS.SendTraceTag(9203911u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Failed to Set FieldXml for JSLink {0} in List{1} at Web {2}", xmlAttribute.Value, List.Title, List.ParentWeb.Url);
				xroot.Attributes.Remove(xmlAttribute);
			}
		}
	}

	private string AddFieldToWeb(string strXml, bool checkDisplayName, bool isMigration, bool ignoreExistsError, Guid featureId, Guid solutionId)
	{
		SPSite site = m_web.Site;
		m_web.CheckAccessContentTypesPermission(update: true);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		RemoveJSLinkIfNecessary(documentElement);
		string namedStringItem = SPGlobal.GetNamedStringItem(documentElement, "DisplayName");
		string text = SPGlobal.GetNamedStringItem(documentElement, "Name");
		bool flag = false;
		string name = null;
		string namedStringItem2 = SPGlobal.GetNamedStringItem(documentElement, "StaticName");
		FixFieldV3Attrs(xmlDocument, documentElement, out var fid, out name);
		if (text == null)
		{
			text = name;
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Name", text);
			flag = true;
		}
		string namedStringItem3 = SPGlobal.GetNamedStringItem(documentElement, "RelationshipDeleteBehavior");
		if (!string.IsNullOrEmpty(namedStringItem3) && string.Compare(namedStringItem3, "None", StringComparison.OrdinalIgnoreCase) != 0)
		{
			throw new SPException(SPResource.GetString("LookupRelationshipsSiteColumnsCannotHaveRI"));
		}
		string text2 = ((text != null) ? text : namedStringItem);
		SPFieldCollection availableFields = m_web.AvailableFields;
		if (checkDisplayName)
		{
			try
			{
				_ = availableFields[namedStringItem];
				throw new SPException(SPResource.GetString("DuplicateFieldName", namedStringItem));
			}
			catch (ArgumentException)
			{
			}
		}
		int num = 0;
		while (availableFields.GetFieldByInternalName(text2, bThrowException: false) != null && !isMigration)
		{
			if (!flag)
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", text2));
			}
			num++;
			text2 += num.ToString(CultureInfo.InvariantCulture);
			if (namedStringItem2 == null)
			{
				SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "StaticName", text2);
			}
		}
		if (num > 0)
		{
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Name", text2);
		}
		string namedStringItem4 = SPGlobal.GetNamedStringItem(documentElement, "Type");
		if (SPField.GetTypeOrBaseTypeIfTypeIsInvalid(this, namedStringItem4) == SPFieldType.Invalid)
		{
			throw new SPException(SPResource.GetString("InvalidFieldType", namedStringItem4));
		}
		SPUtility.FixXmlForDependentLookup(xmlDocument, documentElement);
		SPFieldCalculated.CheckFormulaForTemplate(Web, xmlDocument, documentElement);
		SqlSession sqlSession = site.SqlSession;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddContentTypeToScope(site.ID, 0, fid.ToByteArray(), m_web.StoreRelativeUrl, documentElement.OuterXml, null, null, null, (featureId != Guid.Empty) ? new Guid?(featureId) : ((Guid?)null), (solutionId != Guid.Empty) ? new Guid?(solutionId) : ((Guid?)null), null))
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			int returnValue = sPSqlCommand.ReturnValue;
			if (returnValue != 0)
			{
				if (ignoreExistsError && returnValue == 85)
				{
					ULS.SendTraceTag(2221015u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "The specified field xml cannot be added to this web {0} because it is already there. Field schema xml: {1}", m_web.StoreRelativeUrl, strXml);
				}
				else
				{
					m_web.Request.ThrowError(returnValue);
				}
			}
		}
		return text2;
	}

	private void DeleteFromWeb(SPField fld)
	{
		m_web.CheckAccessContentTypesPermission(update: true);
		SPSite site = m_web.Site;
		SqlSession sqlSession = site.SqlSession;
		if (site.ContentTypesAndFieldActivationPending)
		{
			SPFeatureActivationManager.ProvisionFieldsAndContentTypes(site);
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteFieldTemplateInScope(site.ID, m_web.StoreRelativeUrl, fld.Id, fld.InternalName, SPBaseFieldId.BaseTypesFromFieldId(fld.Id));
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		int returnValue = sPSqlCommand.ReturnValue;
		if (returnValue == 4307)
		{
			throw new SPException(SPResource.GetString("ColumnTemplateInUse"));
		}
	}

	private void NukeHashTables()
	{
		InternalNameDict = null;
		DisplayNameDict = null;
		InternalNameWithPrefixDict = null;
		StaticNameDict = null;
		IdDict = null;
		m_htIdx2Fld = null;
	}

	internal void SetFieldsStateAsDirty()
	{
		SetFieldsStateAsDirty(fResetCTCol: true);
	}

	internal void SetFieldsStateAsDirty(bool fResetCTCol)
	{
		FieldsSafeArray = null;
		m_arrFieldSchemaInited = false;
		FieldsSafeArrayFullXML = null;
		m_arrFieldSchemaFullInited = false;
		projectedFields = null;
		m_strExtendedFieldsXml.Clear();
		NukeHashTables();
		if (m_List != null)
		{
			m_List.DirtyProps();
			m_List.Lists.SetListsStateAsDirty();
			if (fResetCTCol)
			{
				m_List.ResetContentTypes();
			}
		}
		if (m_web != null)
		{
			m_web.Invalidate(SPContentTypeClass.Field);
		}
	}

	internal void AddFieldAsXmlToWeb(string schemaXml, SPAddFieldOptions op, Guid featureId, Guid solutionId)
	{
		if (m_List != null)
		{
			ULS.SendTraceTag(1731294581u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "The specified field xml cannot be added because it is bound to a list. SPList Id: {0}. Field schema xml: {1}", m_List.ID.ToString("B"), schemaXml);
			throw new InvalidOperationException();
		}
		bool checkDisplayName = (op & SPAddFieldOptions.AddFieldCheckDisplayName) != 0;
		string strName = AddFieldToWeb(schemaXml, checkDisplayName, isMigration: false, ignoreExistsError: true, featureId, solutionId);
		SetFieldsStateAsDirty();
		SPField fieldByInternalName = GetFieldByInternalName(strName);
		fieldByInternalName.OnAdded(op);
		string typeName = fieldByInternalName.FieldTypeDefinition.TypeName;
		FieldsTrackLog usageEvent = new FieldsTrackLog("Add", typeName, "SPWeb");
		SPSimpleUsageEventLog.WriteLog(usageEvent);
	}

	internal string AddFieldAsXmlInternal(string schemaXml, bool addToDefaultView, SPAddFieldOptions op)
	{
		return AddFieldAsXmlInternal(schemaXml, addToDefaultView, op, isMigration: false, fResetCTCol: true);
	}

	internal string AddFieldAsXmlInternal(string schemaXml, bool addToDefaultView, SPAddFieldOptions op, bool isMigration, bool fResetCTCol)
	{
		if (!SPKillSwitch.IsActivated(BcsSiteColumnBugFix, "2018-04-18", "SOX_BusinessConnectivityServices"))
		{
			ULS.SendTraceTag(37298763u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "BcsSiteColumnBugFix killswitch is inactive");
			return AddFieldAsXml(schemaXml, addToDefaultView, op, isMigration, fResetCTCol);
		}
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection"));
		}
		string text = null;
		string strStaticNew = null;
		bool flag = (op & SPAddFieldOptions.AddFieldCheckDisplayName) != 0;
		if (m_List != null)
		{
			Guid fid;
			string strDisp;
			string bstrSchemaXml = TranslateFieldSchema(schemaXml, out fid, out strDisp, out strStaticNew);
			SPField fieldById = GetFieldById(fid, bThrowException: false);
			if (fieldById != null)
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", fid.ToString()));
			}
			if (string.IsNullOrEmpty(strDisp))
			{
				throw new SPException(SPResource.GetString("NoDisplayName"));
			}
			if (flag && DisplayNameDict.ContainsKey(strDisp))
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", strDisp));
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, m_List.InternalName);
			if (addToDefaultView)
			{
				op |= SPAddFieldOptions.AddFieldToDefaultView;
			}
			text = m_List.Lists.Web.Request.AddField(m_List.Lists.Web.Url, m_List.InternalName, bstrSchemaXml, (int)op);
			SetFieldsStateAsDirty(fResetCTCol);
		}
		else
		{
			text = AddFieldToWeb(schemaXml, flag, isMigration, ignoreExistsError: false, Guid.Empty, Guid.Empty);
			SetFieldsStateAsDirty(fResetCTCol);
		}
		SPField fieldByInternalName = GetFieldByInternalName(text);
		bool flag2 = false;
		if (m_List != null && strStaticNew != null && strStaticNew != fieldByInternalName.InternalName)
		{
			fieldByInternalName.StaticName = fieldByInternalName.InternalName;
			flag2 = true;
		}
		else if (m_List == null && !flag2 && fieldByInternalName.TitleResource != null && !fieldByInternalName.IsTaxField)
		{
			fieldByInternalName.TitleResource.SetValueForUICulture(CultureInfo.CurrentUICulture, fieldByInternalName.InternalName);
			flag2 = true;
		}
		if (flag2)
		{
			fieldByInternalName.Update();
		}
		fieldByInternalName.OnAdded(op);
		if (string.CompareOrdinal(fieldByInternalName.TypeAsKnownString, "Geolocation") == 0)
		{
			if (fieldByInternalName.Type == SPFieldType.Geolocation)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDNORMALUSAGE);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDEXTENDEDUSAGE);
			}
			if (string.CompareOrdinal(fieldByInternalName.ColName, "geography1") == 0 && m_List != null && m_List.BaseTemplate == SPListTemplateType.Contacts)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDINCONTACTLISTS);
			}
		}
		string pHostAgent = "SPWeb";
		if (m_List != null)
		{
			pHostAgent = m_List.GetType().Name;
		}
		string typeName = fieldByInternalName.FieldTypeDefinition.TypeName;
		FieldsTrackLog usageEvent = new FieldsTrackLog("Add", typeName, pHostAgent);
		SPSimpleUsageEventLog.WriteLog(usageEvent);
		return text;
	}

	internal string AddFieldAsXml(string schemaXml, bool addToDefaultView, SPAddFieldOptions addFieldOptions, bool isMigration, bool resetContentTypes)
	{
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection"));
		}
		string text = null;
		string strStaticNew = null;
		bool flag = (addFieldOptions & SPAddFieldOptions.AddFieldCheckDisplayName) != 0;
		if (m_List != null)
		{
			Guid fid;
			string strDisp;
			string bstrSchemaXml = TranslateFieldSchema(schemaXml, out fid, out strDisp, out strStaticNew);
			if (GetFieldById(fid, bThrowException: false) != null)
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", fid.ToString()));
			}
			if (string.IsNullOrEmpty(strDisp))
			{
				throw new SPException(SPResource.GetString("NoDisplayName"));
			}
			if (flag && DisplayNameDict.ContainsKey(strDisp))
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", strDisp));
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, m_List.InternalName);
			if (addToDefaultView)
			{
				addFieldOptions |= SPAddFieldOptions.AddFieldToDefaultView;
			}
			text = m_List.Lists.Web.Request.AddField(m_List.Lists.Web.Url, m_List.InternalName, bstrSchemaXml, (int)addFieldOptions);
		}
		else
		{
			text = AddFieldToWeb(schemaXml, flag, isMigration, ignoreExistsError: false, Guid.Empty, Guid.Empty);
		}
		SetFieldsStateAsDirty(resetContentTypes);
		SPField fieldByInternalName = GetFieldByInternalName(text);
		fieldByInternalName.OnAdded(addFieldOptions);
		if (m_List != null && strStaticNew != null && strStaticNew != fieldByInternalName.InternalName)
		{
			fieldByInternalName.StaticName = fieldByInternalName.InternalName;
			fieldByInternalName.Update();
		}
		else if (m_List == null && fieldByInternalName.TitleResource != null && !fieldByInternalName.IsTaxField)
		{
			fieldByInternalName.TitleResource.SetValueForUICulture(CultureInfo.CurrentUICulture, fieldByInternalName.InternalName);
			fieldByInternalName.Update();
		}
		if ("Geolocation".Equals(fieldByInternalName.TypeAsKnownString, StringComparison.OrdinalIgnoreCase))
		{
			if (fieldByInternalName.Type == SPFieldType.Geolocation)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDNORMALUSAGE);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDEXTENDEDUSAGE);
			}
			if ("geography1".Equals(fieldByInternalName.ColName, StringComparison.OrdinalIgnoreCase) && m_List != null && m_List.BaseTemplate == SPListTemplateType.Contacts)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDINCONTACTLISTS);
			}
		}
		string pHostAgent = ((m_List == null) ? "SPWeb" : m_List.GetType().Name);
		FieldsTrackLog usageEvent = new FieldsTrackLog("Add", fieldByInternalName.FieldTypeDefinition.TypeName, pHostAgent);
		SPSimpleUsageEventLog.WriteLog(usageEvent);
		return text;
	}

	private bool FixFieldV3Attrs(XmlDocument xd, XmlElement xe, out Guid fid, out string name)
	{
		string[] array = new string[3] { "ID", "SourceID", "StaticName" };
		bool result = false;
		name = null;
		fid = Guid.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string text2 = SPGlobal.GetNamedStringItem(xe, text);
			if (text2 == null || text2.Length == 0)
			{
				result = true;
				switch (text)
				{
				case "ID":
					fid = Guid.NewGuid();
					text2 = fid.ToString("B");
					break;
				case "SourceID":
					text2 = ((m_List == null) ? m_web.ID.ToString("B") : m_List.ID.ToString("B"));
					break;
				case "StaticName":
				{
					text2 = SPGlobal.GetNamedStringItem(xe, "Name");
					if (text2 == null || text2.Length == 0)
					{
						text2 = SPUtility.GetLocalizedString(SPGlobal.GetNamedStringItem(xe, "DisplayName"), "core", (uint)Web.UICulture.LCID);
					}
					string text3 = XmlConvert.EncodeLocalName(text2);
					if (text3 != text2)
					{
						text2 = SPStringUtility.EscapedCodeToLower(text3);
					}
					name = text3;
					break;
				}
				}
				SPGlobal.SetNamedStringItem(xd, xe, text, text2);
				continue;
			}
			switch (i)
			{
			case 0:
			{
				fid = new Guid(text2);
				string text4 = fid.ToString("B");
				if (text2 != text4)
				{
					text2 = text4;
					result = true;
					SPGlobal.SetNamedStringItem(xd, xe, text, text2);
				}
				break;
			}
			case 2:
				name = text2;
				break;
			}
		}
		return result;
	}

	private static Type GetDotNetFieldType(string sTypeName)
	{
		Type type = null;
		try
		{
			type = SPTypeSerializer.DeserializeType(sTypeName, bThrowOnError: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667789108u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to determine the field type '{0}': {1}", sTypeName, ex.ToString());
		}
		if (type == null)
		{
			string text = sTypeName.Replace("14.0.0.0", "15.0.0.0");
			try
			{
				type = SPTypeSerializer.DeserializeType(text, bThrowOnError: true);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(591555u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to determine the field type '{0}': {1}", text, ex2.ToString());
			}
		}
		return type;
	}

	private string TranslateFieldSchema(string schemaXml, out Guid fid, out string strDisp, out string strStaticNew)
	{
		StringBuilder stringBuilder = new StringBuilder(schemaXml.Length);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = documentElement.Attributes["DisplayName"];
		RemoveJSLinkIfNecessary(documentElement);
		if (xmlAttribute != null)
		{
			strDisp = xmlAttribute.Value;
		}
		else
		{
			strDisp = string.Empty;
		}
		xmlAttribute = documentElement.Attributes["StaticName"];
		strStaticNew = null;
		string name;
		bool flag = FixFieldV3Attrs(xmlDocument, documentElement, out fid, out name);
		string namedStringItem = SPGlobal.GetNamedStringItem(documentElement, "Type");
		if (SPField.GetFieldType(namedStringItem) == SPFieldType.Calculated && m_List != null)
		{
			XmlNode xmlNode = documentElement.SelectSingleNode("FieldRefs");
			if (xmlNode != null)
			{
				documentElement.RemoveChild(xmlNode);
				flag = true;
			}
		}
		bool namedBoolItem = SPGlobal.GetNamedBoolItem(documentElement, "RichText");
		if (SPField.GetFieldType(namedStringItem) == SPFieldType.Note && m_List != null && namedBoolItem)
		{
			XmlNode xmlNode2 = documentElement.SelectSingleNode("Default");
			if (xmlNode2 != null)
			{
				SPStringCallback sPStringCallback = new SPStringCallback();
				Web.Request.GetSafeHtml(xmlNode2.InnerText, fAllowEmbedding: false, (ISPDataCallback)(object)sPStringCallback);
				xmlNode2.InnerText = sPStringCallback.StringResult;
				flag = true;
			}
		}
		if (flag)
		{
			if (xmlAttribute == null)
			{
				strStaticNew = name;
			}
			if (xmlAttribute == null && m_List != null)
			{
				int num = 0;
				while (GetFieldByInternalName(name, bThrowException: false) != null)
				{
					num++;
					name += num.ToString(CultureInfo.InvariantCulture);
					SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "StaticName", name);
				}
			}
			xmlDocument.WriteTo(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}
		xmlTextWriter.Close();
		return schemaXml;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		Undirty(bGetFullXML: false);
	}

	internal void Undirty(bool bGetFullXML)
	{
		EnsureFieldsData(bGetFullXML);
	}

	internal int GetIndexForInternalName(string internalName)
	{
		if (InternalNameDict.ContainsKey(internalName))
		{
			return (int)InternalNameDict[internalName];
		}
		throw new SPException(SPResource.GetString("FieldNotFound", internalName));
	}

	internal void GetInternalAndDisplayNamesByIndex(int iIndex, out string IntName, out string DispName)
	{
		if (iIndex < 0 || iIndex >= Count)
		{
			IntName = string.Empty;
			DispName = string.Empty;
		}
		EnsureFieldsData(bGetFullXML: false);
		if (HasExternalDataSource)
		{
			IEnumerator<IField> enumerator = null;
			enumerator = ((IEnumerable<IField>)EntityFieldCollection).GetEnumerator();
			SPExternalList.MoveNextViableAsSPField(ref enumerator);
			for (int i = 0; i < Count; i++)
			{
				if (i == iIndex)
				{
					if (enumerator.Current != null)
					{
						IntName = enumerator.Current.Name;
					}
					else
					{
						IntName = string.Empty;
					}
					DispName = IntName;
					return;
				}
				SPExternalList.MoveNextViableAsSPField(ref enumerator);
			}
			throw new ArgumentOutOfRangeException("iIndex");
		}
		IntName = (string)FieldsSafeArray[0, iIndex];
		DispName = (string)FieldsSafeArray[3, iIndex];
		if (!string.IsNullOrEmpty(DispName) && DispName.StartsWith("$Resources"))
		{
			DispName = SPUtility.GetLocalizedString(DispName, "core", (uint)CultureInfo.CurrentUICulture.LCID);
		}
	}

	public SPField CreateNewField(string typeName, string displayName)
	{
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("CreateNewField", GetType());
		}
		return CreateNewFieldInternal(typeName, displayName);
	}

	private Type GetDotNetTypeForFieldType(string typeName)
	{
		SPFieldTypeDefinitionCollection fieldTypeDefinitionCollection = Web.FieldTypeDefinitionCollection;
		string text = null;
		Type type = null;
		if (fieldTypeDefinitionCollection[typeName] != null)
		{
			text = fieldTypeDefinitionCollection[typeName].FieldTypeClass;
		}
		if (!string.IsNullOrEmpty(text))
		{
			type = GetDotNetFieldType(text);
		}
		if (type == null)
		{
			throw new SPException(SPResource.GetString("CannotCreateFieldOfGivenType", typeName));
		}
		return type;
	}

	internal SPField CreateNewFieldInternal(string typeName, string displayName)
	{
		Type dotNetTypeForFieldType = GetDotNetTypeForFieldType(typeName);
		return (SPField)Activator.CreateInstance(dotNetTypeForFieldType, this, typeName, displayName);
	}

	internal SPField CreateNewFieldWithInternalName(string typeName, string internalName)
	{
		Type dotNetTypeForFieldType = GetDotNetTypeForFieldType(typeName);
		SPField sPField = (SPField)Activator.CreateInstance(dotNetTypeForFieldType, this, internalName);
		sPField.m_strTypeNameExternalData = typeName;
		return sPField;
	}

	[ClientCallableMethod(Name = "GetByInternalNameOrTitle", CacheReturnValue = true, OperationType = OperationType.Read)]
	public SPField GetField([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strName)
	{
		return GetField(strName, bThrowException: true);
	}

	internal SPField GetField(string strName, bool bThrowException)
	{
		EnsureFieldsData(bGetFullXML: false);
		SPField sPField = GetFieldByInternalName(strName, bThrowException: false);
		if (sPField == null)
		{
			sPField = GetFieldByDisplayName(strName, bThrowException: false);
		}
		if (sPField == null)
		{
			sPField = TryGetFieldByStaticName(strName);
		}
		if (sPField == null && SPContext.Current != null && SPContext.Current.IsDesignTime && strName != "ContentTypeId")
		{
			try
			{
				SPContentType contentType = SPContext.Current.ContentType;
				if (contentType != null)
				{
					sPField = contentType.Fields.GetFieldByInternalName(strName, bThrowException: false);
					if (sPField == null)
					{
						sPField = contentType.Fields.GetFieldByDisplayName(strName, bThrowException: false);
					}
				}
			}
			catch (InvalidOperationException)
			{
				if (bThrowException)
				{
					throw;
				}
			}
		}
		if (sPField == null && bThrowException)
		{
			throw new ArgumentException(SPResource.GetString("FieldGoneByName", strName));
		}
		return sPField;
	}

	public bool ContainsField(string fieldName)
	{
		bool flag = false;
		if (DisplayNameDict.ContainsKey(fieldName))
		{
			return true;
		}
		if (InternalNameDict.ContainsKey(fieldName))
		{
			return true;
		}
		return InternalNameWithPrefixDict.ContainsKey(fieldName);
	}

	public bool ContainsFieldWithStaticName(string staticName)
	{
		return StaticNameDict.ContainsKey(staticName);
	}

	public bool Contains(Guid fieldId)
	{
		return IdDict.Contains(fieldId);
	}

	public SPField GetFieldByInternalName(string strName)
	{
		return GetFieldByInternalName(strName, bThrowException: true);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	internal SPField GetFieldByInternalName(string strName, bool bThrowException)
	{
		if (!string.IsNullOrEmpty(strName))
		{
			try
			{
				object obj = InternalNameDict[strName];
				if (obj != null)
				{
					return this[(int)obj];
				}
				obj = InternalNameWithPrefixDict[strName];
				if (obj != null)
				{
					return this[(int)obj];
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1698195300u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Exception thrown while fetching field by internal name '{0}' {1}", strName, ex.ToString());
				if (bThrowException)
				{
					throw;
				}
			}
		}
		if (bThrowException)
		{
			throw new ArgumentException(SPResource.GetString("FieldGoneByName", strName) + " " + ((m_web != null) ? m_web.Url : "") + " " + ((m_List != null) ? m_List.RootFolderUrl : ""));
		}
		return null;
	}

	internal string GetViewFieldsForContextualListItem()
	{
		if (HasExternalDataSource)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(2048);
		IDictionaryEnumerator enumerator = InternalNameDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			int index = (int)enumerator.Value;
			string strType = (string)FieldsSafeArray[2, index];
			SPFieldType typeOrBaseTypeIfTypeIsInvalid = SPField.GetTypeOrBaseTypeIfTypeIsInvalid(this, strType);
			if (typeOrBaseTypeIfTypeIsInvalid != SPFieldType.Note)
			{
				stringBuilder.Append("<FieldRef Name=\"");
				stringBuilder.Append((string)enumerator.Key);
				stringBuilder.Append("\"/>");
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString();
		}
		return null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	internal SPField GetFieldById(Guid fieldId, bool bThrowException)
	{
		object obj = IdDict[fieldId];
		if (obj != null)
		{
			return this[(int)obj];
		}
		if (bThrowException)
		{
			throw new ArgumentException(SPResource.GetString("NonExistantField") + " " + fieldId.ToString("B") + " " + ((m_web != null) ? m_web.Url : "") + " " + ((m_List != null) ? m_List.RootFolderUrl : ""));
		}
		return null;
	}

	public string Add(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException();
		}
		return AddFieldAsXml(field.SchemaXmlWithResourceTokens, addToDefaultView: false, SPAddFieldOptions.AddFieldInternalNameHint);
	}

	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
	internal SPField Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPField field)
	{
		string strName = Add(field);
		return GetFieldByInternalName(strName);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "Functionality is unavailable for fields not associated with a list OR User tried to add a new field using a duplicate ID OR User tried to add a relationship behavior to a Site column OR User tried to update a config db while object has been changed by another user OR User tried to add a field without specifying a display name OR User tried to set UCC to true for a field which cannot be set to false", ErrorCode = -2146232832)]
	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to get the field.")]
	[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a throttle failure.", ErrorCode = -2147024860)]
	[ClientCallableExceptionConstraint(FixedId = "d", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a join throttle failure.", ErrorCode = -2147024749)]
	[ClientCallableExceptionConstraint(FixedId = "e", ErrorType = typeof(ArgumentException), Condition = "Field with the specified internal name or title does not exist in the collection at the given scope.")]
	[ClientCallableExceptionConstraint(FixedId = "f", ErrorType = typeof(SPException), Condition = "Formula is empty for the calculated field type.", ErrorCode = -2130575199)]
	[ClientCallableExceptionConstraint(FixedId = "g", ErrorType = typeof(SPException), Condition = "One or more field types are not installed properly.", ErrorCode = -2130575340)]
	[ClientCallableMethod(Name = "AddField", ClientLibraryTargets = ClientLibraryTargets.RESTful, ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	internal SPField Add_Rest(SPFieldCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("paramters");
		}
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection"));
		}
		string strName = AddInternal(parameters.Title, (SPFieldType)parameters.Type, parameters.Required, parameters.IsCompactName, parameters.LookupListId, parameters.LookupWebId, parameters.Choices);
		SPField fieldByInternalName = GetFieldByInternalName(strName, bThrowException: false);
		if (fieldByInternalName is SPFieldLookup sPFieldLookup && !string.IsNullOrEmpty(parameters.LookupFieldName))
		{
			sPFieldLookup.LookupField = parameters.LookupFieldName;
			sPFieldLookup.Update();
		}
		return fieldByInternalName;
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPField Create_Rest(SPFieldEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("paramters");
		}
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection"));
		}
		if (parameters.Type == SPFieldType.Lookup)
		{
			throw new SPException(SPResource.GetString("UseAddFieldInstead"));
		}
		string strName = Add(parameters.Title, parameters.Type, parameters.Required);
		SPField fieldByInternalName = GetFieldByInternalName(strName, bThrowException: false);
		if (fieldByInternalName != null && RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(fieldByInternalName);
			fieldByInternalName.Update();
		}
		return fieldByInternalName;
	}

	public string Add(string strDisplayName, SPFieldType type, bool bRequired)
	{
		return Add(strDisplayName, type, bRequired, bCompactName: false, null);
	}

	public string Add(string strDisplayName, SPFieldType type, bool bRequired, bool bCompactName, StringCollection choices)
	{
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection"));
		}
		if (type == SPFieldType.Lookup)
		{
			throw new SPException(SPResource.GetString("UseAddLookupInstead"));
		}
		return AddInternal(strDisplayName, type, bRequired, bCompactName, Guid.Empty, Guid.Empty, choices);
	}

	public string AddLookup(string displayName, Guid lookupListId, bool bRequired)
	{
		return AddInternal(displayName, SPFieldType.Lookup, bRequired, bCompactName: false, lookupListId, Guid.Empty, null);
	}

	[ClientCallableMethod(Name = "AddDependentLookup", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	internal SPField AddDependentLookup_Client(string displayName, SPField primaryLookupField, string lookupField)
	{
		string strName = AddDependentLookup(displayName, primaryLookupField.Id);
		SPField fieldByInternalName = GetFieldByInternalName(strName);
		SPFieldLookup sPFieldLookup = fieldByInternalName as SPFieldLookup;
		sPFieldLookup.LookupField = lookupField;
		sPFieldLookup.Update();
		return fieldByInternalName;
	}

	[ClientCallableMethod(Name = "AddDependentLookupField", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPField AddDependentLookup_Rest(string displayName, Guid primaryLookupFieldId, string showField)
	{
		string strName = AddDependentLookup(displayName, primaryLookupFieldId);
		SPField fieldByInternalName = GetFieldByInternalName(strName);
		SPFieldLookup sPFieldLookup = fieldByInternalName as SPFieldLookup;
		sPFieldLookup.LookupField = showField;
		sPFieldLookup.Update();
		return fieldByInternalName;
	}

	public string AddDependentLookup(string displayName, Guid primaryLookupFieldId)
	{
		return AddDependentLookupInternal(displayName, primaryLookupFieldId, null, SPAddFieldOptions.Default);
	}

	internal string AddDependentLookupInternal(string displayName, Guid primaryLookupFieldId, string strShowField, SPAddFieldOptions op)
	{
		if (string.IsNullOrEmpty(displayName))
		{
			throw new ArgumentNullException("displayName");
		}
		if (primaryLookupFieldId == Guid.Empty)
		{
			throw new ArgumentNullException("primaryLookupFieldId");
		}
		if (!(GetFieldById(primaryLookupFieldId, bThrowException: false) is SPFieldLookup { IsDependentLookup: false } sPFieldLookup))
		{
			throw new SPException(SPResource.GetString("InvalidPrimaryLookup"));
		}
		if (!(CreateNewField("Lookup", displayName) is SPFieldLookup sPFieldLookup2))
		{
			throw new SPException(SPResource.GetString("CannotCreateFieldOfGivenType", "Lookup"));
		}
		bool addToDefaultView = false;
		SPList parentList = sPFieldLookup.ParentList;
		if (parentList != null)
		{
			SPView defaultView = parentList.DefaultView;
			if (defaultView != null)
			{
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				if (viewFields != null && viewFields.Exists(sPFieldLookup.InternalName))
				{
					addToDefaultView = true;
				}
			}
		}
		sPFieldLookup2.LookupList = sPFieldLookup.LookupList;
		sPFieldLookup2.LookupWebId = sPFieldLookup.LookupWebId;
		if (!string.IsNullOrEmpty(strShowField))
		{
			sPFieldLookup2.LookupField = strShowField;
		}
		sPFieldLookup2.PrimaryFieldId = sPFieldLookup.Id.ToString();
		sPFieldLookup2.ReadOnlyField = true;
		sPFieldLookup2.AllowMultipleValues = sPFieldLookup.AllowMultipleValues;
		sPFieldLookup2.UnlimitedLengthInDocumentLibrary = sPFieldLookup.UnlimitedLengthInDocumentLibrary;
		if (Web.RegionalSettings.IsRightToLeft)
		{
			sPFieldLookup2.Direction = sPFieldLookup.Direction;
		}
		string text = null;
		if (List == null)
		{
			sPFieldLookup2.Group = sPFieldLookup.Group;
			return Add(sPFieldLookup2);
		}
		return AddFieldAsXml(sPFieldLookup2.SchemaXml, addToDefaultView, op);
	}

	public string AddLookup(string displayName, Guid lookupListId, Guid lookupWebId, bool bRequired)
	{
		return AddInternal(displayName, SPFieldType.Lookup, bRequired, bCompactName: false, lookupListId, lookupWebId, null);
	}

	public string AddFieldAsXml(string strXml)
	{
		return AddFieldAsXml(strXml, addToDefaultView: false, SPAddFieldOptions.Default);
	}

	public string AddFieldAsXml(string schemaXml, bool addToDefaultView, SPAddFieldOptions op)
	{
		return AddFieldAsXmlInternal(schemaXml, addToDefaultView, op);
	}

	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to get the field.")]
	[ClientCallableMethod(Name = "AddFieldAsXml", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
	internal SPField AddFieldAsXml_Client([ClientCallableConstraint(FixedId = "validxml", Type = ClientCallableConstraintType.Custom, Value = "MUST be a valid Collaborative Application Markup Language (CAML) string according to the schema specified in [MS-WSSFO2], section 2.2.9.3.3.1")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string schemaXml, bool addToDefaultView, SPAddFieldOptions options)
	{
		string strName = AddFieldAsXml(schemaXml, addToDefaultView, options);
		return GetFieldByInternalName(strName);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "Functionality is unavailable for fields not associated with a list OR User tried to add a new field using a duplicate ID OR User tried to add a field with a duplicate name and the AddFieldOptions.AddFieldCheckDisplayName input parameter is specified OR User tried to add a relationship behavior to a Site column OR User tried to update a config db while object has been changed by another user OR User tried to add a field without specifying a display name OR User tried to set UCC to true for a field which cannot be set to false", ErrorCode = -2146232832)]
	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to get the field.")]
	[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a throttle failure.", ErrorCode = -2147024860)]
	[ClientCallableExceptionConstraint(FixedId = "d", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a join throttle failure.", ErrorCode = -2147024749)]
	[ClientCallableExceptionConstraint(FixedId = "e", ErrorType = typeof(ArgumentException), Condition = "Field with the specified internal name or title does not exist in the collection at the given scope.")]
	[ClientCallableExceptionConstraint(FixedId = "f", ErrorType = typeof(SPException), Condition = "Formula is empty for the calculated field type.", ErrorCode = -2130575199)]
	[ClientCallableExceptionConstraint(FixedId = "g", ErrorType = typeof(SPException), Condition = "One or more field types are not installed properly.", ErrorCode = -2130575340)]
	[ClientCallableMethod(Name = "CreateFieldAsXml", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, AddReturnValueToCollection = true)]
	internal SPField AddFieldAsXml_Rest([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPXmlSchemaFieldCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		bool addToDefaultView = (parameters.Options & SPAddFieldOptions.AddFieldToDefaultView) != 0;
		string strName = AddFieldAsXml(parameters.SchemaXml, addToDefaultView, parameters.Options);
		return GetFieldByInternalName(strName);
	}

	internal string AddFieldAsXmlFromContentType(string schemaXml)
	{
		return AddFieldAsXmlInternal(schemaXml, addToDefaultView: false, SPAddFieldOptions.AddFieldInternalNameHint);
	}

	public void Delete(string strName)
	{
		using (new SPIgnoreCustomFieldTypeErrorsInScope(this))
		{
			if (ReadOnly)
			{
				throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection"));
			}
			EnsureFieldsData(bGetFullXML: false);
			SPField field = GetField(strName, bThrowException: false);
			if (field == null)
			{
				throw new ArgumentException();
			}
			if (!field.CanBeDeleted)
			{
				throw new InvalidOperationException();
			}
			if (field is SPFieldLookup { IsDependentLookup: false } sPFieldLookup)
			{
				string[] array = sPFieldLookup.GetDependentLookupInternalNames().ToArray();
				if (array.Length != 0)
				{
					throw new SPException(SPResource.GetString("DependentLookupsNotDeleted"));
				}
			}
			field.OnDeleting();
			string pHostAgent = "SPWeb";
			string typeName = field.FieldTypeDefinition.TypeName;
			if (m_List != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, m_List.InternalName);
				string bstrFieldXml = ((field.SchemaXml != null) ? field.SchemaXml : "");
				m_List.Lists.Web.Request.RemoveField(m_List.Lists.Web.Url, m_List.InternalName, field.InternalName, bstrFieldXml);
				pHostAgent = m_List.GetType().Name;
			}
			else
			{
				DeleteFromWeb(field);
			}
			SetFieldsStateAsDirty();
			FieldsTrackLog usageEvent = new FieldsTrackLog("Delete", typeName, pHostAgent);
			SPSimpleUsageEventLog.WriteLog(usageEvent);
		}
	}
}
