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

namespace Microsoft.SharePoint
{
	// Token: 0x020015BC RID: 5564
	[SubsetCallableType]
	[ClientCallableType(Name = "CamlQuery", ServerTypeId = "{3d248d7b-fc86-40a3-aa97-02a75d69fb8a}", ValueObject = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPQuery
	{
		// Token: 0x0600E2EC RID: 58092 RVA: 0x005964F1 File Offset: 0x005946F1
		public SPQuery()
		{
		}

		// Token: 0x0600E2ED RID: 58093 RVA: 0x00596524 File Offset: 0x00594724
		public SPQuery(SPView view)
		{
			this.m_strMethod = view.Method;
			this.m_xnMethod = view.GetNodeFromXmlDom("Method");
			this.m_strQuery = view.Query;
			this.m_strViewFields = view.ViewFields.SchemaXml;
			this.m_RowLimit = view.RowLimit;
			this.m_List = view.ParentList;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			XmlAttributeCollection attributes = view.Node.Attributes;
			int count = attributes.Count;
			for (int i = 0; i < count; i++)
			{
				XmlAttribute xmlAttribute = attributes[i];
				xmlTextWriter.WriteAttributeString(xmlAttribute.Name, xmlAttribute.Value);
			}
			this.m_strViewAttributes = stringWriter.ToString();
		}

		// Token: 0x0600E2EE RID: 58094 RVA: 0x00596614 File Offset: 0x00594814
		internal SPQuery(SPQuery query)
		{
			this.Method = query.Method;
			this.m_xnMethod = query.m_xnMethod;
			this.Query = query.Query;
			this.ViewFields = query.ViewFields;
			this.RowLimit = query.RowLimit;
			this.ViewAttributes = query.ViewAttributes;
			this.MeetingInstanceId = query.MeetingInstanceId;
			this.IncludeMandatoryColumns = query.IncludeMandatoryColumns;
			this.RecurrenceOrderBy = query.RecurrenceOrderBy;
			this.IndividualProperties = query.IndividualProperties;
			this.IncludePermissions = query.IncludePermissions;
			this.Folder = query.Folder;
			this.DatesInUtc = query.DatesInUtc;
			this.List = query.List;
			this.ListItemCollectionPosition = query.ListItemCollectionPosition;
			this.m_SafeArrayFlags = query.SafeArrayFlags;
			this.ViewFieldsOnly = query.ViewFieldsOnly;
			this.RenderForDataView = query.RenderForDataView;
			this.ExpandUserField = query.ExpandUserField;
			this.Aggregate = query.Aggregate;
			this.Joins = query.Joins;
			this.ProjectedFields = query.ProjectedFields;
			this.ExpandRecurrence = query.ExpandRecurrence;
			this.AutoHyperlink = query.AutoHyperlink;
		}

		// Token: 0x1700452F RID: 17711
		// (get) Token: 0x0600E2EF RID: 58095 RVA: 0x00596771 File Offset: 0x00594971
		// (set) Token: 0x0600E2F0 RID: 58096 RVA: 0x00596779 File Offset: 0x00594979
		public string Method
		{
			get
			{
				return this.m_strMethod;
			}
			set
			{
				this.m_strMethod = value;
			}
		}

		// Token: 0x17004530 RID: 17712
		// (get) Token: 0x0600E2F1 RID: 58097 RVA: 0x00596784 File Offset: 0x00594984
		private XmlNode MethodXml
		{
			get
			{
				if (this.m_xnMethod == null && !string.IsNullOrEmpty(this.m_strMethod))
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_strMethod)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					this.m_xnMethod = xmlDocument.DocumentElement;
				}
				return this.m_xnMethod;
			}
		}

		// Token: 0x17004531 RID: 17713
		// (get) Token: 0x0600E2F2 RID: 58098 RVA: 0x005967FC File Offset: 0x005949FC
		// (set) Token: 0x0600E2F3 RID: 58099 RVA: 0x00596804 File Offset: 0x00594A04
		public string Query
		{
			get
			{
				return this.m_strQuery;
			}
			set
			{
				this.m_strQuery = value;
			}
		}

		// Token: 0x17004532 RID: 17714
		// (get) Token: 0x0600E2F4 RID: 58100 RVA: 0x0059680D File Offset: 0x00594A0D
		// (set) Token: 0x0600E2F5 RID: 58101 RVA: 0x00596815 File Offset: 0x00594A15
		internal string Aggregate
		{
			get
			{
				return this.m_strAggregate;
			}
			set
			{
				this.m_strAggregate = value;
			}
		}

		// Token: 0x17004533 RID: 17715
		// (get) Token: 0x0600E2F6 RID: 58102 RVA: 0x0059681E File Offset: 0x00594A1E
		// (set) Token: 0x0600E2F7 RID: 58103 RVA: 0x00596826 File Offset: 0x00594A26
		public string ViewFields
		{
			get
			{
				return this.m_strViewFields;
			}
			set
			{
				this.m_strViewFields = value;
			}
		}

		// Token: 0x17004534 RID: 17716
		// (get) Token: 0x0600E2F8 RID: 58104 RVA: 0x0059682F File Offset: 0x00594A2F
		// (set) Token: 0x0600E2F9 RID: 58105 RVA: 0x00596837 File Offset: 0x00594A37
		internal bool HasViewFields { get; set; }

		// Token: 0x17004535 RID: 17717
		// (get) Token: 0x0600E2FA RID: 58106 RVA: 0x00596840 File Offset: 0x00594A40
		// (set) Token: 0x0600E2FB RID: 58107 RVA: 0x00596848 File Offset: 0x00594A48
		public string Joins
		{
			get
			{
				return this.m_strJoins;
			}
			set
			{
				this.m_strJoins = value;
			}
		}

		// Token: 0x17004536 RID: 17718
		// (get) Token: 0x0600E2FC RID: 58108 RVA: 0x00596851 File Offset: 0x00594A51
		// (set) Token: 0x0600E2FD RID: 58109 RVA: 0x00596859 File Offset: 0x00594A59
		public string ProjectedFields
		{
			get
			{
				return this.m_strProjectedFields;
			}
			set
			{
				this.m_strProjectedFields = value;
			}
		}

		// Token: 0x17004537 RID: 17719
		// (get) Token: 0x0600E2FE RID: 58110 RVA: 0x00596862 File Offset: 0x00594A62
		// (set) Token: 0x0600E2FF RID: 58111 RVA: 0x0059686A File Offset: 0x00594A6A
		public uint RowLimit
		{
			get
			{
				return this.m_RowLimit;
			}
			set
			{
				this.m_RowLimit = value;
			}
		}

		// Token: 0x17004538 RID: 17720
		// (get) Token: 0x0600E300 RID: 58112 RVA: 0x00596873 File Offset: 0x00594A73
		// (set) Token: 0x0600E301 RID: 58113 RVA: 0x0059687B File Offset: 0x00594A7B
		public string ViewAttributes
		{
			get
			{
				return this.m_strViewAttributes;
			}
			set
			{
				this.m_strViewAttributes = value;
			}
		}

		// Token: 0x17004539 RID: 17721
		// (get) Token: 0x0600E302 RID: 58114 RVA: 0x00596884 File Offset: 0x00594A84
		// (set) Token: 0x0600E303 RID: 58115 RVA: 0x0059688C File Offset: 0x00594A8C
		public int MeetingInstanceId
		{
			get
			{
				return this.m_iMeetingInstanceId;
			}
			set
			{
				this.m_iMeetingInstanceId = value;
			}
		}

		// Token: 0x1700453A RID: 17722
		// (get) Token: 0x0600E304 RID: 58116 RVA: 0x00596895 File Offset: 0x00594A95
		// (set) Token: 0x0600E305 RID: 58117 RVA: 0x0059689D File Offset: 0x00594A9D
		public bool IncludeMandatoryColumns
		{
			get
			{
				return this.m_bIncludeMandatoryColumns;
			}
			set
			{
				this.m_bIncludeMandatoryColumns = value;
			}
		}

		// Token: 0x1700453B RID: 17723
		// (get) Token: 0x0600E306 RID: 58118 RVA: 0x005968A6 File Offset: 0x00594AA6
		// (set) Token: 0x0600E307 RID: 58119 RVA: 0x005968AE File Offset: 0x00594AAE
		public bool RecurrenceOrderBy
		{
			get
			{
				return this.m_bRecurrenceOrderBy;
			}
			set
			{
				this.m_bRecurrenceOrderBy = value;
			}
		}

		// Token: 0x1700453C RID: 17724
		// (get) Token: 0x0600E308 RID: 58120 RVA: 0x005968B7 File Offset: 0x00594AB7
		// (set) Token: 0x0600E309 RID: 58121 RVA: 0x005968BF File Offset: 0x00594ABF
		public bool ExpandUserField
		{
			get
			{
				return this.m_bExpandUserField;
			}
			set
			{
				this.m_bExpandUserField = value;
				this.m_bExpandUserFieldState = new bool?(this.m_bExpandUserField);
			}
		}

		// Token: 0x1700453D RID: 17725
		// (get) Token: 0x0600E30A RID: 58122 RVA: 0x005968D9 File Offset: 0x00594AD9
		// (set) Token: 0x0600E30B RID: 58123 RVA: 0x005968E1 File Offset: 0x00594AE1
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[PoundPercentUnsafe(Message = "Use FolderServerRelativePath instead", ID = "a3bb411f-25a7-4ca3-933c-e436e785e049")]
		[ClientCallable(Name = "FolderServerRelativeUrl")]
		internal string FolderServerRelativeUrl_Client
		{
			get
			{
				return this.m_folderServerRelativeUrl;
			}
			set
			{
				if (value != null && this.m_folderServerRelativePath != null)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPQuery_SetTwoFolderProperties", new object[0]));
				}
				this.m_folderServerRelativeUrl = value;
			}
		}

