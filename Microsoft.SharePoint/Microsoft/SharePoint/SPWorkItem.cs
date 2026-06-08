using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001750 RID: 5968
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWorkItem
	{
		// Token: 0x0600F708 RID: 63240 RVA: 0x00606E08 File Offset: 0x00605008
		internal SPWorkItem(SPWorkItemCollection workItems, object[,] arrData, uint index)
		{
			if (workItems == null || arrData == null)
			{
				throw new ArgumentNullException();
			}
			this.m_arrData = arrData;
			this.m_index = index;
			this.m_bDataInitialized = true;
			this.m_workItems = workItems;
		}

		// Token: 0x0600F709 RID: 63241 RVA: 0x00606E68 File Offset: 0x00605068
		internal SPWorkItem(SPWorkItemCollection workItems, Guid workItemIdToFetch)
		{
			if (workItems == null || workItemIdToFetch == Guid.Empty)
			{
				throw new ArgumentNullException();
			}
			this.m_workItems = workItems;
			this.m_workItemIdToFetch = workItemIdToFetch;
		}

		// Token: 0x0600F70A RID: 63242 RVA: 0x00606EC4 File Offset: 0x006050C4
		internal void SetUpdated(SPWorkItemCollection.Schema schemaIndex)
		{
			if (!this.m_bDataInitialized)
			{
				this.FetchData();
			}
			this.m_createdProp[(int)schemaIndex] = true;
			this.m_updatedProp[(int)schemaIndex] = true;
		}

		// Token: 0x17004C62 RID: 19554
		// (get) Token: 0x0600F70B RID: 63243 RVA: 0x00606EE6 File Offset: 0x006050E6
		// (set) Token: 0x0600F70C RID: 63244 RVA: 0x00606F05 File Offset: 0x00605105
		public DateTime DeliveryDate
		{
			get
			{
				if (!this.m_createdProp[0])
				{
					this.m_deliveryDate = this.retrieveSchemaDateTime(SPWorkItemCollection.Schema.DeliveryDate);
				}
				return this.m_deliveryDate;
			}
			set
			{
				this.SetUpdated(SPWorkItemCollection.Schema.DeliveryDate);
				this.m_deliveryDate = value;
			}
		}

		// Token: 0x17004C63 RID: 19555
		// (get) Token: 0x0600F70D RID: 63245 RVA: 0x00606F15 File Offset: 0x00605115
		public Guid Type
		{
			get
			{
				if (!this.m_createdProp[1])
				{
					this.m_type = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.Type);
				}
				return this.m_type;
			}
		}

		// Token: 0x17004C64 RID: 19556
		// (get) Token: 0x0600F70E RID: 63246 RVA: 0x00606F34 File Offset: 0x00605134
		public Guid SubType
		{
			get
			{
				if (!this.m_createdProp[2])
				{
					this.m_subType = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.SubType);
				}
				return this.m_subType;
			}
		}

		// Token: 0x17004C65 RID: 19557
		// (get) Token: 0x0600F70F RID: 63247 RVA: 0x00606F53 File Offset: 0x00605153
		public Guid Id
		{
			get
			{
				if (!this.m_bDataInitialized && this.m_workItemIdToFetch != Guid.Empty)
				{
					return this.m_workItemIdToFetch;
				}
				if (!this.m_createdProp[3])
				{
					this.m_id = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.Id);
				}
				return this.m_id;
			}
		}

		// Token: 0x17004C66 RID: 19558
		// (get) Token: 0x0600F710 RID: 63248 RVA: 0x00606F93 File Offset: 0x00605193
		public Guid SiteId
		{
			get
			{
				if (!this.m_createdProp[4])
				{
					this.m_siteId = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.SiteId);
				}
				return this.m_siteId;
			}
		}

		// Token: 0x17004C67 RID: 19559
		// (get) Token: 0x0600F711 RID: 63249 RVA: 0x00606FB2 File Offset: 0x006051B2
		public Guid ParentId
		{
			get
			{
				if (!this.m_createdProp[5])
				{
					this.m_parentId = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.ParentId);
				}
				return this.m_parentId;
			}
		}

		// Token: 0x17004C68 RID: 19560
		// (get) Token: 0x0600F712 RID: 63250 RVA: 0x00606FD1 File Offset: 0x006051D1
		public int ItemId
		{
			get
			{
				return (int)this.retrieveSchema(SPWorkItemCollection.Schema.ItemId);
			}
		}

		// Token: 0x17004C69 RID: 19561
		// (get) Token: 0x0600F713 RID: 63251 RVA: 0x00606FDF File Offset: 0x006051DF
		public Guid BatchId
		{
			get
			{
				if (!this.m_createdProp[7])
				{
					this.m_batchId = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.BatchId);
				}
				return this.m_batchId;
			}
		}

		// Token: 0x17004C6A RID: 19562
		// (get) Token: 0x0600F714 RID: 63252 RVA: 0x00606FFE File Offset: 0x006051FE
		public Guid ItemGuid
		{
			get
			{
				if (!this.m_createdProp[8])
				{
					this.m_itemGuid = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.ItemGuid);
				}
				return this.m_itemGuid;
			}
		}

		// Token: 0x17004C6B RID: 19563
		// (get) Token: 0x0600F715 RID: 63253 RVA: 0x0060701D File Offset: 0x0060521D
		public Guid WebId
		{
			get
			{
				if (!this.m_createdProp[9])
				{
					this.m_webId = this.retrieveSchemaGuid(SPWorkItemCollection.Schema.WebId);
				}
				return this.m_webId;
			}
		}

		// Token: 0x17004C6C RID: 19564
		// (get) Token: 0x0600F716 RID: 63254 RVA: 0x0060703E File Offset: 0x0060523E
		public int UserId
		{
			get
			{
				return (int)this.retrieveSchema(SPWorkItemCollection.Schema.UserId);
			}
		}

		// Token: 0x17004C6D RID: 19565
		// (get) Token: 0x0600F717 RID: 63255 RVA: 0x0060704D File Offset: 0x0060524D
		public DateTime Created
		{
			get
			{
				if (!this.m_createdProp[11])
				{
					this.m_created = this.retrieveSchemaDateTime(SPWorkItemCollection.Schema.Created);
				}
				return this.m_created;
			}
		}

		// Token: 0x17004C6E RID: 19566
		// (get) Token: 0x0600F718 RID: 63256 RVA: 0x0060706E File Offset: 0x0060526E
		// (set) Token: 0x0600F719 RID: 63257 RVA: 0x00607094 File Offset: 0x00605294
		public byte[] BinaryPayload
		{
			get
			{
				if (!this.m_createdProp[12])
				{
					this.m_binaryPayload = this.retrieveSchema(SPWorkItemCollection.Schema.BinaryPayload) as byte[];
				}
				return this.m_binaryPayload;
			}
			set
			{
				this.SetUpdated(SPWorkItemCollection.Schema.BinaryPayload);
				this.m_binaryPayload = value;
			}
		}

		// Token: 0x17004C6F RID: 19567
		// (get) Token: 0x0600F71A RID: 63258 RVA: 0x006070A5 File Offset: 0x006052A5
		internal int BinaryPayloadSize
		{
			get
			{
				if (this.BinaryPayload != null)
				{
					return this.m_binaryPayload.Length;
				}
				return 0;
			}
		}

		// Token: 0x17004C70 RID: 19568
		// (get) Token: 0x0600F71B RID: 63259 RVA: 0x006070B9 File Offset: 0x006052B9
		// (set) Token: 0x0600F71C RID: 63260 RVA: 0x006070DF File Offset: 0x006052DF
		public string TextPayload
		{
			get
			{
				if (!this.m_createdProp[13])
				{
					this.m_textPayload = (string)this.retrieveSchema(SPWorkItemCollection.Schema.TextPayload);
				}
				return this.m_textPayload;
			}
			set
			{
				this.SetUpdated(SPWorkItemCollection.Schema.TextPayload);
				this.m_textPayload = value;
			}
		}

		// Token: 0x17004C71 RID: 19569
		// (get) Token: 0x0600F71D RID: 63261 RVA: 0x006070F0 File Offset: 0x006052F0
		// (set) Token: 0x0600F71E RID: 63262 RVA: 0x006070F8 File Offset: 0x006052F8
		internal object HydratedPayload
		{
			get
			{
				return this.m_hydratedPayload;
			}
			set
			{
				this.m_hydratedPayload = value;
			}
		}

		// Token: 0x17004C72 RID: 19570
		// (get) Token: 0x0600F71F RID: 63263 RVA: 0x00607101 File Offset: 0x00605301
		public SPWorkItemStatus InternalState
		{
			get
			{
				return (SPWorkItemStatus)this.retrieveSchema(SPWorkItemCollection.Schema.InternalState);
			}
		}

		// Token: 0x0600F720 RID: 63264 RVA: 0x00607110 File Offset: 0x00605310
		private Guid retrieveSchemaGuid(SPWorkItemCollection.Schema schemaIndex)
		{
			return SPUtility.ObjectToGuid(this.retrieveSchema(schemaIndex));
		}

		// Token: 0x0600F721 RID: 63265 RVA: 0x0060711E File Offset: 0x0060531E
		private DateTime retrieveSchemaDateTime(SPWorkItemCollection.Schema schemaIndex)
		{
			return SPUtility.ObjectToDateTime(this.retrieveSchema(schemaIndex));
		}

		// Token: 0x0600F722 RID: 63266 RVA: 0x0060712C File Offset: 0x0060532C
		private object retrieveSchema(SPWorkItemCollection.Schema schemaIndex)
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
			if ((long)this.m_arrData.GetLength(0) <= (long)((ulong)schemaIndex))
			{
				return null;
			}
			return this.m_arrData[(int)((UIntPtr)schemaIndex), (int)((UIntPtr)this.m_index)];
		}

		// Token: 0x0600F723 RID: 63267 RVA: 0x00607188 File Offset: 0x00605388
		public void Update()
		{
			try
			{
				this.UpdateNoCatch();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
			finally
			{
				this.m_bDataInitialized = false;
			}
		}

		// Token: 0x0600F724 RID: 63268 RVA: 0x006071F0 File Offset: 0x006053F0
		internal void UpdateNoCatch()
		{
			this.m_workItemIdToFetch = this.Id;
			DateTime dateTime = DateTime.MinValue;
			byte[] array = null;
			string text = null;
			if (this.m_updatedProp[0])
			{
				dateTime = this.DeliveryDate;
			}
			if (this.m_updatedProp[12])
			{
				array = this.m_binaryPayload;
			}
			if (this.m_updatedProp[13])
			{
				text = this.m_textPayload;
			}
			this.m_workItems.UpdateWorkItemNoCatch(this.Id, dateTime, array, text);
			this.m_bDataInitialized = false;
		}

		// Token: 0x0600F725 RID: 63269 RVA: 0x00607264 File Offset: 0x00605464
		internal void Delete()
		{
			this.m_workItemIdToFetch = this.Id;
			try
			{
				if (!this.m_bDeleted)
				{
					this.m_workItems.DeleteWorkItem(this.SiteId, this.Id);
					this.m_bDeleted = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596781U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
			finally
			{
				this.m_bDataInitialized = false;
			}
		}

		// Token: 0x0600F726 RID: 63270 RVA: 0x006072F8 File Offset: 0x006054F8
		internal void DeleteNoCatch()
		{
			this.m_workItemIdToFetch = this.Id;
			try
			{
				if (!this.m_bDeleted)
				{
					this.m_workItems.DeleteWorkItemNoCatch(this.SiteId, this.Id);
					this.m_bDeleted = true;
				}
			}
			finally
			{
				this.m_bDataInitialized = false;
			}
		}

		// Token: 0x0600F727 RID: 63271 RVA: 0x00607354 File Offset: 0x00605554
		private void FetchData()
		{
			try
			{
				uint num = 0U;
				uint num2 = 0U;
				object obj = null;
				this.m_workItems.GetWorkItem(this.m_workItemIdToFetch, out num, out num2, out obj);
				if (obj == null)
				{
					throw new ArgumentNullException();
				}
				this.m_arrData = (object[,])obj;
				this.m_index = 0U;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913596785U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
			finally
			{
				this.m_bDataInitialized = true;
				for (int i = 0; i < 16; i++)
				{
					this.m_createdProp[i] = false;
					this.m_updatedProp[i] = false;
				}
			}
		}

		// Token: 0x0400998D RID: 39309
		private bool m_bDataInitialized;

		// Token: 0x0400998E RID: 39310
		private bool m_bDeleted;

		// Token: 0x0400998F RID: 39311
		private uint m_index;

		// Token: 0x04009990 RID: 39312
		private object[,] m_arrData;

		// Token: 0x04009991 RID: 39313
		private bool[] m_createdProp = new bool[16];

		// Token: 0x04009992 RID: 39314
		private bool[] m_updatedProp = new bool[16];

		// Token: 0x04009993 RID: 39315
		private DateTime m_deliveryDate;

		// Token: 0x04009994 RID: 39316
		private Guid m_type;

		// Token: 0x04009995 RID: 39317
		private Guid m_subType;

		// Token: 0x04009996 RID: 39318
		private Guid m_id;

		// Token: 0x04009997 RID: 39319
		private Guid m_siteId;

		// Token: 0x04009998 RID: 39320
		private Guid m_parentId;

		// Token: 0x04009999 RID: 39321
		private Guid m_batchId;

		// Token: 0x0400999A RID: 39322
		private Guid m_itemGuid;

		// Token: 0x0400999B RID: 39323
		private Guid m_webId;

		// Token: 0x0400999C RID: 39324
		private DateTime m_created;

		// Token: 0x0400999D RID: 39325
		private byte[] m_binaryPayload;

		// Token: 0x0400999E RID: 39326
		private string m_textPayload;

		// Token: 0x0400999F RID: 39327
		private object m_hydratedPayload;

		// Token: 0x040099A0 RID: 39328
		private SPWorkItemCollection m_workItems;

		// Token: 0x040099A1 RID: 39329
		private Guid m_workItemIdToFetch = Guid.Empty;
	}
}
