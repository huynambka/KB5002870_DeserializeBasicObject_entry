using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024F0 RID: 9456
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWorkflow : IComparable<SPWorkflow>
	{
		// Token: 0x06017250 RID: 94800 RVA: 0x008D5F48 File Offset: 0x008D4148
		internal SPWorkflow(Guid instanceId, SPWorkItemCollection pendingWorkItems)
		{
			this.m_instanceIdToRetrieve = instanceId;
			this.m_instanceId = instanceId;
			this.m_createdProp[0] = true;
			if (pendingWorkItems != null)
			{
				this.m_pendingEvents = new SPWorkflowPendingEventCollection(this, pendingWorkItems);
			}
		}

		// Token: 0x06017251 RID: 94801 RVA: 0x008D6016 File Offset: 0x008D4216
		public SPWorkflow(SPListItem item, Guid workflowInstanceId)
			: this(item, workflowInstanceId, false)
		{
		}

		// Token: 0x06017252 RID: 94802 RVA: 0x008D6024 File Offset: 0x008D4224
		internal SPWorkflow(SPListItem item, Guid workflowInstanceId, bool fetchInstanceData)
		{
			if (item == null || workflowInstanceId == Guid.Empty)
			{
				throw new ArgumentNullException();
			}
			this.m_list = item.ParentList;
			this.m_item = item;
			this.m_createdParentList = true;
			this.m_createdParentItem = true;
			this.m_ItemId = this.m_item.ID;
			this.m_ListId = this.m_list.ID;
			this.m_WebId = this.m_list.ParentWeb.ID;
			this.m_SiteId = this.m_list.ParentWeb.Site.ID;
			this.m_createdProp[0] = true;
			this.m_createdProp[2] = true;
			this.m_createdProp[4] = true;
			this.m_createdProp[3] = true;
			this.m_instanceIdToRetrieve = workflowInstanceId;
			this.m_instanceId = workflowInstanceId;
			this.m_createdProp[0] = true;
			this.m_bCanFetchInstanceData = fetchInstanceData;
		}

		// Token: 0x06017253 RID: 94803 RVA: 0x008D6198 File Offset: 0x008D4398
		internal SPWorkflow(SPList list, Guid workflowInstanceId)
		{
			if (list == null || workflowInstanceId == Guid.Empty)
			{
				throw new ArgumentNullException();
			}
			this.m_list = list;
			this.m_createdParentList = true;
			this.m_ListId = this.m_list.ID;
			this.m_WebId = this.m_list.ParentWeb.ID;
			this.m_SiteId = this.m_list.ParentWeb.Site.ID;
			this.m_createdProp[2] = true;
			this.m_createdProp[4] = true;
			this.m_createdProp[3] = true;
			this.m_instanceIdToRetrieve = workflowInstanceId;
			this.m_instanceId = workflowInstanceId;
			this.m_createdProp[0] = true;
		}

		// Token: 0x06017254 RID: 94804 RVA: 0x008D62D7 File Offset: 0x008D44D7
		public SPWorkflow(SPWeb web, Guid workflowInstanceId)
			: this(web, workflowInstanceId, false)
		{
		}

		// Token: 0x06017255 RID: 94805 RVA: 0x008D62E4 File Offset: 0x008D44E4
		internal SPWorkflow(SPWeb web, Guid workflowInstanceId, bool fetchInstanceData)
		{
			if (workflowInstanceId == Guid.Empty || web == null)
			{
				throw new ArgumentNullException();
			}
			this.m_fetchWeb = web;
			this.m_instanceIdToRetrieve = workflowInstanceId;
			this.m_instanceId = workflowInstanceId;
			this.m_createdProp[0] = true;
			this.m_bCanFetchInstanceData = fetchInstanceData;
		}

		// Token: 0x06017256 RID: 94806 RVA: 0x008D63C8 File Offset: 0x008D45C8
		internal SPWorkflow(SPList list, SPListItem item, object[,] arrData, uint index)
		{
			if ((item == null && list == null) || arrData == null)
			{
				throw new ArgumentNullException();
			}
			this.m_list = ((item == null) ? list : item.ParentList);
			this.m_item = item;
			this.m_createdParentList = true;
			this.m_createdParentItem = item != null;
			this.m_bDataInitialized = true;
			this.m_arrData = arrData;
			this.m_index = index;
		}

		// Token: 0x06017257 RID: 94807 RVA: 0x008D64C4 File Offset: 0x008D46C4
		internal SPWorkflow(SPWeb web, object[,] arrData, uint index)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			this.m_fetchWeb = web;
			this.m_createdParentList = true;
			this.m_createdParentItem = true;
			this.m_bDataInitialized = true;
			this.m_arrData = arrData;
			this.m_index = index;
		}

		// Token: 0x17006E9D RID: 28317
		// (get) Token: 0x06017258 RID: 94808 RVA: 0x008D659E File Offset: 0x008D479E
		public SPWeb ParentWeb
		{
			get
			{
				if (this.m_list != null)
				{
					return this.m_list.ParentWeb;
				}
				return this.m_fetchWeb;
			}
		}

		// Token: 0x17006E9E RID: 28318
		// (get) Token: 0x06017259 RID: 94809 RVA: 0x008D65BC File Offset: 0x008D47BC
		public SPList ParentList
		{
			get
			{
				if (!this.m_createdParentList)
				{
					this.m_createdParentList = true;
					if (this.m_fetchWeb != null && this.ListId != Guid.Empty)
					{
						this.m_list = this.m_fetchWeb.Lists[this.ListId];
					}
				}
				return this.m_list;
			}
		}

		// Token: 0x17006E9F RID: 28319
		// (get) Token: 0x0601725A RID: 94810 RVA: 0x008D6614 File Offset: 0x008D4814
		public SPList TaskList
		{
			get
			{
				if (!this.m_createdTaskList)
				{
					this.m_createdTaskList = true;
					if (this.ParentWeb != null)
					{
						if (this.ParentWeb.Lists.IsDirty)
						{
							this.m_taskList = new SPListCollection(this.ParentWeb, SPListTemplateType.Tasks).GetListById(this.TaskListId, false);
						}
						else
						{
							this.m_taskList = this.ParentWeb.Lists.GetListById(this.TaskListId, false);
						}
					}
				}
				return this.m_taskList;
			}
		}

		// Token: 0x17006EA0 RID: 28320
		// (get) Token: 0x0601725B RID: 94811 RVA: 0x008D6690 File Offset: 0x008D4890
		public SPList HistoryList
		{
			get
			{
				if (!this.m_createdHistoryList)
				{
					this.m_createdHistoryList = true;
					if (this.ParentWeb != null)
					{
						if (this.ParentWeb.Lists.IsDirty)
						{
							this.m_historyList = new SPListCollection(this.ParentWeb, SPListTemplateType.WorkflowHistory).GetListById(this.HistoryListId, false);
						}
						else
						{
							this.m_historyList = this.ParentWeb.Lists.GetListById(this.HistoryListId, false);
						}
					}
				}
				return this.m_historyList;
			}
		}

		// Token: 0x17006EA1 RID: 28321
		// (get) Token: 0x0601725C RID: 94812 RVA: 0x008D6710 File Offset: 0x008D4910
		public SPListItem ParentItem
		{
			get
			{
				if (!this.m_createdParentItem)
				{
					this.m_createdParentItem = true;
					SPList parentList = this.ParentList;
					if (parentList != null && this.ItemId != -1)
					{
						try
						{
							this.m_item = parentList.GetItemById(this.ItemId);
						}
						catch (ArgumentException)
						{
							this.m_item = null;
						}
					}
				}
				return this.m_item;
			}
		}

		// Token: 0x17006EA2 RID: 28322
		// (get) Token: 0x0601725D RID: 94813 RVA: 0x008D6774 File Offset: 0x008D4974
		public SPWorkflowAssociation ParentAssociation
		{
			get
			{
				if (!this.m_createdParentAssociation)
				{
					this.m_parentAssociation = this.GetReadOnlyParentAssociation();
					this.m_createdParentAssociation = true;
				}
				return this.m_parentAssociation;
			}
		}

		// Token: 0x17006EA3 RID: 28323
		// (get) Token: 0x0601725E RID: 94814 RVA: 0x008D6797 File Offset: 0x008D4997
		public bool VisibleParentItem
		{
			get
			{
				return SPGlobal.WorkflowManager.WorkflowHasVisibleParentItem(this.ParentWeb, this.InstanceId);
			}
		}

		// Token: 0x0601725F RID: 94815 RVA: 0x008D67B0 File Offset: 0x008D49B0
		private SPWorkflowAssociation GetReadOnlyParentAssociation()
		{
			if (this.m_item != null && !this.ParentItem.DirtyListWorkflowAssociatons && !this.ParentItem.DirtyContentTypeWorkflowAssociatons)
			{
				SPWorkflowAssociation associationForListItemById = SPWorkflowAssociationCollection.GetAssociationForListItemById(this.ParentItem, this.AssociationId);
				if (associationForListItemById != null)
				{
					return associationForListItemById;
				}
			}
			SPReadOnlyWorkflowAssociationCollection spreadOnlyWorkflowAssociationCollection = new SPReadOnlyWorkflowAssociationCollection(this.ParentWeb);
			return spreadOnlyWorkflowAssociationCollection[this.AssociationId];
		}

		// Token: 0x17006EA4 RID: 28324
		// (get) Token: 0x06017260 RID: 94816 RVA: 0x008D680E File Offset: 0x008D4A0E
		public Guid InstanceId
		{
			get
			{
				if (!this.m_createdProp[0])
				{
					if (!this.m_bDataInitialized && this.m_instanceIdToRetrieve != Guid.Empty)
					{
						return this.m_instanceIdToRetrieve;
					}
					this.m_instanceId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.Id);
				}
				return this.m_instanceId;
			}
		}

		// Token: 0x17006EA5 RID: 28325
		// (get) Token: 0x06017261 RID: 94817 RVA: 0x008D684E File Offset: 0x008D4A4E
		public Guid AssociationId
		{
			get
			{
				if (!this.m_createdProp[1])
				{
					this.m_TemplateId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.TemplateId);
				}
				return this.m_TemplateId;
			}
		}

		// Token: 0x17006EA6 RID: 28326
		// (get) Token: 0x06017262 RID: 94818 RVA: 0x008D686D File Offset: 0x008D4A6D
		public Guid ListId
		{
			get
			{
				if (!this.m_createdProp[2])
				{
					this.m_ListId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.ListId);
				}
				return this.m_ListId;
			}
		}

		// Token: 0x17006EA7 RID: 28327
		// (get) Token: 0x06017263 RID: 94819 RVA: 0x008D688C File Offset: 0x008D4A8C
		public Guid TaskListId
		{
			get
			{
				if (!this.m_createdProp[7])
				{
					this.m_TaskListId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.TaskListId);
				}
				return this.m_TaskListId;
			}
		}

		// Token: 0x17006EA8 RID: 28328
		// (get) Token: 0x06017264 RID: 94820 RVA: 0x008D68AB File Offset: 0x008D4AAB
		public Guid HistoryListId
		{
			get
			{
				return this.ParentAssociation.HistoryListId;
			}
		}

		// Token: 0x17006EA9 RID: 28329
		// (get) Token: 0x06017265 RID: 94821 RVA: 0x008D68B8 File Offset: 0x008D4AB8
		public Guid SiteId
		{
			get
			{
				if (!this.m_createdProp[3])
				{
					this.m_SiteId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.SiteId);
				}
				return this.m_SiteId;
			}
		}

		// Token: 0x17006EAA RID: 28330
		// (get) Token: 0x06017266 RID: 94822 RVA: 0x008D68D7 File Offset: 0x008D4AD7
		public Guid WebId
		{
			get
			{
				if (!this.m_createdProp[4])
				{
					this.m_WebId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.WebId);
				}
				return this.m_WebId;
			}
		}

		// Token: 0x17006EAB RID: 28331
		// (get) Token: 0x06017267 RID: 94823 RVA: 0x008D68F6 File Offset: 0x008D4AF6
		public int ItemId
		{
			get
			{
				if (this.m_ItemId == -1)
				{
					this.m_ItemId = (int)this.retrieveSchema(SPWorkflowCollection.Schema.ItemId);
				}
				return this.m_ItemId;
			}
		}

		// Token: 0x17006EAC RID: 28332
		// (get) Token: 0x06017268 RID: 94824 RVA: 0x008D6919 File Offset: 0x008D4B19
		public Guid ItemGuid
		{
			get
			{
				if (!this.m_createdProp[6])
				{
					this.m_ItemGuid = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.ItemGUID);
				}
				return this.m_ItemGuid;
			}
		}

		// Token: 0x17006EAD RID: 28333
		// (get) Token: 0x06017269 RID: 94825 RVA: 0x008D6938 File Offset: 0x008D4B38
		public int Author
		{
			get
			{
				return (int)this.retrieveSchema(SPWorkflowCollection.Schema.Author);
			}
		}

		// Token: 0x17006EAE RID: 28334
		// (get) Token: 0x0601726A RID: 94826 RVA: 0x008D6947 File Offset: 0x008D4B47
		public SPUser AuthorUser
		{
			get
			{
				if (this.m_authorUser == null)
				{
					this.m_authorUser = this.ParentWeb.SiteUsers.GetByIDNoThrow(this.Author);
				}
				return this.m_authorUser;
			}
		}

		// Token: 0x17006EAF RID: 28335
		// (get) Token: 0x0601726B RID: 94827 RVA: 0x008D6973 File Offset: 0x008D4B73
		public SPUser OwnerUser
		{
			get
			{
				if (this.m_ownerUser == null)
				{
					this.m_ownerUser = this.ParentWeb.SiteUsers.GetByIDNoThrow(this.ParentAssociation.BaseTemplate.OwnerID);
				}
				return this.m_ownerUser;
			}
		}

		// Token: 0x17006EB0 RID: 28336
		// (get) Token: 0x0601726C RID: 94828 RVA: 0x008D69A9 File Offset: 0x008D4BA9
		public DateTime Modified
		{
			get
			{
				if (!this.m_createdProp[10])
				{
					this.m_Modified = this.retrieveSchemaDateTime(SPWorkflowCollection.Schema.Modified);
				}
				return this.m_Modified;
			}
		}

		// Token: 0x17006EB1 RID: 28337
		// (get) Token: 0x0601726D RID: 94829 RVA: 0x008D69CA File Offset: 0x008D4BCA
		public DateTime Created
		{
			get
			{
				if (!this.m_createdProp[11])
				{
					this.m_Created = this.retrieveSchemaDateTime(SPWorkflowCollection.Schema.Created);
				}
				return this.m_Created;
			}
		}

		// Token: 0x17006EB2 RID: 28338
		// (get) Token: 0x0601726E RID: 94830 RVA: 0x008D69EC File Offset: 0x008D4BEC
		public string StatusUrl
		{
			get
			{
				string text = this.ParentAssociation.StatusUrl + "?";
				if (this.ParentList != null)
				{
					text = text + "List=" + SPHttpUtility.UrlKeyValueEncode(this.ParentList.ID.ToString()) + "&";
				}
				return text + "WorkflowInstanceID=" + SPHttpUtility.UrlKeyValueEncode(this.InstanceId.ToString());
			}
		}

		// Token: 0x17006EB3 RID: 28339
		// (get) Token: 0x0601726F RID: 94831 RVA: 0x008D6A6C File Offset: 0x008D4C6C
		public string ItemName
		{
			get
			{
				if (this.m_item != null)
				{
					string text = this.m_item.Name;
					if (this.ParentList != null && this.ParentList.BaseType == SPBaseType.DocumentLibrary)
					{
						text = Path.GetFileNameWithoutExtension(text);
					}
					return text;
				}
				return string.Empty;
			}
		}

		// Token: 0x17006EB4 RID: 28340
		// (get) Token: 0x06017270 RID: 94832 RVA: 0x008D6AB1 File Offset: 0x008D4CB1
		internal bool HasInstanceData
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				return this.m_bHasInstanceData;
			}
		}

		// Token: 0x17006EB5 RID: 28341
		// (get) Token: 0x06017271 RID: 94833 RVA: 0x008D6AC7 File Offset: 0x008D4CC7
		internal bool CanFetchInstanceData
		{
			get
			{
				return this.m_bCanFetchInstanceData;
			}
		}

		// Token: 0x06017272 RID: 94834 RVA: 0x008D6ACF File Offset: 0x008D4CCF
		internal byte[] InstanceData()
		{
			if (!this.m_createdProp[31])
			{
				this.m_createdProp[31] = true;
				if (this.HasInstanceData)
				{
					this.m_InstanceData = (byte[])this.retrieveSchema(SPWorkflowCollection.Schema.InstanceData);
				}
			}
			return this.m_InstanceData;
		}

		// Token: 0x06017273 RID: 94835 RVA: 0x008D6B07 File Offset: 0x008D4D07
		internal void SetInstanceData(byte[] instanceData)
		{
			if (this.HasInstanceData)
			{
				this.m_createdProp[31] = true;
				this.m_InstanceData = instanceData;
			}
		}

		// Token: 0x17006EB6 RID: 28342
		// (get) Token: 0x06017274 RID: 94836 RVA: 0x008D6B22 File Offset: 0x008D4D22
		internal int InstanceDataSize
		{
			get
			{
				return (int)this.retrieveSchema(SPWorkflowCollection.Schema.InstanceDataSize);
			}
		}

		// Token: 0x17006EB7 RID: 28343
		// (get) Token: 0x06017275 RID: 94837 RVA: 0x008D6B31 File Offset: 0x008D4D31
		internal Guid ProcessingId
		{
			get
			{
				if (this.HasInstanceData)
				{
					this.m_processingId = this.retrieveSchemaGuid(SPWorkflowCollection.Schema.ProcessingId);
				}
				return this.m_processingId;
			}
		}

		// Token: 0x17006EB8 RID: 28344
		// (get) Token: 0x06017276 RID: 94838 RVA: 0x008D6B4F File Offset: 0x008D4D4F
		internal bool Exists
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				return this.m_bDataInitialized && this.m_arrData != null;
			}
		}

		// Token: 0x06017277 RID: 94839 RVA: 0x008D6B78 File Offset: 0x008D4D78
		internal byte[] ActivityDetailsByteStream()
		{
			byte[] array = (byte[])this.retrieveSchema(SPWorkflowCollection.Schema.ActivityDetails);
			if (array == null)
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(array, 0, array.Length);
			memoryStream.Position = 0L;
			GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
			List<byte> list = new List<byte>();
			int num;
			while ((num = gzipStream.ReadByte()) != -1)
			{
				list.Add((byte)num);
			}
			gzipStream.Close();
			return list.ToArray();
		}

		// Token: 0x06017278 RID: 94840 RVA: 0x008D6BE4 File Offset: 0x008D4DE4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPWorkflowActivityDetails[] GetActivityDetails()
		{
			byte[] array = this.ActivityDetailsByteStream();
			if (array == null)
			{
				return null;
			}
			string @string = Encoding.Unicode.GetString(array);
			if (string.IsNullOrEmpty(@string))
			{
				return null;
			}
			ActivityDetailsSerializationManager activityDetailsSerializationManager = new ActivityDetailsSerializationManager();
			ActivityDetailsSerializationProvider serializationProvider = activityDetailsSerializationManager.SerializationProvider;
			return serializationProvider.DeserializeActivityDetails(@string);
		}

		// Token: 0x17006EB9 RID: 28345
		// (get) Token: 0x06017279 RID: 94841 RVA: 0x008D6C28 File Offset: 0x008D4E28
		internal SPFieldUrlValue FieldUrlValueForParentItem
		{
			get
			{
				if (this.m_fuvItem == null)
				{
					if (this.ParentItem == null)
					{
						return null;
					}
					string text = this.ParentItem.Name;
					if (this.ParentList.BaseType == SPBaseType.DocumentLibrary)
					{
						text = Path.GetFileNameWithoutExtension(text);
					}
					if (string.IsNullOrEmpty(text))
					{
						text = SPResource.GetString("NoTitle", new object[0]);
					}
					this.m_fuvItem = new SPFieldUrlValue();
					string text2 = this.WebRelativeUrlOfItem();
					if (!string.IsNullOrEmpty(text2))
					{
						this.m_fuvItem.Url = (this.ParentWeb.Url + '/' + text2).Trim().Replace(",", "%2C");
						if (text != null)
						{
							this.m_fuvItem.Description = text.Trim();
						}
					}
				}
				return this.m_fuvItem;
			}
		}

		// Token: 0x0601727A RID: 94842 RVA: 0x008D6CF0 File Offset: 0x008D4EF0
		private string WebRelativeUrlOfItem()
		{
			if (this.ParentList.BaseType == SPBaseType.DocumentLibrary)
			{
				return this.ParentItem.Url;
			}
			SPForm spform = this.ParentList.Forms[PAGETYPE.PAGE_DISPLAYFORM];
			if (spform != null)
			{
				return spform.Url + "?ID=" + this.ParentItem.ID;
			}
			return string.Empty;
		}

		// Token: 0x17006EBA RID: 28346
		// (get) Token: 0x0601727B RID: 94843 RVA: 0x008D6D52 File Offset: 0x008D4F52
		public SPWorkflowState InternalState
		{
			get
			{
				if (!this.m_createdProp[33])
				{
					this.m_createdProp[33] = true;
					this.m_internalState = (SPWorkflowState)this.retrieveSchema(SPWorkflowCollection.Schema.InternalState);
				}
				return this.m_internalState & SPWorkflowState.All;
			}
		}

		// Token: 0x0601727C RID: 94844 RVA: 0x008D6D88 File Offset: 0x008D4F88
		internal bool CheckInternalState(SPWorkflowState state)
		{
			return (this.InternalState & state) != SPWorkflowState.None;
		}

		// Token: 0x0601727D RID: 94845 RVA: 0x008D6D98 File Offset: 0x008D4F98
		internal void ModifyInternalState(SPWorkflowState stateFlags, bool bSetTrue)
		{
			if (bSetTrue)
			{
				this.m_internalState |= stateFlags;
				return;
			}
			this.m_internalState &= ~stateFlags;
		}

		// Token: 0x17006EBB RID: 28347
		// (get) Token: 0x0601727E RID: 94846 RVA: 0x008D6DBB File Offset: 0x008D4FBB
		internal bool HasWakeupTime
		{
			get
			{
				return SPWorkflowState.None != (this.m_internalState & (SPWorkflowState)4096);
			}
		}

		// Token: 0x17006EBC RID: 28348
		// (get) Token: 0x0601727F RID: 94847 RVA: 0x008D6DCF File Offset: 0x008D4FCF
		public bool IsLocked
		{
			get
			{
				return this.CheckInternalState(SPWorkflowState.Locked);
			}
		}

		// Token: 0x17006EBD RID: 28349
		// (get) Token: 0x06017280 RID: 94848 RVA: 0x008D6DD8 File Offset: 0x008D4FD8
		public bool IsCompleted
		{
			get
			{
				return this.CheckInternalState(SPWorkflowState.Completed);
			}
		}

		// Token: 0x17006EBE RID: 28350
		// (get) Token: 0x06017281 RID: 94849 RVA: 0x008D6DE1 File Offset: 0x008D4FE1
		public bool HasNewEvents
		{
			get
			{
				return this.CheckInternalState(SPWorkflowState.HasNewEvents);
			}
		}

		// Token: 0x06017282 RID: 94850 RVA: 0x008D6DEE File Offset: 0x008D4FEE
		internal bool ProcessMoreEvents()
		{
			this.ModifyInternalState(SPWorkflowState.HasNewEvents, false);
			return true;
		}

		// Token: 0x06017283 RID: 94851 RVA: 0x008D6DFD File Offset: 0x008D4FFD
		internal void SetInternalState(SPWorkflowState state)
		{
			this.m_internalState = state;
			this.m_createdProp[33] = true;
		}

		// Token: 0x06017284 RID: 94852 RVA: 0x008D6E10 File Offset: 0x008D5010
		internal void InitForNewWorkflow(SPWorkflowAssociation association)
		{
			this.m_parentAssociation = association;
			this.m_createdParentAssociation = this.m_parentAssociation != null;
		}

		// Token: 0x17006EBF RID: 28351
		// (get) Token: 0x06017285 RID: 94853 RVA: 0x008D6E2B File Offset: 0x008D502B
		internal int StatusVersion
		{
			get
			{
				return (int)this.retrieveSchema(SPWorkflowCollection.Schema.StatusVersion);
			}
		}

		// Token: 0x06017286 RID: 94854 RVA: 0x008D6E3C File Offset: 0x008D503C
		internal int[] IStatusData()
		{
			if (!this.m_createIStatus)
			{
				this.m_createIStatus = true;
				this.m_iStatus = new int[SPWorkflow.MaxIStatus];
				this.m_iStatusUpdated = new bool[SPWorkflow.MaxIStatus];
				this.m_iStatusPersisted = new bool[SPWorkflow.MaxIStatus];
				SPWorkflowCollection.Schema[] array = new SPWorkflowCollection.Schema[]
				{
					SPWorkflowCollection.Schema.Status1,
					SPWorkflowCollection.Schema.Status2,
					SPWorkflowCollection.Schema.Status3,
					SPWorkflowCollection.Schema.Status4,
					SPWorkflowCollection.Schema.Status5,
					SPWorkflowCollection.Schema.Status6,
					SPWorkflowCollection.Schema.Status7,
					SPWorkflowCollection.Schema.Status8,
					SPWorkflowCollection.Schema.Status9,
					SPWorkflowCollection.Schema.Status10
				};
				for (int i = 0; i < SPWorkflow.MaxIStatus; i++)
				{
					object obj = this.retrieveSchema(array[i]);
					if (obj != null)
					{
						this.m_iStatus[i] = (int)obj;
						this.m_iStatusPersisted[i] = true;
					}
				}
			}
			return this.m_iStatus;
		}

		// Token: 0x17006EC0 RID: 28352
		// (get) Token: 0x06017287 RID: 94855 RVA: 0x008D6F02 File Offset: 0x008D5102
		internal static int MaxIStatus
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06017288 RID: 94856 RVA: 0x008D6F06 File Offset: 0x008D5106
		internal bool[] IStatusUpdated()
		{
			return this.m_iStatusUpdated;
		}

		// Token: 0x06017289 RID: 94857 RVA: 0x008D6F0E File Offset: 0x008D510E
		internal bool[] IStatusPersisted()
		{
			return this.m_iStatusPersisted;
		}

		// Token: 0x0601728A RID: 94858 RVA: 0x008D6F18 File Offset: 0x008D5118
		internal int GetIStatus(int i)
		{
			int[] array = this.IStatusData();
			if (this.m_iStatusUpdated[i] || this.m_iStatusPersisted[i])
			{
				return array[i];
			}
			return 0;
		}

		// Token: 0x0601728B RID: 94859 RVA: 0x008D6F45 File Offset: 0x008D5145
		internal void SetIStatus(int i, int iStatus)
		{
			if (i == 0 && iStatus < 15)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.IStatusData()[i] = iStatus;
			this.m_iStatusUpdated[i] = true;
			this.m_iStatusPersisted[i] = false;
		}

		// Token: 0x0601728C RID: 94860 RVA: 0x008D6F70 File Offset: 0x008D5170
		internal string GetIStatusAsText(int iStatus)
		{
			if (!SPKillSwitch.IsActivated(SPWorkflow.GetIStatusAsTextKillSwitch, "6/22/2017", "GetIStatusAsTextKillSwitch"))
			{
				try
				{
					if (this.ParentItem != null && !string.IsNullOrEmpty(this.ParentAssociation.InternalNameStatusField) && string.Compare(this.ParentAssociation.InternalNameStatusField, "ows_", StringComparison.Ordinal) != 0)
					{
						SPField fieldByInternalName = this.ParentItem.Fields.GetFieldByInternalName(this.ParentAssociation.InternalNameStatusField);
						if (fieldByInternalName == null)
						{
							ULS.SendTraceTag(23475225U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "ParentItem.Fields.GetFieldByInternalName(ParentAssociation.InternalNameStatusField) returned a null SPField, returning an empty string.");
							return string.Empty;
						}
						SPFieldWorkflowStatus spfieldWorkflowStatus = fieldByInternalName as SPFieldWorkflowStatus;
						if (spfieldWorkflowStatus == null)
						{
							ULS.SendTraceTag(23475226U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPFieldWorkflowStatus object is null, returning an empty string.");
							return string.Empty;
						}
						return spfieldWorkflowStatus.GetFieldValueAsText(iStatus);
					}
					else
					{
						StringCollection statusChoices = this.ParentAssociation.BaseTemplate.GetStatusChoices(this.ParentWeb);
						if (statusChoices == null)
						{
							ULS.SendTraceTag(23475227U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "ParentAssociation.BaseTemplate.GetStatusChoices returned a null StringCollection object, returning an empty string.");
							return string.Empty;
						}
						if (iStatus >= 0 && iStatus < statusChoices.Count)
						{
							ULS.SendTraceTag(23475228U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "iStatus = {0} choices[iStatus] returning {1}", new object[]
							{
								iStatus,
								statusChoices[iStatus]
							});
							return statusChoices[iStatus];
						}
						return string.Empty;
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(23475229U, ULSCat.msoulscat_WSS_Workflow, ex);
					return string.Empty;
				}
			}
			if (this.ParentItem != null && !string.IsNullOrEmpty(this.ParentAssociation.InternalNameStatusField) && string.Compare(this.ParentAssociation.InternalNameStatusField, "ows_", StringComparison.Ordinal) != 0)
			{
				SPFieldWorkflowStatus spfieldWorkflowStatus2 = this.ParentItem.Fields.GetFieldByInternalName(this.ParentAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
				return spfieldWorkflowStatus2.GetFieldValueAsText(iStatus);
			}
			StringCollection statusChoices2 = this.ParentAssociation.BaseTemplate.GetStatusChoices(this.ParentWeb);
			if (iStatus >= 0 && iStatus < statusChoices2.Count)
			{
				return statusChoices2[iStatus];
			}
			return string.Empty;
		}

		// Token: 0x0601728D RID: 94861 RVA: 0x008D71BC File Offset: 0x008D53BC
		internal string GetIStatusAsHtml()
		{
			return this.GetIStatusAsHtml(this.GetIStatus(0));
		}

		// Token: 0x0601728E RID: 94862 RVA: 0x008D71CB File Offset: 0x008D53CB
		internal string GetIStatusAsHtml(int iStatus)
		{
			return SPHttpUtility.HtmlEncode(this.GetIStatusAsText(iStatus));
		}

		// Token: 0x17006EC1 RID: 28353
		// (get) Token: 0x0601728F RID: 94863 RVA: 0x008D71D9 File Offset: 0x008D53D9
		public int StatusValue
		{
			get
			{
				return this.GetIStatus(0);
			}
		}

		// Token: 0x17006EC2 RID: 28354
		// (get) Token: 0x06017290 RID: 94864 RVA: 0x008D71E2 File Offset: 0x008D53E2
		public string StatusText
		{
			get
			{
				return this.GetIStatusAsText(this.GetIStatus(0));
			}
		}

		// Token: 0x06017291 RID: 94865 RVA: 0x008D71F1 File Offset: 0x008D53F1
		internal void ShowWorkflowStatusField()
		{
			if (this.ParentList != null)
			{
				this.ParentList.ShowWorkflowStatusField(this.ParentAssociation, this.ItemId);
			}
		}

		// Token: 0x17006EC3 RID: 28355
		// (get) Token: 0x06017292 RID: 94866 RVA: 0x008D7212 File Offset: 0x008D5412
		internal bool AllowCancellation
		{
			get
			{
				if (this.ParentList != null)
				{
					return this.ParentList.DoesUserHavePermissions(SPBasePermissions.ManageLists);
				}
				return this.ParentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			}
		}

		// Token: 0x06017293 RID: 94867 RVA: 0x008D723F File Offset: 0x008D543F
		private Guid retrieveSchemaGuid(SPWorkflowCollection.Schema schemaIndex)
		{
			return SPUtility.ObjectToGuid(this.retrieveSchema(schemaIndex));
		}

		// Token: 0x06017294 RID: 94868 RVA: 0x008D724D File Offset: 0x008D544D
		private DateTime retrieveSchemaDateTime(SPWorkflowCollection.Schema schemaIndex)
		{
			return SPUtility.CreateDateTimeFromSqlString((string)this.retrieveSchema(schemaIndex));
		}

		// Token: 0x06017295 RID: 94869 RVA: 0x008D7260 File Offset: 0x008D5460
		private object retrieveSchema(SPWorkflowCollection.Schema schemaIndex)
		{
			this.m_createdProp[(int)schemaIndex] = true;
			if (!this.m_bDataInitialized)
			{
				this.FetchData();
			}
			if (this.m_arrData == null)
			{
				throw new ArgumentNullException();
			}
			return this.m_arrData[(int)((UIntPtr)schemaIndex), (int)((UIntPtr)this.m_index)];
		}

		// Token: 0x06017296 RID: 94870 RVA: 0x008D729C File Offset: 0x008D549C
		internal int GetReservedItemId(SPList list, Guid taskId, bool createNew)
		{
			if (taskId == Guid.Empty || list == null)
			{
				throw new ArgumentNullException();
			}
			if (this.m_lastReservedItemId == null)
			{
				this.m_lastReservedItemId = new HybridDictionary(1);
			}
			if (this.m_lastReservedItemId[taskId] == null)
			{
				if (!createNew)
				{
					return -1;
				}
				this.m_lastReservedItemId.Add(taskId, list.ReserveListItemId());
			}
			return (int)this.m_lastReservedItemId[taskId];
		}

		// Token: 0x06017297 RID: 94871 RVA: 0x008D731F File Offset: 0x008D551F
		internal int GetReservedItemId(SPList list, Guid taskId)
		{
			return this.GetReservedItemId(list, taskId, true);
		}

		// Token: 0x17006EC4 RID: 28356
		// (get) Token: 0x06017298 RID: 94872 RVA: 0x008D732A File Offset: 0x008D552A
		public SPWorkflowTaskCollection Tasks
		{
			get
			{
				if (this.m_toDoTasks == null)
				{
					this.m_toDoTasks = SPGlobal.WorkflowManager.GetWorkflowTasks(this.ParentItem, this, this.TaskFilter);
				}
				return this.m_toDoTasks;
			}
		}

		// Token: 0x17006EC5 RID: 28357
		// (get) Token: 0x06017299 RID: 94873 RVA: 0x008D7357 File Offset: 0x008D5557
		// (set) Token: 0x0601729A RID: 94874 RVA: 0x008D735F File Offset: 0x008D555F
		public SPWorkflowFilter TaskFilter
		{
			get
			{
				return this.m_taskfilter;
			}
			set
			{
				this.m_taskfilter = value;
				this.m_toDoTasks = null;
			}
		}

		// Token: 0x17006EC6 RID: 28358
		// (get) Token: 0x0601729B RID: 94875 RVA: 0x008D736F File Offset: 0x008D556F
		internal SPEventReceiverDefinitionCollection EventReceivers
		{
			get
			{
				return this.Subscriptions;
			}
		}

		// Token: 0x17006EC7 RID: 28359
		// (get) Token: 0x0601729C RID: 94876 RVA: 0x008D7377 File Offset: 0x008D5577
		internal SPWorkflowSubscriptions Subscriptions
		{
			get
			{
				if (this.m_eventReceivers == null)
				{
					this.m_eventReceivers = new SPWorkflowSubscriptions(this);
				}
				return this.m_eventReceivers;
			}
		}

		// Token: 0x17006EC8 RID: 28360
		// (get) Token: 0x0601729D RID: 94877 RVA: 0x008D7393 File Offset: 0x008D5593
		public SPWorkflowModificationCollection Modifications
		{
			get
			{
				if (this.m_modifications == null)
				{
					this.m_modifications = new SPWorkflowModificationCollection(this);
				}
				return this.m_modifications;
			}
		}

		// Token: 0x17006EC9 RID: 28361
		// (get) Token: 0x0601729E RID: 94878 RVA: 0x008D73AF File Offset: 0x008D55AF
		internal string ModificationXml
		{
			get
			{
				return (string)this.retrieveSchema(SPWorkflowCollection.Schema.Modifications);
			}
		}

		// Token: 0x17006ECA RID: 28362
		// (get) Token: 0x0601729F RID: 94879 RVA: 0x008D73BE File Offset: 0x008D55BE
		// (set) Token: 0x060172A0 RID: 94880 RVA: 0x008D73DA File Offset: 0x008D55DA
		internal SPWorkflowPendingEventCollection PendingEvents
		{
			get
			{
				if (this.m_pendingEvents == null)
				{
					this.m_pendingEvents = new SPWorkflowPendingEventCollection(this);
				}
				return this.m_pendingEvents;
			}
			set
			{
				this.m_pendingEvents = value;
			}
		}

		// Token: 0x17006ECB RID: 28363
		// (get) Token: 0x060172A1 RID: 94881 RVA: 0x008D73E3 File Offset: 0x008D55E3
		// (set) Token: 0x060172A2 RID: 94882 RVA: 0x008D73EB File Offset: 0x008D55EB
		internal WorkflowTelemetryEntry TelemetryEntry
		{
			get
			{
				return this.telemetryEntry;
			}
			set
			{
				this.telemetryEntry = value;
			}
		}

		// Token: 0x17006ECC RID: 28364
		// (get) Token: 0x060172A3 RID: 94883 RVA: 0x008D73F4 File Offset: 0x008D55F4
		public Guid CorrelationId
		{
			get
			{
				return this.retrieveSchemaGuid(SPWorkflowCollection.Schema.CorrelationId);
			}
		}

		// Token: 0x17006ECD RID: 28365
		// (get) Token: 0x060172A4 RID: 94884 RVA: 0x008D73FE File Offset: 0x008D55FE
		internal Dictionary<string, object> Variables
		{
			get
			{
				if (this.m_variables == null)
				{
					this.m_variables = new Dictionary<string, object>();
				}
				return this.m_variables;
			}
		}

		// Token: 0x060172A5 RID: 94885 RVA: 0x008D7419 File Offset: 0x008D5619
		public void CreateHistoryEvent(int eventId, object groupId, SPMember user, string outcome, string description, string otherData)
		{
			this.CreateHistoryEvent(eventId, groupId, user, TimeSpan.MinValue, outcome, description, otherData);
		}

		// Token: 0x060172A6 RID: 94886 RVA: 0x008D742F File Offset: 0x008D562F
		public void CreateHistoryDurationEvent(int eventId, object groupId, SPMember user, TimeSpan duration, string outcome, string description, string otherData)
		{
			this.CreateHistoryEvent(eventId, groupId, user, duration, outcome, description, otherData);
		}

		// Token: 0x060172A7 RID: 94887 RVA: 0x008D7444 File Offset: 0x008D5644
		internal void CreateHistoryEvent(int eventId, object groupId, SPMember user, TimeSpan duration, string outcome, string description, string otherData)
		{
			SPList historyList = this.HistoryList;
			if (historyList == null || historyList.BaseTemplate != SPListTemplateType.WorkflowHistory)
			{
				ULSEvent.eventULS5636.Send(SPResource.GetString("NoHistoryListLog", new object[] { this.HistoryListId, this.InstanceId }));
				throw new SPException(SPResource.GetString("HistoryListNotFound", new object[0]));
			}
			int num = ((user == null) ? this.ParentWeb.CurrentUser.ID : user.ID);
			SPWorkflow.CreateHistoryEvent(this.InstanceId, this.AssociationId, this.ParentAssociation.BaseId, historyList, eventId, groupId, this.ListId, this.ItemId, this.MeetingWorkspaceInstanceId, num, duration, outcome, description, otherData);
		}

		// Token: 0x060172A8 RID: 94888 RVA: 0x008D750C File Offset: 0x008D570C
		public static void CreateHistoryEvent(SPWeb web, Guid workflowId, int eventId, SPMember user, TimeSpan duration, string outcome, string description, string otherData)
		{
			SPWorkflow spworkflow = SPGlobal.WorkflowManager.FetchRunningInstance(workflowId);
			if (spworkflow == null)
			{
				spworkflow = new SPWorkflow(web, workflowId);
			}
			int num = ((user == null) ? web.CurrentUser.ID : user.ID);
			SPWorkflow.CreateHistoryEvent(workflowId, spworkflow.AssociationId, spworkflow.ParentAssociation.BaseId, spworkflow.HistoryList, eventId, null, spworkflow.ListId, spworkflow.ItemId, spworkflow.MeetingWorkspaceInstanceId, num, duration, outcome, description, otherData);
		}

		// Token: 0x060172A9 RID: 94889 RVA: 0x008D7584 File Offset: 0x008D5784
		internal static void CreateHistoryEvent(Guid instanceId, Guid templateId, Guid baseTemplateId, SPList historyList, int eventId, object groupId, Guid listId, int itemId, string mwsInstanceId, int userId, TimeSpan duration, string outcome, string description, string otherData)
		{
			SPListItem splistItem = SPWorkflow.CreateHistoryEventBatchable(instanceId, templateId, baseTemplateId, historyList, eventId, groupId, listId, itemId, mwsInstanceId, userId, duration, outcome, description, otherData);
			splistItem.Update();
		}

		// Token: 0x060172AA RID: 94890 RVA: 0x008D75B8 File Offset: 0x008D57B8
		internal static SPListItem CreateHistoryEventBatchable(Guid instanceId, Guid templateId, Guid baseTemplateId, SPList historyList, int eventId, object groupId, Guid listId, int itemId, string mwsInstanceId, int userId, TimeSpan duration, string outcome, string description, string otherData)
		{
			int num = 0;
			if (groupId != null)
			{
				if (!(groupId is int))
				{
					throw new ArgumentException();
				}
				num = (int)groupId;
			}
			if (historyList.ParentWeb.CurrentUser != null && historyList.ParentWeb.CurrentUser.ID == 1073741823)
			{
				uint num2 = (uint)(historyList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation * 0.8);
				if ((long)historyList.ItemCount > (long)((ulong)num2) && historyList.FieldIndexes.GetFieldIndexById(SPBuiltInFieldId.WorkflowInstance, false) == null)
				{
					bool flag = false;
					lock (SPWorkflowManager.LockObjects.ObjForString("HistList" + historyList.ID.ToString(), out flag))
					{
						if (flag)
						{
							try
							{
								historyList.FieldIndexes.Add(historyList.Fields[SPBuiltInFieldId.WorkflowInstance]);
								historyList.Update();
								goto IL_017B;
							}
							catch (SPException ex)
							{
								if (ex.ErrorCode != -2130575305)
								{
									ULS.SendTraceTag(1719087217U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Unknown exception adding a FieldIndex to the history list {0} for workflow {1}: {2}", new object[]
									{
										historyList.ID.ToString(),
										instanceId.ToString(),
										ex.Message.ToString()
									});
								}
								historyList.FieldIndexes.Undirty();
								historyList.DirtyProps();
								goto IL_017B;
							}
						}
						historyList.FieldIndexes.Undirty();
						historyList.DirtyProps();
						IL_017B:;
					}
				}
			}
			SPListItem splistItem = historyList.AddItem();
			splistItem[SPBuiltInFieldId.WorkflowInstance] = instanceId.ToString("B", CultureInfo.InvariantCulture);
			splistItem[SPBuiltInFieldId.WorkflowAssociation] = templateId.ToString("B", CultureInfo.InvariantCulture);
			splistItem[SPBuiltInFieldId.WorkflowTemplate] = baseTemplateId.ToString("B", CultureInfo.InvariantCulture);
			splistItem[SPBuiltInFieldId.List] = listId.ToString("B", CultureInfo.InvariantCulture);
			splistItem[SPBuiltInFieldId.Item] = itemId.ToString(CultureInfo.InvariantCulture);
			if (userId > 0)
			{
				splistItem[SPBuiltInFieldId.User] = userId;
			}
			splistItem[SPBuiltInFieldId.Occurred] = historyList.ParentWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			splistItem[SPBuiltInFieldId.Event] = eventId.ToString(CultureInfo.InvariantCulture);
			splistItem[SPBuiltInFieldId.Group] = num.ToString(CultureInfo.InvariantCulture);
			outcome = SPWorkflow.TruncateString(outcome, 255);
			splistItem[SPBuiltInFieldId.Outcome] = outcome;
			description = SPWorkflow.TruncateString(description, 255);
			splistItem[SPBuiltInFieldId.DLC_Description] = description;
			if (!string.IsNullOrEmpty(mwsInstanceId))
			{
				splistItem[SPBuiltInFieldId.InstanceID] = mwsInstanceId;
			}
			if (duration != TimeSpan.MinValue)
			{
				splistItem[SPBuiltInFieldId.Duration] = duration.Ticks;
			}
			splistItem[SPBuiltInFieldId.Data] = otherData;
			return splistItem;
		}

		// Token: 0x060172AB RID: 94891 RVA: 0x008D78F8 File Offset: 0x008D5AF8
		private static string TruncateString(string s, int maxLength)
		{
			if (maxLength == 0)
			{
				return string.Empty;
			}
			if (s.Length < maxLength)
			{
				return s;
			}
			if (char.IsHighSurrogate(s, maxLength - 1))
			{
				return s.Substring(0, maxLength - 1);
			}
			return s.Substring(0, maxLength);
		}

		// Token: 0x060172AC RID: 94892 RVA: 0x008D792C File Offset: 0x008D5B2C
		private void FetchData()
		{
			try
			{
				this.m_bDataInitialized = true;
				SPList list = this.m_list;
				SPWeb parentWeb = this.ParentWeb;
				int num = ((this.m_item != null) ? Convert.ToInt32(this.m_item.ID) : (-1));
				string text = null;
				if (this.m_instanceIdToRetrieve == Guid.Empty || parentWeb == null)
				{
					throw new ArgumentNullException();
				}
				SPRequest request = parentWeb.Request;
				uint num2 = 0U;
				uint num3 = 0U;
				object obj = null;
				if (list != null)
				{
					text = list.InternalName;
					SPSecurity.SetListInHttpContext(HttpContext.Current, text);
				}
				if (this.m_bCanFetchInstanceData)
				{
					int num4 = 0;
					request.GetListItemWorkflowAsSafeArrayAndLock(parentWeb.Url, text, num, this.m_instanceIdToRetrieve, out num2, out num3, out obj, out num4);
					this.m_bHasInstanceData = num4 != 0;
				}
				else
				{
					this.m_bHasInstanceData = false;
					Guid empty = Guid.Empty;
					request.GetListItemWorkflowsAsSafeArray(parentWeb.Url, text, num, ref this.m_instanceIdToRetrieve, ref empty, 4095, 0, 1, 0, out num2, out num3, out obj);
				}
				if (obj != null)
				{
					this.m_arrData = (object[,])obj;
					this.m_index = 0U;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946303794U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "SPWorkflow.FetchData: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x060172AD RID: 94893 RVA: 0x008D7A74 File Offset: 0x008D5C74
		internal void MakeDirty()
		{
			this.m_bDataInitialized = false;
			this.m_createIStatus = false;
			this.m_modifications = null;
			this.m_createdProp[31] = false;
			this.m_createdProp[32] = false;
			this.m_createdProp[33] = false;
		}

		// Token: 0x17006ECE RID: 28366
		// (get) Token: 0x060172AE RID: 94894 RVA: 0x008D7AAC File Offset: 0x008D5CAC
		public string Xml
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				if (this.m_arrData == null)
				{
					throw new ArgumentNullException();
				}
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteStartElement("Workflow");
				if (this.m_generateXMLStatusUrlAttrib)
				{
					SPFieldWorkflowStatus spfieldWorkflowStatus = this.ParentList.Fields.GetFieldByInternalName(this.ParentAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
					string text = null;
					if (spfieldWorkflowStatus != null)
					{
						text = spfieldWorkflowStatus.GetFieldAttributeValue("WorkflowStatusURL");
					}
					if (text != null)
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"?List=",
							SPHttpUtility.UrlKeyValueEncode(this.ParentList.ID.ToString("B").ToUpperInvariant()),
							"&WorkflowInstanceID=",
							SPHttpUtility.UrlKeyValueEncode(this.InstanceId.ToString("B"))
						});
					}
					else
					{
						text = this.StatusUrl;
					}
					if (text != null)
					{
						xmlTextWriter.WriteAttributeString("StatusPageUrl", text);
					}
				}
				uint num = 0U;
				while (num < 35U)
				{
					string text3 = Convert.ToString((SPWorkflowCollection.Schema)num, CultureInfo.InvariantCulture);
					string text4 = "";
					switch (num)
					{
					case 0U:
					case 1U:
					case 2U:
					case 3U:
					case 4U:
					case 6U:
					case 7U:
						text4 = this.retrieveSchemaGuid((SPWorkflowCollection.Schema)num).ToString();
						break;
					case 5U:
						goto IL_016F;
					default:
						goto IL_016F;
					}
					IL_01A7:
					xmlTextWriter.WriteAttributeString(text3, text4);
					num += 1U;
					continue;
					IL_016F:
					if (this.m_arrData[(int)((UIntPtr)num), (int)((UIntPtr)this.m_index)] != null)
					{
						text4 = Convert.ToString(this.m_arrData[(int)((UIntPtr)num), (int)((UIntPtr)this.m_index)], CultureInfo.InvariantCulture);
						goto IL_01A7;
					}
					goto IL_01A7;
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.Close();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060172AF RID: 94895 RVA: 0x008D7C8C File Offset: 0x008D5E8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public int CompareTo(SPWorkflow wf)
		{
			return this.InstanceId.CompareTo(wf.InstanceId);
		}

		// Token: 0x17006ECF RID: 28367
		// (get) Token: 0x060172B0 RID: 94896 RVA: 0x008D7CAD File Offset: 0x008D5EAD
		// (set) Token: 0x060172B1 RID: 94897 RVA: 0x008D7CB5 File Offset: 0x008D5EB5
		internal Exception LastRuntimeError
		{
			get
			{
				return this.m_exLastError;
			}
			set
			{
				this.m_exLastError = value;
			}
		}

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x060172B2 RID: 94898 RVA: 0x008D7CC0 File Offset: 0x008D5EC0
		// (remove) Token: 0x060172B3 RID: 94899 RVA: 0x008D7CF8 File Offset: 0x008D5EF8
		internal event SPWorkflow.DirtyEventReceiversDelegate OnDirtyEventReceivers;

		// Token: 0x060172B4 RID: 94900 RVA: 0x008D7D2D File Offset: 0x008D5F2D
		internal void DirtyEventReceivers()
		{
			if (this.ParentList != null)
			{
				this.ParentList.Lists.SetListsStateAsDirty();
			}
			if (this.OnDirtyEventReceivers != null)
			{
				this.OnDirtyEventReceivers();
			}
		}

		// Token: 0x17006ED0 RID: 28368
		// (get) Token: 0x060172B5 RID: 94901 RVA: 0x008D7D5C File Offset: 0x008D5F5C
		internal string MeetingWorkspaceInstanceId
		{
			get
			{
				try
				{
					if (this.m_MwsInstanceId == null && this.ParentItem != null && SPMeeting.IsMeetingWorkspaceWeb(this.ParentWeb))
					{
						this.m_MwsInstanceId = SPMeeting.GetItemMeetingInstanceId(this.ParentItem);
					}
				}
				catch (NullReferenceException)
				{
				}
				return this.m_MwsInstanceId;
			}
		}

		// Token: 0x17006ED1 RID: 28369
		// (get) Token: 0x060172B6 RID: 94902 RVA: 0x008D7DB4 File Offset: 0x008D5FB4
		// (set) Token: 0x060172B7 RID: 94903 RVA: 0x008D7DBC File Offset: 0x008D5FBC
		internal object Context
		{
			get
			{
				return this.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x0400EFDD RID: 61405
		internal const int SQLTimeout = 1000;

		// Token: 0x0400EFDE RID: 61406
		private static readonly Guid GetIStatusAsTextKillSwitch = new Guid("C78A8DAF-BC56-456F-93BF-CC4E5ECF4E4C");

		// Token: 0x0400EFDF RID: 61407
		private bool m_bDataInitialized;

		// Token: 0x0400EFE0 RID: 61408
		private uint m_index;

		// Token: 0x0400EFE1 RID: 61409
		private object[,] m_arrData;

		// Token: 0x0400EFE2 RID: 61410
		private bool[] m_createdProp = new bool[35];

		// Token: 0x0400EFE3 RID: 61411
		private bool m_createdParentItem;

		// Token: 0x0400EFE4 RID: 61412
		private bool m_createIStatus;

		// Token: 0x0400EFE5 RID: 61413
		private SPList m_list;

		// Token: 0x0400EFE6 RID: 61414
		private SPList m_historyList;

		// Token: 0x0400EFE7 RID: 61415
		private SPList m_taskList;

		// Token: 0x0400EFE8 RID: 61416
		private SPListItem m_item;

		// Token: 0x0400EFE9 RID: 61417
		private SPWorkflowAssociation m_parentAssociation;

		// Token: 0x0400EFEA RID: 61418
		private Guid m_TemplateId = Guid.Empty;

		// Token: 0x0400EFEB RID: 61419
		private Guid m_instanceId = Guid.Empty;

		// Token: 0x0400EFEC RID: 61420
		private Guid m_ListId = Guid.Empty;

		// Token: 0x0400EFED RID: 61421
		private int m_ItemId = -1;

		// Token: 0x0400EFEE RID: 61422
		private Guid m_TaskListId = Guid.Empty;

		// Token: 0x0400EFEF RID: 61423
		private Guid m_SiteId = Guid.Empty;

		// Token: 0x0400EFF0 RID: 61424
		private Guid m_WebId = Guid.Empty;

		// Token: 0x0400EFF1 RID: 61425
		private Guid m_ItemGuid = Guid.Empty;

		// Token: 0x0400EFF2 RID: 61426
		private DateTime m_Modified = DateTime.MinValue;

		// Token: 0x0400EFF3 RID: 61427
		private DateTime m_Created = DateTime.MinValue;

		// Token: 0x0400EFF4 RID: 61428
		private Guid m_instanceIdToRetrieve = Guid.Empty;

		// Token: 0x0400EFF5 RID: 61429
		private bool m_bHasInstanceData;

		// Token: 0x0400EFF6 RID: 61430
		private bool m_bCanFetchInstanceData;

		// Token: 0x0400EFF7 RID: 61431
		private byte[] m_InstanceData;

		// Token: 0x0400EFF8 RID: 61432
		private string m_MwsInstanceId;

		// Token: 0x0400EFF9 RID: 61433
		private Guid m_processingId = Guid.Empty;

		// Token: 0x0400EFFA RID: 61434
		private SPWorkflowState m_internalState;

		// Token: 0x0400EFFB RID: 61435
		private SPWeb m_fetchWeb;

		// Token: 0x0400EFFC RID: 61436
		private SPFieldUrlValue m_fuvItem;

		// Token: 0x0400EFFD RID: 61437
		private SPUser m_authorUser;

		// Token: 0x0400EFFE RID: 61438
		private SPUser m_ownerUser;

		// Token: 0x0400EFFF RID: 61439
		private bool m_generateXMLStatusUrlAttrib = true;

		// Token: 0x0400F000 RID: 61440
		private SPWorkflowFilter m_taskfilter;

		// Token: 0x0400F001 RID: 61441
		private SPWorkflowTaskCollection m_toDoTasks;

		// Token: 0x0400F002 RID: 61442
		private SPWorkflowSubscriptions m_eventReceivers;

		// Token: 0x0400F003 RID: 61443
		private SPWorkflowPendingEventCollection m_pendingEvents;

		// Token: 0x0400F004 RID: 61444
		private bool m_createdParentAssociation;

		// Token: 0x0400F005 RID: 61445
		private bool m_createdParentList;

		// Token: 0x0400F006 RID: 61446
		private bool m_createdHistoryList;

		// Token: 0x0400F007 RID: 61447
		private bool m_createdTaskList;

		// Token: 0x0400F008 RID: 61448
		private HybridDictionary m_lastReservedItemId;

		// Token: 0x0400F009 RID: 61449
		private int[] m_iStatus;

		// Token: 0x0400F00A RID: 61450
		private bool[] m_iStatusUpdated;

		// Token: 0x0400F00B RID: 61451
		private bool[] m_iStatusPersisted;

		// Token: 0x0400F00C RID: 61452
		private SPWorkflowModificationCollection m_modifications;

		// Token: 0x0400F00D RID: 61453
		private WorkflowTelemetryEntry telemetryEntry;

		// Token: 0x0400F00E RID: 61454
		private Dictionary<string, object> m_variables;

		// Token: 0x0400F00F RID: 61455
		private Exception m_exLastError;

		// Token: 0x0400F011 RID: 61457
		private object m_context;

		// Token: 0x020024F1 RID: 9457
		// (Invoke) Token: 0x060172BA RID: 94906
		internal delegate void DirtyEventReceiversDelegate();
	}
}
