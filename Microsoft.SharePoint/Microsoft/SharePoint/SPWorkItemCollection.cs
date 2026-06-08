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

namespace Microsoft.SharePoint
{
	// Token: 0x02001751 RID: 5969
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWorkItemCollection : SPBaseCollection
	{
		// Token: 0x0600F728 RID: 63272 RVA: 0x00607414 File Offset: 0x00605614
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
			this.m_parentSite = parentWeb.Site;
			this.m_parentWeb = parentWeb;
			this.m_parentList = parentList;
			this.m_host = host;
			this.m_workItemType = workItemType;
			this.m_parentId = parentId;
			this.m_processingId = Guid.NewGuid();
			this.m_defaultBatchId = Guid.Empty;
			this.m_bgetFutureWorkItems = false;
		}

		// Token: 0x0600F729 RID: 63273 RVA: 0x006074B0 File Offset: 0x006056B0
		internal SPWorkItemCollection(SPSite site, Guid workItemType, Guid processingId, int userId, Guid subType, string textPayload, object[,] workItemData, int colCount, int rowCount)
			: this(site, workItemType, new int?(userId), true, subType, textPayload, true)
		{
			if (workItemData == null)
			{
				throw new ArgumentNullException("workItemData");
			}
			this.m_arrData = workItemData;
			this.m_dwCount = (uint)rowCount;
			this.m_processingId = processingId;
			this.m_bDataInitialized = true;
		}

		// Token: 0x0600F72A RID: 63274 RVA: 0x00607500 File Offset: 0x00605700
		public SPWorkItemCollection(SPSite site, Guid workItemType)
			: this(site, workItemType, null, false, Guid.Empty, null, false)
		{
		}

		// Token: 0x0600F72B RID: 63275 RVA: 0x00607526 File Offset: 0x00605726
		public SPWorkItemCollection(SPSite site, Guid workItemType, int userId)
			: this(site, workItemType, new int?(userId), false, Guid.Empty, null, false)
		{
		}

		// Token: 0x0600F72C RID: 63276 RVA: 0x0060753E File Offset: 0x0060573E
		public SPWorkItemCollection(SPSite site, Guid workItemType, int userId, Guid subType, string textPayload)
			: this(site, workItemType, new int?(userId), true, subType, textPayload, false)
		{
		}

		// Token: 0x0600F72D RID: 63277 RVA: 0x00607554 File Offset: 0x00605754
		public SPWorkItemCollection(SPSite site, Guid workItemType, int userId, Guid subType, string textPayload, bool getFutureWorkItems)
			: this(site, workItemType, new int?(userId), true, subType, textPayload, getFutureWorkItems)
		{
		}

		// Token: 0x0600F72E RID: 63278 RVA: 0x0060756C File Offset: 0x0060576C
		private SPWorkItemCollection(SPSite site, Guid workItemType, int? userId, bool subTypeHasValue, Guid subType, string textPayload, bool getFutureWorkItems)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (userId != null && userId.Value < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			this.m_parentSite = site;
			this.m_contentDatabase = site.ContentDatabase;
			this.m_host = site;
			this.m_workItemType = workItemType;
			this.m_parentId = Guid.Empty;
			this.m_processingId = Guid.NewGuid();
			this.m_defaultBatchId = Guid.Empty;
			this.m_bgetFutureWorkItems = getFutureWorkItems;
			if (userId != null)
			{
				this.m_userId = userId.Value;
				this.m_getWorkItemsForUser = true;
				if (subTypeHasValue && !string.IsNullOrEmpty(textPayload))
				{
					if (!this.m_contentDatabase.SupportsGetWorkItemsWithPayload)
					{
						throw new NotSupportedException("GetWorkItemsWithPayload not supported by this DB")
						{
							Data = { { "GetWorkItemsWithPayloadNotSupported", true } }
						};
					}
					this.m_getWorkItemsWithPayload = true;
					this.m_subType = subType;
					this.m_textPayload = textPayload;
				}
			}
		}

		// Token: 0x0600F72F RID: 63279 RVA: 0x00607674 File Offset: 0x00605874
		public SPWorkItemCollection(SPContentDatabase db, Guid workItemType)
		{
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			this.m_contentDatabase = db;
			this.m_host = db;
			this.m_workItemType = workItemType;
			this.m_parentId = Guid.Empty;
			this.m_processingId = Guid.NewGuid();
			this.m_defaultBatchId = Guid.Empty;
		}