		// Token: 0x1700453E RID: 17726
		// (get) Token: 0x0600E30C RID: 58124 RVA: 0x00596916 File Offset: 0x00594B16
		// (set) Token: 0x0600E30D RID: 58125 RVA: 0x0059691E File Offset: 0x00594B1E
		[ClientCallable(Name = "FolderServerRelativePath", IsBeta = true)]
		internal SPResourcePath FolderServerRelativePath_Client
		{
			get
			{
				return this.m_folderServerRelativePath;
			}
			set
			{
				if (value != null && this.m_folderServerRelativeUrl != null)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPQuery_SetTwoFolderProperties", new object[0]));
				}
				this.m_folderServerRelativePath = value;
			}
		}

		// Token: 0x1700453F RID: 17727
		// (get) Token: 0x0600E30E RID: 58126 RVA: 0x00596953 File Offset: 0x00594B53
		// (set) Token: 0x0600E30F RID: 58127 RVA: 0x0059695B File Offset: 0x00594B5B
		public SPFolder Folder
		{
			get
			{
				return this.m_Folder;
			}
			set
			{
				this.m_Folder = value;
			}
		}

		// Token: 0x17004540 RID: 17728
		// (get) Token: 0x0600E310 RID: 58128 RVA: 0x00596964 File Offset: 0x00594B64
		// (set) Token: 0x0600E311 RID: 58129 RVA: 0x0059696D File Offset: 0x00594B6D
		public bool IncludeAllUserPermissions
		{
			get
			{
				return this.GetSafeArrayFlag(SAFEARRAYFLAGS.SAFEARRAYFLAG_GETSECURITYDATA);
			}
			set
			{
				this.SetSafeArrayFlag(value, SAFEARRAYFLAGS.SAFEARRAYFLAG_GETSECURITYDATA);
			}
		}

		// Token: 0x17004541 RID: 17729
		// (get) Token: 0x0600E312 RID: 58130 RVA: 0x00596977 File Offset: 0x00594B77
		// (set) Token: 0x0600E313 RID: 58131 RVA: 0x00596980 File Offset: 0x00594B80
		[ClientCallableProperty(Name = "DatesInUtc")]
		public bool DatesInUtc
		{
			get
			{
				return this.GetSafeArrayFlag(SAFEARRAYFLAGS.SAFEARRAYFLAG_DATES_IN_UTC);
			}
			set
			{
				this.SetSafeArrayFlag(value, SAFEARRAYFLAGS.SAFEARRAYFLAG_DATES_IN_UTC);
			}
		}

		// Token: 0x17004542 RID: 17730
		// (get) Token: 0x0600E314 RID: 58132 RVA: 0x0059698A File Offset: 0x00594B8A
		// (set) Token: 0x0600E315 RID: 58133 RVA: 0x00596993 File Offset: 0x00594B93
		public bool AutoHyperlink
		{
			get
			{
				return this.GetSafeArrayFlag(SAFEARRAYFLAGS.SAFEARRAYFLAG_AUTOHYPERLINK);
			}
			set
			{
				this.SetSafeArrayFlag(value, SAFEARRAYFLAGS.SAFEARRAYFLAG_AUTOHYPERLINK);
			}
		}

		// Token: 0x17004543 RID: 17731
		// (get) Token: 0x0600E316 RID: 58134 RVA: 0x0059699D File Offset: 0x00594B9D
		// (set) Token: 0x0600E317 RID: 58135 RVA: 0x005969A6 File Offset: 0x00594BA6
		public bool ExpandRecurrence
		{
			get
			{
				return this.GetSafeArrayFlag(SAFEARRAYFLAGS.SAFEARRAYFLAG_EXPANDRECURRENCE);
			}
			set
			{
				this.SetSafeArrayFlag(value, SAFEARRAYFLAGS.SAFEARRAYFLAG_EXPANDRECURRENCE);
			}
		}

		// Token: 0x17004544 RID: 17732
		// (get) Token: 0x0600E318 RID: 58136 RVA: 0x005969B0 File Offset: 0x00594BB0
		// (set) Token: 0x0600E319 RID: 58137 RVA: 0x005969B8 File Offset: 0x00594BB8
		public DateTime CalendarDate
		{
			get
			{
				return this.m_CalendarDate;
			}
			set
			{
				this.m_CalendarDate = value;
			}
		}

		// Token: 0x17004545 RID: 17733
		// (get) Token: 0x0600E31A RID: 58138 RVA: 0x005969C1 File Offset: 0x00594BC1
		// (set) Token: 0x0600E31B RID: 58139 RVA: 0x005969CB File Offset: 0x00594BCB
		internal bool CacheRowsetAndId
		{
			get
			{
				return this.GetSafeArrayFlag(SAFEARRAYFLAGS.SAFEARRAYFLAG_CACHEROWSETANDID);
			}
			set
			{
				this.SetSafeArrayFlag(value, SAFEARRAYFLAGS.SAFEARRAYFLAG_CACHEROWSETANDID);
			}
		}

		// Token: 0x17004546 RID: 17734
		// (get) Token: 0x0600E31C RID: 58140 RVA: 0x005969D6 File Offset: 0x00594BD6
		// (set) Token: 0x0600E31D RID: 58141 RVA: 0x005969DE File Offset: 0x00594BDE
		internal int SingleItemId
		{
			get
			{
				return this.m_iSingleItemId;
			}
			set
			{
				this.m_iSingleItemId = value;
				if (this.m_iSingleItemId != 0)
				{
					this.ItemIdQuery = true;
					this.QueryOpt |= SPQuery.SPQueryOpt.ItemId;
					return;
				}
				this.ItemIdQuery = false;
			}
		}

		// Token: 0x17004547 RID: 17735
		// (get) Token: 0x0600E31E RID: 58142 RVA: 0x00596A0C File Offset: 0x00594C0C
		// (set) Token: 0x0600E31F RID: 58143 RVA: 0x00596A14 File Offset: 0x00594C14
		internal SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return this.m_grfQueryOpt;
			}
			set
			{
				this.m_grfQueryOpt = value;
			}
		}

		// Token: 0x17004548 RID: 17736
		// (get) Token: 0x0600E320 RID: 58144 RVA: 0x00596A1D File Offset: 0x00594C1D
		// (set) Token: 0x0600E321 RID: 58145 RVA: 0x00596A25 File Offset: 0x00594C25
		internal SPQuery.SPQueryOpt OrderByOpt { get; set; }

		// Token: 0x17004549 RID: 17737
		// (get) Token: 0x0600E322 RID: 58146 RVA: 0x00596A2E File Offset: 0x00594C2E
		// (set) Token: 0x0600E323 RID: 58147 RVA: 0x00596A42 File Offset: 0x00594C42
		public bool ItemIdQuery
		{
			get
			{
				return (this.m_grfQueryOpt & SPQuery.SPQueryOpt.ItemIdRange) != SPQuery.SPQueryOpt.None;
			}
			set
			{
				if (value)
				{
					this.m_grfQueryOpt |= SPQuery.SPQueryOpt.ItemIdRange;
					return;
				}
				this.m_grfQueryOpt &= ~SPQuery.SPQueryOpt.ItemIdRange;
			}
		}

		// Token: 0x1700454A RID: 17738
		// (get) Token: 0x0600E324 RID: 58148 RVA: 0x00596A6C File Offset: 0x00594C6C
		internal SAFEARRAYFLAGS SafeArrayFlags
		{
			get
			{
				return this.m_SafeArrayFlags;
			}
		}

		// Token: 0x1700454B RID: 17739
		// (get) Token: 0x0600E325 RID: 58149 RVA: 0x00596A74 File Offset: 0x00594C74
		// (set) Token: 0x0600E326 RID: 58150 RVA: 0x00596A7C File Offset: 0x00594C7C
		public bool IndividualProperties
		{
			get
			{
				return this.m_bIndividualProperties;
			}
			set
			{
				this.m_bIndividualProperties = value;
			}
		}

		// Token: 0x1700454C RID: 17740
		// (get) Token: 0x0600E327 RID: 58151 RVA: 0x00596A85 File Offset: 0x00594C85
		// (set) Token: 0x0600E328 RID: 58152 RVA: 0x00596A8D File Offset: 0x00594C8D
		public bool IncludePermissions
		{
			get
			{
				return this.m_bIncludePermissions;
			}
			set
			{
				this.m_bIncludePermissions = value;
			}
		}

		// Token: 0x1700454D RID: 17741
		// (get) Token: 0x0600E329 RID: 58153 RVA: 0x00596A96 File Offset: 0x00594C96
		// (set) Token: 0x0600E32A RID: 58154 RVA: 0x00596A9E File Offset: 0x00594C9E
		public bool IncludeAttachmentUrls
		{
			get
			{
				return this.m_bIncludeAttachmentUrls;
			}
			set
			{
				this.m_bIncludeAttachmentUrls = value;
			}
		}

		// Token: 0x1700454E RID: 17742
		// (get) Token: 0x0600E32B RID: 58155 RVA: 0x00596AA7 File Offset: 0x00594CA7
		// (set) Token: 0x0600E32C RID: 58156 RVA: 0x00596AAF File Offset: 0x00594CAF
		public bool IncludeAttachmentVersion
		{
			get
			{
				return this.m_bIncludeAttachmentVersion;
			}
			set
			{
				this.m_bIncludeAttachmentVersion = value;
			}
		}

		// Token: 0x1700454F RID: 17743
		// (get) Token: 0x0600E32D RID: 58157 RVA: 0x00596AB8 File Offset: 0x00594CB8
		// (set) Token: 0x0600E32E RID: 58158 RVA: 0x00596AC0 File Offset: 0x00594CC0
		public SPQueryThrottleOption QueryThrottleMode
		{
			get
			{
				return this.m_queryThrottleMode;
			}
			set
			{
				this.m_queryThrottleMode = value;
			}
		}

		// Token: 0x17004550 RID: 17744
		// (get) Token: 0x0600E32F RID: 58159 RVA: 0x00596AC9 File Offset: 0x00594CC9
		// (set) Token: 0x0600E330 RID: 58160 RVA: 0x00596AD1 File Offset: 0x00594CD1
		[ClientCallable]
		internal bool AllowIncrementalResults { get; set; }

		// Token: 0x17004551 RID: 17745
		// (get) Token: 0x0600E331 RID: 58161 RVA: 0x00596ADA File Offset: 0x00594CDA
		// (set) Token: 0x0600E332 RID: 58162 RVA: 0x00596AE2 File Offset: 0x00594CE2
		internal bool EnableDynamicFieldIndexing { get; set; }

		// Token: 0x17004552 RID: 17746
		// (get) Token: 0x0600E333 RID: 58163 RVA: 0x00596AEB File Offset: 0x00594CEB
		// (set) Token: 0x0600E334 RID: 58164 RVA: 0x00596AF3 File Offset: 0x00594CF3
		public bool ViewFieldsOnly
		{
			get
			{
				return this.m_bIncludeViewFieldsOnly;
			}
			set
			{
				this.m_bIncludeViewFieldsOnly = value;
			}
		}

		// Token: 0x17004553 RID: 17747
		// (get) Token: 0x0600E335 RID: 58165 RVA: 0x00596AFC File Offset: 0x00594CFC
		// (set) Token: 0x0600E336 RID: 58166 RVA: 0x00596B04 File Offset: 0x00594D04
		internal bool RenderForDataView
		{
			get
			{
				return this.m_brenderForDataView;
			}
			set
			{
				this.m_brenderForDataView = value;
			}
		}

		// Token: 0x17004554 RID: 17748
		// (get) Token: 0x0600E337 RID: 58167 RVA: 0x00596B0D File Offset: 0x00594D0D
		// (set) Token: 0x0600E338 RID: 58168 RVA: 0x00596B15 File Offset: 0x00594D15
		internal bool UseServerDataFormat
		{
			get
			{
				return this.m_bUseServerFormat;
			}
			set
			{
				this.m_bUseServerFormat = value;
			}
		}

		// Token: 0x17004555 RID: 17749
		// (get) Token: 0x0600E339 RID: 58169 RVA: 0x00596B1E File Offset: 0x00594D1E
		// (set) Token: 0x0600E33A RID: 58170 RVA: 0x00596B26 File Offset: 0x00594D26
		internal bool ConsiderManagedPipe
		{
			get
			{
				return this.m_bConsiderManagedPipe;
			}
			set
			{
				this.m_bConsiderManagedPipe = value;
			}
		}

		// Token: 0x17004556 RID: 17750
		// (get) Token: 0x0600E33B RID: 58171 RVA: 0x00596B2F File Offset: 0x00594D2F
		// (set) Token: 0x0600E33C RID: 58172 RVA: 0x00596B37 File Offset: 0x00594D37
		internal SPListGetDataTableOptions DataTableOptions
		{
			get
			{
				return this.m_DataTableOptions;
			}
			set
			{
				this.m_DataTableOptions = value;
			}
		}

		// Token: 0x17004557 RID: 17751
		// (get) Token: 0x0600E33D RID: 58173 RVA: 0x00596B40 File Offset: 0x00594D40
		// (set) Token: 0x0600E33E RID: 58174 RVA: 0x00596B49 File Offset: 0x00594D49
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "aa", Value = "It MUST defines view element")]
		[ClientCallable]
		public string ViewXml
		{
			get
			{
				return this.GetViewXml(false);
			}
			set
			{
				this.m_strViewXml = value;
				this.ExtractJoinsAndProjectedFieldsFromView();
			}
		}

		// Token: 0x17004558 RID: 17752
		// (get) Token: 0x0600E33F RID: 58175 RVA: 0x00596B58 File Offset: 0x00594D58
		// (set) Token: 0x0600E340 RID: 58176 RVA: 0x00596B60 File Offset: 0x00594D60
		internal SPList List
		{
			get
			{
				return this.m_List;
			}
			set
			{
				this.m_List = value;
			}
		}

		// Token: 0x17004559 RID: 17753
		// (get) Token: 0x0600E341 RID: 58177 RVA: 0x00596B69 File Offset: 0x00594D69
		// (set) Token: 0x0600E342 RID: 58178 RVA: 0x00596B71 File Offset: 0x00594D71
		[ClientCallable]
		public SPListItemCollectionPosition ListItemCollectionPosition
		{
			get
			{
				return this.m_licpPos;
			}
			set
			{
				this.m_licpPos = value;
			}
		}

		// Token: 0x1700455A RID: 17754
		// (get) Token: 0x0600E343 RID: 58179 RVA: 0x00596B7C File Offset: 0x00594D7C
		internal static SPQuery TrivialQuery
		{
			get
			{
				return new SPQuery
				{
					Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">-1</Value></Eq></Where>",
					ViewFields = "<FieldRef Name=\"ID\"/>"
				};
			}
		}

		// Token: 0x1700455B RID: 17755
		// (get) Token: 0x0600E344 RID: 58180 RVA: 0x00596BA8 File Offset: 0x00594DA8
		internal static SPQuery TrivialQueryUtc
		{
			get
			{
				return new SPQuery
				{
					Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">-1</Value></Eq></Where>",
					ViewFields = "<FieldRef Name=\"ID\"/>",
					DatesInUtc = true
				};
			}
		}

		// Token: 0x0600E345 RID: 58181 RVA: 0x00596BDC File Offset: 0x00594DDC
		internal static SPQuery TrivialItemQuery(int itemID, SPFolder rootfolder, bool expandUserField = false)
		{
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">" + itemID.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
			spquery.SingleItemId = itemID;
			string text;
			if (rootfolder == null)
			{
				text = "Scope=\"RecursiveAll\" ";
			}
			else
			{
				text = string.Empty;
				spquery.Folder = rootfolder;
			}
			spquery.ViewAttributes = text;
			if (expandUserField)
			{
				spquery.ExpandUserField = true;
			}
			return spquery;
		}

		// Token: 0x1700455C RID: 17756
		// (get) Token: 0x0600E346 RID: 58182 RVA: 0x00596C44 File Offset: 0x00594E44
		internal static SPQuery TrivialQueryExternalList
		{
			get
			{
				return new SPQuery
				{
					Query = "<Where><Eq><FieldRef Name=\"BdcIdentity\"/><Value Type=\"Text\"></Value></Eq></Where>",
					ViewFields = "<FieldRef Name=\"BdcIdentity\"/>"
				};
			}
		}

		// Token: 0x1700455D RID: 17757
		// (get) Token: 0x0600E347 RID: 58183 RVA: 0x00596C70 File Offset: 0x00594E70
		internal static SPQuery TrivialQueryExternalListUtc
		{
			get
			{
				SPQuery trivialQueryExternalList = SPQuery.TrivialQueryExternalList;
				trivialQueryExternalList.DatesInUtc = true;
				return trivialQueryExternalList;
			}
		}

		// Token: 0x0600E348 RID: 58184 RVA: 0x00596C8B File Offset: 0x00594E8B
		private bool GetSafeArrayFlag(SAFEARRAYFLAGS saflag)
		{
			return (this.m_SafeArrayFlags & saflag) != SAFEARRAYFLAGS.SAFEARRAYFLAG_NONE;
		}

		// Token: 0x0600E349 RID: 58185 RVA: 0x00596C9B File Offset: 0x00594E9B
		private void SetSafeArrayFlag(bool bValue, SAFEARRAYFLAGS saflag)
		{
			if (bValue)
			{
				this.m_SafeArrayFlags |= saflag;
				return;
			}
			this.m_SafeArrayFlags &= ~saflag;
		}

		// Token: 0x0600E34A RID: 58186 RVA: 0x00596CC0 File Offset: 0x00594EC0
		private bool MethodAllowsField(SPField fldCandidate)
		{
			return SPExternalList.FieldAllowedForSPQuery(fldCandidate, this);
		}

		// Token: 0x1700455E RID: 17758
		// (get) Token: 0x0600E34B RID: 58187 RVA: 0x00596CD8 File Offset: 0x00594ED8
		internal IView FinderView
		{
			get
			{
				if (this.m_iviewFinder == null && this.m_List != null && this.m_List.HasExternalDataSource)
				{
					XmlNode methodXml = this.MethodXml;
					SPListDataSource dataSource = this.m_List.DataSource;
					IMethodInstance methodInstance = dataSource.DetermineFinderByMethodXml(methodXml);
					this.m_iviewFinder = dataSource.Entity.GetFinderView(methodInstance.Name);
				}
				return this.m_iviewFinder;
			}
		}

		// Token: 0x0600E34C RID: 58188 RVA: 0x00596D3A File Offset: 0x00594F3A
		internal string PeekViewXml()
		{
			return this.m_strViewXml;
		}

		// Token: 0x0600E34D RID: 58189 RVA: 0x00596D44 File Offset: 0x00594F44
		internal string GetViewXml(bool bDontAddViewFieldsIfEmpty)
		{
			if (this.m_strViewXml != null)
			{
				return this.m_strViewXml;
			}
			StringBuilder stringBuilder = new StringBuilder("<View");
			if (this.m_strViewAttributes != null)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(this.m_strViewAttributes);
			}
			stringBuilder.Append(">");
			if (!string.IsNullOrEmpty(this.m_strMethod))
			{
				stringBuilder.Append(this.m_strMethod);
			}
			stringBuilder.Append("<Query>");
			if (!string.IsNullOrEmpty(this.m_strQuery))
			{
				stringBuilder.Append(this.m_strQuery);
			}
			stringBuilder.Append("</Query>");
			if (!string.IsNullOrEmpty(this.m_strAggregate))
			{
				stringBuilder.Append(this.m_strAggregate);
			}
			if (string.IsNullOrEmpty(this.m_strViewFields))
			{
				if (this.m_List == null)
				{
					throw new Exception(SPResource.GetString("ListPropertyNotSet", new object[0]));
				}
				if (!bDontAddViewFieldsIfEmpty)
				{
					SPFieldCollection fields = this.m_List.Fields;
					stringBuilder.Append("<ViewFields>");
					foreach (object obj in fields)
					{
						SPField spfield = (SPField)obj;
						if (this.m_List == null || !this.m_List.HasExternalDataSource || this.MethodAllowsField(spfield))
						{
							stringBuilder.Append("<FieldRef Name=\"");
							stringBuilder.Append(spfield.InternalName);
							stringBuilder.Append("\" />");
						}
					}
					if (!string.IsNullOrEmpty(this.m_strProjectedFields))
					{
						using (StringReader stringReader = new StringReader(this.m_strProjectedFields))
						{
							using (XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
							{
								ConformanceLevel = ConformanceLevel.Fragment
							}))
							{
								while (xmlReader.Read())
								{
									if (xmlReader.NodeType == XmlNodeType.Element)
									{
										string attribute = xmlReader.GetAttribute("Name");
										if (attribute == null)
										{
											ULS.SendTraceTag(2021159015U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Invalid projected field encountered when creating maximal view.");
										}
										else
										{
											stringBuilder.Append("<FieldRef Name=\"");
											stringBuilder.Append(attribute);
											stringBuilder.Append("\" />");
										}
									}
								}
							}
						}
					}
					stringBuilder.Append("</ViewFields>");
				}
			}
			else
			{
				stringBuilder.Append("<ViewFields>");
				stringBuilder.Append(this.m_strViewFields);
				stringBuilder.Append("</ViewFields>");
			}
			if (!string.IsNullOrEmpty(this.m_strProjectedFields))
			{
				stringBuilder.Append("<ProjectedFields>");
				stringBuilder.Append(this.m_strProjectedFields);
				stringBuilder.Append("</ProjectedFields>");
			}
			if (!string.IsNullOrEmpty(this.m_strJoins))
			{
				stringBuilder.Append("<Joins>");
				stringBuilder.Append(this.m_strJoins);
				stringBuilder.Append("</Joins>");
			}
			stringBuilder.Append("<RowLimit Paged=\"TRUE\">");
			stringBuilder.Append(this.m_RowLimit);
			stringBuilder.Append("</RowLimit>");
			stringBuilder.Append("</View>");
			this.m_strViewXml = stringBuilder.ToString();
			return this.m_strViewXml;
		}

		// Token: 0x0600E34E RID: 58190 RVA: 0x00597078 File Offset: 0x00595278
		internal void ExtractJoinsAndProjectedFieldsFromView()
		{
			if (string.IsNullOrEmpty(this.m_strViewXml))
			{
				return;
			}
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_strViewXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("//View/Joins");
				if (xmlNode != null)
				{
					this.Joins = xmlNode.InnerXml;
				}
				XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//View/ProjectedFields");
				if (xmlNode2 != null)
				{
					this.ProjectedFields = xmlNode2.InnerXml;
				}
			}
			catch (XmlException)
			{
			}
		}

		// Token: 0x0600E34F RID: 58191 RVA: 0x0059711C File Offset: 0x0059531C
		internal void LogFeatureUse(string prefix, string suffix)
		{
			if (!string.IsNullOrEmpty(this.Aggregate))
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "Aggregate" + suffix);
			}
			if (!string.IsNullOrEmpty(this.ProjectedFields))
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "ProjectedFields" + suffix);
			}
			if (!string.IsNullOrEmpty(this.Joins))
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "Joins" + suffix);
			}
			if (this.MeetingInstanceId != -3)
			{
				SPFeatureUseProvider.LogFeatureUse(prefix + "MeetingInstance" + suffix);
			}
			if (this.QueryOpt != SPQuery.SPQueryOpt.None)
			{
				if ((this.QueryOpt & SPQuery.SPQueryOpt.UniqueId) == SPQuery.SPQueryOpt.UniqueId)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "UniqueId" + suffix);
				}
				if ((this.QueryOpt & SPQuery.SPQueryOpt.ItemId) == SPQuery.SPQueryOpt.ItemId)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "ItemId" + suffix);
				}
				if ((this.QueryOpt & SPQuery.SPQueryOpt.IgnoreCollation) == SPQuery.SPQueryOpt.IgnoreCollation)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "IgnoreCollation" + suffix);
				}
				if ((this.QueryOpt & SPQuery.SPQueryOpt.ManyItemIds) == SPQuery.SPQueryOpt.ManyItemIds)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "ManyItemIds" + suffix);
				}
				if ((this.QueryOpt & SPQuery.SPQueryOpt.ManyFolders) == SPQuery.SPQueryOpt.ManyFolders)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "ManyFolders" + suffix);
				}
				if ((this.QueryOpt & SPQuery.SPQueryOpt.SearchCrawl) == SPQuery.SPQueryOpt.SearchCrawl)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "SearchCrawl" + suffix);
				}
				if ((this.QueryOpt & SPQuery.SPQueryOpt.FileRef) == SPQuery.SPQueryOpt.FileRef)
				{
					SPFeatureUseProvider.LogFeatureUse(prefix + "FileRef" + suffix);
				}
			}
		}

		// Token: 0x04008ECF RID: 36559
		internal const uint QueryOptOrderByIndex = 6144U;

		// Token: 0x04008ED0 RID: 36560
		internal const int MaxFileRefInValues = 15;

		// Token: 0x04008ED1 RID: 36561
		private const string BDC_TRIVIAL_QUERY = "<Where><Eq><FieldRef Name=\"BdcIdentity\"/><Value Type=\"Text\"></Value></Eq></Where>";

		// Token: 0x04008ED2 RID: 36562
		private const string BDC_TRIVIAL_QUERY_FIELDREF = "<FieldRef Name=\"BdcIdentity\"/>";

		// Token: 0x04008ED3 RID: 36563
		private bool m_bIncludeMandatoryColumns;

		// Token: 0x04008ED4 RID: 36564
		private bool m_bRecurrenceOrderBy;

		// Token: 0x04008ED5 RID: 36565
		private bool m_bExpandUserField;

		// Token: 0x04008ED6 RID: 36566
		private string m_strMethod;

		// Token: 0x04008ED7 RID: 36567
		private XmlNode m_xnMethod;

		// Token: 0x04008ED8 RID: 36568
		private IView m_iviewFinder;

		// Token: 0x04008ED9 RID: 36569
		private string m_strQuery;

		// Token: 0x04008EDA RID: 36570
		private string m_strAggregate;

		// Token: 0x04008EDB RID: 36571
		private string m_strViewFields;

		// Token: 0x04008EDC RID: 36572
		private string m_strProjectedFields;

		// Token: 0x04008EDD RID: 36573
		private string m_strJoins;

		// Token: 0x04008EDE RID: 36574
		private uint m_RowLimit = 2147483647U;

		// Token: 0x04008EDF RID: 36575
		private string m_folderServerRelativeUrl;

		// Token: 0x04008EE0 RID: 36576
		private SPResourcePath m_folderServerRelativePath;

		// Token: 0x04008EE1 RID: 36577
		private SPFolder m_Folder;

		// Token: 0x04008EE2 RID: 36578
		private string m_strViewAttributes;

		// Token: 0x04008EE3 RID: 36579
		private SAFEARRAYFLAGS m_SafeArrayFlags;

		// Token: 0x04008EE4 RID: 36580
		private SPList m_List;

		// Token: 0x04008EE5 RID: 36581
		private int m_iMeetingInstanceId = -3;

		// Token: 0x04008EE6 RID: 36582
		private string m_strViewXml;

		// Token: 0x04008EE7 RID: 36583
		private SPListItemCollectionPosition m_licpPos;

		// Token: 0x04008EE8 RID: 36584
		private bool m_bIndividualProperties;

		// Token: 0x04008EE9 RID: 36585
		private bool m_bIncludePermissions;

		// Token: 0x04008EEA RID: 36586
		private bool m_bIncludeAttachmentUrls;

		// Token: 0x04008EEB RID: 36587
		private bool m_bIncludeAttachmentVersion;

		// Token: 0x04008EEC RID: 36588
		private bool m_bIncludeViewFieldsOnly;

		// Token: 0x04008EED RID: 36589
		private bool m_bConsiderManagedPipe;

		// Token: 0x04008EEE RID: 36590
		private SPListGetDataTableOptions m_DataTableOptions;

		// Token: 0x04008EEF RID: 36591
		private int m_iSingleItemId;

		// Token: 0x04008EF0 RID: 36592
		private DateTime m_CalendarDate = DateTime.MinValue;

		// Token: 0x04008EF1 RID: 36593
		private SPQuery.SPQueryOpt m_grfQueryOpt;

		// Token: 0x04008EF2 RID: 36594
		private SPQueryThrottleOption m_queryThrottleMode;

		// Token: 0x04008EF3 RID: 36595
		internal bool? m_bExpandUserFieldState = null;

		// Token: 0x04008EF4 RID: 36596
		private bool m_brenderForDataView;

		// Token: 0x04008EF5 RID: 36597
		private bool m_bUseServerFormat;

		// Token: 0x020015BD RID: 5565
		[Flags]
		internal enum SPQueryOpt : uint
		{
			// Token: 0x04008EFB RID: 36603
			None = 0U,
			// Token: 0x04008EFC RID: 36604
			UniqueId = 1U,
			// Token: 0x04008EFD RID: 36605
			ItemId = 2U,
			// Token: 0x04008EFE RID: 36606
			IgnoreCollation = 4U,
			// Token: 0x04008EFF RID: 36607
			ManyItemIds = 8U,
			// Token: 0x04008F00 RID: 36608
			ManyFolders = 16U,
			// Token: 0x04008F01 RID: 36609
			SearchCrawl = 64U,
			// Token: 0x04008F02 RID: 36610
			ItemIdRange = 128U,
			// Token: 0x04008F03 RID: 36611
			FileRef = 256U,
			// Token: 0x04008F04 RID: 36612
			OptimizeLookups = 512U,
			// Token: 0x04008F05 RID: 36613
			OptimizeSyncFolders = 1024U,
			// Token: 0x04008F06 RID: 36614
			OrderByIndexNvp = 2048U,
			// Token: 0x04008F07 RID: 36615
			OrderByIndexID = 4096U,
			// Token: 0x04008F08 RID: 36616
			OrderByIndexFileRef = 8192U,
			// Token: 0x04008F09 RID: 36617
			IncrementalResults = 16384U
		}
	}
}
