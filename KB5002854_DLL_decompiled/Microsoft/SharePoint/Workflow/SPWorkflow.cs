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

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflow : IComparable<SPWorkflow>
{
	internal delegate void DirtyEventReceiversDelegate();

	internal const int SQLTimeout = 1000;

	private static readonly Guid GetIStatusAsTextKillSwitch = new Guid("C78A8DAF-BC56-456F-93BF-CC4E5ECF4E4C");

	private bool m_bDataInitialized;

	private uint m_index;

	private object[,] m_arrData;

	private bool[] m_createdProp = new bool[35];

	private bool m_createdParentItem;

	private bool m_createIStatus;

	private SPList m_list;

	private SPList m_historyList;

	private SPList m_taskList;

	private SPListItem m_item;

	private SPWorkflowAssociation m_parentAssociation;

	private Guid m_TemplateId = Guid.Empty;

	private Guid m_instanceId = Guid.Empty;

	private Guid m_ListId = Guid.Empty;

	private int m_ItemId = -1;

	private Guid m_TaskListId = Guid.Empty;

	private Guid m_SiteId = Guid.Empty;

	private Guid m_WebId = Guid.Empty;

	private Guid m_ItemGuid = Guid.Empty;

	private DateTime m_Modified = DateTime.MinValue;

	private DateTime m_Created = DateTime.MinValue;

	private Guid m_instanceIdToRetrieve = Guid.Empty;

	private bool m_bHasInstanceData;

	private bool m_bCanFetchInstanceData;

	private byte[] m_InstanceData;

	private string m_MwsInstanceId;

	private Guid m_processingId = Guid.Empty;

	private SPWorkflowState m_internalState;

	private SPWeb m_fetchWeb;

	private SPFieldUrlValue m_fuvItem;

	private SPUser m_authorUser;

	private SPUser m_ownerUser;

	private bool m_generateXMLStatusUrlAttrib = true;

	private SPWorkflowFilter m_taskfilter;

	private SPWorkflowTaskCollection m_toDoTasks;

	private SPWorkflowSubscriptions m_eventReceivers;

	private SPWorkflowPendingEventCollection m_pendingEvents;

	private bool m_createdParentAssociation;

	private bool m_createdParentList;

	private bool m_createdHistoryList;

	private bool m_createdTaskList;

	private HybridDictionary m_lastReservedItemId;

	private int[] m_iStatus;

	private bool[] m_iStatusUpdated;

	private bool[] m_iStatusPersisted;

	private SPWorkflowModificationCollection m_modifications;

	private WorkflowTelemetryEntry telemetryEntry;

	private Dictionary<string, object> m_variables;

	private Exception m_exLastError;

	private object m_context;

	public SPWeb ParentWeb
	{
		get
		{
			if (m_list != null)
			{
				return m_list.ParentWeb;
			}
			return m_fetchWeb;
		}
	}

	public SPList ParentList
	{
		get
		{
			if (!m_createdParentList)
			{
				m_createdParentList = true;
				if (m_fetchWeb != null && ListId != Guid.Empty)
				{
					m_list = m_fetchWeb.Lists[ListId];
				}
			}
			return m_list;
		}
	}

	public SPList TaskList
	{
		get
		{
			if (!m_createdTaskList)
			{
				m_createdTaskList = true;
				if (ParentWeb != null)
				{
					if (ParentWeb.Lists.IsDirty)
					{
						m_taskList = new SPListCollection(ParentWeb, SPListTemplateType.Tasks).GetListById(TaskListId, bThrowException: false);
					}
					else
					{
						m_taskList = ParentWeb.Lists.GetListById(TaskListId, bThrowException: false);
					}
				}
			}
			return m_taskList;
		}
	}

	public SPList HistoryList
	{
		get
		{
			if (!m_createdHistoryList)
			{
				m_createdHistoryList = true;
				if (ParentWeb != null)
				{
					if (ParentWeb.Lists.IsDirty)
					{
						m_historyList = new SPListCollection(ParentWeb, SPListTemplateType.WorkflowHistory).GetListById(HistoryListId, bThrowException: false);
					}
					else
					{
						m_historyList = ParentWeb.Lists.GetListById(HistoryListId, bThrowException: false);
					}
				}
			}
			return m_historyList;
		}
	}

	public SPListItem ParentItem
	{
		get
		{
			if (!m_createdParentItem)
			{
				m_createdParentItem = true;
				SPList parentList = ParentList;
				if (parentList != null && ItemId != -1)
				{
					try
					{
						m_item = parentList.GetItemById(ItemId);
					}
					catch (ArgumentException)
					{
						m_item = null;
					}
				}
			}
			return m_item;
		}
	}

	public SPWorkflowAssociation ParentAssociation
	{
		get
		{
			if (!m_createdParentAssociation)
			{
				m_parentAssociation = GetReadOnlyParentAssociation();
				m_createdParentAssociation = true;
			}
			return m_parentAssociation;
		}
	}

	public bool VisibleParentItem => SPGlobal.WorkflowManager.WorkflowHasVisibleParentItem(ParentWeb, InstanceId);

	public Guid InstanceId
	{
		get
		{
			if (!m_createdProp[0])
			{
				if (!m_bDataInitialized && m_instanceIdToRetrieve != Guid.Empty)
				{
					return m_instanceIdToRetrieve;
				}
				m_instanceId = retrieveSchemaGuid(SPWorkflowCollection.Schema.Id);
			}
			return m_instanceId;
		}
	}

	public Guid AssociationId
	{
		get
		{
			if (!m_createdProp[1])
			{
				m_TemplateId = retrieveSchemaGuid(SPWorkflowCollection.Schema.TemplateId);
			}
			return m_TemplateId;
		}
	}

	public Guid ListId
	{
		get
		{
			if (!m_createdProp[2])
			{
				m_ListId = retrieveSchemaGuid(SPWorkflowCollection.Schema.ListId);
			}
			return m_ListId;
		}
	}

	public Guid TaskListId
	{
		get
		{
			if (!m_createdProp[7])
			{
				m_TaskListId = retrieveSchemaGuid(SPWorkflowCollection.Schema.TaskListId);
			}
			return m_TaskListId;
		}
	}

	public Guid HistoryListId => ParentAssociation.HistoryListId;

	public Guid SiteId
	{
		get
		{
			if (!m_createdProp[3])
			{
				m_SiteId = retrieveSchemaGuid(SPWorkflowCollection.Schema.SiteId);
			}
			return m_SiteId;
		}
	}

	public Guid WebId
	{
		get
		{
			if (!m_createdProp[4])
			{
				m_WebId = retrieveSchemaGuid(SPWorkflowCollection.Schema.WebId);
			}
			return m_WebId;
		}
	}

	public int ItemId
	{
		get
		{
			if (m_ItemId == -1)
			{
				m_ItemId = (int)retrieveSchema(SPWorkflowCollection.Schema.ItemId);
			}
			return m_ItemId;
		}
	}

	public Guid ItemGuid
	{
		get
		{
			if (!m_createdProp[6])
			{
				m_ItemGuid = retrieveSchemaGuid(SPWorkflowCollection.Schema.ItemGUID);
			}
			return m_ItemGuid;
		}
	}

	public int Author => (int)retrieveSchema(SPWorkflowCollection.Schema.Author);

	public SPUser AuthorUser
	{
		get
		{
			if (m_authorUser == null)
			{
				m_authorUser = ParentWeb.SiteUsers.GetByIDNoThrow(Author);
			}
			return m_authorUser;
		}
	}

	public SPUser OwnerUser
	{
		get
		{
			if (m_ownerUser == null)
			{
				m_ownerUser = ParentWeb.SiteUsers.GetByIDNoThrow(ParentAssociation.BaseTemplate.OwnerID);
			}
			return m_ownerUser;
		}
	}

	public DateTime Modified
	{
		get
		{
			if (!m_createdProp[10])
			{
				m_Modified = retrieveSchemaDateTime(SPWorkflowCollection.Schema.Modified);
			}
			return m_Modified;
		}
	}

	public DateTime Created
	{
		get
		{
			if (!m_createdProp[11])
			{
				m_Created = retrieveSchemaDateTime(SPWorkflowCollection.Schema.Created);
			}
			return m_Created;
		}
	}

	public string StatusUrl
	{
		get
		{
			string text = ParentAssociation.StatusUrl + "?";
			if (ParentList != null)
			{
				text = text + "List=" + SPHttpUtility.UrlKeyValueEncode(ParentList.ID.ToString()) + "&";
			}
			return text + "WorkflowInstanceID=" + SPHttpUtility.UrlKeyValueEncode(InstanceId.ToString());
		}
	}

	public string ItemName
	{
		get
		{
			if (m_item != null)
			{
				string text = m_item.Name;
				if (ParentList != null && ParentList.BaseType == SPBaseType.DocumentLibrary)
				{
					text = Path.GetFileNameWithoutExtension(text);
				}
				return text;
			}
			return string.Empty;
		}
	}

	internal bool HasInstanceData
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			return m_bHasInstanceData;
		}
	}

	internal bool CanFetchInstanceData => m_bCanFetchInstanceData;

	internal int InstanceDataSize => (int)retrieveSchema(SPWorkflowCollection.Schema.InstanceDataSize);

	internal Guid ProcessingId
	{
		get
		{
			if (HasInstanceData)
			{
				m_processingId = retrieveSchemaGuid(SPWorkflowCollection.Schema.ProcessingId);
			}
			return m_processingId;
		}
	}

	internal bool Exists
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			if (m_bDataInitialized)
			{
				return m_arrData != null;
			}
			return false;
		}
	}

	internal SPFieldUrlValue FieldUrlValueForParentItem
	{
		get
		{
			if (m_fuvItem == null)
			{
				if (ParentItem == null)
				{
					return null;
				}
				string text = ParentItem.Name;
				if (ParentList.BaseType == SPBaseType.DocumentLibrary)
				{
					text = Path.GetFileNameWithoutExtension(text);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("NoTitle");
				}
				m_fuvItem = new SPFieldUrlValue();
				string text2 = WebRelativeUrlOfItem();
				if (!string.IsNullOrEmpty(text2))
				{
					m_fuvItem.Url = (ParentWeb.Url + '/' + text2).Trim().Replace(",", "%2C");
					if (text != null)
					{
						m_fuvItem.Description = text.Trim();
					}
				}
			}
			return m_fuvItem;
		}
	}

	public SPWorkflowState InternalState
	{
		get
		{
			if (!m_createdProp[33])
			{
				m_createdProp[33] = true;
				m_internalState = (SPWorkflowState)retrieveSchema(SPWorkflowCollection.Schema.InternalState);
			}
			return m_internalState & SPWorkflowState.All;
		}
	}

	internal bool HasWakeupTime => 0 != (m_internalState & (SPWorkflowState)4096);

	public bool IsLocked => CheckInternalState(SPWorkflowState.Locked);

	public bool IsCompleted => CheckInternalState(SPWorkflowState.Completed);

	public bool HasNewEvents => CheckInternalState(SPWorkflowState.HasNewEvents);

	internal int StatusVersion => (int)retrieveSchema(SPWorkflowCollection.Schema.StatusVersion);

	internal static int MaxIStatus => 10;

	public int StatusValue => GetIStatus(0);

	public string StatusText => GetIStatusAsText(GetIStatus(0));

	internal bool AllowCancellation
	{
		get
		{
			if (ParentList != null)
			{
				return ParentList.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			}
			return ParentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		}
	}

	public SPWorkflowTaskCollection Tasks
	{
		get
		{
			if (m_toDoTasks == null)
			{
				m_toDoTasks = SPGlobal.WorkflowManager.GetWorkflowTasks(ParentItem, this, TaskFilter);
			}
			return m_toDoTasks;
		}
	}

	public SPWorkflowFilter TaskFilter
	{
		get
		{
			return m_taskfilter;
		}
		set
		{
			m_taskfilter = value;
			m_toDoTasks = null;
		}
	}

	internal SPEventReceiverDefinitionCollection EventReceivers => Subscriptions;

	internal SPWorkflowSubscriptions Subscriptions
	{
		get
		{
			if (m_eventReceivers == null)
			{
				m_eventReceivers = new SPWorkflowSubscriptions(this);
			}
			return m_eventReceivers;
		}
	}

	public SPWorkflowModificationCollection Modifications
	{
		get
		{
			if (m_modifications == null)
			{
				m_modifications = new SPWorkflowModificationCollection(this);
			}
			return m_modifications;
		}
	}

	internal string ModificationXml => (string)retrieveSchema(SPWorkflowCollection.Schema.Modifications);

	internal SPWorkflowPendingEventCollection PendingEvents
	{
		get
		{
			if (m_pendingEvents == null)
			{
				m_pendingEvents = new SPWorkflowPendingEventCollection(this);
			}
			return m_pendingEvents;
		}
		set
		{
			m_pendingEvents = value;
		}
	}

	internal WorkflowTelemetryEntry TelemetryEntry
	{
		get
		{
			return telemetryEntry;
		}
		set
		{
			telemetryEntry = value;
		}
	}

	public Guid CorrelationId => retrieveSchemaGuid(SPWorkflowCollection.Schema.CorrelationId);

	internal Dictionary<string, object> Variables
	{
		get
		{
			if (m_variables == null)
			{
				m_variables = new Dictionary<string, object>();
			}
			return m_variables;
		}
	}

	public string Xml
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			if (m_arrData == null)
			{
				throw new ArgumentNullException();
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("Workflow");
			if (m_generateXMLStatusUrlAttrib)
			{
				SPFieldWorkflowStatus sPFieldWorkflowStatus = ParentList.Fields.GetFieldByInternalName(ParentAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
				string text = null;
				if (sPFieldWorkflowStatus != null)
				{
					text = sPFieldWorkflowStatus.GetFieldAttributeValue("WorkflowStatusURL");
				}
				if (text != null)
				{
					string text2 = text;
					text = text2 + "?List=" + SPHttpUtility.UrlKeyValueEncode(ParentList.ID.ToString("B").ToUpperInvariant()) + "&WorkflowInstanceID=" + SPHttpUtility.UrlKeyValueEncode(InstanceId.ToString("B"));
				}
				else
				{
					text = StatusUrl;
				}
				if (text != null)
				{
					xmlTextWriter.WriteAttributeString("StatusPageUrl", text);
				}
			}
			for (uint num = 0u; num < 35; num++)
			{
				string localName = Convert.ToString((SPWorkflowCollection.Schema)num, CultureInfo.InvariantCulture);
				string value = "";
				switch ((SPWorkflowCollection.Schema)num)
				{
				case SPWorkflowCollection.Schema.Id:
				case SPWorkflowCollection.Schema.TemplateId:
				case SPWorkflowCollection.Schema.ListId:
				case SPWorkflowCollection.Schema.SiteId:
				case SPWorkflowCollection.Schema.WebId:
				case SPWorkflowCollection.Schema.ItemGUID:
				case SPWorkflowCollection.Schema.TaskListId:
					value = retrieveSchemaGuid((SPWorkflowCollection.Schema)num).ToString();
					break;
				default:
					if (m_arrData[num, m_index] != null)
					{
						value = Convert.ToString(m_arrData[num, m_index], CultureInfo.InvariantCulture);
					}
					break;
				}
				xmlTextWriter.WriteAttributeString(localName, value);
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}
	}

	internal Exception LastRuntimeError
	{
		get
		{
			return m_exLastError;
		}
		set
		{
			m_exLastError = value;
		}
	}

	internal string MeetingWorkspaceInstanceId
	{
		get
		{
			try
			{
				if (m_MwsInstanceId == null && ParentItem != null && SPMeeting.IsMeetingWorkspaceWeb(ParentWeb))
				{
					m_MwsInstanceId = SPMeeting.GetItemMeetingInstanceId(ParentItem);
				}
			}
			catch (NullReferenceException)
			{
			}
			return m_MwsInstanceId;
		}
	}

	internal object Context
	{
		get
		{
			return m_context;
		}
		set
		{
			m_context = value;
		}
	}

	internal event DirtyEventReceiversDelegate OnDirtyEventReceivers;

	internal SPWorkflow(Guid instanceId, SPWorkItemCollection pendingWorkItems)
	{
		m_instanceIdToRetrieve = instanceId;
		m_instanceId = instanceId;
		m_createdProp[0] = true;
		if (pendingWorkItems != null)
		{
			m_pendingEvents = new SPWorkflowPendingEventCollection(this, pendingWorkItems);
		}
	}

	public SPWorkflow(SPListItem item, Guid workflowInstanceId)
		: this(item, workflowInstanceId, fetchInstanceData: false)
	{
	}

	internal SPWorkflow(SPListItem item, Guid workflowInstanceId, bool fetchInstanceData)
	{
		if (item == null || workflowInstanceId == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		m_list = item.ParentList;
		m_item = item;
		m_createdParentList = true;
		m_createdParentItem = true;
		m_ItemId = m_item.ID;
		m_ListId = m_list.ID;
		m_WebId = m_list.ParentWeb.ID;
		m_SiteId = m_list.ParentWeb.Site.ID;
		m_createdProp[0] = true;
		m_createdProp[2] = true;
		m_createdProp[4] = true;
		m_createdProp[3] = true;
		m_instanceIdToRetrieve = workflowInstanceId;
		m_instanceId = workflowInstanceId;
		m_createdProp[0] = true;
		m_bCanFetchInstanceData = fetchInstanceData;
	}

	internal SPWorkflow(SPList list, Guid workflowInstanceId)
	{
		if (list == null || workflowInstanceId == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		m_list = list;
		m_createdParentList = true;
		m_ListId = m_list.ID;
		m_WebId = m_list.ParentWeb.ID;
		m_SiteId = m_list.ParentWeb.Site.ID;
		m_createdProp[2] = true;
		m_createdProp[4] = true;
		m_createdProp[3] = true;
		m_instanceIdToRetrieve = workflowInstanceId;
		m_instanceId = workflowInstanceId;
		m_createdProp[0] = true;
	}

	public SPWorkflow(SPWeb web, Guid workflowInstanceId)
		: this(web, workflowInstanceId, fetchInstanceData: false)
	{
	}

	internal SPWorkflow(SPWeb web, Guid workflowInstanceId, bool fetchInstanceData)
	{
		if (workflowInstanceId == Guid.Empty || web == null)
		{
			throw new ArgumentNullException();
		}
		m_fetchWeb = web;
		m_instanceIdToRetrieve = workflowInstanceId;
		m_instanceId = workflowInstanceId;
		m_createdProp[0] = true;
		m_bCanFetchInstanceData = fetchInstanceData;
	}

	internal SPWorkflow(SPList list, SPListItem item, object[,] arrData, uint index)
	{
		if ((item == null && list == null) || arrData == null)
		{
			throw new ArgumentNullException();
		}
		m_list = ((item == null) ? list : item.ParentList);
		m_item = item;
		m_createdParentList = true;
		m_createdParentItem = item != null;
		m_bDataInitialized = true;
		m_arrData = arrData;
		m_index = index;
	}

	internal SPWorkflow(SPWeb web, object[,] arrData, uint index)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		m_fetchWeb = web;
		m_createdParentList = true;
		m_createdParentItem = true;
		m_bDataInitialized = true;
		m_arrData = arrData;
		m_index = index;
	}

	private SPWorkflowAssociation GetReadOnlyParentAssociation()
	{
		if (m_item != null && !ParentItem.DirtyListWorkflowAssociatons && !ParentItem.DirtyContentTypeWorkflowAssociatons)
		{
			SPWorkflowAssociation associationForListItemById = SPWorkflowAssociationCollection.GetAssociationForListItemById(ParentItem, AssociationId);
			if (associationForListItemById != null)
			{
				return associationForListItemById;
			}
		}
		SPReadOnlyWorkflowAssociationCollection sPReadOnlyWorkflowAssociationCollection = new SPReadOnlyWorkflowAssociationCollection(ParentWeb);
		return sPReadOnlyWorkflowAssociationCollection[AssociationId];
	}

	internal byte[] InstanceData()
	{
		if (!m_createdProp[31])
		{
			m_createdProp[31] = true;
			if (HasInstanceData)
			{
				m_InstanceData = (byte[])retrieveSchema(SPWorkflowCollection.Schema.InstanceData);
			}
		}
		return m_InstanceData;
	}

	internal void SetInstanceData(byte[] instanceData)
	{
		if (HasInstanceData)
		{
			m_createdProp[31] = true;
			m_InstanceData = instanceData;
		}
	}

	internal byte[] ActivityDetailsByteStream()
	{
		byte[] array = (byte[])retrieveSchema(SPWorkflowCollection.Schema.ActivityDetails);
		if (array == null)
		{
			return null;
		}
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(array, 0, array.Length);
		memoryStream.Position = 0L;
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		List<byte> list = new List<byte>();
		int num;
		while ((num = gZipStream.ReadByte()) != -1)
		{
			list.Add((byte)num);
		}
		gZipStream.Close();
		return list.ToArray();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPWorkflowActivityDetails[] GetActivityDetails()
	{
		byte[] array = ActivityDetailsByteStream();
		if (array == null)
		{
			return null;
		}
		string text = Encoding.Unicode.GetString(array);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		ActivityDetailsSerializationManager activityDetailsSerializationManager = new ActivityDetailsSerializationManager();
		ActivityDetailsSerializationProvider serializationProvider = activityDetailsSerializationManager.SerializationProvider;
		return serializationProvider.DeserializeActivityDetails(text);
	}

	private string WebRelativeUrlOfItem()
	{
		if (ParentList.BaseType == SPBaseType.DocumentLibrary)
		{
			return ParentItem.Url;
		}
		SPForm sPForm = ParentList.Forms[PAGETYPE.PAGE_DISPLAYFORM];
		if (sPForm != null)
		{
			return sPForm.Url + "?ID=" + ParentItem.ID;
		}
		return string.Empty;
	}

	internal bool CheckInternalState(SPWorkflowState state)
	{
		return (InternalState & state) != 0;
	}

	internal void ModifyInternalState(SPWorkflowState stateFlags, bool bSetTrue)
	{
		if (bSetTrue)
		{
			m_internalState |= stateFlags;
		}
		else
		{
			m_internalState &= ~stateFlags;
		}
	}

	internal bool ProcessMoreEvents()
	{
		ModifyInternalState(SPWorkflowState.HasNewEvents, bSetTrue: false);
		return true;
	}

	internal void SetInternalState(SPWorkflowState state)
	{
		m_internalState = state;
		m_createdProp[33] = true;
	}

	internal void InitForNewWorkflow(SPWorkflowAssociation association)
	{
		m_parentAssociation = association;
		m_createdParentAssociation = m_parentAssociation != null;
	}

	internal int[] IStatusData()
	{
		if (!m_createIStatus)
		{
			m_createIStatus = true;
			m_iStatus = new int[MaxIStatus];
			m_iStatusUpdated = new bool[MaxIStatus];
			m_iStatusPersisted = new bool[MaxIStatus];
			SPWorkflowCollection.Schema[] array = new SPWorkflowCollection.Schema[10]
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
			for (int i = 0; i < MaxIStatus; i++)
			{
				object obj = retrieveSchema(array[i]);
				if (obj != null)
				{
					m_iStatus[i] = (int)obj;
					m_iStatusPersisted[i] = true;
				}
			}
		}
		return m_iStatus;
	}

	internal bool[] IStatusUpdated()
	{
		return m_iStatusUpdated;
	}

	internal bool[] IStatusPersisted()
	{
		return m_iStatusPersisted;
	}

	internal int GetIStatus(int i)
	{
		int[] array = IStatusData();
		if (m_iStatusUpdated[i] || m_iStatusPersisted[i])
		{
			return array[i];
		}
		return 0;
	}

	internal void SetIStatus(int i, int iStatus)
	{
		if (i == 0 && iStatus < 15)
		{
			throw new ArgumentOutOfRangeException();
		}
		IStatusData()[i] = iStatus;
		m_iStatusUpdated[i] = true;
		m_iStatusPersisted[i] = false;
	}

	internal string GetIStatusAsText(int iStatus)
	{
		if (!SPKillSwitch.IsActivated(GetIStatusAsTextKillSwitch, "6/22/2017", "GetIStatusAsTextKillSwitch"))
		{
			try
			{
				if (ParentItem != null && !string.IsNullOrEmpty(ParentAssociation.InternalNameStatusField) && string.Compare(ParentAssociation.InternalNameStatusField, "ows_", StringComparison.Ordinal) != 0)
				{
					SPField fieldByInternalName = ParentItem.Fields.GetFieldByInternalName(ParentAssociation.InternalNameStatusField);
					if (fieldByInternalName == null)
					{
						ULS.SendTraceTag(23475225u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "ParentItem.Fields.GetFieldByInternalName(ParentAssociation.InternalNameStatusField) returned a null SPField, returning an empty string.");
						return string.Empty;
					}
					if (!(fieldByInternalName is SPFieldWorkflowStatus sPFieldWorkflowStatus))
					{
						ULS.SendTraceTag(23475226u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPFieldWorkflowStatus object is null, returning an empty string.");
						return string.Empty;
					}
					return sPFieldWorkflowStatus.GetFieldValueAsText(iStatus);
				}
				StringCollection statusChoices = ParentAssociation.BaseTemplate.GetStatusChoices(ParentWeb);
				if (statusChoices == null)
				{
					ULS.SendTraceTag(23475227u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "ParentAssociation.BaseTemplate.GetStatusChoices returned a null StringCollection object, returning an empty string.");
					return string.Empty;
				}
				if (iStatus >= 0 && iStatus < statusChoices.Count)
				{
					ULS.SendTraceTag(23475228u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "iStatus = {0} choices[iStatus] returning {1}", iStatus, statusChoices[iStatus]);
					return statusChoices[iStatus];
				}
				return string.Empty;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(23475229u, ULSCat.msoulscat_WSS_Workflow, ex);
				return string.Empty;
			}
		}
		if (ParentItem != null && !string.IsNullOrEmpty(ParentAssociation.InternalNameStatusField) && string.Compare(ParentAssociation.InternalNameStatusField, "ows_", StringComparison.Ordinal) != 0)
		{
			SPFieldWorkflowStatus sPFieldWorkflowStatus2 = ParentItem.Fields.GetFieldByInternalName(ParentAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
			return sPFieldWorkflowStatus2.GetFieldValueAsText(iStatus);
		}
		StringCollection statusChoices2 = ParentAssociation.BaseTemplate.GetStatusChoices(ParentWeb);
		if (iStatus >= 0 && iStatus < statusChoices2.Count)
		{
			return statusChoices2[iStatus];
		}
		return string.Empty;
	}

	internal string GetIStatusAsHtml()
	{
		return GetIStatusAsHtml(GetIStatus(0));
	}

	internal string GetIStatusAsHtml(int iStatus)
	{
		return SPHttpUtility.HtmlEncode(GetIStatusAsText(iStatus));
	}

	internal void ShowWorkflowStatusField()
	{
		if (ParentList != null)
		{
			ParentList.ShowWorkflowStatusField(ParentAssociation, ItemId);
		}
	}

	private Guid retrieveSchemaGuid(SPWorkflowCollection.Schema schemaIndex)
	{
		return SPUtility.ObjectToGuid(retrieveSchema(schemaIndex));
	}

	private DateTime retrieveSchemaDateTime(SPWorkflowCollection.Schema schemaIndex)
	{
		return SPUtility.CreateDateTimeFromSqlString((string)retrieveSchema(schemaIndex));
	}

	private object retrieveSchema(SPWorkflowCollection.Schema schemaIndex)
	{
		m_createdProp[(int)schemaIndex] = true;
		if (!m_bDataInitialized)
		{
			FetchData();
		}
		if (m_arrData == null)
		{
			throw new ArgumentNullException();
		}
		return m_arrData[(uint)schemaIndex, m_index];
	}

	internal int GetReservedItemId(SPList list, Guid taskId, bool createNew)
	{
		if (taskId == Guid.Empty || list == null)
		{
			throw new ArgumentNullException();
		}
		if (m_lastReservedItemId == null)
		{
			m_lastReservedItemId = new HybridDictionary(1);
		}
		if (m_lastReservedItemId[taskId] == null)
		{
			if (!createNew)
			{
				return -1;
			}
			m_lastReservedItemId.Add(taskId, list.ReserveListItemId());
		}
		return (int)m_lastReservedItemId[taskId];
	}

	internal int GetReservedItemId(SPList list, Guid taskId)
	{
		return GetReservedItemId(list, taskId, createNew: true);
	}

	public void CreateHistoryEvent(int eventId, object groupId, SPMember user, string outcome, string description, string otherData)
	{
		CreateHistoryEvent(eventId, groupId, user, TimeSpan.MinValue, outcome, description, otherData);
	}

	public void CreateHistoryDurationEvent(int eventId, object groupId, SPMember user, TimeSpan duration, string outcome, string description, string otherData)
	{
		CreateHistoryEvent(eventId, groupId, user, duration, outcome, description, otherData);
	}

	internal void CreateHistoryEvent(int eventId, object groupId, SPMember user, TimeSpan duration, string outcome, string description, string otherData)
	{
		SPList historyList = HistoryList;
		if (historyList == null || historyList.BaseTemplate != SPListTemplateType.WorkflowHistory)
		{
			ULSEvent.eventULS5636.Send(SPResource.GetString("NoHistoryListLog", HistoryListId, InstanceId));
			throw new SPException(SPResource.GetString("HistoryListNotFound"));
		}
		int userId = user?.ID ?? ParentWeb.CurrentUser.ID;
		CreateHistoryEvent(InstanceId, AssociationId, ParentAssociation.BaseId, historyList, eventId, groupId, ListId, ItemId, MeetingWorkspaceInstanceId, userId, duration, outcome, description, otherData);
	}

	public static void CreateHistoryEvent(SPWeb web, Guid workflowId, int eventId, SPMember user, TimeSpan duration, string outcome, string description, string otherData)
	{
		SPWorkflow sPWorkflow = SPGlobal.WorkflowManager.FetchRunningInstance(workflowId);
		if (sPWorkflow == null)
		{
			sPWorkflow = new SPWorkflow(web, workflowId);
		}
		int userId = user?.ID ?? web.CurrentUser.ID;
		CreateHistoryEvent(workflowId, sPWorkflow.AssociationId, sPWorkflow.ParentAssociation.BaseId, sPWorkflow.HistoryList, eventId, null, sPWorkflow.ListId, sPWorkflow.ItemId, sPWorkflow.MeetingWorkspaceInstanceId, userId, duration, outcome, description, otherData);
	}

	internal static void CreateHistoryEvent(Guid instanceId, Guid templateId, Guid baseTemplateId, SPList historyList, int eventId, object groupId, Guid listId, int itemId, string mwsInstanceId, int userId, TimeSpan duration, string outcome, string description, string otherData)
	{
		SPListItem sPListItem = CreateHistoryEventBatchable(instanceId, templateId, baseTemplateId, historyList, eventId, groupId, listId, itemId, mwsInstanceId, userId, duration, outcome, description, otherData);
		sPListItem.Update();
	}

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
			uint num2 = (uint)((double)historyList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation * 0.8);
			if (historyList.ItemCount > num2 && historyList.FieldIndexes.GetFieldIndexById(SPBuiltInFieldId.WorkflowInstance, bThrowException: false) == null)
			{
				bool bCreated = false;
				lock (SPWorkflowManager.LockObjects.ObjForString("HistList" + historyList.ID.ToString(), out bCreated))
				{
					if (bCreated)
					{
						try
						{
							historyList.FieldIndexes.Add(historyList.Fields[SPBuiltInFieldId.WorkflowInstance]);
							historyList.Update();
						}
						catch (SPException ex)
						{
							if (ex.ErrorCode != -2130575305)
							{
								ULS.SendTraceTag(1719087217u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Unknown exception adding a FieldIndex to the history list {0} for workflow {1}: {2}", historyList.ID.ToString(), instanceId.ToString(), ex.Message.ToString());
							}
							historyList.FieldIndexes.Undirty();
							historyList.DirtyProps();
						}
					}
					else
					{
						historyList.FieldIndexes.Undirty();
						historyList.DirtyProps();
					}
				}
			}
		}
		SPListItem sPListItem = historyList.AddItem();
		sPListItem[SPBuiltInFieldId.WorkflowInstance] = instanceId.ToString("B", CultureInfo.InvariantCulture);
		sPListItem[SPBuiltInFieldId.WorkflowAssociation] = templateId.ToString("B", CultureInfo.InvariantCulture);
		sPListItem[SPBuiltInFieldId.WorkflowTemplate] = baseTemplateId.ToString("B", CultureInfo.InvariantCulture);
		sPListItem[SPBuiltInFieldId.List] = listId.ToString("B", CultureInfo.InvariantCulture);
		sPListItem[SPBuiltInFieldId.Item] = itemId.ToString(CultureInfo.InvariantCulture);
		if (userId > 0)
		{
			sPListItem[SPBuiltInFieldId.User] = userId;
		}
		sPListItem[SPBuiltInFieldId.Occurred] = historyList.ParentWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		sPListItem[SPBuiltInFieldId.Event] = eventId.ToString(CultureInfo.InvariantCulture);
		sPListItem[SPBuiltInFieldId.Group] = num.ToString(CultureInfo.InvariantCulture);
		outcome = TruncateString(outcome, 255);
		sPListItem[SPBuiltInFieldId.Outcome] = outcome;
		description = TruncateString(description, 255);
		sPListItem[SPBuiltInFieldId.DLC_Description] = description;
		if (!string.IsNullOrEmpty(mwsInstanceId))
		{
			sPListItem[SPBuiltInFieldId.InstanceID] = mwsInstanceId;
		}
		if (duration != TimeSpan.MinValue)
		{
			sPListItem[SPBuiltInFieldId.Duration] = duration.Ticks;
		}
		sPListItem[SPBuiltInFieldId.Data] = otherData;
		return sPListItem;
	}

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

	private void FetchData()
	{
		try
		{
			m_bDataInitialized = true;
			SPList list = m_list;
			SPWeb parentWeb = ParentWeb;
			int num = ((m_item != null) ? Convert.ToInt32(m_item.ID) : (-1));
			string text = null;
			if (m_instanceIdToRetrieve == Guid.Empty || parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			SPRequest request = parentWeb.Request;
			uint pdwColCount = 0u;
			uint pdwRowCount = 0u;
			object pvarDataSet = null;
			if (list != null)
			{
				text = list.InternalName;
				SPSecurity.SetListInHttpContext(HttpContext.Current, text);
			}
			if (m_bCanFetchInstanceData)
			{
				int pHasInstanceData = 0;
				request.GetListItemWorkflowAsSafeArrayAndLock(parentWeb.Url, text, num, m_instanceIdToRetrieve, out pdwColCount, out pdwRowCount, out pvarDataSet, out pHasInstanceData);
				m_bHasInstanceData = pHasInstanceData != 0;
			}
			else
			{
				m_bHasInstanceData = false;
				Guid pGuidTemplateId = Guid.Empty;
				request.GetListItemWorkflowsAsSafeArray(parentWeb.Url, text, num, ref m_instanceIdToRetrieve, ref pGuidTemplateId, 4095, 0, 1, 0, out pdwColCount, out pdwRowCount, out pvarDataSet);
			}
			if (pvarDataSet != null)
			{
				m_arrData = (object[,])pvarDataSet;
				m_index = 0u;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946303794u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "SPWorkflow.FetchData: {0}", ex.ToString());
			throw;
		}
	}

	internal void MakeDirty()
	{
		m_bDataInitialized = false;
		m_createIStatus = false;
		m_modifications = null;
		m_createdProp[31] = false;
		m_createdProp[32] = false;
		m_createdProp[33] = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public int CompareTo(SPWorkflow wf)
	{
		return InstanceId.CompareTo(wf.InstanceId);
	}

	internal void DirtyEventReceivers()
	{
		if (ParentList != null)
		{
			ParentList.Lists.SetListsStateAsDirty();
		}
		if (this.OnDirtyEventReceivers != null)
		{
			this.OnDirtyEventReceivers();
		}
	}
}
