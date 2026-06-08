using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CamlQuery", ServerTypeId = "{3d248d7b-fc86-40a3-aa97-02a75d69fb8a}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPQuery
{
	[Flags]
	internal enum SPQueryOpt : uint
	{
		None = 0u,
		UniqueId = 1u,
		ItemId = 2u,
		IgnoreCollation = 4u,
		ManyItemIds = 8u,
		ManyFolders = 0x10u,
		SearchCrawl = 0x40u,
		ItemIdRange = 0x80u,
		FileRef = 0x100u,
		OptimizeLookups = 0x200u,
		OptimizeSyncFolders = 0x400u,
		OrderByIndexNvp = 0x800u,
		OrderByIndexID = 0x1000u,
		OrderByIndexFileRef = 0x2000u,
		IncrementalResults = 0x4000u
	}

	internal const uint QueryOptOrderByIndex = 6144u;

	internal const int MaxFileRefInValues = 15;

	private const string BDC_TRIVIAL_QUERY = "<Where><Eq><FieldRef Name=\"BdcIdentity\"/><Value Type=\"Text\"></Value></Eq></Where>";

	private const string BDC_TRIVIAL_QUERY_FIELDREF = "<FieldRef Name=\"BdcIdentity\"/>";

	private bool m_bIncludeMandatoryColumns;

	private bool m_bRecurrenceOrderBy;

	private bool m_bExpandUserField;

	private string m_strMethod;

	private XmlNode m_xnMethod;

	private IView m_iviewFinder;

	private string m_strQuery;

	private string m_strAggregate;

	private string m_strViewFields;

	private string m_strProjectedFields;

	private string m_strJoins;

	private uint m_RowLimit = 2147483647u;

	private string m_folderServerRelativeUrl;

	private SPResourcePath m_folderServerRelativePath;

	private SPFolder m_Folder;

	private string m_strViewAttributes;

	private SAFEARRAYFLAGS m_SafeArrayFlags;

	private SPList m_List;

	private int m_iMeetingInstanceId = -3;

	private string m_strViewXml;

	private SPListItemCollectionPosition m_licpPos;

	private bool m_bIndividualProperties;

	private bool m_bIncludePermissions;

	private bool m_bIncludeAttachmentUrls;

	private bool m_bIncludeAttachmentVersion;

	private bool m_bIncludeViewFieldsOnly;

	private bool m_bConsiderManagedPipe;

	private SPListGetDataTableOptions m_DataTableOptions;

	private int m_iSingleItemId;

	private DateTime m_CalendarDate = DateTime.MinValue;

	private SPQueryOpt m_grfQueryOpt;

	private SPQueryThrottleOption m_queryThrottleMode;

	internal bool? m_bExpandUserFieldState = null;

	private bool m_brenderForDataView;

	private bool m_bUseServerFormat;

	public string Method
	{
		get
		{
			return m_strMethod;
		}
		set
		{
			m_strMethod = value;
		}
	}

	private XmlNode MethodXml
	{
		get
		{
			if (m_xnMethod == null && !string.IsNullOrEmpty(m_strMethod))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strMethod)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				m_xnMethod = xmlDocument.DocumentElement;
			}
			return m_xnMethod;
		}
	}

	public string Query
	{
		get
		{
			return m_strQuery;
		}
		set
		{
			m_strQuery = value;
		}
	}

	internal string Aggregate
	{
		get
		{
			return m_strAggregate;
		}
		set
		{
			m_strAggregate = value;
		}
	}

	public string ViewFields
	{
		get
		{
			return m_strViewFields;
		}
		set
		{
			m_strViewFields = value;
		}
	}

	internal bool HasViewFields { get; set; }

	public string Joins
	{
		get
		{
			return m_strJoins;
		}
		set
		{
			m_strJoins = value;
		}
	}

	public string ProjectedFields
	{
		get
		{
			return m_strProjectedFields;
		}
		set
		{
			m_strProjectedFields = value;
		}
	}

	public uint RowLimit
	{
		get
		{
			return m_RowLimit;
		}
		set
		{
			m_RowLimit = value;
		}
	}

	public string ViewAttributes
	{
		get
		{
			return m_strViewAttributes;
		}
		set
		{
			m_strViewAttributes = value;
		}
	}

	public int MeetingInstanceId
	{
		get
		{
			return m_iMeetingInstanceId;
		}
		set
		{
			m_iMeetingInstanceId = value;
		}
	}

	public bool IncludeMandatoryColumns
	{
		get
		{
			return m_bIncludeMandatoryColumns;
		}
		set
		{
			m_bIncludeMandatoryColumns = value;
		}
	}

	public bool RecurrenceOrderBy
	{
		get
		{
			return m_bRecurrenceOrderBy;
		}
		set
		{
			m_bRecurrenceOrderBy = value;
		}
	}

	public bool ExpandUserField
	{
		get
		{
			return m_bExpandUserField;
		}
		set
		{
			m_bExpandUserField = value;
			m_bExpandUserFieldState = m_bExpandUserField;
		}
	}

	[ClientCallable(Name = "FolderServerRelativeUrl")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[PoundPercentUnsafe(Message = "Use FolderServerRelativePath instead", ID = "a3bb411f-25a7-4ca3-933c-e436e785e049")]
	internal string FolderServerRelativeUrl_Client
	{
		get
		{
			return m_folderServerRelativeUrl;
		}
		set
		{
			if (value != null && m_folderServerRelativePath != null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPQuery_SetTwoFolderProperties"));
			}
			m_folderServerRelativeUrl = value;
		}
	}

	[ClientCallable(Name = "FolderServerRelativePath", IsBeta = true)]
	internal SPResourcePath FolderServerRelativePath_Client
	{
		get
		{
			return m_folderServerRelativePath;
		}
		set
		{
			if (value != null && m_folderServerRelativeUrl != null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPQuery_SetTwoFolderProperties"));
			}
			m_folderServerRelativePath = value;
		}
	}

	public SPFolder Folder
	{
		get
		{
			return m_Folder;
		}
		set
		{
			m_Folder = value;
		}
	}

	public bool IncludeAllUserPermissions
	{
		get
		{
			return GetSafeArrayFlag((SAFEARRAYFLAGS)8);
		}
		set
		{
			SetSafeArrayFlag(value, (SAFEARRAYFLAGS)8);
		}
	}

	[ClientCallableProperty(Name = "DatesInUtc")]
	public bool DatesInUtc
	{
		get
		{
			return GetSafeArrayFlag((SAFEARRAYFLAGS)1);
		}
		set
		{
			SetSafeArrayFlag(value, (SAFEARRAYFLAGS)1);
		}
	}

	public bool AutoHyperlink
	{
		get
		{
			return GetSafeArrayFlag((SAFEARRAYFLAGS)2);
		}
		set
		{
			SetSafeArrayFlag(value, (SAFEARRAYFLAGS)2);
		}
	}

	public bool ExpandRecurrence
	{
		get
		{
			return GetSafeArrayFlag((SAFEARRAYFLAGS)4);
		}
		set
		{
			SetSafeArrayFlag(value, (SAFEARRAYFLAGS)4);
		}
	}

	public DateTime CalendarDate
	{
		get
		{
			return m_CalendarDate;
		}
		set
		{
			m_CalendarDate = value;
		}
	}

	internal bool CacheRowsetAndId
	{
		get
		{
			return GetSafeArrayFlag((SAFEARRAYFLAGS)16);
		}
		set
		{
			SetSafeArrayFlag(value, (SAFEARRAYFLAGS)16);
		}
	}

	internal int SingleItemId
	{
		get
		{
			return m_iSingleItemId;
		}
		set
		{
			m_iSingleItemId = value;
			if (m_iSingleItemId != 0)
			{
				ItemIdQuery = true;
				QueryOpt |= SPQueryOpt.ItemId;
			}
			else
			{
				ItemIdQuery = false;
			}
		}
	}

	internal SPQueryOpt QueryOpt
	{
		get
		{
			return m_grfQueryOpt;
		}
		set
		{
			m_grfQueryOpt = value;
		}
	}

	internal SPQueryOpt OrderByOpt { get; set; }

	public bool ItemIdQuery
	{
		get
		{
			return (m_grfQueryOpt & SPQueryOpt.ItemIdRange) != 0;
		}
		set
		{
			if (value)
			{
				m_grfQueryOpt |= SPQueryOpt.ItemIdRange;
			}
			else
			{
				m_grfQueryOpt &= ~SPQueryOpt.ItemIdRange;
			}
		}
	}

	internal SAFEARRAYFLAGS SafeArrayFlags => m_SafeArrayFlags;

	public bool IndividualProperties
	{
		get
		{
			return m_bIndividualProperties;
		}
		set
		{
			m_bIndividualProperties = value;
		}
	}

	public bool IncludePermissions
	{
		get
		{
			return m_bIncludePermissions;
		}
		set
		{
			m_bIncludePermissions = value;
		}
	}

	public bool IncludeAttachmentUrls
	{
		get
		{
			return m_bIncludeAttachmentUrls;
		}
		set
		{
			m_bIncludeAttachmentUrls = value;
		}
	}

	public bool IncludeAttachmentVersion
	{
		get
		{
			return m_bIncludeAttachmentVersion;
		}
		set
		{
			m_bIncludeAttachmentVersion = value;
		}
	}

	public SPQueryThrottleOption QueryThrottleMode
	{
		get
		{
			return m_queryThrottleMode;
		}
		set
		{
			m_queryThrottleMode = value;
		}
	}

	[ClientCallable]
	internal bool AllowIncrementalResults { get; set; }

	internal bool EnableDynamicFieldIndexing { get; set; }

	public bool ViewFieldsOnly
	{
		get
		{
			return m_bIncludeViewFieldsOnly;
		}
		set
		{
			m_bIncludeViewFieldsOnly = value;
		}
	}

	internal bool RenderForDataView
	{
		get
		{
			return m_brenderForDataView;
		}
		set
		{
			m_brenderForDataView = value;
		}
	}

	internal bool UseServerDataFormat
	{
		get
		{
			return m_bUseServerFormat;
		}
		set
		{
			m_bUseServerFormat = value;
		}
	}

	internal bool ConsiderManagedPipe
	{
		get
		{
			return m_bConsiderManagedPipe;
		}
		set
		{
			m_bConsiderManagedPipe = value;
		}
	}

	internal SPListGetDataTableOptions DataTableOptions
	{
		get
		{
			return m_DataTableOptions;
		}
		set
		{
			m_DataTableOptions = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "aa", Value = "It MUST defines view element")]
	[ClientCallable]
	public string ViewXml
	{
		get
		{
			return GetViewXml(bDontAddViewFieldsIfEmpty: false);
		}
		set
		{
			m_strViewXml = value;
			ExtractJoinsAndProjectedFieldsFromView();
		}
	}

	internal SPList List
	{
		get
		{
			return m_List;
		}
		set
		{
			m_List = value;
		}
	}

	[ClientCallable]
	public SPListItemCollectionPosition ListItemCollectionPosition
	{
		get
		{
			return m_licpPos;
		}
		set
		{
			m_licpPos = value;
		}
	}

	internal static SPQuery TrivialQuery
	{
		get
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">-1</Value></Eq></Where>";
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/>";
			return sPQuery;
		}
	}

	internal static SPQuery TrivialQueryUtc
	{
		get
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">-1</Value></Eq></Where>";
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/>";
			sPQuery.DatesInUtc = true;
			return sPQuery;
		}
	}

	internal static SPQuery TrivialQueryExternalList
	{
		get
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"BdcIdentity\"/><Value Type=\"Text\"></Value></Eq></Where>";
			sPQuery.ViewFields = "<FieldRef Name=\"BdcIdentity\"/>";
			return sPQuery;
		}
	}

	internal static SPQuery TrivialQueryExternalListUtc
	{
		get
		{
			SPQuery trivialQueryExternalList = TrivialQueryExternalList;
			trivialQueryExternalList.DatesInUtc = true;
			return trivialQueryExternalList;
		}
	}

	internal IView FinderView
	{
		get
		{
			if (m_iviewFinder == null && m_List != null && m_List.HasExternalDataSource)
			{
				XmlNode methodXml = MethodXml;
				SPListDataSource dataSource = m_List.DataSource;
				IMethodInstance val = dataSource.DetermineFinderByMethodXml(methodXml);
				m_iviewFinder = dataSource.Entity.GetFinderView(((IMetadataStruct)val).Name);
			}
			return m_iviewFinder;
		}
	}

	public SPQuery()
	{
	}

	public SPQuery(SPView view)
	{
		m_strMethod = view.Method;
		m_xnMethod = view.GetNodeFromXmlDom("Method");
		m_strQuery = view.Query;
		m_strViewFields = view.ViewFields.SchemaXml;
		m_RowLimit = view.RowLimit;
		m_List = view.ParentList;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		XmlAttributeCollection attributes = view.Node.Attributes;
		int count = attributes.Count;
		for (int i = 0; i < count; i++)
		{
			XmlAttribute xmlAttribute = attributes[i];
			xmlTextWriter.WriteAttributeString(xmlAttribute.Name, xmlAttribute.Value);
		}
		m_strViewAttributes = stringWriter.ToString();
	}

	internal SPQuery(SPQuery query)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Method = query.Method;
		m_xnMethod = query.m_xnMethod;
		Query = query.Query;
		ViewFields = query.ViewFields;
		RowLimit = query.RowLimit;
		ViewAttributes = query.ViewAttributes;
		MeetingInstanceId = query.MeetingInstanceId;
		IncludeMandatoryColumns = query.IncludeMandatoryColumns;
		RecurrenceOrderBy = query.RecurrenceOrderBy;
		IndividualProperties = query.IndividualProperties;
		IncludePermissions = query.IncludePermissions;
		Folder = query.Folder;
		DatesInUtc = query.DatesInUtc;
		List = query.List;
		ListItemCollectionPosition = query.ListItemCollectionPosition;
		m_SafeArrayFlags = query.SafeArrayFlags;
		ViewFieldsOnly = query.ViewFieldsOnly;
		RenderForDataView = query.RenderForDataView;
		ExpandUserField = query.ExpandUserField;
		Aggregate = query.Aggregate;
		Joins = query.Joins;
		ProjectedFields = query.ProjectedFields;
		ExpandRecurrence = query.ExpandRecurrence;
		AutoHyperlink = query.AutoHyperlink;
	}

	internal static SPQuery TrivialItemQuery(int itemID, SPFolder rootfolder, bool expandUserField = false)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">" + itemID.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
		sPQuery.SingleItemId = itemID;
		string viewAttributes;
		if (rootfolder == null)
		{
			viewAttributes = "Scope=\"RecursiveAll\" ";
		}
		else
		{
			viewAttributes = string.Empty;
			sPQuery.Folder = rootfolder;
		}
		sPQuery.ViewAttributes = viewAttributes;
		if (expandUserField)
		{
			sPQuery.ExpandUserField = true;
		}
		return sPQuery;
	}

	private bool GetSafeArrayFlag(SAFEARRAYFLAGS saflag)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		return (m_SafeArrayFlags & saflag) != 0;
	}

	private void SetSafeArrayFlag(bool bValue, SAFEARRAYFLAGS saflag)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (bValue)
		{
			m_SafeArrayFlags |= saflag;
		}
		else
		{
			m_SafeArrayFlags &= ~saflag;
		}
	}

	private bool MethodAllowsField(SPField fldCandidate)
	{
		return SPExternalList.FieldAllowedForSPQuery(fldCandidate, this);
	}

	internal string PeekViewXml()
	{
		return m_strViewXml;
	}

	internal string GetViewXml(bool bDontAddViewFieldsIfEmpty)
	{
		if (m_strViewXml != null)
		{
			return m_strViewXml;
		}
		StringBuilder stringBuilder = new StringBuilder("<View");
		if (m_strViewAttributes != null)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(m_strViewAttributes);
		}
		stringBuilder.Append(">");
		if (!string.IsNullOrEmpty(m_strMethod))
		{
			stringBuilder.Append(m_strMethod);
		}
		stringBuilder.Append("<Query>");
		if (!string.IsNullOrEmpty(m_strQuery))
		{
			stringBuilder.Append(m_strQuery);
		}
		stringBuilder.Append("</Query>");
		if (!string.IsNullOrEmpty(m_strAggregate))
		{
			stringBuilder.Append(m_strAggregate);
		}
		if (string.IsNullOrEmpty(m_strViewFields))
		{
			if (m_List == null)
			{
				throw new Exception(SPResource.GetString("ListPropertyNotSet"));
			}
			if (!bDontAddViewFieldsIfEmpty)
			{
				SPFieldCollection fields = m_List.Fields;
				stringBuilder.Append("<ViewFields>");
				foreach (SPField item in fields)
				{
					if (m_List == null || !m_List.HasExternalDataSource || MethodAllowsField(item))
					{
						stringBuilder.Append("<FieldRef Name=\"");
						stringBuilder.Append(item.InternalName);
						stringBuilder.Append("\" />");
					}
				}
				if (!string.IsNullOrEmpty(m_strProjectedFields))
				{
					using StringReader input = new StringReader(m_strProjectedFields);
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
					using XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
					while (xmlReader.Read())
					{
						if (xmlReader.NodeType == XmlNodeType.Element)
						{
							string attribute = xmlReader.GetAttribute("Name");
							if (attribute == null)
							{
								ULS.SendTraceTag(2021159015u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Invalid projected field encountered when creating maximal view.");
								continue;
							}
							stringBuilder.Append("<FieldRef Name=\"");
							stringBuilder.Append(attribute);
							stringBuilder.Append("\" />");
						}
					}
				}
				stringBuilder.Append("</ViewFields>");
			}
		}
		else
		{
			stringBuilder.Append("<ViewFields>");
			stringBuilder.Append(m_strViewFields);
			stringBuilder.Append("</ViewFields>");
		}
		if (!string.IsNullOrEmpty(m_strProjectedFields))
		{
			stringBuilder.Append("<ProjectedFields>");
			stringBuilder.Append(m_strProjectedFields);
			stringBuilder.Append("</ProjectedFields>");
		}
		if (!string.IsNullOrEmpty(m_strJoins))
		{
			stringBuilder.Append("<Joins>");
			stringBuilder.Append(m_strJoins);
			stringBuilder.Append("</Joins>");
		}
		stringBuilder.Append("<RowLimit Paged=\"TRUE\">");
		stringBuilder.Append(m_RowLimit);
		stringBuilder.Append("</RowLimit>");
		stringBuilder.Append("</View>");
		m_strViewXml = stringBuilder.ToString();
		return m_strViewXml;
	}

	internal void ExtractJoinsAndProjectedFieldsFromView()
	{
		if (string.IsNullOrEmpty(m_strViewXml))
		{
			return;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strViewXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//View/Joins");
			if (xmlNode != null)
			{
				Joins = xmlNode.InnerXml;
			}
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//View/ProjectedFields");
			if (xmlNode2 != null)
			{
				ProjectedFields = xmlNode2.InnerXml;
			}
		}
		catch (XmlException)
		{
		}
	}

	internal void LogFeatureUse(string prefix, string suffix)
	{
		if (!string.IsNullOrEmpty(Aggregate))
		{
			SPFeatureUseProvider.LogFeatureUse(prefix + "Aggregate" + suffix);
		}
		if (!string.IsNullOrEmpty(ProjectedFields))
		{
			SPFeatureUseProvider.LogFeatureUse(prefix + "ProjectedFields" + suffix);
		}
		if (!string.IsNullOrEmpty(Joins))
		{
			SPFeatureUseProvider.LogFeatureUse(prefix + "Joins" + suffix);
		}
		if (MeetingInstanceId != -3)
		{
			SPFeatureUseProvider.LogFeatureUse(prefix + "MeetingInstance" + suffix);
		}
		if (QueryOpt != SPQueryOpt.None)
		{
			if ((QueryOpt & SPQueryOpt.UniqueId) == SPQueryOpt.UniqueId)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "UniqueId" + suffix);
			}
			if ((QueryOpt & SPQueryOpt.ItemId) == SPQueryOpt.ItemId)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "ItemId" + suffix);
			}
			if ((QueryOpt & SPQueryOpt.IgnoreCollation) == SPQueryOpt.IgnoreCollation)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "IgnoreCollation" + suffix);
			}
			if ((QueryOpt & SPQueryOpt.ManyItemIds) == SPQueryOpt.ManyItemIds)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "ManyItemIds" + suffix);
			}
			if ((QueryOpt & SPQueryOpt.ManyFolders) == SPQueryOpt.ManyFolders)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "ManyFolders" + suffix);
			}
			if ((QueryOpt & SPQueryOpt.SearchCrawl) == SPQueryOpt.SearchCrawl)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "SearchCrawl" + suffix);
			}
			if ((QueryOpt & SPQueryOpt.FileRef) == SPQueryOpt.FileRef)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "FileRef" + suffix);
			}
		}
	}
}
