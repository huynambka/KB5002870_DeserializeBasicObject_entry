using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002516 RID: 9494
	[SubsetCallableType]
	[ClientCallableType(Name = "WorkflowAssociationCollection", ServerTypeId = "{4e1196ea-ce71-4aa9-b3c0-3f8da05deec9}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPWorkflowAssociation))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPWorkflowAssociationCollection : SPBaseCollection
	{
		// Token: 0x060174D2 RID: 95442 RVA: 0x008E59CE File Offset: 0x008E3BCE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPWorkflowAssociationCollection()
		{
		}

		// Token: 0x17006F6E RID: 28526
		// (get) Token: 0x060174D3 RID: 95443 RVA: 0x008E59D6 File Offset: 0x008E3BD6
		public virtual SPList ParentList
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060174D4 RID: 95444 RVA: 0x008E59DC File Offset: 0x008E3BDC
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		internal SPWorkflowAssociation Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWorkflowAssociationCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPWorkflowAssociation spworkflowAssociation = null;
			switch (this.CollectionType)
			{
			case SPWorkflowAssociationCollectionType.List:
				spworkflowAssociation = SPWorkflowAssociation.CreateListAssociation(parameters.Template, parameters.Name, parameters.TaskList, parameters.HistoryList);
				break;
			case SPWorkflowAssociationCollectionType.ContentType:
				if (this.ParentList == null)
				{
					string text = parameters.ContentTypeAssociationTaskListName;
					if (text == null && parameters.TaskList != null)
					{
						text = parameters.TaskList.Title;
					}
					string text2 = parameters.ContentTypeAssociationHistoryListName;
					if (text2 == null && parameters.HistoryList != null)
					{
						text2 = parameters.HistoryList.Title;
					}
					spworkflowAssociation = SPWorkflowAssociation.CreateWebContentTypeAssociation(parameters.Template, parameters.Name, text, text2);
				}
				else
				{
					spworkflowAssociation = SPWorkflowAssociation.CreateListContentTypeAssociation(parameters.Template, parameters.Name, parameters.TaskList, parameters.HistoryList);
				}
				break;
			case SPWorkflowAssociationCollectionType.Web:
				spworkflowAssociation = SPWorkflowAssociation.CreateWebAssociation(parameters.Template, parameters.Name, parameters.TaskList, parameters.HistoryList);
				break;
			}
			return this.Add(spworkflowAssociation);
		}

		// Token: 0x060174D5 RID: 95445
		public abstract SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation);

		// Token: 0x060174D6 RID: 95446
		public abstract void Update(SPWorkflowAssociation workflowAssociation);

		// Token: 0x060174D7 RID: 95447
		public abstract void Remove(Guid associationId);

		// Token: 0x060174D8 RID: 95448 RVA: 0x008E5ADD File Offset: 0x008E3CDD
		public void Remove(SPWorkflowAssociation association)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			this.Remove(association.Id);
		}

		// Token: 0x060174D9 RID: 95449
		internal abstract void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation);

		// Token: 0x060174DA RID: 95450
		internal abstract void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint columnCount, out uint rowCount, out object variantAssociation);

		// Token: 0x17006F6F RID: 28527
		// (get) Token: 0x060174DB RID: 95451
		internal abstract SPWorkflowAssociationCollectionType CollectionType { get; }

		// Token: 0x17006F70 RID: 28528
		public SPWorkflowAssociation this[[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int index]
		{
			get
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
				{
					return new SPWorkflowAssociation(this, this.m_arrData, (uint)index);
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17006F71 RID: 28529
		public virtual SPWorkflowAssociation this[Guid associationId]
		{
			[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read)]
			get
			{
				if (associationId == Guid.Empty)
				{
					return null;
				}
				if (this.IsDirty)
				{
					this.Undirty();
				}
				if (this.m_templateDict == null)
				{
					this.m_templateDict = new HybridDictionary();
					foreach (object obj in this)
					{
						SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
						this.m_templateDict.Add(spworkflowAssociation.Id, spworkflowAssociation);
					}
				}
				return (SPWorkflowAssociation)this.m_templateDict[associationId];
			}
		}

		// Token: 0x060174DE RID: 95454 RVA: 0x008E5BE0 File Offset: 0x008E3DE0
		public SPWorkflowAssociation GetAssociationByName(string name, CultureInfo cultureInfo)
		{
			name = name.Trim();
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				if (string.Compare(spworkflowAssociation.Name, name, true, cultureInfo) == 0)
				{
					return spworkflowAssociation;
				}
			}
			return null;
		}

		// Token: 0x060174DF RID: 95455 RVA: 0x008E5C4C File Offset: 0x008E3E4C
		[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
		internal SPWorkflowAssociation GetByName(string name)
		{
			name = name.Trim();
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				if (spworkflowAssociation.Name == name)
				{
					return spworkflowAssociation;
				}
			}
			return null;
		}

		// Token: 0x060174E0 RID: 95456 RVA: 0x008E5CB8 File Offset: 0x008E3EB8
		public SPWorkflowAssociation GetAssociationByBaseID(Guid baseTemplateId)
		{
			return this.GetAssociationByBaseID(baseTemplateId, false);
		}

		// Token: 0x060174E1 RID: 95457 RVA: 0x008E5CC4 File Offset: 0x008E3EC4
		internal SPWorkflowAssociation GetAssociationByBaseID(Guid baseTemplateId, bool ignoreStartSettings)
		{
			if (this.m_templatesByBaseID == null)
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				this.m_templatesByBaseID = new HybridDictionary();
				foreach (object obj in this)
				{
					SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
					bool flag = spworkflowAssociation.AllowManual || spworkflowAssociation.AutoStartCreate || spworkflowAssociation.AutoStartChange;
					bool flag2 = ignoreStartSettings || flag;
					if (spworkflowAssociation.Enabled && flag2)
					{
						if (this.m_templatesByBaseID.Contains(spworkflowAssociation.BaseId))
						{
							this.m_templatesByBaseID.Remove(spworkflowAssociation.BaseId);
						}
						this.m_templatesByBaseID.Add(spworkflowAssociation.BaseId, spworkflowAssociation);
					}
				}
			}
			return (SPWorkflowAssociation)this.m_templatesByBaseID[baseTemplateId];
		}

		// Token: 0x060174E2 RID: 95458 RVA: 0x008E5DC4 File Offset: 0x008E3FC4
		internal static SPWorkflowAssociation RebaseAssociation(SPWeb web, SPWorkflowAssociation association)
		{
			if (web == association.ParentWeb)
			{
				return association;
			}
			SPWorkflowAssociationCollection spworkflowAssociationCollection;
			if (association.ParentCollection is SPListWorkflowAssociationCollection)
			{
				spworkflowAssociationCollection = new SPListWorkflowAssociationCollection(web.Lists[association.ListId], association.ParentCollection);
			}
			else if (association.ParentCollection is SPContentTypeWorkflowAssociationCollection)
			{
				SPContentType spcontentType = ((SPContentTypeWorkflowAssociationCollection)association.ParentCollection).ParentContentType;
				if (association.ParentList != null)
				{
					spcontentType = web.Lists[association.ParentList.ID].ContentTypes[spcontentType.Id];
				}
				else
				{
					spcontentType = web.ContentTypes[spcontentType.Id];
				}
				spworkflowAssociationCollection = new SPContentTypeWorkflowAssociationCollection(spcontentType, association.ParentCollection);
			}
			else if (association.ParentCollection is SPWebWorkflowAssociationCollection)
			{
				spworkflowAssociationCollection = new SPWebWorkflowAssociationCollection(web, association.ParentCollection);
			}
			else
			{
				if (!(association.ParentCollection is SPReadOnlyWorkflowAssociationCollection))
				{
					return null;
				}
				spworkflowAssociationCollection = new SPReadOnlyWorkflowAssociationCollection(web, association.ParentCollection);
			}
			return spworkflowAssociationCollection[association.Id];
		}

		// Token: 0x060174E3 RID: 95459 RVA: 0x008E5EC4 File Offset: 0x008E40C4
		internal static SPWorkflowAssociation RefreshAssociationForListItem(SPListItem item, SPWorkflowAssociation association)
		{
			if (association == null)
			{
				throw new ArgumentNullException();
			}
			TriState triState = ((association.ParentCollection is SPListWorkflowAssociationCollection) ? TriState.True : ((association.ParentCollection is SPContentTypeWorkflowAssociationCollection) ? TriState.False : TriState.NA));
			return SPWorkflowAssociationCollection.GetAssociationForListItemById(item, association.Id, triState);
		}

		// Token: 0x060174E4 RID: 95460 RVA: 0x008E5F09 File Offset: 0x008E4109
		public static SPWorkflowAssociation GetAssociationForListItemById(SPListItem item, Guid associationId)
		{
			return SPWorkflowAssociationCollection.GetAssociationForListItemById(item, associationId, TriState.NA);
		}

		// Token: 0x060174E5 RID: 95461 RVA: 0x008E5F14 File Offset: 0x008E4114
		internal static SPWorkflowAssociation GetAssociationForListItemById(SPListItem item, Guid associationId, TriState tListAssociation)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (tListAssociation == TriState.NA)
			{
				item.EnsureWorkflowInformation(true, false);
			}
			SPWorkflowAssociation spworkflowAssociation = null;
			if (tListAssociation == TriState.True || tListAssociation == TriState.NA)
			{
				spworkflowAssociation = item.ParentList.WorkflowAssociations[associationId];
			}
			if (spworkflowAssociation == null && (tListAssociation == TriState.False || tListAssociation == TriState.NA))
			{
				spworkflowAssociation = item.ContentType.WorkflowAssociations[associationId];
			}
			return spworkflowAssociation;
		}

		// Token: 0x17006F72 RID: 28530
		// (get) Token: 0x060174E6 RID: 95462 RVA: 0x008E5F6F File Offset: 0x008E416F
		public SPSite ParentSite
		{
			get
			{
				return this.m_parentSite;
			}
		}

		// Token: 0x17006F73 RID: 28531
		// (get) Token: 0x060174E7 RID: 95463 RVA: 0x008E5F77 File Offset: 0x008E4177
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_parentWeb;
			}
		}

		// Token: 0x17006F74 RID: 28532
		// (get) Token: 0x060174E8 RID: 95464 RVA: 0x008E5F7F File Offset: 0x008E417F
		internal uint dwCount
		{
			get
			{
				return this.m_dwCount;
			}
		}

		// Token: 0x17006F75 RID: 28533
		// (get) Token: 0x060174E9 RID: 95465 RVA: 0x008E5F87 File Offset: 0x008E4187
		internal object[,] arrData
		{
			get
			{
				return this.m_arrData;
			}
		}

		// Token: 0x060174EA RID: 95466 RVA: 0x008E5F90 File Offset: 0x008E4190
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void AddCore(SPWorkflowAssociation wa, Guid id, SPList list, bool forceUtilityListCreation)
		{
			SPWeb parentWeb = this.ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(parentWeb.Site))
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (wa.AllowManual && (wa.PermissionsManual & SPBasePermissions.EditListItems) == SPBasePermissions.EmptyMask && (wa.BaseTemplate.PermissionsManual & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationManualNoEditItemsError", new object[0]));
			}
			if (wa.IsDeclarative && !parentWeb.Site.UserDefinedWorkflowsEnabled)
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (wa.IsDeclarative)
			{
				if (list != null)
				{
					SPWorkflowNoCodeSupport.CreateListColumnsFromTemplate(parentWeb, list, wa.BaseTemplate);
				}
				SPList splist = SPWorkflowAssociation.EnsureTaskList(parentWeb, wa.Name, wa.TaskListTitle, wa.TaskListId, forceUtilityListCreation);
				string text = (string)wa.BaseTemplate.GetProperty("ContentTypes");
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml("<ContentTypes>" + text + "</ContentTypes>");
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/ContentTypes/ContentType");
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string attribute = xmlElement.GetAttribute("ContentTypeID");
						if (!string.IsNullOrEmpty(attribute))
						{
							WebPartPagesWebService.UpdateContentTypeXmlDocuments(splist, parentWeb, xmlElement);
						}
					}
				}
				if (list != null)
				{
					Guid taskListId = wa.TaskListId;
					if (wa.TaskListId.Equals(list.ID))
					{
						list.DirtyProps();
					}
				}
			}
			if (list != null)
			{
				list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			}
			else
			{
				parentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			}
			if (wa.Author == 0 && parentWeb.CurrentUser != null)
			{
				wa.InitAuthor(parentWeb.CurrentUser.ID);
			}
			if (list != null)
			{
				this.SetUtilityLists(wa, forceUtilityListCreation);
				SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
				if (wa.AutoStartCreate || wa.AutoStartChange)
				{
					SPWorkflowManager.AddAutoStartToList(list, wa.AutoStartCreate, wa.AutoStartChange);
				}
			}
			Guid listId = wa.ListId;
			Guid taskListId2 = wa.TaskListId;
			Guid historyListId = wa.HistoryListId;
			SPRequest request = parentWeb.Request;
			request.AddWorkflowAssociation(parentWeb.Url, id, wa.BaseId, wa.ParentAssociationId, wa.InternalName, wa.Description, wa.InternalNameStatusField, ref listId, wa.ContentTypeId.ToByteArray(), ref taskListId2, ref historyListId, wa.TaskListTitle, wa.HistoryListTitle, wa.Author, (int)wa.Configuration, wa.AutoCleanupDays, (ulong)wa.PermissionsManual, wa.AssociationData);
			this.MakeDirty();
			if (list != null && !list.WorkflowsAssociated)
			{
				list.SetWorkflowsAssociated(true);
				list.Update();
				list.Lists.SetListsStateAsDirty();
			}
		}

		// Token: 0x060174EB RID: 95467 RVA: 0x008E6280 File Offset: 0x008E4480
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void UpdateCore(Guid id, SPWorkflowAssociation associationTemplate, SPList list)
		{
			SPWeb parentWeb = this.ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			if (associationTemplate.AllowManual && (associationTemplate.PermissionsManual & SPBasePermissions.EditListItems) == SPBasePermissions.EmptyMask && (associationTemplate.BaseTemplate.PermissionsManual & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationManualNoEditItemsError", new object[0]));
			}
			if (list != null && (associationTemplate.AutoStartCreate || associationTemplate.AutoStartChange))
			{
				SPWorkflowManager.AddAutoStartToList(list, associationTemplate.AutoStartCreate, associationTemplate.AutoStartChange);
			}
			if (list != null)
			{
				list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			}
			else
			{
				parentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			}
			try
			{
				Guid guid = (associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.TaskListId) ? associationTemplate.TaskListId : Guid.Empty);
				Guid guid2 = (associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.HistoryListId) ? associationTemplate.HistoryListId : Guid.Empty);
				SPRequest request = parentWeb.Request;
				request.UpdateWorkflowAssociation(parentWeb.Url, id, associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.Name) ? associationTemplate.InternalName : null, associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.Description) ? associationTemplate.Description : null, associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.StatusFieldName) ? associationTemplate.InternalNameStatusField : null, ref guid, ref guid2, associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.TaskListTitle) ? associationTemplate.TaskListTitle : null, associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.HistoryListTitle) ? associationTemplate.HistoryListTitle : null, (int)associationTemplate.Configuration, associationTemplate.AutoCleanupDays, (ulong)associationTemplate.PermissionsManual, associationTemplate.IsUpdated(SPWorkflowAssociationCollection.Schema.AssociationParams) ? associationTemplate.AssociationData : null, associationTemplate.Version);
				if (list != null)
				{
					parentWeb.Lists.SetListsStateAsDirty();
				}
				this.MakeDirty();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926049914U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x060174EC RID: 95468 RVA: 0x008E6444 File Offset: 0x008E4644
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMemberOutParam)]
		protected void GetAssociationCore(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
		{
			columnCount = 0U;
			rowCount = 0U;
			variantAssociation = null;
			try
			{
				SPWeb parentWeb = this.ParentWeb;
				if (parentWeb == null)
				{
					throw new ArgumentNullException();
				}
				SPRequest request = parentWeb.Request;
				request.GetWorkflowAssociationAsSafeArray(parentWeb.Url, associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926050096U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x060174ED RID: 95469 RVA: 0x008E64C0 File Offset: 0x008E46C0
		protected internal void SetUtilityLists(SPWorkflowAssociation wa, bool forceUtilityListCreation)
		{
			SPList splist = null;
			if (!wa.BaseTemplate.NoTaskList)
			{
				splist = SPWorkflowAssociation.EnsureTaskList(this.ParentWeb, wa.Name, wa.TaskListTitle, wa.TaskListId, forceUtilityListCreation);
			}
			if (splist != null)
			{
				if (wa.TaskListId == Guid.Empty || wa.TaskListId != splist.ID)
				{
					wa.SetHistoryListId(Guid.Empty);
				}
				wa.SetTaskList(splist);
			}
			else
			{
				wa.SetTaskListId(Guid.Empty);
			}
			SPList splist2 = null;
			if (!wa.BaseTemplate.NoHistoryList)
			{
				splist2 = SPWorkflowAssociation.EnsureHistoryList(this.ParentWeb, wa.Name, wa.HistoryListTitle, wa.HistoryListId, forceUtilityListCreation);
			}
			if (splist2 != null)
			{
				wa.SetHistoryList(splist2);
				return;
			}
			wa.SetHistoryListId(Guid.Empty);
		}

		// Token: 0x17006F76 RID: 28534
		// (get) Token: 0x060174EE RID: 95470 RVA: 0x008E6586 File Offset: 0x008E4786
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x17006F77 RID: 28535
		// (get) Token: 0x060174EF RID: 95471 RVA: 0x008E659C File Offset: 0x008E479C
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bDataInitialized;
			}
		}

		// Token: 0x060174F0 RID: 95472 RVA: 0x008E65A7 File Offset: 0x008E47A7
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x060174F1 RID: 95473 RVA: 0x008E65B0 File Offset: 0x008E47B0
		internal override void Undirty()
		{
			this.FetchData();
		}

		// Token: 0x060174F2 RID: 95474 RVA: 0x008E65B8 File Offset: 0x008E47B8
		internal void MakeDirty()
		{
			this.m_bDataInitialized = false;
			this.m_templateDict = null;
			this.m_templatesByBaseID = null;
			this.m_dwCount = 0U;
			this.m_arrData = null;
		}

		// Token: 0x060174F3 RID: 95475 RVA: 0x008E65E0 File Offset: 0x008E47E0
		internal void FetchData()
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			if (this.ParentList == null || this.ParentList.WorkflowsAssociated)
			{
				this.GetWorkflowAssociations(this, out num, out num2, out obj);
			}
			this.InitFromArrData(num, num2, obj);
		}

		// Token: 0x060174F4 RID: 95476 RVA: 0x008E661E File Offset: 0x008E481E
		internal void InitFromArrData(uint iColCount, uint idwCount, object variant)
		{
			this.MakeDirty();
			this.m_bDataInitialized = true;
			if (variant != null && idwCount > 0U)
			{
				this.m_arrData = (object[,])variant;
				this.m_dwCount = idwCount;
			}
		}

		// Token: 0x060174F5 RID: 95477 RVA: 0x008E6648 File Offset: 0x008E4848
		internal bool ExportXml(StringBuilder strXml, Guid listId)
		{
			bool flag = false;
			XmlTextWriter xmlTextWriter = null;
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				if (!flag)
				{
					flag = true;
					xmlTextWriter = new XmlTextWriter(new StringWriter(strXml, CultureInfo.InvariantCulture));
				}
				spworkflowAssociation.ExportXml(xmlTextWriter, listId);
			}
			return flag;
		}

		// Token: 0x17006F78 RID: 28536
		// (get) Token: 0x060174F6 RID: 95478 RVA: 0x008E66BC File Offset: 0x008E48BC
		[XmlIgnore]
		public string SoapXml
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				StringBuilder stringBuilder = new StringBuilder("<WorkflowTemplates>");
				foreach (object obj in this)
				{
					SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
					stringBuilder.Append(spworkflowAssociation.SoapXml);
				}
				stringBuilder.Append("</WorkflowTemplates>");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006F79 RID: 28537
		// (get) Token: 0x060174F7 RID: 95479 RVA: 0x008E6744 File Offset: 0x008E4944
		// (set) Token: 0x060174F8 RID: 95480 RVA: 0x008E6784 File Offset: 0x008E4984
		internal static bool AllowAutodelete
		{
			get
			{
				bool allowAutodelete;
				lock (SPWorkflowAssociationCollection._propertiesLock)
				{
					allowAutodelete = SPWorkflowAssociationCollection._allowAutodelete;
				}
				return allowAutodelete;
			}
			set
			{
				lock (SPWorkflowAssociationCollection._propertiesLock)
				{
					SPWorkflowAssociationCollection._allowAutodelete = value;
				}
			}
		}

		// Token: 0x060174F9 RID: 95481 RVA: 0x008E6928 File Offset: 0x008E4B28
		public bool UpdateAssociationsToLatestVersion()
		{
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(this.ParentWeb.Site))
			{
				return false;
			}
			if (!this.ParentWeb.Site.UserDefinedWorkflowsEnabled)
			{
				return false;
			}
			List<SPWorkflowTemplate> alTemplates = new List<SPWorkflowTemplate>();
			List<SPWorkflowAssociation> alAssociations = new List<SPWorkflowAssociation>();
			List<SPWorkflowAssociation> alDelete = new List<SPWorkflowAssociation>();
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				if (spworkflowAssociation.IsDeclarative)
				{
					SPWorkflowTemplate spworkflowTemplate = this.ParentWeb.WorkflowTemplates[spworkflowAssociation.BaseId];
					string text;
					string text2;
					spworkflowAssociation.SplitName(out text, out text2);
					if (spworkflowAssociation.BaseTemplate == null && spworkflowTemplate == null && SPWorkflowAssociationCollection.AllowAutodelete)
					{
						ULS.SendTraceTag(6561867U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Removing out of date global workflow association: {0} with configname of {1}", new object[] { spworkflowAssociation.Id, text2 });
						alDelete.Add(spworkflowAssociation);
					}
					else if (spworkflowAssociation.Enabled && spworkflowAssociation.BaseTemplate != null && spworkflowTemplate != null)
					{
						string text3 = (string)spworkflowAssociation.BaseTemplate["Visibility"];
						bool flag = !string.IsNullOrEmpty(text3) && SPUtility.StsCompareStrings("RootPublic", text3);
						if (((!string.IsNullOrEmpty(text3) && SPUtility.StsCompareStrings("Public", text3)) || flag) && !((string)spworkflowTemplate["DeclarativeConfiguration"] == text2))
						{
							alTemplates.Add(spworkflowTemplate);
							alAssociations.Add(spworkflowAssociation);
						}
					}
				}
			}
			if (alAssociations.Count > 0 || alDelete.Count > 0)
			{
				HttpContext httpContext = HttpContext.Current;
				SPSite elevSite = null;
				SPWeb elevWeb = null;
				try
				{
					HttpContext.Current = null;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						elevSite = new SPSite(this.ParentWeb.Site.ID, this.ParentWeb.Site.Zone);
						elevSite.AllowUnsafeUpdates = true;
						elevWeb = elevSite.OpenWeb(this.ParentWeb.ID);
						elevWeb.AllowUnsafeUpdates = true;
						for (int i = 0; i < alAssociations.Count; i++)
						{
							SPWorkflowAssociation spworkflowAssociation2 = alAssociations[i];
							SPWorkflowAssociation spworkflowAssociation3 = SPWorkflowAssociationCollection.RebaseAssociation(elevWeb, spworkflowAssociation2);
							SPWorkflowTemplate spworkflowTemplate2 = alTemplates[i];
							try
							{
								SPWorkflowNoCodeSupport.ReassociateDeclarativeWorkflow(elevWeb, spworkflowTemplate2, spworkflowAssociation3);
							}
							catch (ArgumentException)
							{
							}
						}
						for (int j = 0; j < alDelete.Count; j++)
						{
							SPWorkflowAssociation spworkflowAssociation4 = alDelete[j];
							SPWorkflowAssociation spworkflowAssociation5 = SPWorkflowAssociationCollection.RebaseAssociation(elevWeb, spworkflowAssociation4);
							spworkflowAssociation5.Delete();
						}
						this.MakeDirty();
					});
				}
				catch
				{
					throw;
				}
				finally
				{
					if (elevWeb != null)
					{
						elevWeb.Close();
					}
					if (elevSite != null)
					{
						elevSite.Close();
					}
					HttpContext.Current = httpContext;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0400F10A RID: 61706
		internal static int WSPConfigurationIgnoreMask = 24576;

		// Token: 0x0400F10B RID: 61707
		private bool m_bDataInitialized;

		// Token: 0x0400F10C RID: 61708
		private uint m_dwCount;

		// Token: 0x0400F10D RID: 61709
		private object[,] m_arrData;

		// Token: 0x0400F10E RID: 61710
		internal SPSite m_parentSite;

		// Token: 0x0400F10F RID: 61711
		internal SPWeb m_parentWeb;

		// Token: 0x0400F110 RID: 61712
		internal HybridDictionary m_templateDict;

		// Token: 0x0400F111 RID: 61713
		private HybridDictionary m_templatesByBaseID;

		// Token: 0x0400F112 RID: 61714
		private static object _propertiesLock = new object();

		// Token: 0x0400F113 RID: 61715
		private static bool _allowAutodelete = true;

		// Token: 0x02002517 RID: 9495
		internal enum Schema
		{
			// Token: 0x0400F115 RID: 61717
			Id,
			// Token: 0x0400F116 RID: 61718
			BaseId,
			// Token: 0x0400F117 RID: 61719
			ParentId,
			// Token: 0x0400F118 RID: 61720
			Name,
			// Token: 0x0400F119 RID: 61721
			Description,
			// Token: 0x0400F11A RID: 61722
			StatusFieldName,
			// Token: 0x0400F11B RID: 61723
			SiteId,
			// Token: 0x0400F11C RID: 61724
			WebId,
			// Token: 0x0400F11D RID: 61725
			ListId,
			// Token: 0x0400F11E RID: 61726
			ContentTypeId,
			// Token: 0x0400F11F RID: 61727
			InstanceCount,
			// Token: 0x0400F120 RID: 61728
			TaskListId,
			// Token: 0x0400F121 RID: 61729
			HistoryListId,
			// Token: 0x0400F122 RID: 61730
			TaskListTitle,
			// Token: 0x0400F123 RID: 61731
			HistoryListTitle,
			// Token: 0x0400F124 RID: 61732
			Author,
			// Token: 0x0400F125 RID: 61733
			Created,
			// Token: 0x0400F126 RID: 61734
			Modified,
			// Token: 0x0400F127 RID: 61735
			PermissionsManual,
			// Token: 0x0400F128 RID: 61736
			Version,
			// Token: 0x0400F129 RID: 61737
			AutoCleanupDays,
			// Token: 0x0400F12A RID: 61738
			AssociationParams,
			// Token: 0x0400F12B RID: 61739
			Configuration,
			// Token: 0x0400F12C RID: 61740
			Max
		}

		// Token: 0x02002518 RID: 9496
		[Flags]
		public enum Configuration
		{
			// Token: 0x0400F12E RID: 61742
			None = 0,
			// Token: 0x0400F12F RID: 61743
			AutoStartAdd = 1,
			// Token: 0x0400F130 RID: 61744
			AutoStartChange = 2,
			// Token: 0x0400F131 RID: 61745
			AutoStartColumnChange = 4,
			// Token: 0x0400F132 RID: 61746
			AllowManualStart = 8,
			// Token: 0x0400F133 RID: 61747
			HasStatusColumn = 16,
			// Token: 0x0400F134 RID: 61748
			LockItem = 32,
			// Token: 0x0400F135 RID: 61749
			Declarative = 64,
			// Token: 0x0400F136 RID: 61750
			NoNewWorkflows = 128,
			// Token: 0x0400F137 RID: 61751
			MarkedForDelete = 512,
			// Token: 0x0400F138 RID: 61752
			GloballyDisabled = 1024,
			// Token: 0x0400F139 RID: 61753
			CompressInstanceData = 4096,
			// Token: 0x0400F13A RID: 61754
			SiteOverQuota = 8192,
			// Token: 0x0400F13B RID: 61755
			SiteWriteLocked = 16384,
			// Token: 0x0400F13C RID: 61756
			AllowAsyncManualStart = 32768,
			// Token: 0x0400F13D RID: 61757
			SkipContentTypePushDown = 65536
		}

		// Token: 0x02002519 RID: 9497
		internal enum InternalConfiguration
		{
			// Token: 0x0400F13F RID: 61759
			AllowMultipleWorkflows = 256,
			// Token: 0x0400F140 RID: 61760
			StatusColumnShown = 2048
		}
	}
}
