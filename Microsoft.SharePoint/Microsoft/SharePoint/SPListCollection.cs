using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001524 RID: 5412
	[ClientCallableType(Name = "ListCollection", CollectionChildItemType = typeof(SPList), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{1E78B736-61F0-441c-A785-10FC25387C8D}", SampleUrl = "{apiroot}/web/lists")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPListCollection : SPBaseCollection
	{
		// Token: 0x0600DD87 RID: 56711 RVA: 0x00572B5A File Offset: 0x00570D5A
		internal SPListCollection(SPWeb web)
		{
			this.m_web = web;
		}

		// Token: 0x0600DD88 RID: 56712 RVA: 0x00572B87 File Offset: 0x00570D87
		internal SPListCollection(SPWeb web, SPBaseType baseType)
			: this(web)
		{
			this.m_BaseType = baseType;
			this.m_bBaseTypeInited = true;
		}

		// Token: 0x0600DD89 RID: 56713 RVA: 0x00572B9E File Offset: 0x00570D9E
		internal SPListCollection(SPWeb web, SPBaseType baseType, SPBaseType baseTypeAlt, bool bGetRecycleBinCount)
			: this(web, baseType)
		{
			this.m_BaseTypeAlt = baseTypeAlt;
			if (bGetRecycleBinCount)
			{
				this.m_dwGetListFlags |= 2U;
			}
		}

		// Token: 0x0600DD8A RID: 56714 RVA: 0x00572BC1 File Offset: 0x00570DC1
		internal SPListCollection(SPWeb web, SPListTemplateType templateType)
			: this(web)
		{
			this.m_ListTemplateType = templateType;
			this.m_bListTemplateTypeInited = true;
		}

		// Token: 0x0600DD8B RID: 56715 RVA: 0x00572BD8 File Offset: 0x00570DD8
		internal SPListCollection(SPWeb web, SPListPropertyFlags flags)
			: this(web)
		{
			this.m_filterFlags = flags;
		}

		// Token: 0x0600DD8C RID: 56716 RVA: 0x00572BE8 File Offset: 0x00570DE8
		internal SPListCollection(SPWeb web, bool getFGPLists)
			: this(web)
		{
			if (getFGPLists)
			{
				this.m_dwGetListFlags |= 64U;
			}
		}

		// Token: 0x17004425 RID: 17445
		// (get) Token: 0x0600DD8D RID: 56717 RVA: 0x00572C03 File Offset: 0x00570E03
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bListsDataInited;
			}
		}

		// Token: 0x17004426 RID: 17446
		// (get) Token: 0x0600DD8E RID: 56718 RVA: 0x00572C0E File Offset: 0x00570E0E
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17004427 RID: 17447
		// (get) Token: 0x0600DD8F RID: 56719 RVA: 0x00572C16 File Offset: 0x00570E16
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureListsData(null);
				return this.m_dwCount;
			}
		}

		// Token: 0x17004428 RID: 17448
		// (get) Token: 0x0600DD90 RID: 56720 RVA: 0x00572C25 File Offset: 0x00570E25
		// (set) Token: 0x0600DD91 RID: 56721 RVA: 0x00572C2D File Offset: 0x00570E2D
		public bool ListsForCurrentUser
		{
			get
			{
				return this.m_bSecurityTrim;
			}
			set
			{
				if (this.m_bSecurityTrim == value)
				{
					return;
				}
				this.m_web.Request.UpdateListSecurityTrim(this.m_web.Url);
				this.m_bSecurityTrim = value;
				this.SetListsStateAsDirty();
			}
		}

		// Token: 0x17004429 RID: 17449
		// (get) Token: 0x0600DD92 RID: 56722 RVA: 0x00572C61 File Offset: 0x00570E61
		// (set) Token: 0x0600DD93 RID: 56723 RVA: 0x00572C70 File Offset: 0x00570E70
		public bool IncludeMobileDefaultViewUrl
		{
			get
			{
				return (this.m_dwGetListFlags & 16U) == 16U;
			}
			set
			{
				if (this.IncludeMobileDefaultViewUrl)
				{
					return;
				}
				if (!value)
				{
					return;
				}
				if (!this.IsDirty)
				{
					throw new InvalidOperationException();
				}
				this.m_dwGetListFlags |= 16U;
			}
		}

		// Token: 0x1700442A RID: 17450
		// (get) Token: 0x0600DD94 RID: 56724 RVA: 0x00572C9C File Offset: 0x00570E9C
		// (set) Token: 0x0600DD95 RID: 56725 RVA: 0x00572CA9 File Offset: 0x00570EA9
		public bool IncludeRootFolder
		{
			get
			{
				return (this.m_dwGetListFlags & 1U) == 1U;
			}
			set
			{
				if (this.IncludeRootFolder)
				{
					return;
				}
				if (!value)
				{
					return;
				}
				this.m_dwGetListFlags |= 1U;
				this.SetListsStateAsDirty();
			}
		}

		// Token: 0x1700442B RID: 17451
		// (get) Token: 0x0600DD96 RID: 56726 RVA: 0x00572CCC File Offset: 0x00570ECC
		internal int RecycleBinCount
		{
			get
			{
				return this.m_citemsRecycled;
			}
		}

		// Token: 0x1700442C RID: 17452
		[PoundPercentUnsafe(ID = "60a78eb8-8c62-4e05-afb8-511fc399c081", AlternateNotImplemented = true)]
		public SPList this[[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableParameter(Name = "title")] string strListName]
		{
			[ClientCallableMethod(Name = "GetByTitle", ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
			get
			{
				return this.GetListByName(strListName, true);
			}
		}

		// Token: 0x0600DD98 RID: 56728 RVA: 0x00572CE0 File Offset: 0x00570EE0
		internal SPList GetListByName(string strListName, bool bThrowException)
		{
			this.EnsureListsData(null);
			SPList splist = null;
			for (int i = 0; i < this.m_dwCount; i++)
			{
				checked
				{
					if (SPUtility.StsCompareStrings(strListName, (string)this.m_arrListsData[(int)((IntPtr)4L), (int)((IntPtr)(unchecked((long)i)))]))
					{
						splist = this.CreateSPList((uint)i);
						break;
					}
				}
			}
			if (splist == null && bThrowException)
			{
				string @string = SPResource.GetString("ListDoesNotExist", new object[]
				{
					strListName,
					(this.Web != null) ? this.Web.Url : string.Empty
				});
				ResourceNotFoundException ex = new ResourceNotFoundException(@string);
				throw new ArgumentException(@string, ex);
			}
			return splist;
		}

		// Token: 0x0600DD99 RID: 56729 RVA: 0x00572D7D File Offset: 0x00570F7D
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600DD9A RID: 56730 RVA: 0x00572D86 File Offset: 0x00570F86
		internal override void Undirty()
		{
			this.EnsureListsData(null);
		}

		// Token: 0x1700442D RID: 17453
		public SPList this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.CreateSPList((uint)index);
			}
		}

		// Token: 0x1700442E RID: 17454
		public SPList this[Guid uniqueID]
		{
			get
			{
				return this.GetListById(uniqueID, true);
			}
		}

		// Token: 0x0600DD9D RID: 56733 RVA: 0x00572DB5 File Offset: 0x00570FB5
		internal SPList GetListById(Guid uniqueID, bool bThrowException)
		{
			return this.ItemByInternalName(uniqueID.ToString("B").ToUpper(CultureInfo.InvariantCulture), bThrowException);
		}

		// Token: 0x0600DD9E RID: 56734 RVA: 0x00572DD4 File Offset: 0x00570FD4
		public SPList GetList(Guid uniqueId, bool fetchMetadata)
		{
			this.m_bPrefetchMetadata = fetchMetadata;
			return this[uniqueId];
		}

		// Token: 0x0600DD9F RID: 56735 RVA: 0x00572DE4 File Offset: 0x00570FE4
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPList GetById([ClientCallableParameter(Name = "id")] Guid uniqueId)
		{
			return this.GetList(uniqueId, false);
		}

		// Token: 0x0600DDA0 RID: 56736 RVA: 0x00572DEE File Offset: 0x00570FEE
		public SPList GetList(Guid uniqueId, bool fetchMetadata, bool fetchSecurityData)
		{
			this.m_bPrefetchMetadata = fetchMetadata;
			this.m_bGetSecurityData = fetchSecurityData;
			return this[uniqueId];
		}

		// Token: 0x0600DDA1 RID: 56737 RVA: 0x00572E05 File Offset: 0x00571005
		public SPList GetList(Guid uniqueId, bool fetchMetadata, bool fetchSecurityData, bool fetchRelatedFields)
		{
			this.m_bPrefetchMetadata = fetchMetadata;
			this.m_bGetSecurityData = fetchSecurityData;
			this.m_bPrefetchRelatedFields = fetchRelatedFields;
			return this[uniqueId];
		}

		// Token: 0x0600DDA2 RID: 56738 RVA: 0x00572E24 File Offset: 0x00571024
		public SPList TryGetList(string listTitle)
		{
			return this.GetListByName(listTitle, false);
		}

		// Token: 0x0600DDA3 RID: 56739 RVA: 0x00572E2E File Offset: 0x0057102E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void EnsureListsData(string strListName)
		{
			this.EnsureListsData(Guid.Empty, strListName);
		}

		// Token: 0x0600DDA4 RID: 56740 RVA: 0x00572E3C File Offset: 0x0057103C
		private void EnsureListsData(Guid webId, string strListName)
		{
			if (this.m_bListsDataInited)
			{
				if (this.m_bFetchedAllLists && Guid.Empty == webId)
				{
					return;
				}
				if (strListName != null && strListName == (string)this.m_arrListsData[(int)((UIntPtr)7), (int)((UIntPtr)0)])
				{
					return;
				}
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, strListName);
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			this.m_web.Request.GetListsWithCallback(this.m_web.DefaultUrl, SPResourcePath.ToStorePath(this.m_web.DefaultPath), webId, strListName, (int)(this.m_bBaseTypeInited ? this.m_BaseType : SPBaseType.UnspecifiedBaseType), (int)(this.m_bBaseTypeInited ? this.m_BaseTypeAlt : SPBaseType.UnspecifiedBaseType), (int)(this.m_bListTemplateTypeInited ? this.m_ListTemplateType : SPListTemplateType.InvalidType), this.m_dwGetListFlags, (uint)this.m_filterFlags, this.m_bPrefetchMetadata, this.m_bSecurityTrim, true, this.m_bPrefetchRelatedFields, sp2DSafeArrayWriter, out this.m_citemsRecycled);
			this.m_arrListsData = sp2DSafeArrayWriter.DataArray;
			this.m_dwCount = sp2DSafeArrayWriter.RowCount;
			int columnCount = sp2DSafeArrayWriter.ColumnCount;
			this.m_bListsDataInited = true;
			if (strListName == null)
			{
				this.m_bFetchedAllLists = true;
				return;
			}
			this.m_bFetchedAllLists = false;
		}

		// Token: 0x0600DDA5 RID: 56741 RVA: 0x00572F57 File Offset: 0x00571157
		internal void SetListsStateAsDirty()
		{
			this.m_bListsDataInited = false;
			this.m_web.Request.ClearListCache();
			this.Web.Request.ClearAllVars(this.Web.Url);
		}

		// Token: 0x0600DDA6 RID: 56742 RVA: 0x00572F8C File Offset: 0x0057118C
		private SPList CreateSPList(uint index)
		{
			uint num = Convert.ToUInt32(this.m_arrListsData[(int)((UIntPtr)8), (int)((UIntPtr)index)]);
			SPBaseType spbaseType = (SPBaseType)num;
			SPList splist;
			if (spbaseType != SPBaseType.DocumentLibrary)
			{
				if (spbaseType != SPBaseType.Issue)
				{
					switch ((SPListTemplateType)this.m_arrListsData[(int)((UIntPtr)10), (int)((UIntPtr)index)])
					{
					case SPListTemplateType.HealthRules:
						splist = new SPHealthRulesList(this, this.m_arrListsData, index);
						break;
					case SPListTemplateType.HealthReports:
						splist = new SPHealthReportsList(this, this.m_arrListsData, index);
						break;
					default:
						splist = new SPList(this, this.m_arrListsData, index);
						break;
					}
				}
				else
				{
					splist = new SPIssueList(this, this.m_arrListsData, index);
				}
			}
			else
			{
				SPListTemplateType splistTemplateType = (SPListTemplateType)this.m_arrListsData[(int)((UIntPtr)10), (int)((UIntPtr)index)];
				SPListTemplateType splistTemplateType2 = splistTemplateType;
				if (splistTemplateType2 == SPListTemplateType.PictureLibrary)
				{
					splist = new SPPictureLibrary(this, this.m_arrListsData, index);
				}
				else
				{
					splist = new SPDocumentLibrary(this, this.m_arrListsData, index);
				}
			}
			return splist;
		}

		// Token: 0x0600DDA7 RID: 56743 RVA: 0x0057306D File Offset: 0x0057126D
		internal SPList ItemByInternalName(string strInternalName)
		{
			return this.ItemByInternalName(strInternalName, true);
		}

		// Token: 0x0600DDA8 RID: 56744 RVA: 0x00573078 File Offset: 0x00571278
		internal SPList ItemByInternalName(string strInternalName, bool bThrowException)
		{
			if (!string.IsNullOrEmpty(strInternalName))
			{
				try
				{
					Guid guid = new Guid(strInternalName);
					strInternalName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
			}
			try
			{
				this.EnsureListsData(strInternalName);
			}
			catch (SPException ex)
			{
				if (!bThrowException && ex.ErrorCode == -2130575322)
				{
					return null;
				}
				throw;
			}
			SPList splist = null;
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.m_dwCount))
			{
				if (string.Compare(strInternalName, (string)this.m_arrListsData[(int)((UIntPtr)7), (int)((UIntPtr)num)], StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					splist = this.CreateSPList(num);
				}
				num += 1U;
			}
			if (splist == null && bThrowException)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ListGone", new object[0]);
				ResourceNotFoundException ex2 = new ResourceNotFoundException(@string);
				throw new ArgumentException(@string, ex2);
			}
			return splist;
		}

		// Token: 0x0600DDA9 RID: 56745 RVA: 0x00573160 File Offset: 0x00571360
		internal SPList ItemByInternalName(Guid webId, string listName)
		{
			this.EnsureListsData(webId, listName);
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.m_dwCount))
			{
				if (string.Compare(listName, (string)this.m_arrListsData[(int)((UIntPtr)7), (int)((UIntPtr)num)], StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					return this.CreateSPList(num);
				}
				num += 1U;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600DDAA RID: 56746 RVA: 0x005731B2 File Offset: 0x005713B2
		internal SPList GetUniqueListByTemplateType(SPListTemplateType type)
		{
			if (this.m_bListsDataInited && (!this.m_bListTemplateTypeInited || this.m_ListTemplateType != type))
			{
				throw new InvalidOperationException();
			}
			this.m_dwGetListFlags |= 12U;
			return this[0];
		}

		// Token: 0x0600DDAB RID: 56747 RVA: 0x005731EC File Offset: 0x005713EC
		public virtual Guid Add(string title, string description, SPListTemplateType templateType)
		{
			string text = LegacyListTemplate.LookupAssociatedFeatureId(ref templateType);
			return this.Add(title, description, null, text, (int)templateType, null, SPListTemplate.QuickLaunchOptions.Off);
		}

		// Token: 0x0600DDAC RID: 56748 RVA: 0x0057320E File Offset: 0x0057140E
		public virtual Guid Add(string title, string description, string url, string featureId, int templateType, string docTemplateType)
		{
			return this.Add(title, description, url, featureId, templateType, docTemplateType, SPListTemplate.QuickLaunchOptions.Off);
		}

		// Token: 0x0600DDAD RID: 56749 RVA: 0x00573220 File Offset: 0x00571420
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2130575237, Condition = "The template type used for list list creation is not a valid type specified by ListTemplateType.", ErrorType = typeof(SPException))]
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[ClientCallableExceptionConstraint(FixedId = "c", ErrorCode = -2130575342, Condition = "The list name specified SPListCreation.Title is already in use.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "e", Condition = "An Entity with the Entity Name equal to ListCreationInformation.DataSourceProperties[Entity]  and Entity Namespace equal to ListCreationInformation.DataSourceProperties[EntityNamespace] doesn't exist on the server, or a specific finder with name equal to ListCreationInformation.DataSourceProperties[SpecificFinderName] doesn't exist on the server.", ErrorType = typeof(MetadataObjectNotFoundException))]
		internal SPList Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPListCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			string title = parameters.Title;
			string description = parameters.Description;
			string url = parameters.Url;
			IDictionary<string, string> dataSourceProperties = parameters.DataSourceProperties;
			SPListTemplate.QuickLaunchOptions quickLaunchOptions = (SPUtility.IsCompatibilityLevel15Up ? SPListTemplate.QuickLaunchOptions.On : parameters.QuickLaunchOption);
			Guid guid;
			if (dataSourceProperties != null && dataSourceProperties.Count > 0)
			{
				SPListDataSource splistDataSource = new SPListDataSource();
				foreach (KeyValuePair<string, string> keyValuePair in dataSourceProperties)
				{
					splistDataSource.SetProperty(keyValuePair.Key, keyValuePair.Value);
				}
				string text = null;
				guid = this.Add(title, description, url, splistDataSource, null, quickLaunchOptions, out text);
			}
			else if (parameters.ListTemplate != null)
			{
				guid = this.Add(parameters.Title, parameters.Description, parameters.ListTemplate);
			}
			else
			{
				string text2;
				if (parameters.TemplateFeatureId == Guid.Empty)
				{
					text2 = null;
				}
				else
				{
					text2 = parameters.TemplateFeatureId.ToString();
				}
				int templateType = parameters.TemplateType;
				string text3 = null;
				if (parameters.DocumentTemplateType != 0)
				{
					text3 = parameters.DocumentTemplateType.ToString(CultureInfo.InvariantCulture);
				}
				string customSchemaXml = parameters.CustomSchemaXml;
				if (templateType == 122 || templateType == 117)
				{
					quickLaunchOptions = SPListTemplate.QuickLaunchOptions.Off;
				}
				guid = this.Add(title, description, url, text2, templateType, text3, customSchemaXml, null, quickLaunchOptions);
			}
			return this.GetList(guid, false);
		}

		// Token: 0x0600DDAE RID: 56750 RVA: 0x005733A0 File Offset: 0x005715A0
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPList Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPListEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			string title = parameters.Title;
			string description = parameters.Description;
			string text = null;
			string text2;
			if (parameters.TemplateFeatureId == Guid.Empty)
			{
				text2 = null;
			}
			else
			{
				text2 = parameters.TemplateFeatureId.ToString();
			}
			int baseTemplate = parameters.BaseTemplate;
			string text3 = null;
			string schemaXml = parameters.SchemaXml;
			Guid guid = this.Add(title, description, text, text2, baseTemplate, text3, schemaXml, null, SPListTemplate.QuickLaunchOptions.Default);
			SPList list = this.GetList(guid, false);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(list);
				list.Update();
			}
			return list;
		}

		// Token: 0x0600DDAF RID: 56751 RVA: 0x00573448 File Offset: 0x00571648
		public virtual Guid Add(string title, string description, string url, string featureId, int templateType, string docTemplateType, SPListTemplate.QuickLaunchOptions quickLaunchOptions)
		{
			return this.CreateList(title, description, url, featureId, templateType, docTemplateType, null, null, null, quickLaunchOptions, SPListCollection.CreateFlags.None);
		}

		// Token: 0x0600DDB0 RID: 56752 RVA: 0x0057346C File Offset: 0x0057166C
		public virtual Guid Add(string title, string description, string url, string featureId, int templateType, string docTemplateType, string customSchemaXml, SPFeatureDefinition listInstanceFeatureDefintion, SPListTemplate.QuickLaunchOptions quickLaunchOptions)
		{
			return this.CreateList(title, description, url, featureId, templateType, docTemplateType, null, customSchemaXml, listInstanceFeatureDefintion, quickLaunchOptions, SPListCollection.CreateFlags.None);
		}

		// Token: 0x0600DDB1 RID: 56753 RVA: 0x00573490 File Offset: 0x00571690
		public virtual Guid Add(string title, string description, SPListTemplate template)
		{
			if (template == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ListsAddArgumentNullException", new object[] { "template" }));
			}
			if (!template.IsCustomTemplate)
			{
				string text = template.FeatureId.ToString();
				return this.Add(title, description, null, text, (int)template.Type, null, SPListTemplate.QuickLaunchOptions.Off);
			}
			if (string.IsNullOrEmpty(title))
			{
				throw new ArgumentException();
			}
			string text2 = this.m_web.Request.CreateCustomList(this.m_web.Url, title, description, template.InternalName);
			this.SetListsStateAsDirty();
			return new Guid(text2);
		}

		// Token: 0x0600DDB2 RID: 56754 RVA: 0x00573530 File Offset: 0x00571730
		public virtual Guid Add(string title, string description, SPListTemplate template, SPDocTemplate documentTemplate)
		{
			if (template == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ListsAddArgumentNullException", new object[] { "template" }));
			}
			if (documentTemplate == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ListsAddArgumentNullException", new object[] { "documentTemplate" }));
			}
			string text = template.FeatureId.ToString();
			return this.CreateList(title, description, null, text, (int)template.Type, Convert.ToString(documentTemplate.Type), null, null, null, SPListTemplate.QuickLaunchOptions.Off, SPListCollection.CreateFlags.None);
		}

		// Token: 0x0600DDB3 RID: 56755 RVA: 0x005735BC File Offset: 0x005717BC
		public virtual Guid Add(string title, string description, string url, SPListDataSource dataSource)
		{
			SPListTemplate.QuickLaunchOptions quickLaunchOptions = SPListTemplate.QuickLaunchOptions.Off;
			string text;
			return SPExternalList.CreateExternalDataList(this.m_web, title, description, url, dataSource, null, quickLaunchOptions, out text);
		}

		// Token: 0x0600DDB4 RID: 56756 RVA: 0x005735DF File Offset: 0x005717DF
		internal virtual Guid Add(string strTitle, string strDescription, string strUrl, SPListDataSource datasrc, string sxmlCustomSchema, SPListTemplate.QuickLaunchOptions qlopts, out string srurlDefaultView)
		{
			return SPExternalList.CreateExternalDataList(this.m_web, strTitle, strDescription, strUrl, datasrc, sxmlCustomSchema, qlopts, out srurlDefaultView);
		}

		// Token: 0x0600DDB5 RID: 56757 RVA: 0x005735F8 File Offset: 0x005717F8
		internal virtual Guid Add(string strTitle, string strDescription, string strUrl, SPListTemplateElement ltelem)
		{
			string text = ltelem.FeatureDefinition.Id.ToString();
			return this.CreateList(strTitle, strDescription, strUrl, text, Convert.ToInt32(ltelem.Type, CultureInfo.InvariantCulture), null, null, null, null, SPListTemplate.QuickLaunchOptions.Off, SPListCollection.CreateFlags.None);
		}

		// Token: 0x0600DDB6 RID: 56758 RVA: 0x00573644 File Offset: 0x00571844
		[ClientCallableMethod(Name = "EnsureSitePagesLibrary", ReturnObjectIdentity = true)]
		public SPList EnsureSitePagesLibrary()
		{
			if (!SPKillSwitch.IsActivated(new Guid("2F91BEFF-E7E3-453C-BA9F-CB473BE04A5A"), "11/29/2017", "WEXEnsureNoLegacyContentTypesInCommSites") && this.m_web.Features[SPListCollection.SitePagePublishingFeatureGuid] != null)
			{
				SPUserEngagement.WriteDiagnosticEvent("SPPages.EnsureSitePagesLibrary.CalledOnCommSite", null);
				return this.EnsureClientRenderedSitePagesLibrary();
			}
			SPList splist = this.m_web.SitePagesLibrary;
			bool flag = this.m_web.Site.CompatibilityLevel >= 15;
			bool flag2 = splist == null;
			if (flag2)
			{
				Guid guid = this.CreateSitePagesSPList(flag);
				splist = this.GetListById(guid, true);
			}
			string text = "0x01010901";
			string text2 = "0x010108";
			try
			{
				this.EnsureSitePagesLibraryContentType(this.Web, splist, text2);
				if (flag)
				{
					this.EnsureSitePagesLibraryContentType(this.Web, splist, text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21091466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "EnsureSitePagesLibrary: Exception adding WebPartPage or WikiPage ContentType to SitePagesLibrary at '{0}' : {1}", new object[] { splist.ParentWebUrl, ex });
			}
			return splist;
		}

		// Token: 0x0600DDB7 RID: 56759 RVA: 0x00573748 File Offset: 0x00571948
		[ClientCallableMethod(Name = "EnsureClientRenderedSitePagesLibrary", ReturnObjectIdentity = true, IsBeta = true)]
		public SPList EnsureClientRenderedSitePagesLibrary()
		{
			SPList splist2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("EnsureClientRenderedSitePagesLibrary", TaggingUtilities.ReserveTag(21091467U), TaggingUtilities.ReserveTag(21091468U), TaggingUtilities.ReserveTag(21091469U), SPLogType.Engagement, null))
			{
				try
				{
					if (this.m_web.Site.CompatibilityLevel < 15)
					{
						throw new InvalidOperationException();
					}
					SPList splist = this.m_web.SitePagesLibrary;
					bool flag = splist == null;
					if (flag)
					{
						Guid guid = this.CreateSitePagesSPList(true);
						splist = this.GetListById(guid, true);
						string text = "0x010108";
						SPContentType byId = this.Web.AvailableContentTypes.GetById(text);
						if (byId != null)
						{
							SPContentTypeId spcontentTypeId = splist.ContentTypes.BestMatch(byId.Id);
							if (spcontentTypeId.IsChildOf(byId.Id))
							{
								splist.ContentTypesEnabled = true;
								splist.ContentTypes.Delete(spcontentTypeId);
							}
						}
						this.EnsureSitePagesLibraryContentType(this.Web, splist, SitePagesFeatureReceiver.SitePageContentTypeId.ToString());
					}
					spreliabilityMonitor.Success(null);
					splist2 = splist;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21091470U), ex, null);
					throw;
				}
			}
			return splist2;
		}

		// Token: 0x0600DDB8 RID: 56760 RVA: 0x0057389C File Offset: 0x00571A9C
		[ClientCallableMethod(Name = "EnsureEventsList", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPList EnsureEventsList()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("EnsureEventsList", TaggingUtilities.ReserveTag(22877962U), TaggingUtilities.ReserveTag(22877963U), TaggingUtilities.ReserveTag(22877964U), SPLogType.Engagement, null))
			{
				IEnumerable<SPList> enumerable;
				try
				{
					enumerable = from list in this.OfType<SPList>()
						orderby list.Title
						select list;
					SPList splist = enumerable.FirstOrDefault<SPList>((SPList list) => list.BaseTemplate == SPListTemplateType.Events);
					if (splist != null)
					{
						spreliabilityMonitor.Success(null);
						return splist;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22877965U), ex, null);
					throw;
				}
				try
				{
					if (this.Web.DoesUserHavePermissions(SPBasePermissions.ManageLists | SPBasePermissions.Open))
					{
						SPListCollection.ActivateFeatureIfNecessary(this.Web, SPListCollection.EventsListFeatureGuid);
						string text;
						string text2;
						this.GetUnusedEventsList(enumerable, out text, out text2);
						Guid guid = this.Add(text2, string.Empty, text, SPListCollection.EventsListFeatureGuid.ToString(), 106, null, SPListTemplate.QuickLaunchOptions.Off);
						SPList splist = this.GetListById(guid, true);
						spreliabilityMonitor.Success(null);
						return splist;
					}
				}
				catch (Exception ex2)
				{
					if (ex2 is SPException && ((SPException)ex2).ErrorCode == -2130575342)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22877966U), ex2, null);
						throw;
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22877967U), ex2, null);
					throw;
				}
				Exception ex3 = new UnauthorizedAccessException();
				spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22877968U), ex3, null);
				throw ex3;
			}
			SPList splist2;
			return splist2;
		}

		// Token: 0x0600DDB9 RID: 56761 RVA: 0x00573A74 File Offset: 0x00571C74
		private static void ActivateFeatureIfNecessary(SPWeb web, Guid featureId)
		{
			using (new SPReliabilityMonitor("ActivateFeatureIfNecessary-" + featureId.ToString(), TaggingUtilities.ReserveTag(22877969U), TaggingUtilities.ReserveTag(22877970U), TaggingUtilities.ReserveTag(22877971U), SPLogType.Engagement, null))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageWeb))
				{
					if (web.Features[featureId] == null)
					{
						web.Features.Add(featureId);
					}
				}
			}
		}

		// Token: 0x0600DDBA RID: 56762 RVA: 0x00573B58 File Offset: 0x00571D58
		private void GetUnusedEventsList(IEnumerable<SPList> lists, out string path, out string title)
		{
			SPListCollection.<>c__DisplayClass8 CS$<>8__locals1 = new SPListCollection.<>c__DisplayClass8();
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,EventsList_Title;", "core", this.Web.Language);
			CS$<>8__locals1.eventsPath = SPUtility.GetLocalizedString("$Resources:core,EventsList_Path;", "core", this.Web.Language);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,EventsList_Format;", "core", this.Web.Language);
			IEnumerable<string> enumerable = lists.Select<SPList, string>((SPList list) => list.RootFolder.Name);
			if (!enumerable.Any<string>((string p) => p == CS$<>8__locals1.eventsPath))
			{
				path = CS$<>8__locals1.eventsPath;
				title = localizedString;
				return;
			}
			SPListCollection.<>c__DisplayClassa CS$<>8__locals2 = new SPListCollection.<>c__DisplayClassa();
			CS$<>8__locals2.CS$<>8__locals9 = CS$<>8__locals1;
			int num = 0;
			CS$<>8__locals2.targetPath = "";
			do
			{
				num++;
				SPListCollection.<>c__DisplayClassa CS$<>8__locals3 = CS$<>8__locals2;
				string text;
				path = (text = string.Format(localizedString2, CS$<>8__locals1.eventsPath, num));
				CS$<>8__locals3.targetPath = text;
				title = string.Format(localizedString2, localizedString, num);
			}
			while (enumerable.Any<string>((string p) => p == CS$<>8__locals2.targetPath));
		}

		// Token: 0x0600DDBB RID: 56763 RVA: 0x00573C70 File Offset: 0x00571E70
		private Guid CreateSitePagesSPList(bool isV15Plus)
		{
			return this.CreateList("$Resources:core,WikiLibDefaultTitle;", isV15Plus ? null : "$Resources:core,WikiLibDefaultDesc;", "SitePages", "00BFEA71-C796-4402-9F2F-0EB9A6E71B18", 119, "100", null, null, null, isV15Plus ? SPListTemplate.QuickLaunchOptions.Off : SPListTemplate.QuickLaunchOptions.On, SPListCollection.CreateFlags.None);
		}

		// Token: 0x0600DDBC RID: 56764 RVA: 0x00573CB4 File Offset: 0x00571EB4
		private void EnsureSitePagesLibraryContentType(SPWeb web, SPList sitePagesLibrary, string contentTypeId)
		{
			SPContentType byId = web.AvailableContentTypes.GetById(contentTypeId);
			if (byId != null && !sitePagesLibrary.ContentTypes.ContainsDescendantOf(byId.Id))
			{
				sitePagesLibrary.ContentTypesEnabled = true;
				sitePagesLibrary.ContentTypes.Add(byId);
				sitePagesLibrary.Update();
			}
		}

		// Token: 0x0600DDBD RID: 56765 RVA: 0x00573D00 File Offset: 0x00571F00
		internal void EnsureSitePagesWebPartContentType(SPWeb web, SPList sitePagesLibrary)
		{
			try
			{
				string text = "0x01010901";
				SPContentType byId = web.AvailableContentTypes.GetById(text);
				if (byId != null && !sitePagesLibrary.ContentTypes.ContainsDescendantOf(byId.Id))
				{
					sitePagesLibrary.ContentTypesEnabled = true;
					sitePagesLibrary.ContentTypes.Add(byId);
					sitePagesLibrary.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2889699U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "EnsureSitePagesWebPartContentType: Exception adding WebPartPage ContentType to SitePagesLibrary at '{0}' : {1}", new object[] { sitePagesLibrary.ParentWebUrl, ex });
			}
		}

		// Token: 0x0600DDBE RID: 56766 RVA: 0x00573D90 File Offset: 0x00571F90
		[ClientCallableMethod(Name = "EnsureSiteAssetsLibrary", ReturnObjectIdentity = true)]
		public SPList EnsureSiteAssetsLibrary()
		{
			SPList splist = this.m_web.SiteAssetsLibrary;
			if (splist != null)
			{
				return splist;
			}
			Guid guid = this.CreateList("$Resources:core,webpageassetList;", "$Resources:core,WikiAssetLibDefaultDesc;", "SiteAssets", "00bfea71-e717-4e80-aa17-d0c71b360101", 101, "101", null, null, null, SPListTemplate.QuickLaunchOptions.Off, SPListCollection.CreateFlags.None);
			splist = this.GetListById(guid, true);
			splist.IsSiteAssetsLibrary = true;
			splist.IsApplicationList = true;
			splist.Update();
			return splist;
		}

		// Token: 0x0600DDBF RID: 56767 RVA: 0x00573DF4 File Offset: 0x00571FF4
		internal Guid CreateList(string strTitle, string strDescription, string strListUrl, string strFeatureId, int templateID, string strDocTemplateType, string strDataSource, string customSchemaXml, SPFeatureDefinition listInstanceFeatureDefintion, SPListTemplate.QuickLaunchOptions qlOpt, SPListCollection.CreateFlags flags)
		{
			Guid guid4;
			using (new SPMonitoredScope("List Creation: " + strListUrl, 3000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter(2)
			}))
			{
				string text = null;
				if (string.IsNullOrEmpty(strTitle))
				{
					throw new ArgumentException("Passing in an empty or null value of parameter 'strTitle'");
				}
				if (this.Web.Site.WebApplication.Prefixes.Contains(strListUrl) || this.Web.Site.WebApplication.WebService.HostHeaderPrefixes.Contains(strListUrl))
				{
					throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { strListUrl }));
				}
				Guid guid3;
				if (string.IsNullOrEmpty(strDataSource))
				{
					if (string.IsNullOrEmpty(customSchemaXml))
					{
						Guid guid;
						bool flag = SPUtility.TryParseGuid(strFeatureId, out guid);
						if (flag && guid == SPExternalList.TemplateFeatureId && templateID == 600)
						{
							throw new SPException(SPResource.GetString("ListDoesNotExist", new object[] { strTitle, strListUrl }));
						}
					}
					else
					{
						using (new StringReader(customSchemaXml))
						{
							SPListCreationInformation splistCreationInformation = new SPListCreationInformation();
							splistCreationInformation.Title = strTitle;
							splistCreationInformation.Description = strDescription;
							splistCreationInformation.Url = strListUrl;
							if (!string.IsNullOrEmpty(strFeatureId))
							{
								try
								{
									splistCreationInformation.TemplateFeatureId = new Guid(strFeatureId);
								}
								catch
								{
									splistCreationInformation.TemplateFeatureId = Guid.Empty;
								}
							}
							splistCreationInformation.TemplateType = templateID;
							splistCreationInformation.DocumentTemplateType = Convert.ToInt32(strDocTemplateType, CultureInfo.InvariantCulture);
							splistCreationInformation.CustomSchemaXml = customSchemaXml;
							splistCreationInformation.QuickLaunchOption = qlOpt;
						}
					}
					ISPEnableModuleCallback ispenableModuleCallback = null;
					string text2 = string.Empty;
					string text3 = null;
					string text4 = null;
					ISPEnableModuleCallback ispenableModuleCallback2 = null;
					string text5 = null;
					if (listInstanceFeatureDefintion != null)
					{
						ispenableModuleCallback = listInstanceFeatureDefintion.SPFeatureDefinitionContext.GetEnableModuleCallback(listInstanceFeatureDefintion);
						if (ispenableModuleCallback != null)
						{
							text2 = ispenableModuleCallback.GetTemplateRelativePathForFeature();
							text3 = listInstanceFeatureDefintion.SPFeatureDefinitionContext.SolutionSignature;
						}
						else
						{
							text2 = listInstanceFeatureDefintion.SPFeatureDefinitionContext.GetRootDirectoryFullPath(listInstanceFeatureDefintion);
						}
						text4 = listInstanceFeatureDefintion.FeatureId.ToString();
					}
					if (strFeatureId != null && text4 != null && strFeatureId.Equals(text4, StringComparison.OrdinalIgnoreCase))
					{
						text5 = text3;
						ispenableModuleCallback2 = ispenableModuleCallback;
					}
					else
					{
						int num = 15;
						if (this.Web != null && this.Web.Site != null)
						{
							num = this.Web.Site.CompatibilityLevel;
						}
						Guid guid2;
						if (Guid.TryParse(strFeatureId, out guid2))
						{
							SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(guid2, this.Web.Site, this.Web, num);
							if (definition != null)
							{
								ispenableModuleCallback2 = definition.SPFeatureDefinitionContext.GetEnableModuleCallback(definition);
								if (ispenableModuleCallback2 != null)
								{
									text5 = definition.SPFeatureDefinitionContext.SolutionSignature;
								}
							}
						}
					}
					text = this.m_web.Request.CreateList(this.m_web.Url, strTitle, strDescription, strListUrl, strFeatureId, templateID, strDocTemplateType, (ListQuickLaunchOptions)qlOpt, true, ispenableModuleCallback, text3, text2, text4, customSchemaXml, ispenableModuleCallback2, text5);
					try
					{
						if (109 == templateID)
						{
							SQM.DpIncrementOne(SQMDP.DATAID_LISTCREATEDPICLIB);
						}
					}
					catch
					{
					}
					guid3 = new Guid(text);
					this.SetListsStateAsDirty();
					this.FixFieldsForNewList(guid3, (flags & SPListCollection.CreateFlags.FromSTP) != SPListCollection.CreateFlags.None);
					this.FixEventReceivers(guid3);
				}
				else
				{
					SPListDataSource splistDataSource = new SPListDataSource();
					splistDataSource.FromXml(strDataSource);
					string text6;
					guid3 = this.Add(strTitle, strDescription, strListUrl, splistDataSource, customSchemaXml, qlOpt, out text6);
				}
				guid4 = guid3;
			}
			return guid4;
		}

		// Token: 0x0600DDC0 RID: 56768 RVA: 0x005741BC File Offset: 0x005723BC
		internal virtual void Delete(string strInternalListName)
		{
			Guid guid;
			this.m_web.Request.DeleteList(this.m_web.Url, strInternalListName, 3U, out guid);
			this.SetListsStateAsDirty();
		}

		// Token: 0x0600DDC1 RID: 56769 RVA: 0x005741EE File Offset: 0x005723EE
		public virtual void Delete(Guid uniqueID)
		{
			this.Delete(uniqueID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600DDC2 RID: 56770 RVA: 0x0057420C File Offset: 0x0057240C
		public SPList CreateListFromRpc(NameValueCollection queryString, out Uri nextUrl)
		{
			if (queryString == null)
			{
				throw new ArgumentNullException("queryString");
			}
			SPReliabilityMonitorBase.WriteUsageTag(8693640U, "New list created", null, default(Guid), null, null);
			string text = queryString["ListTemplate"];
			string text2 = queryString["FeatureId"];
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(text2))
			{
				empty = new Guid(text2);
			}
			int num = 600;
			Guid guid;
			string text10;
			if (text == "ExternalList" || (text == num.ToString(CultureInfo.InvariantCulture) && empty == SPExternalList.TemplateFeatureId))
			{
				string text3 = queryString["Title"];
				string text4 = queryString["Description"];
				string text5 = "Lists/" + text3;
				SPListDataSource splistDataSource = new SPListDataSource();
				foreach (string text6 in SPListDataSource.PropertyWhiteList.Keys)
				{
					string[] values = queryString.GetValues(text6);
					if (values == null || values.Length == 0)
					{
						ULS.SendTraceTag(875591793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "VL Provisioning: Failed to determine the '{0}' value from the query string.", new object[] { text6 });
					}
					else
					{
						string text7 = values[0];
						splistDataSource.SetProperty(text6, text7);
					}
				}
				SPListTemplate.QuickLaunchOptions quickLaunchOptions = SPListTemplate.QuickLaunchOptions.Off;
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					quickLaunchOptions = SPListTemplate.QuickLaunchOptions.On;
				}
				else
				{
					string text8 = queryString["displayOnLeft"];
					if (!string.IsNullOrEmpty(text8) && bool.Parse(text8))
					{
						quickLaunchOptions = SPListTemplate.QuickLaunchOptions.On;
					}
				}
				string text9;
				guid = this.Add(text3, text4, text5, splistDataSource, null, quickLaunchOptions, out text9);
				text10 = text9;
			}
			else
			{
				foreach (object obj in queryString)
				{
					string text11 = (string)obj;
					foreach (string text12 in queryString.GetValues(text11))
					{
						this.Web.Request.SetVar(this.Web.Url, text11, text12);
					}
				}
				string text13 = queryString["Title"];
				if (this.Web.Site.WebApplication.Prefixes.Contains(text13) || this.Web.Site.WebApplication.WebService.HostHeaderPrefixes.Contains(text13))
				{
					throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { text13 }));
				}
				string text14;
				this.Web.Request.CreateListFromFormPost(this.Web.Url, out text14, out text10);
				guid = new Guid(text14);
				this.SetListsStateAsDirty();
				try
				{
					if (text != null && 109 == Convert.ToInt32(text, CultureInfo.InvariantCulture))
					{
						SQM.DpIncrementOne(SQMDP.DATAID_LISTCREATEDPICLIB);
					}
				}
				catch
				{
				}
				bool flag = !string.IsNullOrEmpty(queryString["CustomTemplate"]);
				this.FixFieldsForNewList(guid, flag);
				this.FixEventReceivers(guid);
			}
			if (text10[0] == '/')
			{
				string text15 = this.Web.Site.MakeFullUrl(text10);
				nextUrl = new Uri(text15);
			}
			else
			{
				nextUrl = new Uri(text10);
			}
			return this[guid];
		}

		// Token: 0x0600DDC3 RID: 56771 RVA: 0x0057456C File Offset: 0x0057276C
		internal void OnNewList(Guid lid)
		{
			this.FixFieldsForNewList(lid, false);
			this.FixEventReceivers(lid);
		}

		// Token: 0x0600DDC4 RID: 56772 RVA: 0x00574580 File Offset: 0x00572780
		private void FixFieldsForNewList(Guid lid, bool bCreateFromSTP)
		{
			SPList splist = this[lid];
			if (!bCreateFromSTP)
			{
				splist.FixFieldsFromColumnTemplate();
			}
			SPContentType.SyncNewList(splist, bCreateFromSTP);
		}

		// Token: 0x0600DDC5 RID: 56773 RVA: 0x005745A8 File Offset: 0x005727A8
		internal void FixEventReceivers(Guid lid)
		{
			SPList splist = this[lid];
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPEventElement> list = availableProvider.QueryForEventReceivers(this.Web, splist.BaseTemplate, true);
			foreach (SPEventElement speventElement in list)
			{
				speventElement.AddEventReceiversForOneList(this.Web, splist);
			}
			string text = "";
			SPContentTypeCollection contentTypes = splist.ContentTypes;
			foreach (object obj in contentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				SPEventReceiverDefinitionCollection eventReceivers = spcontentType.GetEventReceivers();
				if (0 < eventReceivers.Count)
				{
					text += eventReceivers.GetSqlToAddEventReceiversToList(splist, spcontentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				SqlSession sqlSession = this.Web.Site.SqlSession;
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery(text);
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x04008B74 RID: 35700
		private static Guid EventsListFeatureGuid = Guid.Parse("00BFEA71-EC85-4903-972D-EBE475780106");

		// Token: 0x04008B75 RID: 35701
		private static Guid SitePagePublishingFeatureGuid = Guid.Parse("F39DAD74-EA79-46EF-9EF7-FE2370754F6F");

		// Token: 0x04008B76 RID: 35702
		private SPWeb m_web;

		// Token: 0x04008B77 RID: 35703
		private int m_dwCount;

		// Token: 0x04008B78 RID: 35704
		private object[,] m_arrListsData;

		// Token: 0x04008B79 RID: 35705
		private bool m_bListsDataInited;

		// Token: 0x04008B7A RID: 35706
		internal bool m_bFetchedAllLists;

		// Token: 0x04008B7B RID: 35707
		internal uint m_dwGetListFlags;

		// Token: 0x04008B7C RID: 35708
		internal bool m_bSecurityTrim = true;

		// Token: 0x04008B7D RID: 35709
		private SPBaseType m_BaseType;

		// Token: 0x04008B7E RID: 35710
		private SPBaseType m_BaseTypeAlt = SPBaseType.UnspecifiedBaseType;

		// Token: 0x04008B7F RID: 35711
		private bool m_bBaseTypeInited;

		// Token: 0x04008B80 RID: 35712
		private SPListTemplateType m_ListTemplateType = SPListTemplateType.GenericList;

		// Token: 0x04008B81 RID: 35713
		private bool m_bListTemplateTypeInited;

		// Token: 0x04008B82 RID: 35714
		internal SPListPropertyFlags m_filterFlags = SPListPropertyFlags.InvalidFlags;

		// Token: 0x04008B83 RID: 35715
		internal bool m_bPrefetchMetadata;

		// Token: 0x04008B84 RID: 35716
		internal bool m_bPrefetchRelatedFields;

		// Token: 0x04008B85 RID: 35717
		internal bool m_bGetSecurityData;

		// Token: 0x04008B86 RID: 35718
		private int m_citemsRecycled;

		// Token: 0x02001525 RID: 5413
		internal enum ListsFields
		{
			// Token: 0x04008B8B RID: 35723
			Min = -1,
			// Token: 0x04008B8C RID: 35724
			DocTemplateUrl,
			// Token: 0x04008B8D RID: 35725
			DefaultViewUrl,
			// Token: 0x04008B8E RID: 35726
			MobileDefaultViewUrl,
			// Token: 0x04008B8F RID: 35727
			ID,
			// Token: 0x04008B90 RID: 35728
			Title,
			// Token: 0x04008B91 RID: 35729
			Description,
			// Token: 0x04008B92 RID: 35730
			ImageUrl,
			// Token: 0x04008B93 RID: 35731
			Name,
			// Token: 0x04008B94 RID: 35732
			BaseType,
			// Token: 0x04008B95 RID: 35733
			FeatureId,
			// Token: 0x04008B96 RID: 35734
			ServerTemplate,
			// Token: 0x04008B97 RID: 35735
			Created,
			// Token: 0x04008B98 RID: 35736
			Modified,
			// Token: 0x04008B99 RID: 35737
			LastDeleted,
			// Token: 0x04008B9A RID: 35738
			Version,
			// Token: 0x04008B9B RID: 35739
			Direction,
			// Token: 0x04008B9C RID: 35740
			ThumbnailSize,
			// Token: 0x04008B9D RID: 35741
			WebImageWidth,
			// Token: 0x04008B9E RID: 35742
			WebImageHeight,
			// Token: 0x04008B9F RID: 35743
			Flags,
			// Token: 0x04008BA0 RID: 35744
			ItemCount,
			// Token: 0x04008BA1 RID: 35745
			AnonymousPermMask,
			// Token: 0x04008BA2 RID: 35746
			RootFolder,
			// Token: 0x04008BA3 RID: 35747
			ReadSecurity,
			// Token: 0x04008BA4 RID: 35748
			WriteSecurity,
			// Token: 0x04008BA5 RID: 35749
			Author,
			// Token: 0x04008BA6 RID: 35750
			EventSinkAssembly,
			// Token: 0x04008BA7 RID: 35751
			EventSinkClass,
			// Token: 0x04008BA8 RID: 35752
			EventSinkData,
			// Token: 0x04008BA9 RID: 35753
			EmailAlias,
			// Token: 0x04008BAA RID: 35754
			WebFullUrl,
			// Token: 0x04008BAB RID: 35755
			WebId,
			// Token: 0x04008BAC RID: 35756
			SendToLocation,
			// Token: 0x04008BAD RID: 35757
			ScopeId,
			// Token: 0x04008BAE RID: 35758
			MajorVersionLimit,
			// Token: 0x04008BAF RID: 35759
			MajorWithMinorVersionsLimit,
			// Token: 0x04008BB0 RID: 35760
			WorkFlowId,
			// Token: 0x04008BB1 RID: 35761
			HasUniqueScopes,
			// Token: 0x04008BB2 RID: 35762
			NoThrottleListOperations,
			// Token: 0x04008BB3 RID: 35763
			HasRelatedLists,
			// Token: 0x04008BB4 RID: 35764
			Followable,
			// Token: 0x04008BB5 RID: 35765
			ValidationFormula,
			// Token: 0x04008BB6 RID: 35766
			ValidationMessage,
			// Token: 0x04008BB7 RID: 35767
			TitleResourceId,
			// Token: 0x04008BB8 RID: 35768
			DescriptionResourceId,
			// Token: 0x04008BB9 RID: 35769
			Acl,
			// Token: 0x04008BBA RID: 35770
			Flags2,
			// Token: 0x04008BBB RID: 35771
			RootFolderId,
			// Token: 0x04008BBC RID: 35772
			ComplianceTag,
			// Token: 0x04008BBD RID: 35773
			ComplianceFlags,
			// Token: 0x04008BBE RID: 35774
			UserModified,
			// Token: 0x04008BBF RID: 35775
			ListSchemaVersion,
			// Token: 0x04008BC0 RID: 35776
			AclVersion,
			// Token: 0x04008BC1 RID: 35777
			Max
		}

		// Token: 0x02001526 RID: 5414
		internal enum CreateFlags : uint
		{
			// Token: 0x04008BC3 RID: 35779
			None,
			// Token: 0x04008BC4 RID: 35780
			FromSTP
		}
	}
}