		// Token: 0x0600F730 RID: 63280 RVA: 0x006076D8 File Offset: 0x006058D8
		public SPWorkItemCollection SubCollection(SPSite site, SPWeb web, uint offset, uint maxIndex)
		{
			if ((ulong)offset >= (ulong)((long)this.Count) || offset >= maxIndex)
			{
				throw new ArgumentOutOfRangeException();
			}
			SPWorkItemCollection spworkItemCollection = (SPWorkItemCollection)base.MemberwiseClone();
			spworkItemCollection.m_parentSite = site;
			spworkItemCollection.m_parentWeb = web;
			spworkItemCollection.m_dwOffset = offset;
			spworkItemCollection.m_dwCount = maxIndex - offset;
			return spworkItemCollection;
		}

		// Token: 0x17004C73 RID: 19571
		// (get) Token: 0x0600F731 RID: 63281 RVA: 0x00607727 File Offset: 0x00605927
		public SPContentDatabase ContentDatabase
		{
			get
			{
				return this.m_contentDatabase;
			}
		}

		// Token: 0x17004C74 RID: 19572
		// (get) Token: 0x0600F732 RID: 63282 RVA: 0x0060772F File Offset: 0x0060592F
		// (set) Token: 0x0600F733 RID: 63283 RVA: 0x00607737 File Offset: 0x00605937
		public int ProcessingBatchSize
		{
			get
			{
				return this.m_ProcessingBatchSize;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryBatchSize", new object[0]));
				}
				this.m_ProcessingBatchSize = value;
			}
		}

		// Token: 0x17004C75 RID: 19573
		// (get) Token: 0x0600F734 RID: 63284 RVA: 0x0060775A File Offset: 0x0060595A
		// (set) Token: 0x0600F735 RID: 63285 RVA: 0x00607762 File Offset: 0x00605962
		public int ProcessingThrottle
		{
			get
			{
				return this.m_ProcessingThrottle;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryThrottle", new object[0]));
				}
				this.m_ProcessingThrottle = value;
			}
		}

		// Token: 0x17004C76 RID: 19574
		// (get) Token: 0x0600F736 RID: 63286 RVA: 0x00607785 File Offset: 0x00605985
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_parentWeb;
			}
		}

		// Token: 0x17004C77 RID: 19575
		// (get) Token: 0x0600F737 RID: 63287 RVA: 0x0060778D File Offset: 0x0060598D
		public SPList ParentList
		{
			get
			{
				return this.m_parentList;
			}
		}

		// Token: 0x17004C78 RID: 19576
		// (get) Token: 0x0600F738 RID: 63288 RVA: 0x00607795 File Offset: 0x00605995
		internal ISPWorkItemHost Host
		{
			get
			{
				return this.m_host;
			}
		}

		// Token: 0x17004C79 RID: 19577
		// (get) Token: 0x0600F739 RID: 63289 RVA: 0x0060779D File Offset: 0x0060599D
		public Guid WorkItemType
		{
			get
			{
				return this.m_workItemType;
			}
		}

		// Token: 0x17004C7A RID: 19578
		// (get) Token: 0x0600F73A RID: 63290 RVA: 0x006077A5 File Offset: 0x006059A5
		public Guid ParentId
		{
			get
			{
				return this.m_parentId;
			}
		}

		// Token: 0x17004C7B RID: 19579
		// (get) Token: 0x0600F73B RID: 63291 RVA: 0x006077AD File Offset: 0x006059AD
		internal Guid ProcessingId
		{
			get
			{
				return this.m_processingId;
			}
		}

		// Token: 0x17004C7C RID: 19580
		// (get) Token: 0x0600F73C RID: 63292 RVA: 0x006077B5 File Offset: 0x006059B5
		// (set) Token: 0x0600F73D RID: 63293 RVA: 0x006077BD File Offset: 0x006059BD
		internal Guid DefaultBatchId
		{
			get
			{
				return this.m_defaultBatchId;
			}
			set
			{
				this.m_defaultBatchId = value;
			}
		}

		// Token: 0x17004C7D RID: 19581
		// (get) Token: 0x0600F73E RID: 63294 RVA: 0x006077C6 File Offset: 0x006059C6
		// (set) Token: 0x0600F73F RID: 63295 RVA: 0x006077CE File Offset: 0x006059CE
		internal bool GetAllWorkItems
		{
			get
			{
				return this.m_getAllWorkItems;
			}
			set
			{
				this.m_getAllWorkItems = value;
			}
		}

		// Token: 0x17004C7E RID: 19582
		// (get) Token: 0x0600F740 RID: 63296 RVA: 0x006077D7 File Offset: 0x006059D7
		// (set) Token: 0x0600F741 RID: 63297 RVA: 0x006077DF File Offset: 0x006059DF
		public bool MustGetAllWorkItems
		{
			get
			{
				return this.m_getAllWorkItems;
			}
			set
			{
				this.m_getAllWorkItems = value;
			}
		}

		// Token: 0x0600F742 RID: 63298 RVA: 0x006077E8 File Offset: 0x006059E8
		internal SPWorkItem Add(DateTime deliveryDate, Guid workItemId, Guid workItemSubType, int itemId, Guid batchId, Guid itemGuid, bool rememberWebId, int userId, byte[] binaryPayload, string textPayload, bool inProgress)
		{
			return this.Add(deliveryDate, workItemId, workItemSubType, itemId, batchId, itemGuid, rememberWebId, userId, binaryPayload, textPayload, inProgress, false);
		}

		// Token: 0x0600F743 RID: 63299 RVA: 0x00607810 File Offset: 0x00605A10
		internal SPWorkItem Add(DateTime deliveryDate, Guid workItemId, Guid workItemSubType, int itemId, Guid batchId, Guid itemGuid, bool rememberWebId, int userId, byte[] binaryPayload, string textPayload, bool inProgress, bool autoDeleteOldUnprocessedEvents)
		{
			SPList parentList = this.ParentList;
			SPWeb spweb = this.ParentWeb;
			if (spweb == null && parentList != null)
			{
				spweb = parentList.ParentWeb;
			}
			if (spweb == null)
			{
				throw new ArgumentNullException();
			}
			SPRequest request = spweb.Request;
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			if (inProgress && this.m_processingId == Guid.Empty)
			{
				this.m_processingId = Guid.NewGuid();
			}
			request.AddWorkItem(spweb.Url, ref workItemId, ref deliveryDate, this.WorkItemType, workItemSubType, this.ParentId, ref itemId, rememberWebId, ref itemGuid, ref batchId, userId, binaryPayload, textPayload, inProgress ? this.m_processingId : Guid.Empty, autoDeleteOldUnprocessedEvents);
			this.MakeDirty();
			return this[workItemId];
		}

		// Token: 0x0600F744 RID: 63300 RVA: 0x006078C8 File Offset: 0x00605AC8
		private void FetchData()
		{
			this.MakeDirty();
			this.m_bDataInitialized = true;
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			if (this.m_getWorkItemsForUser && this.m_getWorkItemsWithPayload)
			{
				this.Host.GetWorkItemsWithPayload(this, this.m_userId, this.m_subType, this.m_textPayload, this.m_bgetFutureWorkItems, out num, out num2, out obj);
			}
			else if (this.m_getWorkItemsForUser)
			{
				this.Host.GetWorkItemsForUser(this, this.m_userId, out num, out num2, out obj);
			}
			else
			{
				this.Host.GetWorkItems(this, out num, out num2, out obj);
			}
			if (obj != null && num2 > 0U)
			{
				this.m_arrData = (object[,])obj;
				this.m_dwCount = num2;
				return;
			}
			this.m_arrData = null;
			this.m_dwCount = 0U;
		}

		// Token: 0x0600F745 RID: 63301 RVA: 0x00607984 File Offset: 0x00605B84
		internal void GetWorkItem(Guid workItemIdToFetch, out uint columnCount, out uint rowCount, out object variantWorkItems)
		{
			columnCount = 0U;
			rowCount = 0U;
			variantWorkItems = null;
			try
			{
				SPList parentList = this.ParentList;
				SPWeb spweb = this.ParentWeb;
				if (spweb == null && parentList != null)
				{
					spweb = parentList.ParentWeb;
				}
				if (spweb == null)
				{
					throw new ArgumentNullException();
				}
				SPRequest request = spweb.Request;
				if (parentList != null)
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				}
				request.GetWorkItemAsSafeArray(spweb.Url, workItemIdToFetch, out columnCount, out rowCount, out variantWorkItems);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600F746 RID: 63302 RVA: 0x00607A2C File Offset: 0x00605C2C
		public void UpdateWorkItem(Guid workItemId, DateTime deliveryDate, byte[] binaryPayload, string textPayload)
		{
			try
			{
				this.UpdateWorkItemNoCatch(workItemId, deliveryDate, binaryPayload, textPayload);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600F747 RID: 63303 RVA: 0x00607A80 File Offset: 0x00605C80
		internal void UpdateWorkItemNoCatch(Guid workItemId, DateTime deliveryDate, byte[] binaryPayload, string textPayload)
		{
			SPList parentList = this.ParentList;
			SPWeb spweb = this.ParentWeb;
			SPWorkItem spworkItem = null;
			if (spweb == null && parentList != null)
			{
				spweb = parentList.ParentWeb;
			}
			if (spweb != null)
			{
				SPRequest request = spweb.Request;
				if (parentList != null)
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				}
				request.UpdateWorkItem(spweb.Url, workItemId, ref deliveryDate, binaryPayload, textPayload, this.ProcessingId);
			}
			else
			{
				if (this.ContentDatabase != null)
				{
					spworkItem = this[workItemId];
				}
				if (spworkItem == null)
				{
					throw new ArgumentNullException();
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateWorkItem(new Guid?(workItemId), new Guid?(spworkItem.SiteId), (deliveryDate == DateTime.MinValue) ? null : new DateTime?(deliveryDate), binaryPayload, textPayload, new Guid?(this.ProcessingId), new bool?(false)))
				{
					this.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			this.MakeDirty();
		}

		// Token: 0x0600F748 RID: 63304 RVA: 0x00607B8C File Offset: 0x00605D8C
		internal void DeleteWorkItem(Guid siteId, Guid workItemId)
		{
			if (this.ContentDatabase == null)
			{
				this.DeleteWorkItem(workItemId);
				return;
			}
			try
			{
				this.DeleteWorkItemFromDB(siteId, workItemId);
				this.MakeDirty();
				if (base.InDelayedUpdate && this.Contains(workItemId))
				{
					this.m_workItemDict.Remove(workItemId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596790U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600F749 RID: 63305 RVA: 0x00607C1C File Offset: 0x00605E1C
		internal void DeleteWorkItemNoCatch(Guid siteId, Guid workItemId)
		{
			if (this.ContentDatabase == null)
			{
				this.DeleteWorkItemNoCatch(workItemId);
				return;
			}
			this.DeleteWorkItemFromDB(siteId, workItemId);
			this.MakeDirty();
			if (base.InDelayedUpdate && this.Contains(workItemId))
			{
				this.m_workItemDict.Remove(workItemId);
			}
		}

		// Token: 0x0600F74A RID: 63306 RVA: 0x00607C70 File Offset: 0x00605E70
		private void DeleteWorkItemFromDB(Guid siteId, Guid workItemId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DropWorkItem(new Guid?(siteId), new Guid?(workItemId)))
			{
				this.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600F74B RID: 63307 RVA: 0x00607CC4 File Offset: 0x00605EC4
		public void DeleteWorkItem(Guid workItemId)
		{
			SPRequest sprequest = null;
			SPWorkItem spworkItem = null;
			if (this.m_parentWeb != null && this.m_parentWeb.HasRequest)
			{
				sprequest = this.m_parentWeb.Request;
			}
			if (sprequest == null && this.m_parentSite != null)
			{
				sprequest = this.m_parentSite.Request;
			}
			if (sprequest == null)
			{
				if (this.ContentDatabase != null)
				{
					spworkItem = this[workItemId];
				}
				if (spworkItem == null)
				{
					throw new ArgumentNullException("workItemId");
				}
			}
			try
			{
				if (sprequest != null)
				{
					sprequest.DeleteWorkItem(this.m_parentSite.Url, workItemId);
				}
				else
				{
					this.DeleteWorkItemFromDB(spworkItem.SiteId, workItemId);
				}
				this.MakeDirty();
				if (base.InDelayedUpdate && this.Contains(workItemId))
				{
					this.m_workItemDict.Remove(workItemId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600F74C RID: 63308 RVA: 0x00607DBC File Offset: 0x00605FBC
		internal void DeleteWorkItemNoCatch(Guid workItemId)
		{
			SPRequest sprequest = null;
			SPWorkItem spworkItem = null;
			if (this.m_parentWeb != null && this.m_parentWeb.HasRequest)
			{
				sprequest = this.m_parentWeb.Request;
			}
			if (sprequest == null && this.m_parentSite != null)
			{
				sprequest = this.m_parentSite.Request;
			}
			if (sprequest == null)
			{
				if (this.ContentDatabase != null)
				{
					spworkItem = this[workItemId];
				}
				if (spworkItem == null)
				{
					throw new ArgumentNullException("workItemId");
				}
			}
			if (sprequest != null)
			{
				sprequest.DeleteWorkItem(this.m_parentSite.Url, workItemId);
			}
			else
			{
				this.DeleteWorkItemFromDB(spworkItem.SiteId, workItemId);
			}
			this.MakeDirty();
			if (base.InDelayedUpdate && this.Contains(workItemId))
			{
				this.m_workItemDict.Remove(workItemId);
			}
		}

		// Token: 0x0600F74D RID: 63309 RVA: 0x00607E78 File Offset: 0x00606078
		public void CompleteInProgressWorkItems(Guid parentId, Guid typeId, Guid batchId)
		{
			if (this.ProcessingId != Guid.Empty && this.m_parentSite != null)
			{
				try
				{
					SPRequest request = this.m_parentSite.Request;
					request.CompleteInProgressWorkItems(this.ProcessingId, this.m_parentSite.Url, ref parentId, ref typeId, ref batchId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913596792U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x0600F74E RID: 63310 RVA: 0x00607F04 File Offset: 0x00606104
		public void RevertInProgressWorkItem(Guid workItemId)
		{
			if (this.ProcessingId != Guid.Empty && this.m_parentSite != null)
			{
				try
				{
					SPRequest request = this.m_parentSite.Request;
					request.RevertInProgressWorkItem(this.ProcessingId, this.m_parentSite.Url, workItemId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913596793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x0600F74F RID: 63311 RVA: 0x00607F8C File Offset: 0x0060618C
		public bool RevertInProgressWorkItems(Guid processingMachineId, Guid parentId, Guid typeId, Guid batchId, bool bRevertAll)
		{
			bool flag = false;
			if (this.ProcessingId != Guid.Empty && this.m_parentSite != null)
			{
				try
				{
					SPRequest request = this.m_parentSite.Request;
					Guid processingId = this.ProcessingId;
					request.RevertInProgressWorkItems(ref processingId, ref processingMachineId, this.m_parentSite.Url, ref parentId, ref typeId, ref batchId, bRevertAll, out flag);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913596794U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				finally
				{
					this.MakeDirty();
				}
			}
			return flag;
		}

		// Token: 0x0600F750 RID: 63312 RVA: 0x0060803C File Offset: 0x0060623C
		internal bool RevertAllInProgressWorkItems(SPContentDatabase db, Guid workItemTypeId)
		{
			bool flag = false;
			bool flag2 = !SPKillSwitch.IsActivated(SPWorkItemCollection.UseSiteIdInRevertAllInProgressWorkItems, "4/13/2016", "UseSiteIdInRevertAllInProgressWorkItems");
			if (this.ProcessingId != Guid.Empty)
			{
				try
				{
					Guid processingId = this.ProcessingId;
					SqlParameter sqlParameter;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RevertInProgressWorkItems(new Guid?(this.ProcessingId), null, null, null, new Guid?(workItemTypeId), null, out sqlParameter, new bool?(flag2)))
					{
						if (!this.ContentDatabase.SupportsAvoidTableScanOfScheduledWorkItems)
						{
							SqlParameterCollection parameters = spsqlCommand.Parameters;
							if (parameters.Contains("@AvoidTableScanOfScheduledWorkItems"))
							{
								parameters.RemoveAt("@AvoidTableScanOfScheduledWorkItems");
							}
						}
						db.SqlSession.ExecuteNonQuery(spsqlCommand);
						if (!DBNull.Value.Equals(sqlParameter.Value))
						{
							flag = (int)sqlParameter.Value != 0;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913596976U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				finally
				{
					this.MakeDirty();
				}
			}
			return flag;
		}

		// Token: 0x0600F751 RID: 63313 RVA: 0x0060819C File Offset: 0x0060639C
		public void DeleteInProgressWorkItems(Guid parentId, Guid typeId, Guid batchId)
		{
			if (this.ProcessingId != Guid.Empty && this.m_parentSite != null)
			{
				try
				{
					SPRequest request = this.m_parentSite.Request;
					request.DeleteInProgressWorkItems(this.ProcessingId, this.m_parentSite.Url, ref parentId, ref typeId, ref batchId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913596977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				finally
				{
					this.MakeDirty();
				}
			}
		}

		// Token: 0x17004C7F RID: 19583
		public SPWorkItem this[int index]
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
				{
					return new SPWorkItem(this, this.m_arrData, (uint)(index + (int)this.m_dwOffset));
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17004C80 RID: 19584
		public SPWorkItem this[Guid workItemId]
		{
			get
			{
				if (this.IsDirty)
				{
					SPWorkItem spworkItem = null;
					if (this.m_workItemDict == null)
					{
						this.m_workItemDict = new HybridDictionary();
					}
					else if (this.m_workItemDict.Contains(workItemId))
					{
						spworkItem = (SPWorkItem)this.m_workItemDict[workItemId];
					}
					if (spworkItem == null)
					{
						spworkItem = new SPWorkItem(this, workItemId);
						try
						{
							workItemId = spworkItem.Id;
							this.m_workItemDict.Add(workItemId, spworkItem);
						}
						catch
						{
						}
					}
				}
				if (this.m_workItemDict == null)
				{
					this.m_workItemDict = new HybridDictionary();
					foreach (object obj in this)
					{
						SPWorkItem spworkItem2 = (SPWorkItem)obj;
						this.m_workItemDict.Add(spworkItem2.Id, spworkItem2);
					}
				}
				return (SPWorkItem)this.m_workItemDict[workItemId];
			}
		}

		// Token: 0x0600F754 RID: 63316 RVA: 0x00608398 File Offset: 0x00606598
		internal bool Contains(Guid workItemId)
		{
			bool flag = false;
			try
			{
				if (this[workItemId] != null)
				{
					flag = true;
				}
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x17004C81 RID: 19585
		// (get) Token: 0x0600F755 RID: 63317 RVA: 0x006083C8 File Offset: 0x006065C8
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x17004C82 RID: 19586
		// (get) Token: 0x0600F756 RID: 63318 RVA: 0x006083DE File Offset: 0x006065DE
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bDataInitialized || (this.m_bDelayedUpdate && !base.InDelayedUpdate);
			}
		}

		// Token: 0x0600F757 RID: 63319 RVA: 0x006083FD File Offset: 0x006065FD
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600F758 RID: 63320 RVA: 0x00608406 File Offset: 0x00606606
		internal override void Undirty()
		{
			if (!this.m_bDataInitialized)
			{
				this.FetchData();
			}
		}

		// Token: 0x0600F759 RID: 63321 RVA: 0x00608416 File Offset: 0x00606616
		internal void MakeDirty()
		{
			if (base.InDelayedUpdate)
			{
				this.m_bDelayedUpdate = true;
				return;
			}
			this.m_bDataInitialized = false;
			this.m_bDelayedUpdate = false;
			this.m_workItemDict = null;
			this.m_dwCount = 0U;
			this.m_dwOffset = 0U;
			this.m_arrData = null;
		}

		// Token: 0x17004C83 RID: 19587
		// (get) Token: 0x0600F75A RID: 63322 RVA: 0x00608452 File Offset: 0x00606652
		internal override bool DelayDirtyUpdate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600F75B RID: 63323 RVA: 0x00608455 File Offset: 0x00606655
		internal override void ClearDirtyUpdate()
		{
			this.MakeDirty();
		}

		// Token: 0x0600F75C RID: 63324 RVA: 0x0060845D File Offset: 0x0060665D
		public void CopyTo(SPWorkItem[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x0600F75D RID: 63325 RVA: 0x00608468 File Offset: 0x00606668
		public static int GetWorkItemCount(SPContentDatabase contentDb, Guid workItemTypeId)
		{
			int returnValue;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWorkItemCountForType(new Guid?(workItemTypeId)))
			{
				contentDb.SqlSession.ExecuteNonQuery(spsqlCommand);
				returnValue = spsqlCommand.ReturnValue;
			}
			return returnValue;
		}

		// Token: 0x0600F75E RID: 63326 RVA: 0x006084B8 File Offset: 0x006066B8
		public static bool DoesUserHaveWorkItems(int userId, SPContentDatabase contentDb, params Guid[] workItemTypes)
		{
			IList<Guid> list;
			return SPWorkItemCollection.DoesUserHaveWorkItems(userId, Guid.Empty, contentDb, out list, workItemTypes);
		}

		// Token: 0x0600F75F RID: 63327 RVA: 0x006084D4 File Offset: 0x006066D4
		public static bool DoesUserHaveWorkItems(int userId, Guid siteId, SPContentDatabase contentDb, params Guid[] workItemTypes)
		{
			IList<Guid> list;
			return SPWorkItemCollection.DoesUserHaveWorkItems(userId, siteId, contentDb, out list, workItemTypes);
		}

		// Token: 0x0600F760 RID: 63328 RVA: 0x006084EC File Offset: 0x006066EC
		public static bool DoesUserHaveWorkItems(int userId, SPContentDatabase contentDb, out IList<Guid> existingWorkItemTypes, params Guid[] workItemTypes)
		{
			return SPWorkItemCollection.DoesUserHaveWorkItems(userId, Guid.Empty, contentDb, out existingWorkItemTypes, workItemTypes);
		}

		// Token: 0x0600F761 RID: 63329 RVA: 0x006084FC File Offset: 0x006066FC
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
			bool flag = false;
			existingWorkItemTypes = new List<Guid>();
			Guid[] array = new Guid[5];
			for (int i = 0; i < workItemTypes.Length; i++)
			{
				array[i] = workItemTypes[i];
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DoesUserHaveWorkItemInTypes(new int?(userId), new Guid?(array[0]), new Guid?(array[1]), new Guid?(array[2]), new Guid?(array[3]), new Guid?(array[4]), new Guid?(siteId)))
			{
				if (!contentDb.SupportsSiteIdInWorkItemsSProc || siteId == Guid.Empty)
				{
					spsqlCommand.Parameters.RemoveAt("@SiteId");
				}
				if (contentDb.SupportsGetRunnableWorkItemsForUser)
				{
					using (SqlDataReader sqlDataReader = contentDb.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							flag = true;
							existingWorkItemTypes.Add(sqlDataReader.GetGuid(0));
						}
						goto IL_0165;
					}
				}
				contentDb.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				flag = returnValue != 0;
				IL_0165:;
			}
			return flag;
		}

		// Token: 0x0600F762 RID: 63330 RVA: 0x00608698 File Offset: 0x00606898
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
				ULS.SendTraceTag(7394144U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "workItemTypes length is unusual: {0} for payload {1}", new object[] { workItemTypes.Length, textPayload });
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
			bool flag = false;
			existingWorkItemType = Guid.Empty;
			ULS.SendTraceTag(7394145U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HasWorkItemWithPayload being called for text payload: {0}", new object[] { textPayload });
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_HasWorkItemWithPayload(new Guid?(siteId), new Guid?(parentId), new Guid?((workItemTypes.Length > 0) ? workItemTypes[0] : Guid.Empty), new Guid?((workItemTypes.Length > 1) ? workItemTypes[1] : Guid.Empty), new Guid?((workItemTypes.Length > 2) ? workItemTypes[2] : Guid.Empty), hasUserId ? new int?(userId) : null, new Guid?(subType), textPayload))
			{
				using (SqlDataReader sqlDataReader = contentDb.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						flag = true;
						existingWorkItemType = sqlDataReader.GetGuid(0);
						ULS.SendTraceTag(7394146U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HasWorkItemWithPayload found one workitem of type {0} for payload {1}", new object[] { existingWorkItemType, textPayload });
					}
					else
					{
						ULS.SendTraceTag(7394147U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HasWorkItemWithPayload found no workitems for payload {1}", new object[] { textPayload });
					}
				}
			}
			return flag;
		}

		// Token: 0x0600F763 RID: 63331 RVA: 0x006088D4 File Offset: 0x00606AD4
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
			int returnValue;
			try
			{
				ULS.SendTraceTag(36234390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "DropWorkItemByItemGuid being called for item guid: {0}", new object[] { itemGuid });
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DropWorkItemByItemGuid(new Guid?(siteId), new Guid?(parentId), new Guid?(workItemType), itemGuid.ToByteArray()))
				{
					contentDb.SqlSession.ExecuteNonQuery(spsqlCommand);
					returnValue = spsqlCommand.ReturnValue;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36234391U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { ex.Message });
				throw;
			}
			return returnValue;
		}

		// Token: 0x040099A2 RID: 39330
		private bool m_bDataInitialized;

		// Token: 0x040099A3 RID: 39331
		private bool m_bDelayedUpdate;

		// Token: 0x040099A4 RID: 39332
		private uint m_dwCount;

		// Token: 0x040099A5 RID: 39333
		private uint m_dwOffset;

		// Token: 0x040099A6 RID: 39334
		private object[,] m_arrData;

		// Token: 0x040099A7 RID: 39335
		private SPContentDatabase m_contentDatabase;

		// Token: 0x040099A8 RID: 39336
		private SPSite m_parentSite;

		// Token: 0x040099A9 RID: 39337
		private SPWeb m_parentWeb;

		// Token: 0x040099AA RID: 39338
		private SPList m_parentList;

		// Token: 0x040099AB RID: 39339
		private ISPWorkItemHost m_host;

		// Token: 0x040099AC RID: 39340
		private Guid m_workItemType;

		// Token: 0x040099AD RID: 39341
		private Guid m_parentId;

		// Token: 0x040099AE RID: 39342
		private Guid m_processingId;

		// Token: 0x040099AF RID: 39343
		private Guid m_defaultBatchId;

		// Token: 0x040099B0 RID: 39344
		private bool m_getAllWorkItems;

		// Token: 0x040099B1 RID: 39345
		private int m_ProcessingBatchSize = 100;

		// Token: 0x040099B2 RID: 39346
		private int m_ProcessingThrottle;

		// Token: 0x040099B3 RID: 39347
		private static Guid UseSiteIdInRevertAllInProgressWorkItems = new Guid("8e2bbd56-d3fa-4601-b5e4-bd959c0e1a6e");

		// Token: 0x040099B4 RID: 39348
		private bool m_getWorkItemsForUser;

		// Token: 0x040099B5 RID: 39349
		private int m_userId;

		// Token: 0x040099B6 RID: 39350
		private bool m_getWorkItemsWithPayload;

		// Token: 0x040099B7 RID: 39351
		private Guid m_subType;

		// Token: 0x040099B8 RID: 39352
		private string m_textPayload;

		// Token: 0x040099B9 RID: 39353
		private bool m_bgetFutureWorkItems;

		// Token: 0x040099BA RID: 39354
		private HybridDictionary m_workItemDict;

		// Token: 0x02001752 RID: 5970
		internal enum Schema
		{
			// Token: 0x040099BC RID: 39356
			DeliveryDate,
			// Token: 0x040099BD RID: 39357
			Type,
			// Token: 0x040099BE RID: 39358
			SubType,
			// Token: 0x040099BF RID: 39359
			Id,
			// Token: 0x040099C0 RID: 39360
			SiteId,
			// Token: 0x040099C1 RID: 39361
			ParentId,
			// Token: 0x040099C2 RID: 39362
			ItemId,
			// Token: 0x040099C3 RID: 39363
			BatchId,
			// Token: 0x040099C4 RID: 39364
			ItemGuid,
			// Token: 0x040099C5 RID: 39365
			WebId,
			// Token: 0x040099C6 RID: 39366
			UserId,
			// Token: 0x040099C7 RID: 39367
			Created,
			// Token: 0x040099C8 RID: 39368
			BinaryPayload,
			// Token: 0x040099C9 RID: 39369
			TextPayload,
			// Token: 0x040099CA RID: 39370
			InternalState,
			// Token: 0x040099CB RID: 39371
			ProcessingId,
			// Token: 0x040099CC RID: 39372
			Max
		}
	}
}
