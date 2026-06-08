using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWorkItemCollection : SPBaseCollection
{
	internal enum Schema
	{
		DeliveryDate,
		Type,
		SubType,
		Id,
		SiteId,
		ParentId,
		ItemId,
		BatchId,
		ItemGuid,
		WebId,
		UserId,
		Created,
		BinaryPayload,
		TextPayload,
		InternalState,
		ProcessingId,
		Max
	}

	private bool m_bDataInitialized;

	private bool m_bDelayedUpdate;

	private uint m_dwCount;

	private uint m_dwOffset;

	private object[,] m_arrData;

	private SPContentDatabase m_contentDatabase;

	private SPSite m_parentSite;

	private SPWeb m_parentWeb;

	private SPList m_parentList;

	private ISPWorkItemHost m_host;

	private Guid m_workItemType;

	private Guid m_parentId;

	private Guid m_processingId;

	private Guid m_defaultBatchId;

	private bool m_getAllWorkItems;

	private int m_ProcessingBatchSize = 100;

	private int m_ProcessingThrottle;

	private static Guid UseSiteIdInRevertAllInProgressWorkItems = new Guid("8e2bbd56-d3fa-4601-b5e4-bd959c0e1a6e");

	private bool m_getWorkItemsForUser;

	private int m_userId;

	private bool m_getWorkItemsWithPayload;

	private Guid m_subType;

	private string m_textPayload;

	private bool m_bgetFutureWorkItems;

	private HybridDictionary m_workItemDict;

	public SPContentDatabase ContentDatabase => m_contentDatabase;

	public int ProcessingBatchSize
	{
		get
		{
			return m_ProcessingBatchSize;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryBatchSize"));
			}
			m_ProcessingBatchSize = value;
		}
	}

	public int ProcessingThrottle
	{
		get
		{
			return m_ProcessingThrottle;
		}
		set
		{
			if (value < -1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryThrottle"));
			}
			m_ProcessingThrottle = value;
		}
	}

	public SPWeb ParentWeb => m_parentWeb;

	public SPList ParentList => m_parentList;

	internal ISPWorkItemHost Host => m_host;

	public Guid WorkItemType => m_workItemType;

	public Guid ParentId => m_parentId;

	internal Guid ProcessingId => m_processingId;

	internal Guid DefaultBatchId
	{
		get
		{
			return m_defaultBatchId;
		}
		set
		{
			m_defaultBatchId = value;
		}
	}

	internal bool GetAllWorkItems
	{
		get
		{
			return m_getAllWorkItems;
		}
		set
		{
			m_getAllWorkItems = value;
		}
	}

	public bool MustGetAllWorkItems
	{
		get
		{
			return m_getAllWorkItems;
		}
		set
		{
			m_getAllWorkItems = value;
		}
	}

	public SPWorkItem this[int index]
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			if (index >= 0 && index < m_dwCount && m_dwCount != 0)
			{
				return new SPWorkItem(this, m_arrData, (uint)index + m_dwOffset);
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public SPWorkItem this[Guid workItemId]
	{
		get
		{
			if (IsDirty)
			{
				SPWorkItem sPWorkItem = null;
				if (m_workItemDict == null)
				{
					m_workItemDict = new HybridDictionary();
				}
				else if (m_workItemDict.Contains(workItemId))
				{
					sPWorkItem = (SPWorkItem)m_workItemDict[workItemId];
				}
				if (sPWorkItem == null)
				{
					sPWorkItem = new SPWorkItem(this, workItemId);
					try
					{
						workItemId = sPWorkItem.Id;
						m_workItemDict.Add(workItemId, sPWorkItem);
					}
					catch
					{
					}
				}
			}
			if (m_workItemDict == null)
			{
				m_workItemDict = new HybridDictionary();
				{
					IEnumerator enumerator = GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SPWorkItem sPWorkItem2 = (SPWorkItem)enumerator.Current;
							m_workItemDict.Add(sPWorkItem2.Id, sPWorkItem2);
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
			}
			return (SPWorkItem)m_workItemDict[workItemId];
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			return (int)m_dwCount;
		}
	}

	internal override bool IsDirty
	{
		get
		{
			if (m_bDataInitialized)
			{
				if (m_bDelayedUpdate)
				{
					return !base.InDelayedUpdate;
				}
				return false;
			}
			return true;
		}
	}

	internal override bool DelayDirtyUpdate => true;

	internal SPWorkItemCollection(ISPWorkItemHost host, SPWeb parentWeb, SPList parentList, Guid workItemType, Guid parentId)
	{
		if (host == null)
		{
			host = this as ISPWorkItemHost;
		}
		if (host == null || (parentWeb == null && parentList == null) || workItemType == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		if (parentWeb == null)
		{
			parentWeb = parentList.ParentWeb;
		}
		m_parentSite = parentWeb.Site;
		m_parentWeb = parentWeb;
		m_parentList = parentList;
		m_host = host;
		m_workItemType = workItemType;
		m_parentId = parentId;
		m_processingId = Guid.NewGuid();
		m_defaultBatchId = Guid.Empty;
		m_bgetFutureWorkItems = false;
	}

	internal SPWorkItemCollection(SPSite site, Guid workItemType, Guid processingId, int userId, Guid subType, string textPayload, object[,] workItemData, int colCount, int rowCount)
		: this(site, workItemType, userId, subTypeHasValue: true, subType, textPayload, getFutureWorkItems: true)
	{
		if (workItemData == null)
		{
			throw new ArgumentNullException("workItemData");
		}
		m_arrData = workItemData;
		m_dwCount = (uint)rowCount;
		m_processingId = processingId;
		m_bDataInitialized = true;
	}

	public SPWorkItemCollection(SPSite site, Guid workItemType)
		: this(site, workItemType, null, subTypeHasValue: false, Guid.Empty, null, getFutureWorkItems: false)
	{
	}

	public SPWorkItemCollection(SPSite site, Guid workItemType, int userId)
		: this(site, workItemType, userId, subTypeHasValue: false, Guid.Empty, null, getFutureWorkItems: false)
	{
	}

	public SPWorkItemCollection(SPSite site, Guid workItemType, int userId, Guid subType, string textPayload)
		: this(site, workItemType, userId, subTypeHasValue: true, subType, textPayload, getFutureWorkItems: false)
	{
	}

	public SPWorkItemCollection(SPSite site, Guid workItemType, int userId, Guid subType, string textPayload, bool getFutureWorkItems)
		: this(site, workItemType, userId, subTypeHasValue: true, subType, textPayload, getFutureWorkItems)
	{
	}

	private SPWorkItemCollection(SPSite site, Guid workItemType, int? userId, bool subTypeHasValue, Guid subType, string textPayload, bool getFutureWorkItems)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (userId.HasValue && userId.Value < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		m_parentSite = site;
		m_contentDatabase = site.ContentDatabase;
		m_host = site;
		m_workItemType = workItemType;
		m_parentId = Guid.Empty;
		m_processingId = Guid.NewGuid();
		m_defaultBatchId = Guid.Empty;
		m_bgetFutureWorkItems = getFutureWorkItems;
		if (!userId.HasValue)
		{
			return;
		}
		m_userId = userId.Value;
		m_getWorkItemsForUser = true;
		if (subTypeHasValue && !string.IsNullOrEmpty(textPayload))
		{
			if (!m_contentDatabase.SupportsGetWorkItemsWithPayload)
			{
				throw new NotSupportedException("GetWorkItemsWithPayload not supported by this DB")
				{
					Data = { 
					{
						(object)"GetWorkItemsWithPayloadNotSupported",
						(object)true
					} }
				};
			}
			m_getWorkItemsWithPayload = true;
			m_subType = subType;
			m_textPayload = textPayload;
		}
	}

	public SPWorkItemCollection(SPContentDatabase db, Guid workItemType)
	{
		if ((object)db == null)
		{
			throw new ArgumentNullException("db");
		}
		m_contentDatabase = db;
		m_host = db;
		m_workItemType = workItemType;
		m_parentId = Guid.Empty;
		m_processingId = Guid.NewGuid();
		m_defaultBatchId = Guid.Empty;
	}

	public SPWorkItemCollection SubCollection(SPSite site, SPWeb web, uint offset, uint maxIndex)
	{
		if (offset >= Count || offset >= maxIndex)
		{
			throw new ArgumentOutOfRangeException();
		}
		SPWorkItemCollection sPWorkItemCollection = (SPWorkItemCollection)MemberwiseClone();
		sPWorkItemCollection.m_parentSite = site;
		sPWorkItemCollection.m_parentWeb = web;
		sPWorkItemCollection.m_dwOffset = offset;
		sPWorkItemCollection.m_dwCount = maxIndex - offset;
		return sPWorkItemCollection;
	}

	internal SPWorkItem Add(DateTime deliveryDate, Guid workItemId, Guid workItemSubType, int itemId, Guid batchId, Guid itemGuid, bool rememberWebId, int userId, byte[] binaryPayload, string textPayload, bool inProgress)
	{
		return Add(deliveryDate, workItemId, workItemSubType, itemId, batchId, itemGuid, rememberWebId, userId, binaryPayload, textPayload, inProgress, autoDeleteOldUnprocessedEvents: false);
	}

	internal SPWorkItem Add(DateTime deliveryDate, Guid workItemId, Guid workItemSubType, int itemId, Guid batchId, Guid itemGuid, bool rememberWebId, int userId, byte[] binaryPayload, string textPayload, bool inProgress, bool autoDeleteOldUnprocessedEvents)
	{
		SPList parentList = ParentList;
		SPWeb parentWeb = ParentWeb;
		if (parentWeb == null && parentList != null)
		{
			parentWeb = parentList.ParentWeb;
		}
		if (parentWeb == null)
		{
			throw new ArgumentNullException();
		}
		SPRequest request = parentWeb.Request;
		if (parentList != null)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
		}
		if (inProgress && m_processingId == Guid.Empty)
		{
			m_processingId = Guid.NewGuid();
		}
		request.AddWorkItem(parentWeb.Url, ref workItemId, ref deliveryDate, WorkItemType, workItemSubType, ParentId, ref itemId, rememberWebId, ref itemGuid, ref batchId, userId, binaryPayload, textPayload, inProgress ? m_processingId : Guid.Empty, autoDeleteOldUnprocessedEvents);
		MakeDirty();
		return this[workItemId];
	}

	private void FetchData()
	{
		MakeDirty();
		m_bDataInitialized = true;
		uint columnCount = 0u;
		uint rowCount = 0u;
		object variantWorkItems = null;
		if (m_getWorkItemsForUser && m_getWorkItemsWithPayload)
		{
			Host.GetWorkItemsWithPayload(this, m_userId, m_subType, m_textPayload, m_bgetFutureWorkItems, out columnCount, out rowCount, out variantWorkItems);
		}
		else if (m_getWorkItemsForUser)
		{
			Host.GetWorkItemsForUser(this, m_userId, out columnCount, out rowCount, out variantWorkItems);
		}
		else
		{
			Host.GetWorkItems(this, out columnCount, out rowCount, out variantWorkItems);
		}
		if (variantWorkItems != null && rowCount != 0)
		{
			m_arrData = (object[,])variantWorkItems;
			m_dwCount = rowCount;
		}
		else
		{
			m_arrData = null;
			m_dwCount = 0u;
		}
	}

	internal void GetWorkItem(Guid workItemIdToFetch, out uint columnCount, out uint rowCount, out object variantWorkItems)
	{
		columnCount = 0u;
		rowCount = 0u;
		variantWorkItems = null;
		try
		{
			SPList parentList = ParentList;
			SPWeb parentWeb = ParentWeb;
			if (parentWeb == null && parentList != null)
			{
				parentWeb = parentList.ParentWeb;
			}
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			SPRequest request = parentWeb.Request;
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			request.GetWorkItemAsSafeArray(parentWeb.Url, workItemIdToFetch, out columnCount, out rowCount, out variantWorkItems);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}

	public void UpdateWorkItem(Guid workItemId, DateTime deliveryDate, byte[] binaryPayload, string textPayload)
	{
		try
		{
			UpdateWorkItemNoCatch(workItemId, deliveryDate, binaryPayload, textPayload);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}

	internal void UpdateWorkItemNoCatch(Guid workItemId, DateTime deliveryDate, byte[] binaryPayload, string textPayload)
	{
		SPList parentList = ParentList;
		SPWeb parentWeb = ParentWeb;
		SPWorkItem sPWorkItem = null;
		if (parentWeb == null && parentList != null)
		{
			parentWeb = parentList.ParentWeb;
		}
		if (parentWeb != null)
		{
			SPRequest request = parentWeb.Request;
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			request.UpdateWorkItem(parentWeb.Url, workItemId, ref deliveryDate, binaryPayload, textPayload, ProcessingId);
		}
		else
		{
			if (ContentDatabase != null)
			{
				sPWorkItem = this[workItemId];
			}
			if (sPWorkItem == null)
			{
				throw new ArgumentNullException();
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateWorkItem(workItemId, sPWorkItem.SiteId, (deliveryDate == DateTime.MinValue) ? ((DateTime?)null) : new DateTime?(deliveryDate), binaryPayload, textPayload, ProcessingId, false);
			ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		MakeDirty();
	}

	internal void DeleteWorkItem(Guid siteId, Guid workItemId)
	{
		if (ContentDatabase == null)
		{
			DeleteWorkItem(workItemId);
			return;
		}
		try
		{
			DeleteWorkItemFromDB(siteId, workItemId);
			MakeDirty();
			if (base.InDelayedUpdate && Contains(workItemId))
			{
				m_workItemDict.Remove(workItemId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596790u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}

	internal void DeleteWorkItemNoCatch(Guid siteId, Guid workItemId)
	{
		if (ContentDatabase == null)
		{
			DeleteWorkItemNoCatch(workItemId);
			return;
		}
		DeleteWorkItemFromDB(siteId, workItemId);
		MakeDirty();
		if (base.InDelayedUpdate && Contains(workItemId))
		{
			m_workItemDict.Remove(workItemId);
		}
	}

	private void DeleteWorkItemFromDB(Guid siteId, Guid workItemId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DropWorkItem(siteId, workItemId);
		ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	public void DeleteWorkItem(Guid workItemId)
	{
		SPRequest sPRequest = null;
		SPWorkItem sPWorkItem = null;
		if (m_parentWeb != null && m_parentWeb.HasRequest)
		{
			sPRequest = m_parentWeb.Request;
		}
		if (sPRequest == null && m_parentSite != null)
		{
			sPRequest = m_parentSite.Request;
		}
		if (sPRequest == null)
		{
			if (ContentDatabase != null)
			{
				sPWorkItem = this[workItemId];
			}
			if (sPWorkItem == null)
			{
				throw new ArgumentNullException("workItemId");
			}
		}
		try
		{
			if (sPRequest != null)
			{
				sPRequest.DeleteWorkItem(m_parentSite.Url, workItemId);
			}
			else
			{
				DeleteWorkItemFromDB(sPWorkItem.SiteId, workItemId);
			}
			MakeDirty();
			if (base.InDelayedUpdate && Contains(workItemId))
			{
				m_workItemDict.Remove(workItemId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}

	internal void DeleteWorkItemNoCatch(Guid workItemId)
	{
		SPRequest sPRequest = null;
		SPWorkItem sPWorkItem = null;
		if (m_parentWeb != null && m_parentWeb.HasRequest)
		{
			sPRequest = m_parentWeb.Request;
		}
		if (sPRequest == null && m_parentSite != null)
		{
			sPRequest = m_parentSite.Request;
		}
		if (sPRequest == null)
		{
			if (ContentDatabase != null)
			{
				sPWorkItem = this[workItemId];
			}
			if (sPWorkItem == null)
			{
				throw new ArgumentNullException("workItemId");
			}
		}
		if (sPRequest != null)
		{
			sPRequest.DeleteWorkItem(m_parentSite.Url, workItemId);
		}
		else
		{
			DeleteWorkItemFromDB(sPWorkItem.SiteId, workItemId);
		}
		MakeDirty();
		if (base.InDelayedUpdate && Contains(workItemId))
		{
			m_workItemDict.Remove(workItemId);
		}
	}

	public void CompleteInProgressWorkItems(Guid parentId, Guid typeId, Guid batchId)
	{
		if (ProcessingId != Guid.Empty && m_parentSite != null)
		{
			try
			{
				SPRequest request = m_parentSite.Request;
				request.CompleteInProgressWorkItems(ProcessingId, m_parentSite.Url, ref parentId, ref typeId, ref batchId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596792u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
		}
	}

	public void RevertInProgressWorkItem(Guid workItemId)
	{
		if (ProcessingId != Guid.Empty && m_parentSite != null)
		{
			try
			{
				SPRequest request = m_parentSite.Request;
				request.RevertInProgressWorkItem(ProcessingId, m_parentSite.Url, workItemId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
		}
	}

	public bool RevertInProgressWorkItems(Guid processingMachineId, Guid parentId, Guid typeId, Guid batchId, bool bRevertAll)
	{
		bool pAnyRemaining = false;
		if (ProcessingId != Guid.Empty && m_parentSite != null)
		{
			try
			{
				SPRequest request = m_parentSite.Request;
				Guid pProcessingId = ProcessingId;
				request.RevertInProgressWorkItems(ref pProcessingId, ref processingMachineId, m_parentSite.Url, ref parentId, ref typeId, ref batchId, bRevertAll, out pAnyRemaining);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596794u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			finally
			{
				MakeDirty();
			}
		}
		return pAnyRemaining;
	}

	internal bool RevertAllInProgressWorkItems(SPContentDatabase db, Guid workItemTypeId)
	{
		bool result = false;
		bool value = !SPKillSwitch.IsActivated(UseSiteIdInRevertAllInProgressWorkItems, "4/13/2016", "UseSiteIdInRevertAllInProgressWorkItems");
		if (ProcessingId != Guid.Empty)
		{
			try
			{
				_ = ProcessingId;
				SqlParameter AnyRemaining;
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RevertInProgressWorkItems(ProcessingId, null, null, null, workItemTypeId, null, out AnyRemaining, value);
				if (!ContentDatabase.SupportsAvoidTableScanOfScheduledWorkItems)
				{
					SqlParameterCollection parameters = sPSqlCommand.Parameters;
					if (parameters.Contains("@AvoidTableScanOfScheduledWorkItems"))
					{
						parameters.RemoveAt("@AvoidTableScanOfScheduledWorkItems");
					}
				}
				db.SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (!DBNull.Value.Equals(AnyRemaining.Value))
				{
					result = (int)AnyRemaining.Value != 0;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596976u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			finally
			{
				MakeDirty();
			}
		}
		return result;
	}

	public void DeleteInProgressWorkItems(Guid parentId, Guid typeId, Guid batchId)
	{
		if (!(ProcessingId != Guid.Empty) || m_parentSite == null)
		{
			return;
		}
		try
		{
			SPRequest request = m_parentSite.Request;
			request.DeleteInProgressWorkItems(ProcessingId, m_parentSite.Url, ref parentId, ref typeId, ref batchId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
		finally
		{
			MakeDirty();
		}
	}

	internal bool Contains(Guid workItemId)
	{
		bool result = false;
		try
		{
			if (this[workItemId] != null)
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (!m_bDataInitialized)
		{
			FetchData();
		}
	}

	internal void MakeDirty()
	{
		if (base.InDelayedUpdate)
		{
			m_bDelayedUpdate = true;
			return;
		}
		m_bDataInitialized = false;
		m_bDelayedUpdate = false;
		m_workItemDict = null;
		m_dwCount = 0u;
		m_dwOffset = 0u;
		m_arrData = null;
	}

	internal override void ClearDirtyUpdate()
	{
		MakeDirty();
	}

	public void CopyTo(SPWorkItem[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	public static int GetWorkItemCount(SPContentDatabase contentDb, Guid workItemTypeId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWorkItemCountForType(workItemTypeId);
		contentDb.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue;
	}

	public static bool DoesUserHaveWorkItems(int userId, SPContentDatabase contentDb, params Guid[] workItemTypes)
	{
		IList<Guid> existingWorkItemTypes;
		return DoesUserHaveWorkItems(userId, Guid.Empty, contentDb, out existingWorkItemTypes, workItemTypes);
	}

	public static bool DoesUserHaveWorkItems(int userId, Guid siteId, SPContentDatabase contentDb, params Guid[] workItemTypes)
	{
		IList<Guid> existingWorkItemTypes;
		return DoesUserHaveWorkItems(userId, siteId, contentDb, out existingWorkItemTypes, workItemTypes);
	}

	public static bool DoesUserHaveWorkItems(int userId, SPContentDatabase contentDb, out IList<Guid> existingWorkItemTypes, params Guid[] workItemTypes)
	{
		return DoesUserHaveWorkItems(userId, Guid.Empty, contentDb, out existingWorkItemTypes, workItemTypes);
	}

	public static bool DoesUserHaveWorkItems(int userId, Guid siteId, SPContentDatabase contentDb, out IList<Guid> existingWorkItemTypes, params Guid[] workItemTypes)
	{
		if (workItemTypes == null)
		{
			throw new ArgumentNullException("workItemTypes");
		}
		if (workItemTypes.Length < 1 || workItemTypes.Length > 5)
		{
			throw new ArgumentException(null, "workItemTypes");
		}
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		bool result = false;
		existingWorkItemTypes = new List<Guid>();
		Guid[] array = new Guid[5];
		for (int i = 0; i < workItemTypes.Length; i++)
		{
			ref Guid reference = ref array[i];
			reference = workItemTypes[i];
		}
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DoesUserHaveWorkItemInTypes(userId, array[0], array[1], array[2], array[3], array[4], siteId))
		{
			if (!contentDb.SupportsSiteIdInWorkItemsSProc || siteId == Guid.Empty)
			{
				sPSqlCommand.Parameters.RemoveAt("@SiteId");
			}
			if (contentDb.SupportsGetRunnableWorkItemsForUser)
			{
				using SqlDataReader sqlDataReader = contentDb.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					result = true;
					existingWorkItemTypes.Add(sqlDataReader.GetGuid(0));
				}
			}
			else
			{
				contentDb.SqlSession.ExecuteNonQuery(sPSqlCommand);
				int returnValue = sPSqlCommand.ReturnValue;
				result = returnValue != 0;
			}
		}
		return result;
	}

	public static bool DoesWorkItemWithPayloadExist(SPContentDatabase contentDb, Guid siteId, Guid parentId, bool hasUserId, int userId, Guid subType, string textPayload, out Guid existingWorkItemType, params Guid[] workItemTypes)
	{
		if (null == contentDb)
		{
			throw new ArgumentNullException("contentDb");
		}
		if (workItemTypes == null)
		{
			throw new ArgumentNullException("workItemTypes");
		}
		if (workItemTypes.Length < 1 || workItemTypes.Length > 3)
		{
			throw new ArgumentOutOfRangeException("workItemTypes");
		}
		if (workItemTypes.Length != 3)
		{
			ULS.SendTraceTag(7394144u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "workItemTypes length is unusual: {0} for payload {1}", workItemTypes.Length, textPayload);
		}
		if (hasUserId && userId < 0)
		{
			throw new ArgumentOutOfRangeException("userId");
		}
		if (string.IsNullOrEmpty(textPayload))
		{
			throw new ArgumentNullException("textPayload");
		}
		if (!contentDb.SupportsGetWorkItemsWithPayload)
		{
			throw new NotSupportedException("GetWorkItemWithPayload not supported by this content DB yet");
		}
		bool result = false;
		existingWorkItemType = Guid.Empty;
		ULS.SendTraceTag(7394145u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HasWorkItemWithPayload being called for text payload: {0}", textPayload);
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_HasWorkItemWithPayload(siteId, parentId, (workItemTypes.Length > 0) ? workItemTypes[0] : Guid.Empty, (workItemTypes.Length > 1) ? workItemTypes[1] : Guid.Empty, (workItemTypes.Length > 2) ? workItemTypes[2] : Guid.Empty, hasUserId ? new int?(userId) : ((int?)null), subType, textPayload))
		{
			using SqlDataReader sqlDataReader = contentDb.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				result = true;
				existingWorkItemType = sqlDataReader.GetGuid(0);
				ULS.SendTraceTag(7394146u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HasWorkItemWithPayload found one workitem of type {0} for payload {1}", existingWorkItemType, textPayload);
			}
			else
			{
				ULS.SendTraceTag(7394147u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HasWorkItemWithPayload found no workitems for payload {1}", textPayload);
			}
		}
		return result;
	}

	internal static int DropWorkItemByItemGuid(SPContentDatabase contentDb, Guid siteId, Guid parentId, Guid workItemType, Guid itemGuid)
	{
		if (contentDb == null)
		{
			throw new ArgumentNullException("contentDb");
		}
		if (siteId == Guid.Empty)
		{
			throw new ArgumentNullException("siteId");
		}
		if (parentId == Guid.Empty)
		{
			throw new ArgumentNullException("parentId");
		}
		if (workItemType == Guid.Empty)
		{
			throw new ArgumentNullException("workItemType");
		}
		if (itemGuid == Guid.Empty)
		{
			throw new ArgumentNullException("itemGuid");
		}
		if (!contentDb.SupportsDropWorkItemByItemGuid)
		{
			throw new NotSupportedException("DropWorkItemByItemGuid sp is not supported by this content DB yet");
		}
		try
		{
			ULS.SendTraceTag(36234390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "DropWorkItemByItemGuid being called for item guid: {0}", itemGuid);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DropWorkItemByItemGuid(siteId, parentId, workItemType, itemGuid.ToByteArray());
			contentDb.SqlSession.ExecuteNonQuery(sPSqlCommand);
			return sPSqlCommand.ReturnValue;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36234391u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", ex.Message);
			throw;
		}
	}
}
