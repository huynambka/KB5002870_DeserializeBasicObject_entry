using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200151A RID: 5402
	[SubsetCallableType]
	[ClientCallableType(Name = "ListItemCollection", CollectionChildItemType = typeof(SPListItem), ServerTypeId = "{1722DF25-A4D3-44bb-A1C6-04DBB90E9D91}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPListItemCollection : SPBaseCollection, IEnumerable
	{
		// Token: 0x0600DC43 RID: 56387 RVA: 0x00569873 File Offset: 0x00567A73
		internal SPListItemCollection(SPList list, SPQuery query)
			: this(list, query, null)
		{
		}

		// Token: 0x0600DC44 RID: 56388 RVA: 0x0056987E File Offset: 0x00567A7E
		internal SPListItemCollection(SPList list, SPQuery query, string strViewName)
		{
			this.m_bNeedToFetch = true;
			this.m_bRecurrencePatternV3 = true;
			this.m_iListVersion = -1;
			this.m_iListScopeRow = -1;
			base..ctor();
			this.Init(list, query, strViewName);
		}

		// Token: 0x0600DC45 RID: 56389 RVA: 0x005698AB File Offset: 0x00567AAB
		internal SPListItemCollection(SPList list, SPQuery query, string strViewName, string strQualifer)
		{
			this.m_bNeedToFetch = true;
			this.m_bRecurrencePatternV3 = true;
			this.m_iListVersion = -1;
			this.m_iListScopeRow = -1;
			base..ctor();
			this.Init(list, query, strViewName);
			this.m_strQualifier = strQualifer;
			this.m_bFetchRenderedView = true;
		}

		// Token: 0x0600DC46 RID: 56390 RVA: 0x005698E7 File Offset: 0x00567AE7
		internal SPListItemCollection()
		{
			this.m_bNeedToFetch = true;
			this.m_bRecurrencePatternV3 = true;
			this.m_iListVersion = -1;
			this.m_iListScopeRow = -1;
			base..ctor();
		}

		// Token: 0x0600DC47 RID: 56391 RVA: 0x0056990C File Offset: 0x00567B0C
		internal SPListItemCollection(SPListItemCollection coll1, SPListItemCollection coll2)
		{
			this.m_bNeedToFetch = true;
			this.m_bRecurrencePatternV3 = true;
			this.m_iListVersion = -1;
			this.m_iListScopeRow = -1;
			base..ctor();
			coll1.EnsureListItemsData();
			coll2.m_List.Lists.Web.Request.SetVar(SPAlternateUrl.ContextUri.OriginalString, "IsGroupRender", "1");
			coll2.EnsureListItemsData();
			this.m_coll1 = coll1;
			this.m_coll2 = coll2;
			this.m_strFields = coll2.m_strFields;
			this.m_List = coll2.m_List;
			this.m_strViewName = coll2.m_strViewName;
			this.m_licpPos = coll2.m_licpPos;
			this.m_licpPosPrev = coll2.m_licpPosPrev;
			this.m_rowCount = coll2.m_rowCount;
			this.m_filterLink = coll2.m_filterLink;
			this.m_iRowCount = coll1.m_iRowCount + coll2.m_iRowCount;
			this.m_arrDirtyItems = new bool[this.m_iRowCount];
			for (int i = 0; i < this.m_iRowCount; i++)
			{
				this.m_arrDirtyItems[i] = false;
			}
			this.m_bNeedToFetch = false;
		}

		// Token: 0x0600DC48 RID: 56392 RVA: 0x00569A1C File Offset: 0x00567C1C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void Init(SPList list, SPQuery query, string strViewName)
		{
			if (query.FolderServerRelativePath_Client != null)
			{
				query.Folder = list.ParentWeb.GetFolder(query.FolderServerRelativePath_Client);
			}
			else if (query.FolderServerRelativeUrl_Client != null)
			{
				query.Folder = list.ParentWeb.GetFolder(query.FolderServerRelativeUrl_Client);
			}
			this.m_List = list;
			this.m_Query = query;
			if (this.m_Query != null)
			{
				this.m_Query.List = this.m_List;
			}
			this.m_strViewName = strViewName;
			this.m_iCollection = this as ISPListItemCollection;
		}

		// Token: 0x170043D2 RID: 17362
		// (get) Token: 0x0600DC49 RID: 56393 RVA: 0x00569AA9 File Offset: 0x00567CA9
		// (set) Token: 0x0600DC4A RID: 56394 RVA: 0x00569AB1 File Offset: 0x00567CB1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
		protected bool XMLUseAllProperties
		{
			get
			{
				return this.m_bAllProperties;
			}
			set
			{
				this.m_bAllProperties = value;
			}
		}

		// Token: 0x170043D3 RID: 17363
		// (get) Token: 0x0600DC4B RID: 56395 RVA: 0x00569ABA File Offset: 0x00567CBA
		internal override bool IsDirty
		{
			get
			{
				return this.m_bNeedToFetch;
			}
		}

		// Token: 0x0600DC4C RID: 56396 RVA: 0x00569AC2 File Offset: 0x00567CC2
		internal void SetIsDirty(bool bDirty)
		{
			if (this.m_bNeedToFetch != bDirty)
			{
				if (!bDirty)
				{
					if (this.m_arrItemsData != null)
					{
						this.m_bNeedToFetch = bDirty;
						return;
					}
				}
				else
				{
					this.m_bNeedToFetch = bDirty;
				}
			}
		}

		// Token: 0x170043D4 RID: 17364
		// (get) Token: 0x0600DC4D RID: 56397 RVA: 0x00569AE7 File Offset: 0x00567CE7
		// (set) Token: 0x0600DC4E RID: 56398 RVA: 0x00569AEF File Offset: 0x00567CEF
		internal bool AvoidUserLookupForSelect
		{
			get
			{
				return this.m_avoidUserLookupForSelect;
			}
			set
			{
				this.m_avoidUserLookupForSelect = value;
			}
		}

		// Token: 0x170043D5 RID: 17365
		// (get) Token: 0x0600DC4F RID: 56399 RVA: 0x00569AF8 File Offset: 0x00567CF8
		// (set) Token: 0x0600DC50 RID: 56400 RVA: 0x00569B00 File Offset: 0x00567D00
		internal bool IsRecurrencePatternV3
		{
			get
			{
				return this.m_bRecurrencePatternV3;
			}
			set
			{
				this.m_bRecurrencePatternV3 = value;
			}
		}

		// Token: 0x170043D6 RID: 17366
		// (get) Token: 0x0600DC51 RID: 56401 RVA: 0x00569B09 File Offset: 0x00567D09
		// (set) Token: 0x0600DC52 RID: 56402 RVA: 0x00569B11 File Offset: 0x00567D11
		internal bool XMLAppendOnlyHistory
		{
			get
			{
				return this.m_bAppendOnlyHistory;
			}
			set
			{
				this.m_bAppendOnlyHistory = value;
			}
		}

		// Token: 0x0600DC53 RID: 56403 RVA: 0x00569B1C File Offset: 0x00567D1C
		internal void UpdateListItemPosition(string previousID, string nextID)
		{
			if (!string.IsNullOrWhiteSpace(nextID))
			{
				if (this.m_licpPos != null)
				{
					this.m_licpPos.PagingDict["p_ID"] = nextID;
					this.m_licpPos.PagingInfo = this.m_licpPos.SerializePagingInfo();
				}
				else
				{
					this.m_licpPos = new SPListItemCollectionPosition("Paged=TRUE&p_ID=" + nextID);
				}
			}
			else
			{
				this.m_licpPos = null;
			}
			if (!string.IsNullOrWhiteSpace(previousID))
			{
				if (this.m_licpPosPrev != null)
				{
					this.m_licpPosPrev.PagingDict["p_ID"] = previousID;
					this.m_licpPosPrev.PagingInfo = this.m_licpPosPrev.SerializePagingInfo();
					return;
				}
				this.m_licpPosPrev = new SPListItemCollectionPosition("Paged=TRUE&PagedPrev=TRUE&p_ID=" + previousID);
			}
		}

		// Token: 0x170043D7 RID: 17367
		// (get) Token: 0x0600DC54 RID: 56404 RVA: 0x00569BD9 File Offset: 0x00567DD9
		[ClientCallable]
		public SPListItemCollectionPosition ListItemCollectionPosition
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_licpPos;
			}
		}

		// Token: 0x170043D8 RID: 17368
		// (get) Token: 0x0600DC55 RID: 56405 RVA: 0x00569BE7 File Offset: 0x00567DE7
		// (set) Token: 0x0600DC56 RID: 56406 RVA: 0x00569BEF File Offset: 0x00567DEF
		internal SPListItemEntityCollectionQuery EntitySetQuery { get; set; }

		// Token: 0x170043D9 RID: 17369
		// (get) Token: 0x0600DC57 RID: 56407 RVA: 0x00569BF8 File Offset: 0x00567DF8
		internal SPListItemCollectionPosition PreviousPage
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_licpPosPrev;
			}
		}

		// Token: 0x170043DA RID: 17370
		// (get) Token: 0x0600DC58 RID: 56408 RVA: 0x00569C06 File Offset: 0x00567E06
		internal string FilterLink
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_filterLink;
			}
		}

		// Token: 0x170043DB RID: 17371
		// (get) Token: 0x0600DC59 RID: 56409 RVA: 0x00569C14 File Offset: 0x00567E14
		internal string RowCount
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_rowCount;
			}
		}

		// Token: 0x170043DC RID: 17372
		// (get) Token: 0x0600DC5A RID: 56410 RVA: 0x00569C22 File Offset: 0x00567E22
		private bool UseBooleanDataType
		{
			get
			{
				return this.m_Query != null && (this.m_Query.DataTableOptions & SPListGetDataTableOptions.UseBooleanDataType) != SPListGetDataTableOptions.None;
			}
		}

		// Token: 0x170043DD RID: 17373
		// (get) Token: 0x0600DC5B RID: 56411 RVA: 0x00569C41 File Offset: 0x00567E41
		private bool UseCalculatedDataType
		{
			get
			{
				return this.m_Query != null && (this.m_Query.DataTableOptions & SPListGetDataTableOptions.UseCalculatedDataType) != SPListGetDataTableOptions.None;
			}
		}

		// Token: 0x170043DE RID: 17374
		// (get) Token: 0x0600DC5C RID: 56412 RVA: 0x00569C60 File Offset: 0x00567E60
		private bool RetrieveLookupIds
		{
			get
			{
				return this.m_Query != null && (this.m_Query.DataTableOptions & SPListGetDataTableOptions.RetrieveLookupIdsOnly) != SPListGetDataTableOptions.None;
			}
		}

		// Token: 0x170043DF RID: 17375
		// (get) Token: 0x0600DC5D RID: 56413 RVA: 0x00569C80 File Offset: 0x00567E80
		private XmlDocument QueryViewXmlDocument
		{
			get
			{
				if (this.m_xdQueryView == null && this.QueryInternal != null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.QueryInternal.ViewXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					this.m_xdQueryView = xmlDocument;
				}
				return this.m_xdQueryView;
			}
		}

		// Token: 0x170043E0 RID: 17376
		// (get) Token: 0x0600DC5E RID: 56414 RVA: 0x00569CF0 File Offset: 0x00567EF0
		public SPFieldCollection Fields
		{
			get
			{
				if (this.m_Fields == null)
				{
					this.m_Fields = new SPFieldCollection(this);
				}
				return this.m_Fields;
			}
		}

		// Token: 0x170043E1 RID: 17377
		// (get) Token: 0x0600DC5F RID: 56415 RVA: 0x00569D0C File Offset: 0x00567F0C
		public SPList List
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x170043E2 RID: 17378
		// (get) Token: 0x0600DC60 RID: 56416 RVA: 0x00569D14 File Offset: 0x00567F14
		internal bool UsesProjectedFields
		{
			get
			{
				return this.m_bUsesProjectedFields;
			}
		}

		// Token: 0x170043E3 RID: 17379
		// (get) Token: 0x0600DC61 RID: 56417 RVA: 0x00569D1C File Offset: 0x00567F1C
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureListItemsData();
				return this.m_iRowCount;
			}
		}

		// Token: 0x0600DC62 RID: 56418 RVA: 0x00569D2C File Offset: 0x00567F2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override IEnumerator GetEnumerator()
		{
			IEnumerator enumerator;
			if (this.HasExternalDataSource)
			{
				enumerator = new SPEntityInstanceEnumerator(this);
			}
			else
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				enumerator = new SPBaseCollection.SPEnumerator(this);
			}
			return enumerator;
		}

		// Token: 0x170043E4 RID: 17380
		// (get) Token: 0x0600DC63 RID: 56419 RVA: 0x00569D62 File Offset: 0x00567F62
		public string XmlDataSchema
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_strSchema;
			}
		}

		// Token: 0x170043E5 RID: 17381
		// (get) Token: 0x0600DC64 RID: 56420 RVA: 0x00569D70 File Offset: 0x00567F70
		public int NumberOfFields
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_iColumnCount;
			}
		}

		// Token: 0x170043E6 RID: 17382
		// (get) Token: 0x0600DC65 RID: 56421 RVA: 0x00569D7E File Offset: 0x00567F7E
		public StringCollection QueryFieldNames
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return new StringCollection();
				}
				this.EnsureFieldMap();
				return this.m_mapFields.FieldNames;
			}
		}

		// Token: 0x170043E7 RID: 17383
		// (get) Token: 0x0600DC66 RID: 56422 RVA: 0x00569D9F File Offset: 0x00567F9F
		internal SPQuery QueryInternal
		{
			get
			{
				return this.m_Query;
			}
		}

		// Token: 0x170043E8 RID: 17384
		// (get) Token: 0x0600DC67 RID: 56423 RVA: 0x00569DA7 File Offset: 0x00567FA7
		public SPQuery SourceQuery
		{
			get
			{
				if (this.m_querySrc == null)
				{
					this.m_querySrc = new SPQuery(this.m_Query);
				}
				return this.m_querySrc;
			}
		}

		// Token: 0x170043E9 RID: 17385
		// (get) Token: 0x0600DC68 RID: 56424 RVA: 0x00569DC8 File Offset: 0x00567FC8
		internal object[,] ItemsData
		{
			get
			{
				this.EnsureListItemsData();
				return this.ConvertItemsDataTo2DArray();
			}
		}

		// Token: 0x0600DC69 RID: 56425 RVA: 0x00569DD8 File Offset: 0x00567FD8
		private object[,] ConvertItemsDataTo2DArray()
		{
			object[,] array = new object[this.m_iColumnCount, this.m_iRowCount];
			for (int i = 0; i < this.m_iRowCount; i++)
			{
				for (int j = 0; j < this.m_iColumnCount; j++)
				{
					array[j, i] = this.m_arrItemsData[j, i];
				}
			}
			return array;
		}

		// Token: 0x170043EA RID: 17386
		// (get) Token: 0x0600DC6A RID: 56426 RVA: 0x00569E2F File Offset: 0x0056802F
		internal uint UpdateVersion
		{
			get
			{
				return this.m_uiUpdateVersion;
			}
		}

		// Token: 0x170043EB RID: 17387
		// (get) Token: 0x0600DC6B RID: 56427 RVA: 0x00569E37 File Offset: 0x00568037
		internal List<object[]> EntityTable
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_lstEntityData;
			}
		}

		// Token: 0x170043EC RID: 17388
		// (get) Token: 0x0600DC6C RID: 56428 RVA: 0x00569E45 File Offset: 0x00568045
		internal List<int> EntityRowOrdering
		{
			get
			{
				this.EnsureListItemsData();
				return this.m_mapRowOrdering;
			}
		}

		// Token: 0x170043ED RID: 17389
		// (get) Token: 0x0600DC6D RID: 56429 RVA: 0x00569E53 File Offset: 0x00568053
		internal SPListItemEntityMetadata ListEntityMetadata
		{
			get
			{
				if (this.m_listEntityMetadata == null)
				{
					this.m_listEntityMetadata = new SPListItemEntityMetadata(this);
				}
				return this.m_listEntityMetadata;
			}
		}

		// Token: 0x170043EE RID: 17390
		// (get) Token: 0x0600DC6E RID: 56430 RVA: 0x00569E6F File Offset: 0x0056806F
		// (set) Token: 0x0600DC6F RID: 56431 RVA: 0x00569E77 File Offset: 0x00568077
		private SPField AdHocFieldToIndex { get; set; }

		// Token: 0x170043EF RID: 17391
		// (get) Token: 0x0600DC70 RID: 56432 RVA: 0x00569E80 File Offset: 0x00568080
		public string Xml
		{
			get
			{
				return this.GetXml(true);
			}
		}

		// Token: 0x0600DC71 RID: 56433 RVA: 0x00569E89 File Offset: 0x00568089
		internal string GetXml(bool allowRichText)
		{
			return this.GetXml(allowRichText, null);
		}

		// Token: 0x0600DC72 RID: 56434 RVA: 0x00569E94 File Offset: 0x00568094
		internal string GetXml(bool allowRichText, Hashtable changes)
		{
			XmlHelperFlags xmlHelperFlags = XmlHelperFlags.None;
			xmlHelperFlags = xmlHelperFlags.SetFlag(XmlHelperFlags.AllowRichText, allowRichText);
			string text;
			using (SPChunkedStringBuffer xmlInternal = this.GetXmlInternal(changes, xmlHelperFlags))
			{
				if (xmlInternal != null)
				{
					text = xmlInternal.ToString();
				}
				else
				{
					text = null;
				}
			}
			return text;
		}

		// Token: 0x0600DC73 RID: 56435 RVA: 0x00569EE4 File Offset: 0x005680E4
		internal SPChunkedStringBuffer GetXmlInternal(Hashtable changes, XmlHelperFlags flags)
		{
			this.EnsureListItemsData();
			this.EnsureFieldMap();
			int num = this.m_strSchema.LastIndexOf("</s:ElementType>", StringComparison.Ordinal);
			int num2 = ((num > 0) ? num : 0);
			num2 = num2 + 128 * this.m_iRowCount * this.m_iColumnCount + 4096;
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(num2);
			if (num > 0)
			{
				spchunkedStringBuffer.Append(this.m_strSchema, 0, num);
			}
			StringCollection stringCollection = null;
			bool bAllProperties = this.m_bAllProperties;
			if (this.m_iRowCount > 0 && this.m_Query.IndividualProperties)
			{
				this.PropertiesHelper(ref spchunkedStringBuffer, ref stringCollection, ref bAllProperties);
			}
			spchunkedStringBuffer.Append("</s:ElementType></s:Schema>");
			if (this.m_Query.IncludeAllUserPermissions)
			{
				this.EnsureListScopeData(flags.HasFlag(XmlHelperFlags.TrimScopes));
				if (this.m_Query.IncludePermissions)
				{
					this.EnsureListScopeDict();
				}
				else
				{
					spchunkedStringBuffer.Append(this.ListScopeXmlHelper(flags));
				}
			}
			spchunkedStringBuffer.Append("<rs:data ItemCount=\"");
			spchunkedStringBuffer.Append(this.Count.ToString(CultureInfo.InvariantCulture));
			if (this.m_licpPos != null && this.m_licpPos.PagingInfo != null)
			{
				spchunkedStringBuffer.Append("\" ListItemCollectionPositionNext=\"");
				spchunkedStringBuffer.AppendHTMLText(this.m_licpPos.PagingInfo, false);
			}
			spchunkedStringBuffer.Append("\">\r\n");
			flags = flags.SetFlag(XmlHelperFlags.AddPermissions, this.m_Query.IncludePermissions);
			flags = flags.SetFlag(XmlHelperFlags.AddServerRedir, this.m_Query.IncludePermissions | this.m_Query.IncludeAllUserPermissions);
			flags = flags.SetFlag(XmlHelperFlags.AllProperties, bAllProperties);
			flags = flags.SetFlag(XmlHelperFlags.AppendOnlyHistory, this.m_bAppendOnlyHistory);
			for (int i = 0; i < this.Count; i++)
			{
				spchunkedStringBuffer.Append("   ");
				this.XmlHelperCore(ref spchunkedStringBuffer, i, stringCollection, null, changes, flags);
			}
			spchunkedStringBuffer.Append("</rs:data>\r\n</xml>");
			return spchunkedStringBuffer;
		}

		// Token: 0x0600DC74 RID: 56436 RVA: 0x0056A0BA File Offset: 0x005682BA
		internal void SetListItemsStateAsDirty()
		{
			this.SetOnlyListItemsStateAsDirty();
			if (!this.m_bLoadingData)
			{
				this.m_List.Lists.SetListsStateAsDirty();
			}
		}

		// Token: 0x0600DC75 RID: 56437 RVA: 0x0056A0DA File Offset: 0x005682DA
		internal void SetListItemStateAsDirty(int iIndex)
		{
			if (iIndex >= 0 && !this.HasExternalDataSource)
			{
				this.m_arrDirtyItems[iIndex] = true;
			}
		}

		// Token: 0x0600DC76 RID: 56438 RVA: 0x0056A0F1 File Offset: 0x005682F1
		internal void SetOnlyListItemsStateAsDirty()
		{
			this.m_bNeedToFetch = true;
		}

		// Token: 0x0600DC77 RID: 56439 RVA: 0x0056A0FC File Offset: 0x005682FC
		internal void SetFileRefForDeleteDocLibItem(SPListItem item)
		{
			SPRequest request = this.m_List.Lists.Web.Request;
			SPResourcePath path = this.m_List.Lists.Web.Path;
			string text = (string)item.GetValue("FileRef");
			if (text == null)
			{
				throw new SPException(SPResource.GetString("MissingFileRef", new object[0]));
			}
			request.ClearAllVars(SPResourcePath.GetDecodedUrlOrDefault(path));
			StorePath storePath = default(StorePath);
			storePath.strPath = text;
			request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsfileref", storePath);
		}

		// Token: 0x0600DC78 RID: 56440 RVA: 0x0056A18D File Offset: 0x0056838D
		private int Int32FromByteArray(byte[] b, int i)
		{
			if (i + 4 > b.Length)
			{
				return 0;
			}
			return (int)b[i] | ((int)b[i + 1] << 8) | ((int)b[i + 2] << 16) | ((int)b[i + 3] << 24);
		}

		// Token: 0x0600DC79 RID: 56441 RVA: 0x0056A1B8 File Offset: 0x005683B8
		private ulong Uint64FromByteArray(byte[] b, int i)
		{
			if (i + 8 > b.Length)
			{
				return 0UL;
			}
			return (ulong)b[i] | ((ulong)b[i + 1] << 8) | ((ulong)b[i + 2] << 16) | ((ulong)b[i + 3] << 24) | ((ulong)b[i + 4] << 32) | ((ulong)b[i + 5] << 40) | ((ulong)b[i + 6] << 48) | ((ulong)b[i + 7] << 56);
		}

		// Token: 0x0600DC7A RID: 56442 RVA: 0x0056A219 File Offset: 0x00568419
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected string ListScopeXmlHelper()
		{
			return this.ListScopeXmlHelper(XmlHelperFlags.None);
		}

		// Token: 0x0600DC7B RID: 56443 RVA: 0x0056A224 File Offset: 0x00568424
		internal string ListScopeXmlHelper(XmlHelperFlags flags)
		{
			this.m_List.CheckPermissions(SPBasePermissions.EnumeratePermissions);
			Hashtable hashtable = ((flags.HasFlag(XmlHelperFlags.TrimScopes) && this.m_iListScopeRow > 0) ? new Hashtable(10) : null);
			if (hashtable != null)
			{
				this.EnsureFieldMap();
				if (this.m_mapFields != null)
				{
					int columnNumber = this.m_mapFields.GetColumnNumber("ScopeId", false);
					if (columnNumber != -1)
					{
						int attachmentColNumber = this.GetAttachmentColNumber();
						hashtable.Add(this.m_List.SecurableObjectImpl.ScopeId, null);
						for (int i = 0; i < this.Count; i++)
						{
							string columnData = this.GetColumnData(i, columnNumber, attachmentColNumber);
							int num = SPUtility.StsBinaryCompareIndexOf(columnData, ";#");
							if (num <= 0)
							{
								hashtable = null;
								break;
							}
							string text = columnData.Substring(num + 2);
							try
							{
								Guid guid = new Guid(text);
								if (!hashtable.Contains(guid))
								{
									hashtable.Add(guid, null);
								}
							}
							catch (FormatException)
							{
								hashtable = null;
							}
							catch (OverflowException)
							{
								hashtable = null;
							}
							if (hashtable == null)
							{
								break;
							}
						}
					}
				}
				if (hashtable != null && hashtable.Count == 0)
				{
					hashtable = null;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<scopes>\r\n");
			for (int j = 0; j < this.m_iListScopeRow; j++)
			{
				Guid guid2 = new Guid((byte[])this.m_arrListScopeData[0, j]);
				byte[] array = (byte[])this.m_arrListScopeData[1, j];
				if (hashtable == null || hashtable.Contains(guid2))
				{
					stringBuilder.Append("<scope id='{");
					stringBuilder.Append(guid2.ToString());
					stringBuilder.Append("}' >\r\n");
					if (array != null)
					{
						int num2 = this.Int32FromByteArray(array, 12);
						int num3 = 16;
						for (int k = 0; k < num2; k++)
						{
							int num4 = this.Int32FromByteArray(array, num3);
							num3 += 4;
							ulong num5 = this.Uint64FromByteArray(array, num3);
							num3 += 8;
							if (flags.HasFlag(XmlHelperFlags.IncludeDenyMask) && this.m_List.ParentWeb != null)
							{
								ulong denyPermissionsMask = (ulong)this.m_List.ParentWeb.Site.DenyPermissionsMask;
								num5 &= ~denyPermissionsMask;
							}
							stringBuilder.Append("<permission memberid='");
							stringBuilder.Append(num4);
							stringBuilder.Append("' mask='");
							stringBuilder.Append(num5);
							stringBuilder.Append("' />\r\n");
						}
					}
					stringBuilder.Append("</scope>\r\n");
				}
			}
			stringBuilder.Append("</scopes>\r\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600DC7C RID: 56444 RVA: 0x0056A4F4 File Offset: 0x005686F4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void EnsureListScopeData()
		{
			this.EnsureListScopeData(false);
		}

		// Token: 0x0600DC7D RID: 56445 RVA: 0x0056A500 File Offset: 0x00568700
		private void EnsureListScopeData(bool bTrimScopes)
		{
			if (this.m_iListScopeRow == -1)
			{
				if (this.m_List.HasUniqueScopes)
				{
					int num = (bTrimScopes ? this.m_Query.SingleItemId : 0);
					uint num2 = 0U;
					uint num3 = 0U;
					object obj = null;
					SPWeb web = this.m_List.Lists.Web;
					SPRequest request = web.Request;
					request.GetListScopeDataAsSafeArray(web.Url, this.m_List.InternalName, num, out num2, out num3, out obj);
					this.m_arrListScopeData = (object[,])obj;
					this.m_iListScopeRow = (int)num3;
					return;
				}
				this.m_arrListScopeData = null;
				this.m_iListScopeRow = 0;
			}
		}

		// Token: 0x0600DC7E RID: 56446 RVA: 0x0056A59C File Offset: 0x0056879C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void EnsureListScopeDict()
		{
			if (this.m_dictListScope != null || !this.m_List.HasUniqueScopes)
			{
				return;
			}
			this.m_dictListScope = new Hashtable();
			for (int i = 0; i < this.m_iListScopeRow; i++)
			{
				Guid guid = new Guid((byte[])this.m_arrListScopeData[0, i]);
				this.m_dictListScope[guid] = i;
			}
		}

		// Token: 0x0600DC7F RID: 56447 RVA: 0x0056A60C File Offset: 0x0056880C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void EnsureListItemsData()
		{
			if (!this.m_bNeedToFetch || this.m_List == null)
			{
				this.m_bNeedToFetch = false;
				return;
			}
			using (new SPMonitoredScope("EnsureListItemsData", 250U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(1)
			}))
			{
				if (this.HasExternalDataSource)
				{
					string empty = string.Empty;
					string empty2 = string.Empty;
					this.EnsureEntityDataViewAndOrdering(ref empty, ref empty2);
					this.m_iColumnCount = this.m_dictColumnsUsed.Count;
					if (this.m_Query.ListItemCollectionPosition != null)
					{
						if (!string.IsNullOrEmpty(empty2))
						{
							this.m_licpPos = new SPListItemCollectionPosition("Paged=TRUE&p_ID=" + empty2);
						}
						if (!string.IsNullOrEmpty(empty))
						{
							this.m_licpPosPrev = new SPListItemCollectionPosition("Paged=TRUE&PagedPrev=TRUE&p_ID=" + empty);
						}
					}
					this.m_strSchema = SPExternalList.GetSchemaXml(this);
					this.m_iRowCount = this.m_mapRowOrdering.Count;
				}
				else
				{
					string text = string.Empty;
					SPWeb web = this.m_List.Lists.Web;
					SPRequest request = web.Request;
					bool flag = true;
					this.PrepareSPQueryOpt(web);
					if (this.m_Query.ListItemCollectionPosition != null)
					{
						IDictionaryEnumerator enumerator = this.m_Query.ListItemCollectionPosition.PagingDict.GetEnumerator();
						while (enumerator.MoveNext())
						{
							request.SetVar(web.Url, enumerator.Key.ToString(), enumerator.Value.ToString());
						}
					}
					if (this.m_Query.IncludeMandatoryColumns)
					{
						request.SetVar(web.Url, "MandatoryColumns", "TRUE");
					}
					else
					{
						request.SetVar(web.Url, "MandatoryColumns", null);
					}
					if (this.m_Query.ViewFieldsOnly)
					{
						request.SetVar(web.Url, "HtmlViewFieldsOnly", "1");
					}
					else
					{
						request.SetVar(web.Url, "HtmlViewFieldsOnly", null);
					}
					if (this.m_Query.RenderForDataView)
					{
						request.SetVar(web.Url, "RenderForDataView", this.m_Query.UseServerDataFormat ? "1" : "2");
					}
					else
					{
						request.SetVar(web.Url, "RenderForDataView", null);
					}
					try
					{
						flag = this.m_List.HasUniqueScopes;
					}
					catch
					{
						ULS.SendTraceTag(655755U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPListItemCollection.EnsureListItemData: exception checking for unique scopes. Skip the mostly managed pipe.");
					}
					if (this.m_Query.ConsiderManagedPipe && this.m_Query.SafeArrayFlags == SAFEARRAYFLAGS.SAFEARRAYFLAG_NONE && this.m_Query.CalendarDate == DateTime.MinValue && !this.m_Query.IncludeMandatoryColumns && this.m_Query.ViewFieldsOnly && (this.m_Query.DataTableOptions & SPListGetDataTableOptions.RetrieveLookupIdsOnly) != SPListGetDataTableOptions.None && (this.m_Query.DataTableOptions & SPListGetDataTableOptions.UseBooleanDataType) != SPListGetDataTableOptions.None && (this.m_Query.DataTableOptions & SPListGetDataTableOptions.UseCalculatedDataType) != SPListGetDataTableOptions.None && !string.IsNullOrEmpty(this.m_Query.ViewFields) && string.IsNullOrEmpty(this.m_Query.ViewAttributes) && this.m_List.BaseType != SPBaseType.DiscussionBoard && !this.QueryIncludesMultiValueLookup(this.m_Query.ViewFields) && !flag)
					{
						ULS.SendTraceTag(963012918U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPListItemCollection.EnsureListItemData: Retrieving data through the managed pipe.");
						this.m_bUseManagedPipe = true;
					}
					if (!this.m_bFetchRenderedView)
					{
						if (this.m_Query.Folder != null)
						{
							request.SetStorePathVar(SPResourcePath.ToStorePath(web.Path), "RootFolder", (SPResourcePath.GetDecodedUrlOrDefault(this.m_Query.Folder.Path) == "*") ? SPResourcePath.ToStorePath(this.m_Query.Folder.Path) : SPResourcePath.ToStorePath(this.m_Query.Folder.ServerRelativePath));
						}
						else
						{
							StorePath storePath = default(StorePath);
							request.SetStorePathVar(SPResourcePath.ToStorePath(web.Path), "RootFolder", storePath);
						}
					}
					if (this.m_Query.RecurrenceOrderBy)
					{
						request.SetVar(this.List.Lists.Web.Url, "RecurrenceOrderBy", "TRUE");
					}
					else
					{
						request.SetVar(this.List.Lists.Web.Url, "RecurrenceOrderBy", null);
					}
					if (this.m_Query.ExpandUserField && !this.AvoidUserLookupForSelect)
					{
						request.SetVar(web.Url, "ExpandUserField", "TRUE");
					}
					else
					{
						request.SetVar(web.Url, "ExpandUserField", null);
					}
					if (this.m_Query.MeetingInstanceId != -3)
					{
						request.SetVar(web.Url, "InstanceID", this.m_Query.MeetingInstanceId.ToString());
					}
					else
					{
						request.SetVar(web.Url, "InstanceID", null);
						if (SPMeeting.IsMeetingWorkspaceWeb(web))
						{
							web.MeetingInformation.InitInstanceInfo();
						}
					}
					if (this.m_Query.SingleItemId != 0)
					{
						request.SetVar(web.Url, "ID", this.m_Query.SingleItemId.ToString());
					}
					else
					{
						request.SetVar(web.Url, "ID", null);
					}
					if (this.m_Query.QueryOpt != SPQuery.SPQueryOpt.None)
					{
						request.SetVar(web.Url, "QueryOpt", ((uint)this.m_Query.QueryOpt).ToString(CultureInfo.InvariantCulture));
					}
					else
					{
						request.SetVar(web.Url, "QueryOpt", null);
					}
					if (this.m_Query.QueryThrottleMode != SPQueryThrottleOption.Default)
					{
						request.SetVar(web.Url, "ThrottleMode", ((uint)this.m_Query.QueryThrottleMode).ToString(CultureInfo.InvariantCulture));
					}
					else
					{
						request.SetVar(web.Url, "ThrottleMode", null);
					}
					if (this.m_Query.ExpandRecurrence && this.m_Query.CalendarDate != DateTime.MinValue)
					{
						request.SetVar(web.Url, "CalendarDate", string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}", new object[]
						{
							this.m_Query.CalendarDate.Year,
							this.m_Query.CalendarDate.Month,
							this.m_Query.CalendarDate.Day
						}));
					}
					string text2;
					if (this.m_strViewName == null)
					{
						text2 = this.m_Query.GetViewXml(true);
					}
					else
					{
						text2 = null;
					}
					if (this.AvoidUserLookupForSelect)
					{
						request.SetVar(web.Url, "AvoidUserLookupForSelect", "TRUE");
					}
					bool flag2 = (this.m_Query.QueryOpt & SPQuery.SPQueryOpt.IncrementalResults) != SPQuery.SPQueryOpt.None && (this.m_Query.QueryOpt & (SPQuery.SPQueryOpt.OrderByIndexNvp | SPQuery.SPQueryOpt.OrderByIndexID)) == SPQuery.SPQueryOpt.None && this.m_Query.OrderByOpt != SPQuery.SPQueryOpt.None;
					bool flag3 = false;
					bool flag4 = this.AdHocFieldToIndex != null && ((this.m_Query.QueryOpt & SPQuery.SPQueryOpt.OrderByIndexNvp) != SPQuery.SPQueryOpt.None || this.m_Query.OrderByOpt == SPQuery.SPQueryOpt.OrderByIndexNvp);
					bool flag5 = false;
					int num = 0;
					SPListItemSqlClient splistItemSqlClient = null;
					SP2DSafeArrayWriter sp2DSafeArrayWriter = null;
					SPStringCallback spstringCallback = null;
					SPStringCallback spstringCallback2 = null;
					SPStringCallback spstringCallback3 = null;
					SPStringCallback spstringCallback4 = null;
					SPStringCallback spstringCallback5 = null;
					for (;;)
					{
						spstringCallback5 = new SPStringCallback();
						if (this.m_bUseManagedPipe)
						{
							splistItemSqlClient = new SPListItemSqlClient(this.m_Query.RowLimit);
						}
						else
						{
							sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
							spstringCallback = new SPStringCallback();
							spstringCallback2 = new SPStringCallback();
							spstringCallback3 = new SPStringCallback();
							spstringCallback4 = new SPStringCallback();
						}
						num++;
						if (flag5)
						{
							flag5 = false;
							this.m_Query.QueryOpt |= this.m_Query.OrderByOpt;
							request.SetVar(web.Url, "QueryOpt", ((uint)this.m_Query.QueryOpt).ToString(CultureInfo.InvariantCulture));
							if (flag3 && !this.CreateAdHocFieldIndex())
							{
								break;
							}
						}
						try
						{
							if (this.m_bFetchRenderedView)
							{
								this.m_strRenderedView = new SPChunkedStringBuffer();
								SPChunkedStringCallback spchunkedStringCallback = new SPChunkedStringCallback(this.m_strRenderedView);
								this.m_Query.CacheRowsetAndId = true;
								bool flag6;
								if (web.Site != null)
								{
									using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(web.Site.SafeSubScriptionId), null))
									{
										request.GetListItemDataAndRenderedViewWithCallback(web.Url, this.m_List.InternalName, this.m_strViewName, text2, this.m_Query.SafeArrayFlags, this.m_strQualifier, sp2DSafeArrayWriter, spstringCallback, spstringCallback5, spchunkedStringCallback, out flag6);
										goto IL_095A;
									}
								}
								request.GetListItemDataAndRenderedViewWithCallback(web.Url, this.m_List.InternalName, this.m_strViewName, text2, this.m_Query.SafeArrayFlags, this.m_strQualifier, sp2DSafeArrayWriter, spstringCallback, spstringCallback5, spchunkedStringCallback, out flag6);
							}
							else
							{
								bool flag6;
								if (web.Site != null)
								{
									using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(web.Site.SafeSubScriptionId), null))
									{
										request.GetListItemDataWithCallback2(splistItemSqlClient, web.Url, this.m_List.InternalName, this.m_strViewName, text2, this.m_Query.SafeArrayFlags, sp2DSafeArrayWriter, spstringCallback, spstringCallback2, spstringCallback3, spstringCallback5, spstringCallback4, out flag6);
										goto IL_095A;
									}
								}
								request.GetListItemDataWithCallback2(splistItemSqlClient, web.Url, this.m_List.InternalName, this.m_strViewName, text2, this.m_Query.SafeArrayFlags, sp2DSafeArrayWriter, spstringCallback, spstringCallback2, spstringCallback3, spstringCallback5, spstringCallback4, out flag6);
							}
							IL_095A:
							this.m_bUsesProjectedFields = !string.IsNullOrEmpty(this.m_Query.ProjectedFields);
							if (this.m_bUseManagedPipe)
							{
								this.m_rowset = splistItemSqlClient.Rowset;
								text = this.m_rowset.PagingInfo;
								this.m_iColumnCount = (int)this.m_rowset.ColumnCount;
								this.m_iRowCount = (int)this.m_rowset.RowCount;
							}
							else
							{
								text = spstringCallback.StringResult;
								this.m_arrItemsData = sp2DSafeArrayWriter.ChunkedDataArray;
								this.m_iColumnCount = sp2DSafeArrayWriter.ColumnCount;
								this.m_iRowCount = sp2DSafeArrayWriter.RowCount;
							}
							PerfEnsureListItemData perfEnsureListItemData = new PerfEnsureListItemData(this.m_bUseManagedPipe, this.m_iRowCount, this.m_iColumnCount, this.m_List.InternalName, this.m_strViewName);
							SPSimpleUsageEventLog.WriteLog(perfEnsureListItemData);
							ULS.SendTraceTag(6174031U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "EnsureListItemData finished. ViewXml: '{0}'", new object[] { text2 });
						}
						catch (SPQueryThrottledException ex)
						{
							bool flag7 = true;
							if (ex.ErrorCode == -2147024749)
							{
								ULS.SendTraceTag(1668231784U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Query exceeds lookup column threshold. List: {0}, View: '{1}', ViewXml: '{2}'", new object[]
								{
									this.m_List.InternalName,
									this.m_strViewName,
									text2
								});
							}
							else
							{
								if (num <= 1)
								{
									if (flag4)
									{
										flag5 = true;
										flag3 = true;
									}
									else
									{
										flag5 = flag2;
									}
								}
								else
								{
									flag5 = false;
								}
								if (flag5)
								{
									flag7 = false;
								}
								else
								{
									ULSTraceLevel ulstraceLevel = ULSTraceLevel.High;
									ULS.SendTraceTag(875983465U, ULSCat.msoulscat_WSS_Health, ulstraceLevel, "Big list slow query. List: {0}, View: '{1}', ViewXml: '{2}'", new object[]
									{
										this.m_List.InternalName,
										this.m_strViewName,
										text2
									});
								}
							}
							if (flag7)
							{
								throw;
							}
						}
						finally
						{
							if (splistItemSqlClient != null)
							{
								splistItemSqlClient.Dispose();
								splistItemSqlClient = null;
							}
						}
						if (!flag5)
						{
							goto Block_51;
						}
					}
					throw new SPQueryThrottledException();
					Block_51:
					if (!this.m_Query.RenderForDataView)
					{
						this.m_strSchema = spstringCallback5.StringResult;
					}
					else
					{
						this.m_strFields = spstringCallback5.StringResult;
					}
					if (text.Length > 0)
					{
						this.m_licpPos = new SPListItemCollectionPosition(text);
					}
					if (spstringCallback2 != null && !string.IsNullOrEmpty(spstringCallback2.StringResult))
					{
						this.m_licpPosPrev = new SPListItemCollectionPosition(spstringCallback2.StringResult);
					}
					if (spstringCallback4 != null && !string.IsNullOrEmpty(spstringCallback4.StringResult))
					{
						this.m_rowCount = spstringCallback4.StringResult;
					}
					if (spstringCallback3 != null && !string.IsNullOrEmpty(spstringCallback3.StringResult))
					{
						this.m_filterLink = spstringCallback3.StringResult;
					}
					this.m_arrDirtyItems = new bool[this.m_iRowCount];
					for (int i = 0; i < this.m_iRowCount; i++)
					{
						this.m_arrDirtyItems[i] = false;
					}
					this.m_uiUpdateVersion += 1U;
				}
				this.m_bNeedToFetch = false;
			}
		}

		// Token: 0x0600DC80 RID: 56448 RVA: 0x0056B2C0 File Offset: 0x005694C0
		private static bool ReadXmlNode(XmlReader xrdr, string strName, XmlNodeType type = XmlNodeType.Element)
		{
			bool flag = xrdr.Read();
			if (flag)
			{
				flag = xrdr.NodeType == type && xrdr.Name == strName;
			}
			return flag;
		}

		// Token: 0x0600DC81 RID: 56449 RVA: 0x0056B2F4 File Offset: 0x005694F4
		private static bool ReadXmlElementWithSkip(XmlReader xrdr, string strName, string strSkipElem)
		{
			bool flag = SPListItemCollection.ReadXmlNode(xrdr, strName, XmlNodeType.Element);
			if (!flag && xrdr.NodeType == XmlNodeType.Element && xrdr.Name == strSkipElem)
			{
				xrdr.Skip();
				flag = xrdr.NodeType == XmlNodeType.Element && xrdr.Name == strName;
			}
			return flag;
		}

		// Token: 0x0600DC82 RID: 56450 RVA: 0x0056B344 File Offset: 0x00569544
		private bool ValidateSyncFoldersInClause(XmlReader rdrXml)
		{
			bool flag = SPListItemCollection.ReadXmlNode(rdrXml, "In", XmlNodeType.Element);
			if (flag)
			{
				flag = SPListItemCollection.ReadXmlNode(rdrXml, "FieldRef", XmlNodeType.Element);
				if (flag)
				{
					string attribute = rdrXml.GetAttribute("Name");
					if (attribute != "FileRef")
					{
						flag = false;
					}
					else
					{
						flag = SPListItemCollection.ReadXmlNode(rdrXml, "Values", XmlNodeType.Element);
						if (flag)
						{
							int num = 0;
							for (;;)
							{
								flag = rdrXml.Read();
								if (!flag)
								{
									goto IL_00F9;
								}
								if (rdrXml.Name == "Values")
								{
									break;
								}
								flag = rdrXml.NodeType == XmlNodeType.Element && rdrXml.Name == "Value" && !rdrXml.IsEmptyElement;
								if (!flag)
								{
									goto IL_00F9;
								}
								flag = rdrXml.Read();
								if (!flag || (rdrXml.NodeType != XmlNodeType.Element && rdrXml.NodeType != XmlNodeType.Text))
								{
									goto IL_00F9;
								}
								flag = SPListItemCollection.ReadXmlNode(rdrXml, "Value", XmlNodeType.EndElement);
								if (!flag)
								{
									goto IL_00F9;
								}
								num++;
							}
							flag = rdrXml.NodeType == XmlNodeType.EndElement && num > 0 && num <= 15;
							IL_00F9:
							if (flag)
							{
								flag = SPListItemCollection.ReadXmlNode(rdrXml, "In", XmlNodeType.EndElement);
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600DC83 RID: 56451 RVA: 0x0056B460 File Offset: 0x00569660
		private static string GetNonComputedFieldName(string strFieldName)
		{
			string text = strFieldName;
			if (strFieldName == "LinkTitle" || strFieldName == "LinkTitleNoMenu")
			{
				text = "Title";
			}
			return text;
		}

		// Token: 0x0600DC84 RID: 56452 RVA: 0x0056B540 File Offset: 0x00569740
		private bool CreateAdHocFieldIndex()
		{
			SPField fld = this.AdHocFieldToIndex;
			if (fld == null)
			{
				return false;
			}
			if (fld.Indexed)
			{
				return true;
			}
			bool flag = false;
			SPWeb web = fld.ParentList.ParentWeb;
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(web.Site.ID))
					{
						SPWeb spweb = spsite.OpenWeb(web.ID);
						SPList splist = spweb.Lists[fld.ParentList.ID];
						SPField spfield = splist.Fields[fld.Id];
						spweb.AllowUnsafeUpdates = true;
						splist.FieldIndexes.Add(spfield, new TimeSpan?(SPListItemCollection.AdHocIndexTimeSpan));
						spweb.Close();
					}
				});
				ULS.SendTraceTag(23951306U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Successfully created ad hoc field index. List: {0}, Field: {1}", new object[]
				{
					this.m_List.InternalName,
					this.AdHocFieldToIndex.Id.ToString("B").ToUpper(CultureInfo.InvariantCulture)
				});
				web.Request.ClearListCache();
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(23951307U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "Exception when creating ad hoc field index. List: {0}, Field: {1}, Exception: ", new object[]
				{
					this.m_List.InternalName,
					this.AdHocFieldToIndex.Id.ToString("B").ToUpper(CultureInfo.InvariantCulture),
					ex
				});
			}
			return flag;
		}

		// Token: 0x0600DC85 RID: 56453 RVA: 0x0056B684 File Offset: 0x00569884
		private bool TestAdHocIndexField(SPField fld)
		{
			if (!this.m_Query.EnableDynamicFieldIndexing)
			{
				return false;
			}
			if (fld.Indexed)
			{
				return false;
			}
			SPList parentList = fld.ParentList;
			if (!parentList.EnableManagedIndexes)
			{
				return false;
			}
			SPFieldIndexCollection fieldIndexes = parentList.FieldIndexes;
			if (fieldIndexes.Count >= SPFieldIndexCollection.Capacity)
			{
				return false;
			}
			int itemCount = parentList.ItemCount;
			int maxItemsPerThrottledOperation = (int)parentList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			int num = maxItemsPerThrottledOperation * 4;
			num = Math.Max(maxItemsPerThrottledOperation, num);
			if (itemCount > num)
			{
				return false;
			}
			if (!this.IsValidPagedIndexFieldType(fld))
			{
				return false;
			}
			this.AdHocFieldToIndex = fld;
			return true;
		}

		// Token: 0x0600DC86 RID: 56454 RVA: 0x0056B718 File Offset: 0x00569918
		private bool IsValidPagedIndexFieldType(SPField field)
		{
			bool flag = false;
			SPFieldType type = field.Type;
			switch (type)
			{
			case SPFieldType.Integer:
			case SPFieldType.Text:
			case SPFieldType.Note:
			case SPFieldType.DateTime:
			case SPFieldType.Counter:
			case SPFieldType.Choice:
			case SPFieldType.Boolean:
			case SPFieldType.Number:
			case SPFieldType.Currency:
			case SPFieldType.Guid:
				break;
			case SPFieldType.Lookup:
			case SPFieldType.URL:
			case SPFieldType.Computed:
			case SPFieldType.Threading:
				return flag;
			default:
				if (type != SPFieldType.ContentTypeId)
				{
					return flag;
				}
				break;
			}
			flag = true;
			return flag;
		}

		// Token: 0x0600DC87 RID: 56455 RVA: 0x0056B778 File Offset: 0x00569978
		internal static SPField GetQueryOrderByField(SPList list, XmlReader rdrXml, bool bStrict)
		{
			SPField spfield = null;
			bool flag = SPListItemCollection.ReadXmlNode(rdrXml, "FieldRef", XmlNodeType.Element);
			if (flag)
			{
				string attribute = rdrXml.GetAttribute("ID");
				Guid guid;
				if (!string.IsNullOrEmpty(attribute) && Guid.TryParse(attribute, out guid))
				{
					spfield = list.Fields.GetFieldById(guid, false);
				}
				if (spfield == null)
				{
					string text = rdrXml.GetAttribute("Name");
					if (!string.IsNullOrEmpty(text))
					{
						text = SPListItemCollection.GetNonComputedFieldName(text);
						spfield = list.Fields.GetFieldByInternalName(text, false);
					}
				}
				if (spfield == null)
				{
					flag = false;
				}
				else
				{
					if (!rdrXml.IsEmptyElement)
					{
						flag = SPListItemCollection.ReadXmlNode(rdrXml, "FieldRef", XmlNodeType.EndElement);
						if (!flag)
						{
							goto IL_00B6;
						}
					}
					flag = SPListItemCollection.ReadXmlNode(rdrXml, "OrderBy", XmlNodeType.EndElement);
					if (flag && bStrict)
					{
						flag = SPListItemCollection.ReadXmlNode(rdrXml, "Query", XmlNodeType.EndElement);
					}
				}
			}
			IL_00B6:
			if (!flag)
			{
				spfield = null;
			}
			return spfield;
		}

		// Token: 0x0600DC88 RID: 56456 RVA: 0x0056B844 File Offset: 0x00569A44
		private bool ValidateSingleItemQueryOpt(XmlReader rdrXml, bool bEmptyOpt, bool bSOAPOpt, out SPQuery.SPQueryOpt qryOptFlag)
		{
			qryOptFlag = SPQuery.SPQueryOpt.None;
			bool flag = SPListItemCollection.ReadXmlNode(rdrXml, "Eq", XmlNodeType.Element);
			if (flag)
			{
				flag = SPListItemCollection.ReadXmlNode(rdrXml, "FieldRef", XmlNodeType.Element);
				if (flag)
				{
					string text = rdrXml["Name"];
					if (bEmptyOpt && text == "UniqueId")
					{
						qryOptFlag = SPQuery.SPQueryOpt.UniqueId;
					}
					else
					{
						if (!bSOAPOpt || !(text == "ID"))
						{
							return flag;
						}
						qryOptFlag = SPQuery.SPQueryOpt.ItemId;
					}
					if (!rdrXml.IsEmptyElement)
					{
						flag = SPListItemCollection.ReadXmlNode(rdrXml, "FieldRef", XmlNodeType.EndElement);
						if (!flag)
						{
							return flag;
						}
					}
					flag = SPListItemCollection.ReadXmlNode(rdrXml, "Value", XmlNodeType.Element);
					if (flag && !rdrXml.IsEmptyElement)
					{
						flag = rdrXml.Read();
						if (flag && (rdrXml.NodeType == XmlNodeType.Element || rdrXml.NodeType == XmlNodeType.Text))
						{
							flag = SPListItemCollection.ReadXmlNode(rdrXml, "Value", XmlNodeType.EndElement);
							if (flag)
							{
								flag = SPListItemCollection.ReadXmlNode(rdrXml, "Eq", XmlNodeType.EndElement);
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600DC89 RID: 56457 RVA: 0x0056B924 File Offset: 0x00569B24
		private string GetViewXmlForValidation()
		{
			string text = this.m_Query.PeekViewXml();
			if (text == null)
			{
				string viewAttributes = this.m_Query.ViewAttributes;
				string text2 = this.m_Query.Query ?? string.Empty;
				text = "<View " + viewAttributes + ">";
				text = text + "<Query>" + text2 + "</Query>";
				text += "</View>";
			}
			return text;
		}

		// Token: 0x0600DC8A RID: 56458 RVA: 0x0056B994 File Offset: 0x00569B94
		private void PrepareSPQueryOpt(SPWeb web)
		{
			if (this.m_Query == null)
			{
				return;
			}
			SPQuery.SPQueryOpt queryOpt = this.m_Query.QueryOpt;
			this.m_Query.QueryOpt &= ~(SPQuery.SPQueryOpt.OrderByIndexNvp | SPQuery.SPQueryOpt.OrderByIndexID);
			this.m_Query.QueryOpt &= ~SPQuery.SPQueryOpt.IncrementalResults;
			this.m_Query.OrderByOpt = SPQuery.SPQueryOpt.None;
			bool flag = (this.m_Query.QueryOpt & SPQuery.SPQueryOpt.OptimizeSyncFolders) == SPQuery.SPQueryOpt.OptimizeSyncFolders;
			if (flag)
			{
				this.m_Query.QueryOpt &= ~SPQuery.SPQueryOpt.OptimizeSyncFolders;
			}
			if (this.m_List == null || (!flag && !this.m_List.IsThrottled))
			{
				return;
			}
			bool flag2 = false;
			SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
			bool flag3 = !flag && this.m_Query.QueryOpt == SPQuery.SPQueryOpt.None;
			bool flag4 = false;
			if (!flag3)
			{
				if (!flag)
				{
					flag4 = (SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.ManyFolders) == (this.m_Query.QueryOpt & (SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.ManyFolders)) && SPQuery.SPQueryOpt.None == (this.m_Query.QueryOpt & ~(SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.ManyFolders | SPQuery.SPQueryOpt.OptimizeLookups));
				}
				if (!flag && !flag4)
				{
					return;
				}
			}
			string viewXmlForValidation = this.GetViewXmlForValidation();
			if (viewXmlForValidation == null)
			{
				return;
			}
			this.EvaluateWhereQueryOptions(viewXmlForValidation, flag, flag3, flag4, out flag2, ref spqueryOpt);
			if (spqueryOpt == SPQuery.SPQueryOpt.None)
			{
				this.EvaluateOrderByQueryOptions(viewXmlForValidation, flag2, web, ref spqueryOpt);
			}
			if (spqueryOpt != SPQuery.SPQueryOpt.None)
			{
				if (flag4)
				{
					this.m_Query.QueryOpt &= ~SPQuery.SPQueryOpt.ManyFolders;
				}
				this.m_Query.QueryOpt |= spqueryOpt;
				if (this.m_Query.QueryOpt != queryOpt)
				{
					ULS.SendTraceTag(6415818U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Modified query options from '{0}' to '{1}'", new object[]
					{
						queryOpt.ToString(CultureInfo.InvariantCulture),
						this.m_Query.QueryOpt.ToString(CultureInfo.InvariantCulture)
					});
					return;
				}
			}
			else if (this.m_Query.QueryOpt != queryOpt)
			{
				ULS.SendTraceTag(17409944U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Query options failed validation. Modified query options from '{0}' to '{1}' for query '{2}'", new object[]
				{
					queryOpt.ToString(CultureInfo.InvariantCulture),
					this.m_Query.QueryOpt.ToString(CultureInfo.InvariantCulture),
					this.m_Query.Query
				});
			}
		}

		// Token: 0x0600DC8B RID: 56459 RVA: 0x0056BBC4 File Offset: 0x00569DC4
		private void EvaluateWhereQueryOptions(string strViewXml, bool bSyncFolders, bool bEmptyOpt, bool bSOAPOpt, out bool bHasWhere, ref SPQuery.SPQueryOpt qryOpt)
		{
			bHasWhere = false;
			SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
			StringReader stringReader = new StringReader(strViewXml);
			XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
			try
			{
				XmlNodeType xmlNodeType = xmlReader.MoveToContent();
				bool flag = xmlNodeType == XmlNodeType.Element && xmlReader.Name == "View";
				if (flag)
				{
					string text = xmlReader["Scope"];
					flag = SPListItemCollection.ReadXmlNode(xmlReader, "Query", XmlNodeType.Element);
					if (flag)
					{
						flag = SPListItemCollection.ReadXmlElementWithSkip(xmlReader, "Where", "OrderBy");
						if (flag)
						{
							bHasWhere = true;
							flag = !this.m_List.EnableFolderCreation || text == "RecursiveAll" || text == "Recursive";
							if (flag)
							{
								if (bSyncFolders)
								{
									flag = this.ValidateSyncFoldersInClause(xmlReader);
									if (!flag)
									{
										goto IL_00FB;
									}
									spqueryOpt = SPQuery.SPQueryOpt.OptimizeSyncFolders;
								}
								else
								{
									flag = this.ValidateSingleItemQueryOpt(xmlReader, bEmptyOpt, bSOAPOpt, out spqueryOpt);
									if (!flag)
									{
										goto IL_00FB;
									}
								}
								flag = SPListItemCollection.ReadXmlNode(xmlReader, "Where", XmlNodeType.EndElement);
								if (flag)
								{
									qryOpt |= spqueryOpt;
								}
							}
						}
					}
				}
				IL_00FB:;
			}
			catch
			{
			}
			finally
			{
				xmlReader.Close();
				stringReader.Close();
			}
		}

		// Token: 0x0600DC8C RID: 56460 RVA: 0x0056BCFC File Offset: 0x00569EFC
		private void EvaluateOrderByQueryOptions(string strViewXml, bool bQueryHasWhere, SPWeb web, ref SPQuery.SPQueryOpt qryOpt)
		{
			StringReader stringReader = new StringReader(strViewXml);
			XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
			try
			{
				XmlNodeType xmlNodeType = xmlReader.MoveToContent();
				bool flag = xmlNodeType == XmlNodeType.Element && xmlReader.Name == "View";
				if (flag)
				{
					string text = xmlReader["Scope"];
					bool flag2 = false;
					if (!bQueryHasWhere && (!this.m_List.EnableFolderCreation || text == "RecursiveAll" || text == "Recursive"))
					{
						string var = web.Request.GetVar(web.Url, "FilterField1");
						flag2 = string.IsNullOrEmpty(var);
					}
					bool flag3 = false;
					if (!flag2 && this.m_Query.AllowIncrementalResults && qryOpt == SPQuery.SPQueryOpt.None && !this.m_Query.ExpandRecurrence)
					{
						flag3 = true;
					}
					if (flag2 || flag3)
					{
						SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
						bool flag4 = false;
						string text2 = web.Request.GetVar(web.Url, "SortField");
						bool flag5 = !string.IsNullOrEmpty(text2);
						SPField spfield;
						if (flag5)
						{
							text2 = SPListItemCollection.GetNonComputedFieldName(text2);
							spfield = this.m_List.Fields.GetFieldByInternalName(text2, false);
						}
						else
						{
							flag = SPListItemCollection.ReadXmlNode(xmlReader, "Query", XmlNodeType.Element);
							if (!flag)
							{
								goto IL_02AB;
							}
							if (!SPListItemCollection.ReadXmlElementWithSkip(xmlReader, "OrderBy", "Where"))
							{
								if (xmlReader.NodeType != XmlNodeType.EndElement || xmlReader.Name != "Query")
								{
									goto IL_02AB;
								}
								spfield = this.m_List.Fields.GetFieldById(SPBuiltInFieldId.ID, false);
							}
							else
							{
								spfield = SPListItemCollection.GetQueryOrderByField(this.m_List, xmlReader, false);
							}
						}
						if (spfield != null)
						{
							if (spfield.IsIDField)
							{
								spqueryOpt = SPQuery.SPQueryOpt.OrderByIndexID;
							}
							else if (spfield.Indexed)
							{
								if (this.IsValidPagedIndexFieldType(spfield))
								{
									spqueryOpt = SPQuery.SPQueryOpt.OrderByIndexNvp;
								}
							}
							else if (flag5 && this.TestAdHocIndexField(spfield))
							{
								spqueryOpt = SPQuery.SPQueryOpt.OrderByIndexNvp;
								flag4 = !flag3;
							}
							if (spqueryOpt != SPQuery.SPQueryOpt.None)
							{
								if (flag3)
								{
									qryOpt |= SPQuery.SPQueryOpt.IncrementalResults;
									this.m_Query.OrderByOpt = spqueryOpt;
									string var2 = web.Request.GetVar(web.Url, "ix_Paged");
									bool flag6 = var2 == "TRUE";
									if (flag6)
									{
										qryOpt |= spqueryOpt;
										ULS.SendTraceTag(22369375U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Query will use paged-index incremental mode.");
									}
								}
								else if (flag4)
								{
									this.m_Query.OrderByOpt = spqueryOpt;
								}
								else
								{
									qryOpt |= spqueryOpt;
								}
								ULS.SendTraceTag(20719075U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Enabled {0} query option.", new object[] { Enum.GetName(typeof(SPQuery.SPQueryOpt), qryOpt) });
							}
						}
					}
				}
				IL_02AB:;
			}
			catch
			{
			}
			finally
			{
				xmlReader.Close();
				stringReader.Close();
			}
		}

		// Token: 0x0600DC8D RID: 56461 RVA: 0x0056BFFC File Offset: 0x0056A1FC
		private void EnsureListItemIsValid(int iIndex)
		{
			if (!this.m_arrDirtyItems[iIndex])
			{
				return;
			}
			ULS.SendTraceTag(942957171U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListItemCollection.EnsureListItemIsValid: issuing SQL query");
			this.EnsureFieldMap();
			int columnNumber = this.m_mapFields.GetColumnNumber("ID");
			SPQuery spquery = new SPQuery(this.m_Query);
			spquery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + this.ReadRawValue(columnNumber, iIndex).ToString() + "</Value></Eq></Where>";
			spquery.SingleItemId = Convert.ToInt32(this.ReadRawValue(columnNumber, iIndex), CultureInfo.InvariantCulture);
			spquery.RowLimit = 1U;
			SPListItem splistItem = this.List.GetItems(spquery)[0];
			this.CopyRow(splistItem.ListItems, 0, iIndex);
			this.m_arrDirtyItems[iIndex] = false;
		}

		// Token: 0x0600DC8E RID: 56462 RVA: 0x0056C0B8 File Offset: 0x0056A2B8
		internal SPChunkedStringBuffer GetRenderedView()
		{
			this.EnsureListItemsData();
			return this.m_strRenderedView;
		}

		// Token: 0x0600DC8F RID: 56463 RVA: 0x0056C0C8 File Offset: 0x0056A2C8
		internal void EnsureAttachmentsData()
		{
			if (this.m_lAllAttachments != null)
			{
				return;
			}
			string text = null;
			uint num = 0U;
			object obj = null;
			SPWeb web = this.m_List.Lists.Web;
			web.Request.GetAttachmentsInfo(web.Url, this.m_List.InternalName, Convert.ToInt32("-1", 10), true, out text, out num, out obj);
			this.m_lAllAttachments = new SPListAllAttachments(web.Site.MakeFullUrl(text), num, (object[,])obj, this.m_Query.IncludeAttachmentVersion);
		}

		// Token: 0x0600DC90 RID: 56464 RVA: 0x0056C150 File Offset: 0x0056A350
		internal void EnsureFieldMap()
		{
			if (this.m_mapFields != null)
			{
				return;
			}
			this.EnsureListItemsData();
			if (this.HasExternalDataSource)
			{
				this.m_iAttachmentColNum = -1;
			}
			else
			{
				if (!string.IsNullOrEmpty(this.m_strFields))
				{
					if (this.m_strFields[this.m_strFields.Length - 1] == '.')
					{
						this.m_strFields = this.m_strFields.Substring(0, this.m_strFields.Length - 1);
					}
					string[] array = this.m_strFields.Split(new char[] { '.' });
					StringCollection stringCollection = new StringCollection();
					foreach (string text in array)
					{
						stringCollection.Add(text);
					}
					if (this.UsesProjectedFields)
					{
						this.m_mapFields = new SPFieldMap(this.m_Fields, stringCollection);
					}
					else
					{
						this.m_mapFields = new SPFieldMap(this.m_List, stringCollection);
					}
				}
				else if (this.UsesProjectedFields)
				{
					this.m_mapFields = new SPFieldMap(this.m_Fields, this.m_strSchema);
				}
				else
				{
					this.m_mapFields = new SPFieldMap(this.m_List, this.m_strSchema);
				}
				this.m_iAttachmentColNum = -2;
			}
			this.m_iListVersion = this.m_List.Version;
		}

		// Token: 0x0600DC91 RID: 56465 RVA: 0x0056C28F File Offset: 0x0056A48F
		internal void InvalidateFieldMap()
		{
			this.m_mapFields = null;
			this.m_htViewFields = null;
		}

		// Token: 0x0600DC92 RID: 56466 RVA: 0x0056C2A0 File Offset: 0x0056A4A0
		private Hashtable BuildViewFieldsDict(string strViewFields)
		{
			Hashtable hashtable = new Hashtable();
			if (!string.IsNullOrEmpty(strViewFields))
			{
				XmlParserContext xmlParserContext = new XmlParserContext(null, null, null, XmlSpace.None);
				using (XmlTextReader xmlTextReader = new XmlTextReader(strViewFields, XmlNodeType.Element, xmlParserContext))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					try
					{
						while (xmlTextReader.Read())
						{
							if (xmlTextReader.NodeType == XmlNodeType.Element && !(xmlTextReader.LocalName != "FieldRef"))
							{
								SPField spfield = null;
								string attribute = xmlTextReader.GetAttribute("Name");
								if (!string.IsNullOrEmpty(attribute))
								{
									spfield = this.Fields.GetFieldByInternalName(attribute, false);
								}
								if (spfield == null)
								{
									string attribute2 = xmlTextReader.GetAttribute("ID");
									if (!string.IsNullOrEmpty(attribute2))
									{
										try
										{
											Guid guid = new Guid(attribute2);
											spfield = this.Fields.GetFieldById(guid, false);
										}
										catch (ArgumentException)
										{
										}
										catch (OverflowException)
										{
										}
									}
								}
								if (spfield != null)
								{
									hashtable.Add(spfield.InternalName, null);
								}
							}
						}
					}
					catch (XmlException)
					{
					}
				}
			}
			return hashtable;
		}

		// Token: 0x0600DC93 RID: 56467 RVA: 0x0056C3BC File Offset: 0x0056A5BC
		private bool IsFieldInViewFields(SPField field)
		{
			if (this.m_htViewFields == null)
			{
				this.m_htViewFields = this.BuildViewFieldsDict(this.QueryInternal.ViewFields);
			}
			return this.m_htViewFields.Contains(field.InternalName);
		}

		// Token: 0x0600DC94 RID: 56468 RVA: 0x0056C3F0 File Offset: 0x0056A5F0
		internal void GetVisibleFieldIndices(DataTableFetchOptions fetchOptions, out int[] arrVisibleFieldIndices, out int iVisibleFieldCount)
		{
			int num = this.m_iColumnCount;
			if (num == 0 && this.m_iRowCount == 0 && fetchOptions != DataTableFetchOptions.None)
			{
				num = this.m_mapFields.FieldNames.Count;
			}
			arrVisibleFieldIndices = new int[num];
			iVisibleFieldCount = 0;
			for (int i = 0; i < num; i++)
			{
				SPField fieldObject = this.m_mapFields.GetFieldObject(i);
				if (fetchOptions != DataTableFetchOptions.None || (!this.QueryInternal.ViewFieldsOnly && !fieldObject.Hidden) || this.IsFieldInViewFields(fieldObject))
				{
					arrVisibleFieldIndices[iVisibleFieldCount++] = i;
				}
			}
		}

		// Token: 0x170043F0 RID: 17392
		// (get) Token: 0x0600DC95 RID: 56469 RVA: 0x0056C478 File Offset: 0x0056A678
		internal string ViewFields
		{
			get
			{
				if (this.m_mapFields == null)
				{
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.NumberOfFields; i++)
				{
					SPField fieldObject = this.m_mapFields.GetFieldObject(i);
					stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", fieldObject.InternalName);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170043F1 RID: 17393
		// (get) Token: 0x0600DC96 RID: 56470 RVA: 0x0056C4CB File Offset: 0x0056A6CB
		internal int ListVersion
		{
			get
			{
				if (this.m_mapFields == null)
				{
					return -1;
				}
				return this.m_iListVersion;
			}
		}

		// Token: 0x0600DC97 RID: 56471 RVA: 0x0056C4E0 File Offset: 0x0056A6E0
		internal SPField GetFieldObjectForColumnNumber(int iCol)
		{
			this.EnsureFieldMap();
			if (iCol < 0)
			{
				return null;
			}
			if (this.HasExternalDataSource)
			{
				string @string = SPResource.GetString("ExternalDataLists_UnsupportedListItemCollectionIndexer_Guid", new object[0]);
				ULS.SendTraceTag(846018919U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
				throw new NotSupportedException(@string);
			}
			return this.m_mapFields.GetFieldObject(iCol);
		}

		// Token: 0x0600DC98 RID: 56472 RVA: 0x0056C537 File Offset: 0x0056A737
		internal SPField GetFieldObjectForColumnName(string columnName, bool bThrowException)
		{
			this.EnsureFieldMap();
			if (this.HasExternalDataSource)
			{
				return this.m_List.Fields.GetFieldByInternalName(columnName, bThrowException);
			}
			return this.GetFieldObjectForColumnNumber(this.GetColumnNumber(columnName, bThrowException));
		}

		// Token: 0x0600DC99 RID: 56473 RVA: 0x0056C568 File Offset: 0x0056A768
		internal bool HasColumn(string columnName)
		{
			this.EnsureFieldMap();
			if (this.HasExternalDataSource)
			{
				return this.m_List.Fields.GetFieldByInternalName(columnName, false) != null;
			}
			return this.m_mapFields.HasColumn(columnName);
		}

		// Token: 0x0600DC9A RID: 56474 RVA: 0x0056C59D File Offset: 0x0056A79D
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600DC9B RID: 56475 RVA: 0x0056C5A6 File Offset: 0x0056A7A6
		internal override void Undirty()
		{
			this.EnsureListItemsData();
		}

		// Token: 0x0600DC9C RID: 56476 RVA: 0x0056C5B0 File Offset: 0x0056A7B0
		internal int GetColumnNumber(string groupName, bool bThrowException)
		{
			this.EnsureFieldMap();
			int num = -1;
			if (this.HasExternalDataSource)
			{
				if (!this.m_dictColumnsUsed.TryGetValue(groupName, out num))
				{
					if (bThrowException)
					{
						throw new ArgumentException();
					}
					num = -1;
				}
			}
			else if (this.m_mapFields != null)
			{
				num = this.m_mapFields.GetColumnNumber(groupName, bThrowException);
			}
			else if (bThrowException)
			{
				throw new ArgumentException();
			}
			return num;
		}

		// Token: 0x0600DC9D RID: 56477 RVA: 0x0056C60C File Offset: 0x0056A80C
		internal object GetRawValue(string fieldname, int iIndex)
		{
			return this.GetRawValue(fieldname, iIndex, true);
		}

		// Token: 0x0600DC9E RID: 56478 RVA: 0x0056C618 File Offset: 0x0056A818
		internal object GetRawValue(string fieldname, int iIndex, bool bThrow)
		{
			this.EnsureFieldMap();
			int columnNumber = this.GetColumnNumber(fieldname, bThrow);
			if (columnNumber < 0)
			{
				return null;
			}
			return this.GetRawValue(columnNumber, iIndex, bThrow);
		}

		// Token: 0x0600DC9F RID: 56479 RVA: 0x0056C643 File Offset: 0x0056A843
		internal object GetRawValue(int iCol, int iIndex)
		{
			return this.GetRawValue(iCol, iIndex, true);
		}

		// Token: 0x0600DCA0 RID: 56480 RVA: 0x0056C650 File Offset: 0x0056A850
		internal object GetRawValue(int iCol, int iIndex, bool bThrow)
		{
			this.EnsureListItemsData();
			if (iIndex < 0 || iIndex >= this.m_iRowCount)
			{
				if (bThrow)
				{
					throw new ArgumentOutOfRangeException("iIndex");
				}
				return null;
			}
			else
			{
				if (iCol >= 0 && iCol < this.m_iColumnCount)
				{
					this.EnsureListItemIsValid(iIndex);
					return this.ReadRawValue(iCol, iIndex);
				}
				if (bThrow)
				{
					throw new ArgumentOutOfRangeException("iCol");
				}
				return null;
			}
		}

		// Token: 0x170043F2 RID: 17394
		// (set) Token: 0x0600DCA1 RID: 56481 RVA: 0x0056C6AC File Offset: 0x0056A8AC
		internal List<string> RequestedSearchIDs
		{
			set
			{
				if (value != null)
				{
					if (this.m_coll1 != null && this.m_coll2 != null)
					{
						this.m_coll1.RequestedSearchIDs = value;
						this.m_coll2.RequestedSearchIDs = value;
						return;
					}
					List<string> list = new List<string>(value);
					this.EnsureFieldMap();
					int columnNumber = this.GetColumnNumber("ID", false);
					if (-1 != columnNumber)
					{
						List<string> list2 = new List<string>();
						if (this.m_rowset != null)
						{
							using (List<object[]>.Enumerator enumerator = this.m_rowset.Rows.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object[] array = enumerator.Current;
									list2.Add(array[columnNumber] as string);
								}
								goto IL_00E0;
							}
						}
						if (this.m_arrItemsData != null)
						{
							int dimension1Length = this.m_arrItemsData.Dimension1Length;
							for (int i = 0; i < dimension1Length; i++)
							{
								list2.Add(this.m_arrItemsData[columnNumber, i] as string);
							}
						}
						IL_00E0:
						if (list2.Count > 0)
						{
							List<string> list3 = new List<string>(list.Count);
							foreach (string text in list)
							{
								if (list2.Contains(text))
								{
									list3.Add(text);
								}
							}
							this.m_searchBasedOrdering = new List<int>();
							int count = list2.Count;
							for (int j = 0; j < count; j++)
							{
								string text2 = list2[j];
								if (!string.IsNullOrEmpty(text2))
								{
									this.m_searchBasedOrdering.Add(list3.IndexOf(text2));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600DCA2 RID: 56482 RVA: 0x0056C858 File Offset: 0x0056AA58
		internal object ReadRawValue(int iCol, int iIndex)
		{
			if (this.m_coll1 == null || this.m_coll2 == null)
			{
				object obj = null;
				if (this.m_rowset != null)
				{
					if (this.m_searchBasedOrdering != null && iIndex >= 0 && iIndex < this.m_searchBasedOrdering.Count)
					{
						iIndex = this.m_searchBasedOrdering[iIndex];
					}
					SPField fieldObject = this.m_mapFields.GetFieldObject(iCol);
					if (fieldObject.Type == SPFieldType.Lookup)
					{
						object obj2 = this.m_rowset.Rows[iIndex][this.m_rowset.LookupColumns[iCol]];
						if (obj2 == DBNull.Value)
						{
							obj = null;
						}
						else
						{
							obj = ((int)obj2).ToString();
						}
					}
					else
					{
						object obj3 = this.m_rowset[iIndex, iCol];
						if (obj3 != DBNull.Value)
						{
							obj = obj3;
							if (fieldObject.Type == SPFieldType.DateTime || (fieldObject.Type == SPFieldType.Calculated && ((SPFieldCalculated)fieldObject).OutputType == SPFieldType.DateTime && obj3.GetType() != typeof(byte[])))
							{
								DateTime dateTime = (DateTime)obj3;
								SPTimeZone timeZone = this.GetTimeZone();
								obj = timeZone.UTCToLocalTime(dateTime);
							}
							else if (fieldObject.Type == SPFieldType.URL)
							{
								string text = obj3 as string;
								object obj4 = this.m_rowset.Rows[iIndex][this.m_rowset.UrlColumns[iCol]];
								StringBuilder stringBuilder = new StringBuilder(80);
								if (text.Length > 0 && text[0] == '/')
								{
									stringBuilder.Append(this.m_List.Lists.Web.Site.ServerUrl);
								}
								stringBuilder.Append(text.Replace(",", ",,"));
								stringBuilder.Append(", ");
								stringBuilder.Append(obj4);
								obj = stringBuilder.ToString();
							}
							else if (fieldObject.Type == SPFieldType.Calculated && obj3.GetType() == typeof(byte[]))
							{
								byte[] array = (byte[])obj3;
								obj = SPFieldCalculated.GetCalcLibErrorString((((int)array[0] << 8) | (int)array[1]).ToString());
							}
						}
						else
						{
							obj = null;
						}
					}
				}
				else if (this.m_arrItemsData != null)
				{
					if (this.m_searchBasedOrdering != null && iIndex >= 0 && iIndex < this.m_searchBasedOrdering.Count)
					{
						iIndex = this.m_searchBasedOrdering[iIndex];
					}
					obj = this.m_arrItemsData[iCol, iIndex];
				}
				else if (this.m_lstEntityData != null && this.m_mapRowOrdering != null)
				{
					obj = this.m_lstEntityData[this.m_mapRowOrdering[iIndex]][iCol];
				}
				return obj;
			}
			if (iIndex < this.m_coll1.m_iRowCount)
			{
				return this.m_coll1.m_arrItemsData[iCol, iIndex];
			}
			return this.m_coll2.m_arrItemsData[iCol, iIndex - this.m_coll1.m_iRowCount];
		}

		// Token: 0x170043F3 RID: 17395
		public SPListItem this[int iIndex]
		{
			get
			{
				SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Index.Get");
				if (this.m_coll1 == null || this.m_coll2 == null)
				{
					SPListItem splistItem = null;
					if (this.HasExternalDataSource)
					{
						if (this.EntityRowOrdering.Count > iIndex)
						{
							int num = this.EntityRowOrdering[iIndex];
							splistItem = new SPListItem(this, this.EntityTable[num], this.m_dictColumnsUsed, iIndex);
						}
					}
					else
					{
						if (!SPContext.RenderingFromCurrentMetainfo || !SPContext.GettingItemFromCurrentContextItem)
						{
							this.EnsureListItemsData();
							if (iIndex < 0 || iIndex >= this.m_iRowCount)
							{
								throw new ArgumentOutOfRangeException();
							}
							this.EnsureListItemIsValid(iIndex);
						}
						if (this.m_iCollection != null)
						{
							splistItem = this.m_iCollection.ItemFactory(iIndex);
						}
						else
						{
							splistItem = new SPListItem(this, iIndex);
						}
					}
					return splistItem;
				}
				if (iIndex < this.m_coll1.m_iRowCount)
				{
					return this.m_coll1[iIndex];
				}
				return this.m_coll2[iIndex - this.m_coll1.m_iRowCount];
			}
		}

		// Token: 0x170043F4 RID: 17396
		public SPListItem this[Guid uniqueId]
		{
			get
			{
				SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Id.Guid.Get");
				if (this.HasExternalDataSource)
				{
					string @string = SPResource.GetString("ExternalDataLists_UnsupportedListItemCollectionIndexer_Guid", new object[0]);
					ULS.SendTraceTag(1701065332U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
					throw new NotSupportedException(@string);
				}
				this.EnsureListItemsData();
				this.EnsureFieldMap();
				int i = 0;
				int columnNumber = this.m_mapFields.GetColumnNumber("UniqueId");
				string text = uniqueId.ToString("B").ToLower();
				while (i < this.m_iRowCount)
				{
					string text2 = ((string)this.ReadRawValue(columnNumber, i)).ToLower();
					int num = SPUtility.StsBinaryCompareIndexOf(text2, ";#");
					if (num > 0 && text2.Substring(num + 2) == text)
					{
						this.EnsureListItemIsValid(i);
						if (this.m_iCollection != null)
						{
							return this.m_iCollection.ItemFactory(i);
						}
						return new SPListItem(this, i);
					}
					else
					{
						i++;
					}
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x0600DCA5 RID: 56485 RVA: 0x0056CD10 File Offset: 0x0056AF10
		internal int GetItemIndexById(int id)
		{
			this.EnsureListItemsData();
			this.EnsureFieldMap();
			int i = 0;
			int columnNumber = this.m_mapFields.GetColumnNumber("ID");
			while (i < this.m_iRowCount)
			{
				if (Convert.ToInt32(this.ReadRawValue(columnNumber, i), CultureInfo.InvariantCulture) == id)
				{
					return i;
				}
				i++;
			}
			return -1;
		}

		// Token: 0x0600DCA6 RID: 56486 RVA: 0x0056CD64 File Offset: 0x0056AF64
		public SPListItem GetItemById(int id)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Id.Int32.Get");
			int itemIndexById = this.GetItemIndexById(id);
			if (itemIndexById < 0)
			{
				throw new ArgumentException();
			}
			this.EnsureListItemIsValid(itemIndexById);
			if (this.m_iCollection != null)
			{
				return this.m_iCollection.ItemFactory(itemIndexById);
			}
			return new SPListItem(this, itemIndexById);
		}

		// Token: 0x0600DCA7 RID: 56487 RVA: 0x0056CDB0 File Offset: 0x0056AFB0
		internal void EnsureEntityDataViewAndOrdering(ref string bdcidFirstRow, ref string bdcidNextPageFirstRow)
		{
			if (this.m_lstEntityData == null && this.List.HasExternalDataSource)
			{
				string text = null;
				int num = 1;
				bool flag = false;
				if (this.m_Query.ListItemCollectionPosition != null)
				{
					text = this.m_Query.ListItemCollectionPosition.PagingDict["p_ID"] as string;
					num = Convert.ToInt32(this.m_Query.ListItemCollectionPosition.PagingDict["PageFirstRow"], CultureInfo.InvariantCulture);
					flag = string.Equals(this.m_Query.ListItemCollectionPosition.PagingDict["PagedPrev"] as string, "TRUE");
				}
				SPListDataSource dataSource = this.List.DataSource;
				dataSource.GetFilteredEntityInstances(this.QueryViewXmlDocument, this.m_Query.RenderForDataView, !this.m_Query.DatesInUtc, text, num, flag, ref bdcidFirstRow, ref bdcidNextPageFirstRow, out this.m_lstColumnNames, out this.m_dictColumnsUsed, out this.m_mapRowOrdering, out this.m_lstEntityData);
			}
		}

		// Token: 0x0600DCA8 RID: 56488 RVA: 0x0056CEA8 File Offset: 0x0056B0A8
		[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight)]
		internal SPListItem GetById_Client(int id)
		{
			if (this.m_bNeedToFetch)
			{
				return this.m_List.GetItemById(id);
			}
			return this.GetItemById(id);
		}

		// Token: 0x0600DCA9 RID: 56489 RVA: 0x0056CEC8 File Offset: 0x0056B0C8
		[ClientCallableExceptionConstraint(FixedId = "getex3", Condition = "sId is not a list item identifier, and the list is not an external list.", ErrorType = typeof(FormatException))]
		[ClientCallableExceptionConstraint(FixedId = "getex5", ErrorCode = -2130575338, Condition = "List item does not exist, and the list is an external list.", ErrorType = typeof(SPException))]
		[ClientCallableMethod(CacheReturnValue = true, Internal = true, OperationType = OperationType.Read)]
		[ClientCallableExceptionConstraint(FixedId = "getex4", Condition = "The list does NOT have an external data source and the specified ID is an integer requiring more than 32 bits to represent.", ErrorType = typeof(OverflowException))]
		internal SPListItem GetByStringId(string sId)
		{
			if (this.HasExternalDataSource)
			{
				SPListDataSource dataSource = this.List.DataSource;
				return dataSource.GetListItemByBdcIdentity(this, sId);
			}
			int num = Convert.ToInt32(sId, CultureInfo.InvariantCulture);
			return this.GetById_Client(num);
		}

		// Token: 0x0600DCAA RID: 56490 RVA: 0x0056CF05 File Offset: 0x0056B105
		public void BeginLoadData()
		{
			this.m_bLoadingData = true;
		}

		// Token: 0x0600DCAB RID: 56491 RVA: 0x0056CF0E File Offset: 0x0056B10E
		public void EndLoadData()
		{
			this.m_bLoadingData = false;
			this.m_List.Lists.SetListsStateAsDirty();
		}

		// Token: 0x0600DCAC RID: 56492 RVA: 0x0056CF28 File Offset: 0x0056B128
		[PoundPercentUnsafe(Message = "Use Add(SPListItemCreationInformationUsingPath parameters) instead", ID = "dd8d2bbe-e06f-49b7-8623-300fdcb4c104")]
		internal SPListItem Add(SPListItemCreationInformation parameters)
		{
			string text = this.m_List.RootFolderUrl;
			string text2 = null;
			SPFileSystemObjectType spfileSystemObjectType = SPFileSystemObjectType.File;
			if (parameters != null)
			{
				if (parameters.FolderUrl != null)
				{
					text = parameters.FolderUrl;
				}
				spfileSystemObjectType = parameters.UnderlyingObjectType;
				text2 = parameters.LeafName;
			}
			return this.Add(text, spfileSystemObjectType, text2);
		}

		// Token: 0x0600DCAD RID: 56493 RVA: 0x0056CF70 File Offset: 0x0056B170
		internal SPListItem Add(SPListItemCreationInformationUsingPath parameters)
		{
			SPResourcePath spresourcePath = this.m_List.RootFolderPath;
			SPResourcePath spresourcePath2 = null;
			SPFileSystemObjectType spfileSystemObjectType = SPFileSystemObjectType.File;
			if (parameters != null)
			{
				if (parameters.FolderPath != null)
				{
					spresourcePath = parameters.FolderPath;
				}
				spfileSystemObjectType = parameters.UnderlyingObjectType;
				spresourcePath2 = parameters.LeafName;
			}
			return this.Add(spresourcePath, spfileSystemObjectType, spresourcePath2);
		}

		// Token: 0x0600DCAE RID: 56494 RVA: 0x0056CFBE File Offset: 0x0056B1BE
		public SPListItem Add()
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.New");
			this.m_List.LogByTemplate(SPList.ListUsageKind.ItemNew);
			return this.Add(this.m_List.RootFolderPath, SPFileSystemObjectType.File, null);
		}

		// Token: 0x0600DCAF RID: 56495 RVA: 0x0056CFE9 File Offset: 0x0056B1E9
		[PoundPercentUnsafe(Message = "Use SPListItem Add(\r\n                SPResourcePath folderPath,\r\n                SPFileSystemObjectType underlyingObjectType,\r\n                SPResourcePath leafName) instead", ID = "49158481-c83f-4e77-9667-31cfeb6190b6")]
		public SPListItem Add(string folderUrl, SPFileSystemObjectType underlyingObjectType, string leafName)
		{
			if (!string.IsNullOrEmpty(folderUrl))
			{
				folderUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(folderUrl, false);
			}
			if (!string.IsNullOrEmpty(leafName))
			{
				leafName = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(leafName, false);
			}
			return this.Add(SPResourcePath.FromDecodedUrl(folderUrl), underlyingObjectType, SPResourcePath.FromDecodedUrl(leafName));
		}

		// Token: 0x0600DCB0 RID: 56496 RVA: 0x0056D020 File Offset: 0x0056B220
		public SPListItem Add(SPResourcePath folderPath, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
		{
			if (leafName == null)
			{
				SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.NoLeafName.New");
			}
			else
			{
				SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.New");
			}
			this.m_List.LogByTemplate(SPList.ListUsageKind.ItemNew);
			return new SPListItem(this, folderPath, underlyingObjectType, leafName);
		}

		// Token: 0x0600DCB1 RID: 56497 RVA: 0x0056D056 File Offset: 0x0056B256
		[PoundPercentUnsafe(Message = "Use SPListItem Add(\r\n                SPResourcePath folderPath,\r\n                SPFileSystemObjectType underlyingObjectType,\r\n                SPResourcePath leafName) instead", ID = "b6323422-3aa8-4965-99ca-78114492e9c9")]
		public SPListItem Add(string folderUrl, SPFileSystemObjectType underlyingObjectType)
		{
			return this.Add(folderUrl, underlyingObjectType, null);
		}

		// Token: 0x0600DCB2 RID: 56498 RVA: 0x0056D064 File Offset: 0x0056B264
		public void DeleteItemById(int id)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Id.Int32.Remove");
			this.m_List.LogByTemplate(SPList.ListUsageKind.ItemRemove);
			SPListItem itemById = this.GetItemById(id);
			itemById.Delete();
		}

		// Token: 0x0600DCB3 RID: 56499 RVA: 0x0056D098 File Offset: 0x0056B298
		public void Delete(int iIndex)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Index.Remove");
			this.m_List.LogByTemplate(SPList.ListUsageKind.ItemRemove);
			SPListItem splistItem = this[iIndex];
			splistItem.Delete();
		}

		// Token: 0x0600DCB4 RID: 56500 RVA: 0x0056D0CC File Offset: 0x0056B2CC
		private void PropertiesHelper(ref SPChunkedStringBuffer strXml, ref StringCollection scPropertyNames, ref bool bAllProperties)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<ViewFields>" + this.m_Query.ViewFields + "</ViewFields>");
			foreach (object obj in xmlDocument.FirstChild.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "FieldRef")
				{
					bool flag = false;
					string text = null;
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						if (xmlAttribute.Name == "Name")
						{
							flag = xmlAttribute.Value == "MetaInfo";
						}
						else if (xmlAttribute.Name == "Property")
						{
							text = xmlAttribute.Value;
						}
					}
					if (flag)
					{
						if (text != null)
						{
							if (scPropertyNames == null)
							{
								scPropertyNames = new StringCollection();
							}
							scPropertyNames.Add(text);
						}
						else
						{
							bAllProperties = true;
						}
					}
				}
			}
		}

		// Token: 0x0600DCB5 RID: 56501 RVA: 0x0056D21C File Offset: 0x0056B41C
		private SPTimeZone GetTimeZone()
		{
			if (this.m_timeZone == null)
			{
				SPContext context = SPContext.GetContext(this.m_List.ParentWeb);
				this.m_timeZone = context.RegionalSettings.TimeZone;
			}
			return this.m_timeZone;
		}

		// Token: 0x0600DCB6 RID: 56502 RVA: 0x0056D25C File Offset: 0x0056B45C
		private int GetAttachmentColNumber()
		{
			if (this.m_iAttachmentColNum != -2)
			{
				return this.m_iAttachmentColNum;
			}
			this.m_iAttachmentColNum = -1;
			if (this.m_Query.IncludeAttachmentUrls)
			{
				for (int i = 0; i < this.m_iColumnCount; i++)
				{
					if (this.GetFieldObjectForColumnNumber(i) != null && this.GetFieldObjectForColumnNumber(i).Type == SPFieldType.Attachments)
					{
						this.m_iAttachmentColNum = i;
						break;
					}
				}
			}
			return this.m_iAttachmentColNum;
		}

		// Token: 0x0600DCB7 RID: 56503 RVA: 0x0056D2C8 File Offset: 0x0056B4C8
		internal string GetAttachmentDetails(int iRow)
		{
			this.EnsureAttachmentsData();
			int columnNumber = this.m_mapFields.GetColumnNumber("ID");
			int num = Convert.ToInt32(this.ReadRawValue(columnNumber, iRow), CultureInfo.InvariantCulture);
			return this.m_lAllAttachments.GetAttachmentsData(num);
		}

		// Token: 0x0600DCB8 RID: 56504 RVA: 0x0056D30B File Offset: 0x0056B50B
		private bool HasAttachments(int iRow, int iColumn)
		{
			return (bool)SPListItem.ValueFromSafeArrayObject(this.ReadRawValue(iColumn, iRow), this.GetFieldObjectForColumnNumber(iColumn));
		}

		// Token: 0x0600DCB9 RID: 56505 RVA: 0x0056D328 File Offset: 0x0056B528
		private string GetColumnData(int iRow, int iColumn, int iAttColNum)
		{
			if (iColumn == iAttColNum && this.HasAttachments(iRow, iColumn))
			{
				return this.GetAttachmentDetails(iRow);
			}
			object obj = this.ReadRawValue(iColumn, iRow);
			if (obj == DBNull.Value)
			{
				return null;
			}
			return (string)obj;
		}

		// Token: 0x0600DCBA RID: 56506 RVA: 0x0056D364 File Offset: 0x0056B564
		internal SPBasePermissions PermissionsHelper(int iRow)
		{
			if (!this.m_List.HasUniqueScopes)
			{
				return this.m_List.EffectiveBasePermissions;
			}
			if (this.m_dictListScope == null)
			{
				return this[iRow].EffectiveBasePermissions;
			}
			string text = (string)this.GetRawValue("ScopeId", iRow);
			int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num <= 0)
			{
				throw new SPException(SPResource.GetString("IncorrectFormat", new object[0]));
			}
			string text2 = text.Substring(num + 2);
			Guid guid = new Guid(text2);
			int num2 = (int)this.m_dictListScope[guid];
			return (SPBasePermissions)this.m_arrListScopeData[2, num2];
		}

		// Token: 0x0600DCBB RID: 56507 RVA: 0x0056D417 File Offset: 0x0056B617
		internal virtual void XmlHelper(ref SPChunkedStringBuffer strXml, int iRow, StringCollection scPropertyNames, XmlHelperFlags flags)
		{
			this.XmlHelperCore(ref strXml, iRow, scPropertyNames, null, null, flags);
		}

		// Token: 0x0600DCBC RID: 56508 RVA: 0x0056D428 File Offset: 0x0056B628
		internal void XmlHelperCore(ref SPChunkedStringBuffer strXml, int iRow, StringCollection scPropertyNames, IDictionary<string, string> addlProps, Hashtable changes, XmlHelperFlags flags)
		{
			this.EnsureListItemsData();
			this.EnsureFieldMap();
			string text = null;
			string text2 = null;
			bool flag = flags.HasFlag(XmlHelperFlags.RemoveInvalidXmlChars);
			bool flag2 = flags.HasFlag(XmlHelperFlags.AllProperties);
			bool flag3 = this.List.BaseTemplate == SPListTemplateType.Events;
			int num = 0;
			if (flags.HasFlag(XmlHelperFlags.AddServerRedir) && (flags.HasFlag(XmlHelperFlags.ForceBrowserRender) || this.List.DefaultItemOpen == DefaultItemOpen.Browser))
			{
				num = 1;
			}
			int attachmentColNumber = this.GetAttachmentColNumber();
			string text3 = null;
			SPListItemVersionCollection splistItemVersionCollection = null;
			strXml.Append("<z:row ");
			if (flags.HasFlag(XmlHelperFlags.AddNameSpace))
			{
				strXml.Append("xmlns:z='#RowsetSchema' ");
			}
			if (flags.HasFlag(XmlHelperFlags.AppendOnlyHistory))
			{
				splistItemVersionCollection = new SPListItem(this, iRow).Versions;
			}
			for (int i = 0; i < this.m_iColumnCount; i++)
			{
				text3 = this.GetColumnData(iRow, i, attachmentColNumber);
				string text4 = null;
				if (this.HasExternalDataSource)
				{
					text4 = "ows_" + this.m_lstColumnNames[i];
				}
				else
				{
					text4 = this.m_mapFields.GetFieldName(i);
				}
				if (text3 != null && ((!flag2 && scPropertyNames == null) || !(text4 == "ows_MetaInfo")))
				{
					if (text4 == "ows_DocConcurrencyNumber")
					{
						int num2 = SPUtility.StsBinaryCompareIndexOf(text3, ";#");
						if (num2 > -1)
						{
							text2 = text3.Substring(num2 + 2);
							SPListItemCollection.AppendEtag(ref strXml, this[iRow], text2);
						}
					}
					else if (text4 == "ows_SyncClientId")
					{
						text = text3;
					}
					else
					{
						if (text4 == "ows_LinkFilename" && SPUtility.NeedsClientFileRestore(text3))
						{
							text3 = SPUtility.GetOriginalClientFilename(text3, false);
						}
						if (text4 == "ows_EncodedAbsUrl" && SPUtility.NeedsClientFileRestore(text3))
						{
							text3 = SPUtility.GetOriginalClientFilename(text3, true);
						}
						if (flags.HasFlag(XmlHelperFlags.Workflow))
						{
							SPField fieldObject = this.m_mapFields.GetFieldObject(i);
							if (fieldObject.Id == SPBuiltInFieldId.ExtendedProperties)
							{
								for (int j = 0; j < this.m_iColumnCount; j++)
								{
									SPField fieldObject2 = this.m_mapFields.GetFieldObject(j);
									text3 = text3.Replace("ows_" + fieldObject2.StaticName + "=", "owsextended_" + fieldObject2.StaticName + "=");
								}
								strXml.Append(text3);
								goto IL_04B9;
							}
							strXml.Append("ows_");
							strXml.Append(fieldObject.StaticName);
						}
						else
						{
							if (flags.HasFlag(XmlHelperFlags.SkipFieldsWithInvalidName))
							{
								try
								{
									XmlConvert.VerifyName(text4);
								}
								catch (XmlException)
								{
									ULS.SendTraceTag(71042U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping field with invalid name: [{0}] List ID: {1}", new object[]
									{
										text4,
										this.List.ID.ToString("B").ToUpperInvariant()
									});
									goto IL_04B9;
								}
							}
							strXml.Append(text4);
						}
						strXml.Append("='");
						if (flag3 && !this.m_bRecurrencePatternV3)
						{
							if (this.m_Regexpv3pattern == null)
							{
								this.m_Regexpv3pattern = new Regex(" weekday=| weekend_day=|monthlyByDay(.+)day=|yearlyByDay ", RegexOptions.Compiled);
							}
							if (this.m_mapFields.GetFieldName(i) == "ows_RecurrenceData" && this.m_Regexpv3pattern.IsMatch(text3))
							{
								text3 = "<V3RecurrencePattern />";
							}
						}
						if (splistItemVersionCollection != null)
						{
							SPField fieldObject3 = this.m_mapFields.GetFieldObject(i);
							SPFieldMultiLineText spfieldMultiLineText = fieldObject3 as SPFieldMultiLineText;
							if (spfieldMultiLineText != null && spfieldMultiLineText.AppendOnly)
							{
								StringBuilder stringBuilder = new StringBuilder(text3);
								foreach (object obj in splistItemVersionCollection)
								{
									SPListItemVersion splistItemVersion = (SPListItemVersion)obj;
									stringBuilder.Append("\r\n");
									stringBuilder.Append(splistItemVersion.CreatedBy.LookupValue);
									stringBuilder.Append(" (");
									stringBuilder.Append(Convert.ToString(splistItemVersion.Created, CultureInfo.InvariantCulture));
									stringBuilder.Append(") ");
									stringBuilder.Append(splistItemVersion[text4]);
								}
								text3 = stringBuilder.ToString();
							}
						}
						if (!flags.HasFlag(XmlHelperFlags.AllowRichText))
						{
							SPFieldMultiLineText spfieldMultiLineText2 = this.m_mapFields.GetFieldObject(i) as SPFieldMultiLineText;
							if (spfieldMultiLineText2 != null && spfieldMultiLineText2.RichText)
							{
								text3 = SPHttpUtility.ConvertSimpleHtmlToText(text3, -1);
							}
						}
						strXml.AppendXmlValueEncode(text3, flag);
						strXml.Append("' ");
					}
				}
				IL_04B9:;
			}
			if (flag2 || scPropertyNames != null)
			{
				SPListItem splistItem = this[iRow];
				Hashtable properties = splistItem.Properties;
				IEnumerable enumerable;
				if (flag2)
				{
					if (properties["vti_versionhistory"] == null)
					{
						properties["vti_versionhistory"] = string.Empty;
					}
					enumerable = properties.Keys;
				}
				else
				{
					enumerable = scPropertyNames;
				}
				foreach (object obj2 in enumerable)
				{
					string text5 = (string)obj2;
					if (!(text5 == "vti_contentchangeunit") && !(text5 == "vti_syncupdatehiddenversion") && !(text5 == "vti_clientid"))
					{
						object obj3 = properties[text5];
						if (text5 == "vti_versionhistory")
						{
							if (this.List.IsUserInformationList || (this.PermissionsHelper(iRow) & SPBasePermissions.EditListItems) != SPBasePermissions.EditListItems)
							{
								obj3 = null;
							}
							if (obj3 != null)
							{
								SPVersionHistory spversionHistory = new SPVersionHistory(obj3.ToString());
								object value = splistItem.GetValue("owshiddenversion");
								int num3 = int.Parse(value.ToString(), CultureInfo.InvariantCulture);
								int num4 = 0;
								object obj4 = properties["vti_externalversion"];
								if (obj4 != null)
								{
									num4 = int.Parse(obj4.ToString(), CultureInfo.InvariantCulture);
								}
								uint num5 = 0U;
								if (num3 > num4)
								{
									uint num6 = (uint)(num3 - num4);
									uint num7 = 0U;
									object obj5 = properties["vti_clientversion"];
									if (obj5 != null)
									{
										num7 = uint.Parse(obj5.ToString(), CultureInfo.InvariantCulture);
									}
									if (num7 > 2147483647U || num6 > 2147483647U || num6 + num7 > 2147483647U)
									{
										num7 = spversionHistory.RemoveOldVersions(num6);
									}
									num5 = num6 + num7;
								}
								else
								{
									object obj6 = properties["vti_serverversion"];
									if (obj6 != null)
									{
										num5 = uint.Parse(obj6.ToString(), CultureInfo.InvariantCulture);
									}
								}
								spversionHistory.SetVersion(this.List.ID, num5);
								obj3 = spversionHistory.ToString();
							}
						}
						if (obj3 != null)
						{
							strXml.Append("ows_MetaInfo_");
							strXml.AppendXmlNameEncode(obj2.ToString());
							strXml.Append("='");
							strXml.AppendXmlValueEncode(obj3.ToString(), flag);
							strXml.Append("' ");
						}
					}
				}
				if (text != null)
				{
					SPListItemCollection.AppendSyncClientId(ref strXml, text);
				}
				string text6;
				string text7;
				this.GetChangeUnits(splistItem, changes, text2, out text6, out text7);
				if (text6.Length > 0)
				{
					strXml.Append("ows_MetaInfo_vti_serverchangeunit");
					strXml.Append("='");
					strXml.AppendXmlValueEncode(text6, flag);
					strXml.Append("' ");
				}
				if (text7.Length > 0)
				{
					strXml.Append("ows_MetaInfo_");
					strXml.AppendXmlNameEncode("vti_contentchangeunit");
					strXml.Append("='");
					strXml.AppendXmlValueEncode(text7, flag);
					strXml.Append("' ");
				}
			}
			if (flags.HasFlag(XmlHelperFlags.AddPermissions))
			{
				SPBasePermissions spbasePermissions = this.PermissionsHelper(iRow);
				if (spbasePermissions != this.List.EffectiveBasePermissions)
				{
					strXml.Append("EffectivePermMask='");
					strXml.Append(spbasePermissions.ToString());
					strXml.Append("' ");
				}
			}
			if (flags.HasFlag(XmlHelperFlags.AddServerRedir))
			{
				SPListItem splistItem2 = this[iRow];
				string serverRedirectedUrl = splistItem2.ServerRedirectedUrl;
				if (serverRedirectedUrl != null)
				{
					strXml.Append("ows_ServerRedirected='1' ows_ServerRedirectedUrl='");
					strXml.AppendXmlValueEncode(serverRedirectedUrl, flag);
					strXml.AppendXmlValueEncode("&DefaultItemOpen=", flag);
					strXml.Append(num.ToString(CultureInfo.InvariantCulture));
					strXml.Append("' ");
				}
				else
				{
					strXml.Append("ows_ServerRedirected='0' ");
				}
				string serverRedirectedPreviewUrl = splistItem2.ServerRedirectedPreviewUrl;
				if (!string.IsNullOrEmpty(serverRedirectedPreviewUrl))
				{
					strXml.Append("ows_ServerRedirectedPreviewUrl='");
					strXml.AppendXmlValueEncode(serverRedirectedPreviewUrl, flag);
					strXml.Append("' ");
				}
				string serverRedirectedEmbedUrl = splistItem2.ServerRedirectedEmbedUrl;
				if (!string.IsNullOrEmpty(serverRedirectedEmbedUrl))
				{
					strXml.Append("ows_ServerRedirectedEmbedUrl='");
					strXml.AppendXmlValueEncode(serverRedirectedEmbedUrl, flag);
					strXml.Append("' ");
				}
				string linkingUrl = splistItem2.LinkingUrl;
				if (!string.IsNullOrEmpty(linkingUrl))
				{
					strXml.Append("ows_LinkingUrl='");
					strXml.AppendXmlValueEncode(linkingUrl, flag);
					strXml.Append("' ");
				}
				if (!SPKillSwitch.IsActivated(new Guid("E3CCB62D-2D36-4983-885F-5B0FE7BFEA56"), "03/20/2018", "ShouldSendIsShared_KillSwitch"))
				{
					SharingInformation sharingInformation = splistItem2.GetSharingInformation(null);
					if (sharingInformation != null)
					{
						int num8 = ((sharingInformation.SharingStatus == SharingStatus.Shared) ? 1 : 0);
						strXml.Append("ows_IsShared='");
						strXml.AppendXmlValueEncode(num8.ToString(), flag);
						strXml.Append("' ");
					}
				}
			}
			if (addlProps != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in addlProps)
				{
					strXml.Append(keyValuePair.Key);
					strXml.Append("='");
					strXml.Append(keyValuePair.Value);
					strXml.Append("' ");
				}
			}
			strXml.Append("/>\r\n");
		}

		// Token: 0x0600DCBD RID: 56509 RVA: 0x0056DE84 File Offset: 0x0056C084
		private static void AppendSyncClientId(ref SPChunkedStringBuffer sb, string strClientId)
		{
			Guid guid;
			if (SPListItemCollection.TryGetClientIdGuid(strClientId, out guid))
			{
				sb.Append("ows_MetaInfo_");
				sb.AppendXmlNameEncode("vti_clientid");
				sb.Append("='");
				sb.Append(guid.ToString("B").ToUpperInvariant());
				sb.Append("' ");
			}
		}

		// Token: 0x0600DCBE RID: 56510 RVA: 0x0056DEE4 File Offset: 0x0056C0E4
		private static bool TryGetClientIdGuid(string strClientId, out Guid g)
		{
			g = Guid.Empty;
			if (!string.IsNullOrEmpty(strClientId))
			{
				int num = SPUtility.StsBinaryCompareIndexOf(strClientId, ";#0x");
				if (num > 0)
				{
					string text = strClientId.Substring(num + 4);
					if (text.Length > 0)
					{
						byte[] array = SPListItemCollection.ConvertStringToByteArray(text);
						if (array == null || array.Length == 0)
						{
							return false;
						}
						try
						{
							g = new Guid(array);
							return true;
						}
						catch (ArgumentNullException)
						{
							return false;
						}
						catch (ArgumentException)
						{
							return false;
						}
						return false;
					}
				}
			}
			return false;
		}

		// Token: 0x0600DCBF RID: 56511 RVA: 0x0056DF74 File Offset: 0x0056C174
		private static byte[] ConvertStringToByteArray(string s)
		{
			int length = s.Length;
			byte[] array = new byte[length / 2];
			int i = 0;
			int num = 0;
			while (i < length)
			{
				char c = s[i];
				char c2 = s[i + 1];
				i += 2;
				if (!Uri.IsHexDigit(c) || !Uri.IsHexDigit(c2))
				{
					return null;
				}
				byte b = SPListItemCollection.ConvertCharToByte(c);
				byte b2 = SPListItemCollection.ConvertCharToByte(c2);
				array[num] = (byte)(((int)(b & 15) << 4) | (int)(b2 & 15));
				num++;
			}
			return array;
		}

		// Token: 0x0600DCC0 RID: 56512 RVA: 0x0056DFEF File Offset: 0x0056C1EF
		private static byte ConvertCharToByte(char c)
		{
			if (c >= '0' && c <= '9')
			{
				return (byte)(c - '0');
			}
			if (c >= 'a' && c <= 'f')
			{
				return (byte)(c - 'a' + '\n');
			}
			if (c >= 'A' && c <= 'F')
			{
				return (byte)(c - 'A' + '\n');
			}
			return byte.MaxValue;
		}

		// Token: 0x170043F5 RID: 17397
		// (get) Token: 0x0600DCC1 RID: 56513 RVA: 0x0056E02C File Offset: 0x0056C22C
		internal bool HasExternalDataSource
		{
			get
			{
				return this.m_List != null && this.m_List.HasExternalDataSource;
			}
		}

		// Token: 0x0600DCC2 RID: 56514 RVA: 0x0056E043 File Offset: 0x0056C243
		public DataTable GetDataTable()
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.DataTable.Get");
			return this.GetDataTableCore(DataTableFetchOptions.None);
		}

		// Token: 0x0600DCC3 RID: 56515 RVA: 0x0056E058 File Offset: 0x0056C258
		internal void AppendDataTable(DataTable dataTable)
		{
			if (dataTable == null || dataTable.Columns == null)
			{
				throw new ArgumentException();
			}
			this.EnsureListItemsData();
			this.EnsureFieldMap();
			if (this.m_iRowCount == 0)
			{
				return;
			}
			int[] array;
			int num;
			this.GetVisibleFieldIndices(DataTableFetchOptions.None, out array, out num);
			if (dataTable.Columns.Count != num)
			{
				throw new ArgumentException();
			}
			this.AppendDataTableCore(dataTable, array, num, DataTableFetchOptions.None);
		}

		// Token: 0x0600DCC4 RID: 56516 RVA: 0x0056E0B4 File Offset: 0x0056C2B4
		private string GetServerChangeUnit(SPListItem item, Hashtable changes)
		{
			string text = string.Empty;
			if (changes != null && changes[item.ID] != null)
			{
				ulong changeNumber = (ulong)((SPChange)changes[item.ID]).ChangeNumber;
				if (changeNumber != 0UL)
				{
					text = item.Web.Site.WebApplication.Farm.Id.ToString("B").ToUpperInvariant() + ':' + changeNumber.ToString(NumberFormatInfo.InvariantInfo);
				}
			}
			return text;
		}

		// Token: 0x0600DCC5 RID: 56517 RVA: 0x0056E144 File Offset: 0x0056C344
		private string GetClientChangeUnit(SPListItem item, string versionData)
		{
			string text = string.Empty;
			int num;
			if (this.List.BaseTemplate == SPListTemplateType.DocumentLibrary && !string.IsNullOrEmpty(versionData))
			{
				num = int.Parse(versionData, CultureInfo.InvariantCulture);
			}
			else
			{
				object value = item.GetValue("owshiddenversion");
				num = int.Parse(value.ToString(), CultureInfo.InvariantCulture);
			}
			object obj = item.Properties["vti_syncupdatehiddenversion"];
			int num2 = -1;
			if (obj != null)
			{
				num2 = int.Parse(obj.ToString(), CultureInfo.InvariantCulture);
			}
			object obj2 = item.Properties["vti_contentchangeunit"];
			if (obj != null && obj2 != null && num2 == num)
			{
				text = obj2.ToString();
			}
			return text;
		}

		// Token: 0x0600DCC6 RID: 56518 RVA: 0x0056E1E9 File Offset: 0x0056C3E9
		private void GetChangeUnits(SPListItem item, Hashtable changes, string versionData, out string strItemServerVersion, out string strItemClientVersion)
		{
			strItemServerVersion = this.GetServerChangeUnit(item, changes);
			strItemClientVersion = this.GetClientChangeUnit(item, versionData);
			if (string.IsNullOrEmpty(strItemClientVersion))
			{
				strItemClientVersion = strItemServerVersion;
			}
		}

		// Token: 0x0600DCC7 RID: 56519 RVA: 0x0056E211 File Offset: 0x0056C411
		internal static void AppendEtag(ref SPChunkedStringBuffer sb, SPListItem item, string versionData)
		{
			sb.Append("Etag=");
			sb.Append(item.ETag);
			sb.Append(" ");
		}

		// Token: 0x0600DCC8 RID: 56520 RVA: 0x0056E238 File Offset: 0x0056C438
		internal DataTable GetDataTableCore(DataTableFetchOptions fetchOptions)
		{
			DataTable dataTable = null;
			bool useBooleanDataType = this.UseBooleanDataType;
			bool useCalculatedDataType = this.UseCalculatedDataType;
			if (this.HasExternalDataSource)
			{
				SPListDataSource dataSource = this.List.DataSource;
				XmlDocument queryViewXmlDocument = this.QueryViewXmlDocument;
				string empty = string.Empty;
				string empty2 = string.Empty;
				List<string> list;
				Dictionary<string, int> dictionary;
				List<int> list2;
				List<object[]> list3;
				dataSource.GetFilteredEntityInstances(queryViewXmlDocument, true, !this.m_Query.DatesInUtc, null, 1, false, ref empty, ref empty2, out list, out dictionary, out list2, out list3);
				dataTable = new DataTable();
				dataTable.Locale = CultureInfo.CurrentCulture;
				foreach (string text in dictionary.Keys)
				{
					SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text);
					SPFieldType type = fieldByInternalName.Type;
					string text2;
					switch (type)
					{
					case SPFieldType.Invalid:
						goto IL_010C;
					case SPFieldType.Integer:
					case SPFieldType.Counter:
						text2 = "System.Int32";
						break;
					case SPFieldType.Text:
					case SPFieldType.Note:
					case SPFieldType.Choice:
					case SPFieldType.Lookup:
						goto IL_013B;
					case SPFieldType.DateTime:
						text2 = "System.DateTime";
						break;
					case SPFieldType.Boolean:
						text2 = (useBooleanDataType ? "System.Boolean" : "System.String");
						break;
					case SPFieldType.Number:
					case SPFieldType.Currency:
						text2 = "System.Double";
						break;
					default:
						if (type != SPFieldType.Calculated)
						{
							if (type != SPFieldType.Error)
							{
								goto IL_013B;
							}
							goto IL_010C;
						}
						else
						{
							text2 = (useCalculatedDataType ? "System.Object" : "System.String");
						}
						break;
					}
					IL_0142:
					DataColumn dataColumn = dataTable.Columns.Add(fieldByInternalName.InternalName, Type.GetType(text2));
					if (dataColumn != null)
					{
						dataColumn.Caption = fieldByInternalName.Title;
						continue;
					}
					continue;
					IL_010C:
					text2 = "System.String";
					goto IL_0142;
					IL_013B:
					text2 = "System.String";
					goto IL_0142;
				}
				for (int i = 0; i < list2.Count; i++)
				{
					dataTable.Rows.Add(list3[list2[i]]);
				}
			}
			else
			{
				this.EnsureListItemsData();
				this.EnsureFieldMap();
				if (this.m_iRowCount == 0 && fetchOptions == DataTableFetchOptions.None)
				{
					return null;
				}
				int[] array;
				int num;
				this.GetVisibleFieldIndices(fetchOptions, out array, out num);
				bool retrieveLookupIds = this.RetrieveLookupIds;
				dataTable = new DataTable(this.m_List.Title);
				dataTable.Locale = CultureInfo.CurrentCulture;
				for (int j = 0; j < num; j++)
				{
					int num2 = array[j];
					SPField fieldObject = this.m_mapFields.GetFieldObject(num2);
					if (fieldObject != null && !dataTable.Columns.Contains(fieldObject.InternalName))
					{
						string text3 = this.ComputeFieldTypeString(fieldObject, useBooleanDataType, useCalculatedDataType, retrieveLookupIds);
						DataColumn dataColumn2 = dataTable.Columns.Add(fieldObject.InternalName, Type.GetType(text3));
						if (dataColumn2 != null)
						{
							dataColumn2.Caption = fieldObject.Title;
						}
						num2++;
					}
				}
				this.AppendDataTableCore(dataTable, array, num, fetchOptions);
			}
			return dataTable;
		}

		// Token: 0x0600DCC9 RID: 56521 RVA: 0x0056E4F4 File Offset: 0x0056C6F4
		internal string ComputeFieldTypeString(SPField field, bool bUseBooleanDataType, bool bUseCalculatedDataType, bool bRetrieveLookupIds)
		{
			SPFieldType type = field.Type;
			switch (type)
			{
			case SPFieldType.Invalid:
			case SPFieldType.Error:
				return "System.String";
			case SPFieldType.Integer:
			case SPFieldType.Counter:
				return "System.Int32";
			case SPFieldType.Text:
			case SPFieldType.Note:
			case SPFieldType.Choice:
			case SPFieldType.URL:
			case SPFieldType.Computed:
			case SPFieldType.Threading:
			case SPFieldType.Guid:
			case SPFieldType.MultiChoice:
			case SPFieldType.GridChoice:
			case SPFieldType.File:
			case SPFieldType.User:
			case SPFieldType.ModStat:
				goto IL_00DC;
			case SPFieldType.DateTime:
				return "System.DateTime";
			case SPFieldType.Lookup:
				return (bRetrieveLookupIds && !((SPFieldLookup)field).AllowMultipleValues) ? "System.Int32" : "System.String";
			case SPFieldType.Boolean:
			case SPFieldType.Attachments:
			case SPFieldType.Recurrence:
			case SPFieldType.CrossProjectLink:
				break;
			case SPFieldType.Number:
			case SPFieldType.Currency:
				return "System.Double";
			case SPFieldType.Calculated:
				return bUseCalculatedDataType ? "System.Object" : "System.String";
			default:
				if (type != SPFieldType.AllDayEvent)
				{
					goto IL_00DC;
				}
				break;
			}
			return bUseBooleanDataType ? "System.Boolean" : "System.String";
			IL_00DC:
			return "System.String";
		}

		// Token: 0x0600DCCA RID: 56522 RVA: 0x0056E5E4 File Offset: 0x0056C7E4
		internal void AppendDataTableCore(DataTable dataTable, int[] arrVisibleFieldIndices, int iVisibleFieldCount, DataTableFetchOptions fetchOptions)
		{
			int num = 0;
			int num2 = 0;
			int i = 0;
			bool flag = this.m_Query != null && (!string.IsNullOrEmpty(this.m_Query.ViewFields) || this.m_Query.HasViewFields) && !this.m_Query.IncludeMandatoryColumns && this.m_Query.ViewFieldsOnly;
			bool useBooleanDataType = this.UseBooleanDataType;
			bool useCalculatedDataType = this.UseCalculatedDataType;
			bool retrieveLookupIds = this.RetrieveLookupIds;
			dataTable.BeginLoadData();
			try
			{
				while (i < this.m_iRowCount)
				{
					DataRow dataRow = dataTable.NewRow();
					SPListItem splistItem = null;
					num = 0;
					num2 = 0;
					if (!flag)
					{
						splistItem = this[i];
					}
					HashSet<SPField> hashSet = new HashSet<SPField>();
					for (int j = 0; j < iVisibleFieldCount; j++)
					{
						num = arrVisibleFieldIndices[j];
						SPField fieldObject = this.m_mapFields.GetFieldObject(num);
						if (fieldObject == null || hashSet.Contains(fieldObject))
						{
							num++;
						}
						else
						{
							hashSet.Add(fieldObject);
							object obj;
							if (flag)
							{
								obj = this.ReadRawValue(num, i);
							}
							else
							{
								string fieldName = this.m_mapFields.GetFieldName(num);
								obj = splistItem[fieldName];
							}
							try
							{
								SPFieldType type = fieldObject.Type;
								switch (type)
								{
								case SPFieldType.Integer:
								case SPFieldType.Counter:
									dataRow[num2] = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
									goto IL_0569;
								case SPFieldType.Text:
								case SPFieldType.Note:
								case SPFieldType.Choice:
								case SPFieldType.URL:
								case SPFieldType.Computed:
								case SPFieldType.Threading:
								case SPFieldType.Guid:
								case SPFieldType.MultiChoice:
								case SPFieldType.GridChoice:
								case SPFieldType.File:
									goto IL_055F;
								case SPFieldType.DateTime:
								{
									if (obj == null)
									{
										dataRow[num2] = DBNull.Value;
										goto IL_0569;
									}
									if (!flag)
									{
										dataRow[num2] = Convert.ToDateTime(obj, CultureInfo.CurrentCulture);
										goto IL_0569;
									}
									if (fetchOptions == DataTableFetchOptions.ForGridSerializer)
									{
										dataRow[num2] = SPListItem.ValueFromSafeArrayObject(obj, fieldObject);
										goto IL_0569;
									}
									if (!this.m_Query.RenderForDataView)
									{
										dataRow[num2] = Convert.ToDateTime(obj, CultureInfo.InvariantCulture);
										goto IL_0569;
									}
									SPFieldDateTime spfieldDateTime = fieldObject as SPFieldDateTime;
									if (spfieldDateTime != null)
									{
										SPDateFormat spdateFormat = ((spfieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly) ? SPDateFormat.DateOnly : SPDateFormat.DateTime);
										dataRow[num2] = SPFieldDateTime.GetDateTimeFromObject(this.m_List.Lists.Web, spdateFormat, obj, false);
										goto IL_0569;
									}
									goto IL_0569;
								}
								case SPFieldType.Lookup:
								case SPFieldType.User:
								{
									string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
									if (fetchOptions == DataTableFetchOptions.ForGridSerializer || fetchOptions == DataTableFetchOptions.ForHierarchyInformation)
									{
										dataRow[num2] = text;
										goto IL_0569;
									}
									int num3 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
									if (retrieveLookupIds && fieldObject.Type == SPFieldType.Lookup)
									{
										if (num3 > 0)
										{
											if (((SPFieldLookup)fieldObject).AllowMultipleValues)
											{
												dataRow[num2] = this.ExtractMultiValueLookupIds(text);
												goto IL_0569;
											}
											dataRow[num2] = int.Parse(text.Substring(0, num3), CultureInfo.InvariantCulture);
											goto IL_0569;
										}
										else
										{
											if (string.IsNullOrEmpty(text))
											{
												dataRow[num2] = DBNull.Value;
												goto IL_0569;
											}
											dataRow[num2] = int.Parse(text);
											goto IL_0569;
										}
									}
									else
									{
										if (num3 > 0)
										{
											dataRow[num2] = text.Substring(num3 + 2);
											goto IL_0569;
										}
										dataRow[num2] = text;
										goto IL_0569;
									}
									break;
								}
								case SPFieldType.Boolean:
								case SPFieldType.Attachments:
								case SPFieldType.Recurrence:
								case SPFieldType.CrossProjectLink:
									break;
								case SPFieldType.Number:
								case SPFieldType.Currency:
									if (obj == null)
									{
										dataRow[num2] = DBNull.Value;
										goto IL_0569;
									}
									dataRow[num2] = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
									goto IL_0569;
								case SPFieldType.Calculated:
								{
									string text2 = Convert.ToString(obj, CultureInfo.InvariantCulture);
									int num4 = SPUtility.StsBinaryCompareIndexOf(text2, ";#");
									object obj2;
									if (num4 > 0)
									{
										string text3 = text2.Substring(0, num4).ToUpperInvariant();
										text2 = text2.Substring(num4 + 2);
										try
										{
											if (text3 == "INT" || text3 == "I4" || text3 == "I2" || text3 == "UI1")
											{
												obj2 = Convert.ToInt32(text2, CultureInfo.InvariantCulture);
											}
											else if (text3 == "DATETIME")
											{
												obj2 = Convert.ToDateTime(text2, DateTimeFormatInfo.InvariantInfo);
											}
											else if (text3 == "BOOLEAN")
											{
												obj2 = Convert.ToBoolean(text2, CultureInfo.InvariantCulture);
											}
											else if (text3 == "FLOAT")
											{
												obj2 = Convert.ToDouble(text2, CultureInfo.InvariantCulture);
											}
											else if (text3 == "ERROR")
											{
												obj2 = SPFieldCalculated.GetCalcLibErrorString(text2);
											}
											else
											{
												obj2 = text2;
											}
											goto IL_04D3;
										}
										catch
										{
											obj2 = text2;
											goto IL_04D3;
										}
									}
									if (useCalculatedDataType)
									{
										obj2 = obj;
									}
									else
									{
										obj2 = text2;
									}
									IL_04D3:
									if (useCalculatedDataType)
									{
										dataRow[num2] = obj2;
										goto IL_0569;
									}
									SPFieldType outputType = ((SPFieldCalculated)fieldObject).OutputType;
									if (outputType == SPFieldType.DateTime)
									{
										if (!(obj2 is DateTime))
										{
											object obj3 = obj2;
											try
											{
												obj2 = DateTime.FromOADate(Convert.ToDouble(obj2, CultureInfo.InvariantCulture));
											}
											catch
											{
												obj2 = obj3;
											}
										}
										dataRow[num2] = Microsoft.SharePoint.WebPartPages.Utility.PossibleDateToString(obj2);
										goto IL_0569;
									}
									if (outputType == SPFieldType.Boolean)
									{
										this.SetBooleanColumnValue(obj2, dataRow, num2, useBooleanDataType);
										goto IL_0569;
									}
									dataRow[num2] = Convert.ToString(obj2, CultureInfo.InvariantCulture);
									goto IL_0569;
								}
								default:
									if (type != SPFieldType.AllDayEvent)
									{
										goto IL_055F;
									}
									break;
								}
								if (obj == null)
								{
									dataRow[num2] = (useBooleanDataType ? DBNull.Value : null);
									goto IL_0569;
								}
								this.SetBooleanColumnValue(obj, dataRow, num2, useBooleanDataType);
								goto IL_0569;
								IL_055F:
								dataRow[num2] = obj;
								IL_0569:;
							}
							catch
							{
								dataRow[num2] = obj;
							}
							num++;
							num2++;
						}
					}
					dataTable.Rows.Add(dataRow);
					i++;
				}
			}
			finally
			{
				dataTable.EndLoadData();
			}
		}

		// Token: 0x0600DCCB RID: 56523 RVA: 0x0056EC0C File Offset: 0x0056CE0C
		internal bool QueryIncludesMultiValueLookup(string strViewFields)
		{
			try
			{
				string text = string.Format("<{0}>{1}</{0}>", "FieldRefs", strViewFields);
				StringReader stringReader = new StringReader(text);
				XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				xmlTextReader.Read();
				while (xmlTextReader.Read() && (!(xmlTextReader.Name == "FieldRefs") || xmlTextReader.NodeType != XmlNodeType.EndElement))
				{
					if (!(xmlTextReader.Name == "FieldRef"))
					{
						throw new ArgumentException();
					}
					string attribute = xmlTextReader.GetAttribute("Name");
					if (string.IsNullOrEmpty(attribute))
					{
						throw new ArgumentException();
					}
					if (this.IsMultiValueLookup(attribute))
					{
						return true;
					}
				}
			}
			catch
			{
				return true;
			}
			return false;
		}

		// Token: 0x0600DCCC RID: 56524 RVA: 0x0056ECC4 File Offset: 0x0056CEC4
		internal bool IsMultiValueLookup(string strFieldName)
		{
			SPField fieldByInternalName = this.m_List.Fields.GetFieldByInternalName(strFieldName);
			return fieldByInternalName != null && fieldByInternalName.Type == SPFieldType.Lookup && ((SPFieldLookup)fieldByInternalName).AllowMultipleValues;
		}

		// Token: 0x0600DCCD RID: 56525 RVA: 0x0056ECFC File Offset: 0x0056CEFC
		internal string ExtractMultiValueLookupIds(string lookupValue)
		{
			string[] array = new string[] { ";#" };
			string[] array2 = lookupValue.Split(array, StringSplitOptions.None);
			StringBuilder stringBuilder = new StringBuilder(5 * array2.Length);
			for (int i = 0; i < array2.Length; i += 2)
			{
				if (i > 0)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(array2[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600DCCE RID: 56526 RVA: 0x0056ED60 File Offset: 0x0056CF60
		public void ReorderItems(bool[] arrMovedItems, int[] arrNewPositions, int positionOffset)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Index.Move");
			this.m_List.LogByTemplate(SPList.ListUsageKind.ItemsMove);
			this.EnsureListItemsData();
			if (this.m_Query.ExpandRecurrence)
			{
				throw new SPException(SPResource.GetString("CannotUpdateRecurrentItems", new object[0]));
			}
			SortedList sortedList = new SortedList();
			for (int i = 0; i < this.Count; i++)
			{
				if (arrMovedItems[i])
				{
					if (arrNewPositions[i] < positionOffset || arrNewPositions[i] > this.Count + positionOffset)
					{
						throw new ArgumentOutOfRangeException();
					}
					SPListItem splistItem = this[i];
					int id = splistItem.ID;
					sortedList.Add(arrNewPositions[i], id);
				}
			}
			if (sortedList.Count > 0)
			{
				int[] array = new int[sortedList.Count];
				int[] array2 = new int[sortedList.Count];
				for (int j = 0; j < sortedList.Count; j++)
				{
					array[j] = (int)sortedList.GetByIndex(j);
					array2[j] = (int)sortedList.GetKey(j) + 1;
				}
				object obj = array;
				object obj2 = array2;
				string text = ((this.m_Query.Folder == null) ? null : this.m_Query.Folder.ServerRelativeUrl);
				SPWeb web = this.m_List.Lists.Web;
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
				web.Request.ExecuteBatchReorder(web.Url, this.m_List.ID.ToString("B").ToUpper(), text, ref obj, ref obj2);
				this.SetListItemsStateAsDirty();
			}
		}

		// Token: 0x0600DCCF RID: 56527 RVA: 0x0056EEF4 File Offset: 0x0056D0F4
		internal void CopyRow(SPListItemCollection srcListItems, int iSrcIndex, int iDestIndex)
		{
			srcListItems.EnsureListItemsData();
			if (iSrcIndex < 0 || iSrcIndex >= srcListItems.m_iRowCount)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (iDestIndex < 0 || iDestIndex >= this.m_iRowCount)
			{
				throw new ArgumentOutOfRangeException();
			}
			for (int i = 0; i < this.m_iColumnCount; i++)
			{
				this.m_arrItemsData[i, iDestIndex] = srcListItems.m_arrItemsData[i, iSrcIndex];
			}
			this.m_arrDirtyItems[iDestIndex] = srcListItems.m_arrDirtyItems[iSrcIndex];
		}

		// Token: 0x0600DCD0 RID: 56528 RVA: 0x0056EF68 File Offset: 0x0056D168
		internal void SetBooleanColumnValue(object value, DataRow dr, int iCol, bool bUseBooleanDataType)
		{
			string text = Convert.ToString(value, CultureInfo.InvariantCulture);
			bool flag = text == "1" || text == "-1" || (!(text == "0") && Convert.ToBoolean(value, CultureInfo.InvariantCulture));
			if (bUseBooleanDataType)
			{
				dr[iCol] = flag;
				return;
			}
			dr[iCol] = (flag ? "1" : "0");
		}

		// Token: 0x04008B01 RID: 35585
		internal const string GuidFormat = "B";

		// Token: 0x04008B02 RID: 35586
		private const string IDFieldName = "ID";

		// Token: 0x04008B03 RID: 35587
		internal const string s_rsdataopen = "<rs:data ItemCount=\"";

		// Token: 0x04008B04 RID: 35588
		internal const string s_rsitemcountclose = "\"";

		// Token: 0x04008B05 RID: 35589
		internal const string s_rsdataclose = "</rs:data>";

		// Token: 0x04008B06 RID: 35590
		private const long AdHocIndexTimeSpanTicks = 6048000000000L;

		// Token: 0x04008B07 RID: 35591
		internal const string s_zrowopen = "<z:row ";

		// Token: 0x04008B08 RID: 35592
		private SPListItemCollectionPosition m_licpPos;

		// Token: 0x04008B09 RID: 35593
		private SPListItemCollectionPosition m_licpPosPrev;

		// Token: 0x04008B0A RID: 35594
		private string m_rowCount;

		// Token: 0x04008B0B RID: 35595
		private string m_filterLink;

		// Token: 0x04008B0C RID: 35596
		private SPListAllAttachments m_lAllAttachments;

		// Token: 0x04008B0D RID: 35597
		private SPList m_List;

		// Token: 0x04008B0E RID: 35598
		private ISPListItemCollection m_iCollection;

		// Token: 0x04008B0F RID: 35599
		protected int m_iRowCount;

		// Token: 0x04008B10 RID: 35600
		private int m_iColumnCount;

		// Token: 0x04008B11 RID: 35601
		private SPChunked2DObjectArray m_arrItemsData;

		// Token: 0x04008B12 RID: 35602
		private SPListItemRowset m_rowset;

		// Token: 0x04008B13 RID: 35603
		private bool[] m_arrDirtyItems;

		// Token: 0x04008B14 RID: 35604
		private bool m_bNeedToFetch;

		// Token: 0x04008B15 RID: 35605
		private bool m_bLoadingData;

		// Token: 0x04008B16 RID: 35606
		private bool m_bRecurrencePatternV3;

		// Token: 0x04008B17 RID: 35607
		private Regex m_Regexpv3pattern;

		// Token: 0x04008B18 RID: 35608
		private bool m_bUsesProjectedFields;

		// Token: 0x04008B19 RID: 35609
		private string m_strSchema;

		// Token: 0x04008B1A RID: 35610
		private string m_strFields;

		// Token: 0x04008B1B RID: 35611
		internal SPFieldMap m_mapFields;

		// Token: 0x04008B1C RID: 35612
		private int m_iListVersion;

		// Token: 0x04008B1D RID: 35613
		private SPQuery m_Query;

		// Token: 0x04008B1E RID: 35614
		private SPQuery m_querySrc;

		// Token: 0x04008B1F RID: 35615
		private SPFieldCollection m_Fields;

		// Token: 0x04008B20 RID: 35616
		private Hashtable m_htViewFields;

		// Token: 0x04008B21 RID: 35617
		private string m_strViewName;

		// Token: 0x04008B22 RID: 35618
		internal object[,] m_arrListScopeData;

		// Token: 0x04008B23 RID: 35619
		private int m_iListScopeRow;

		// Token: 0x04008B24 RID: 35620
		private bool m_bAllProperties;

		// Token: 0x04008B25 RID: 35621
		private bool m_bAppendOnlyHistory;

		// Token: 0x04008B26 RID: 35622
		private Hashtable m_dictListScope;

		// Token: 0x04008B27 RID: 35623
		private bool m_bFetchRenderedView;

		// Token: 0x04008B28 RID: 35624
		private bool m_bUseManagedPipe;

		// Token: 0x04008B29 RID: 35625
		private string m_strQualifier;

		// Token: 0x04008B2A RID: 35626
		private SPChunkedStringBuffer m_strRenderedView;

		// Token: 0x04008B2B RID: 35627
		private int m_iAttachmentColNum;

		// Token: 0x04008B2C RID: 35628
		private uint m_uiUpdateVersion;

		// Token: 0x04008B2D RID: 35629
		private bool m_avoidUserLookupForSelect;

		// Token: 0x04008B2E RID: 35630
		private XmlDocument m_xdQueryView;

		// Token: 0x04008B2F RID: 35631
		internal List<int> m_mapRowOrdering;

		// Token: 0x04008B30 RID: 35632
		private List<string> m_lstColumnNames;

		// Token: 0x04008B31 RID: 35633
		internal Dictionary<string, int> m_dictColumnsUsed;

		// Token: 0x04008B32 RID: 35634
		private List<object[]> m_lstEntityData;

		// Token: 0x04008B33 RID: 35635
		internal List<int> m_searchBasedOrdering;

		// Token: 0x04008B34 RID: 35636
		private SPTimeZone m_timeZone;

		// Token: 0x04008B35 RID: 35637
		internal SPListItemCollection m_coll1;

		// Token: 0x04008B36 RID: 35638
		internal SPListItemCollection m_coll2;

		// Token: 0x04008B37 RID: 35639
		private SPListItemEntityMetadata m_listEntityMetadata;

		// Token: 0x04008B38 RID: 35640
		private static TimeSpan AdHocIndexTimeSpan = new TimeSpan(6048000000000L);
	}
}
