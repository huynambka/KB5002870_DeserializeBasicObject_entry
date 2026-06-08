using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200250E RID: 9486
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWorkflowCollection : SPBaseCollection
	{
		// Token: 0x060173C5 RID: 95173 RVA: 0x008E1FD9 File Offset: 0x008E01D9
		public SPWorkflowCollection(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			this.m_item = item;
		}

		// Token: 0x060173C6 RID: 95174 RVA: 0x008E2007 File Offset: 0x008E0207
		public SPWorkflowCollection(SPListItem item, SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates)
			: this(item, inclusiveFilterStates, exclusiveFilterStates, 0, false)
		{
		}

		// Token: 0x060173C7 RID: 95175 RVA: 0x008E2014 File Offset: 0x008E0214
		public SPWorkflowCollection(SPListItem item, SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates, int rowCountLimit, bool ascending)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			this.m_inclusiveFilterStates = inclusiveFilterStates;
			this.m_exclusiveFilterStates = exclusiveFilterStates;
			this.m_rowCountLimit = rowCountLimit;
			this.m_rowLimitFlags = (ascending ? 1 : 0);
			this.m_item = item;
		}

		// Token: 0x060173C8 RID: 95176 RVA: 0x008E2071 File Offset: 0x008E0271
		public SPWorkflowCollection(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException();
			}
			this.m_list = list;
		}

		// Token: 0x060173C9 RID: 95177 RVA: 0x008E20A0 File Offset: 0x008E02A0
		public SPWorkflowCollection(SPList list, Guid associationId)
		{
			if (list == null || associationId == Guid.Empty)
			{
				throw new ArgumentNullException();
			}
			this.m_list = list;
			this.m_fetchTemplateId = associationId;
		}

		// Token: 0x060173CA RID: 95178 RVA: 0x008E20ED File Offset: 0x008E02ED
		public SPWorkflowCollection(SPWeb web)
			: this(web, SPWorkflowState.All, SPWorkflowState.None, 0, false)
		{
		}

		// Token: 0x060173CB RID: 95179 RVA: 0x008E2100 File Offset: 0x008E0300
		public SPWorkflowCollection(SPWeb web, SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates, int rowCountLimit, bool descending)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			this.m_inclusiveFilterStates = inclusiveFilterStates;
			this.m_exclusiveFilterStates = exclusiveFilterStates;
			this.m_rowCountLimit = rowCountLimit;
			this.m_rowLimitFlags = (descending ? 0 : 1);
			this.m_fetchWeb = web;
		}

		// Token: 0x17006EF5 RID: 28405
		public SPWorkflow this[int index]
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				if (index < 0 || (long)index >= (long)((ulong)this.m_dwCount) || this.m_dwCount == 0U)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.m_fetchWeb == null)
				{
					return new SPWorkflow(this.m_list, this.m_item, this.m_arrData, (uint)index);
				}
				return new SPWorkflow(this.m_fetchWeb, this.m_arrData, (uint)index);
			}
		}

		// Token: 0x060173CD RID: 95181 RVA: 0x008E21CC File Offset: 0x008E03CC
		public Collection<Guid> GetInstanceIds()
		{
			if (this.m_instanceIDs == null)
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				this.m_instanceIDs = new Collection<Guid>();
				foreach (object obj in this)
				{
					SPWorkflow spworkflow = (SPWorkflow)obj;
					this.m_instanceIDs.Add(spworkflow.InstanceId);
				}
			}
			return this.m_instanceIDs;
		}

		// Token: 0x17006EF6 RID: 28406
		// (get) Token: 0x060173CE RID: 95182 RVA: 0x008E2254 File Offset: 0x008E0454
		public string Xml
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.FetchData();
				}
				StringBuilder stringBuilder = new StringBuilder("<Workflows>");
				int num = 0;
				while ((long)num < (long)((ulong)this.m_dwCount))
				{
					stringBuilder.Append(this[num].Xml);
					num++;
				}
				stringBuilder.Append("</Workflows>");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006EF7 RID: 28407
		// (get) Token: 0x060173CF RID: 95183 RVA: 0x008E22B2 File Offset: 0x008E04B2
		public SPWorkflowState InclusiveFilterStates
		{
			get
			{
				return this.m_inclusiveFilterStates;
			}
		}

		// Token: 0x17006EF8 RID: 28408
		// (get) Token: 0x060173D0 RID: 95184 RVA: 0x008E22BA File Offset: 0x008E04BA
		public SPWorkflowState ExclusiveFilterStates
		{
			get
			{
				return this.m_exclusiveFilterStates;
			}
		}

		// Token: 0x060173D1 RID: 95185 RVA: 0x008E22C4 File Offset: 0x008E04C4
		private void FetchData()
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			SPList splist = ((this.m_item != null) ? this.m_item.ParentList : this.m_list);
			if (splist == null)
			{
				SPWeb fetchWeb = this.m_fetchWeb;
				SPRequest request = fetchWeb.Request;
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				request.GetSiteWorkflowsAsSafeArray(fetchWeb.Url, ref empty, ref empty2, (int)this.m_inclusiveFilterStates, (int)this.m_exclusiveFilterStates, this.m_rowCountLimit, this.m_rowLimitFlags, out num, out num2, out obj);
			}
			else if (splist.WorkflowsAssociated)
			{
				SPWeb parentWeb = splist.ParentWeb;
				SPRequest request2 = parentWeb.Request;
				Guid empty3 = Guid.Empty;
				Guid guid = Guid.Empty;
				if (this.m_fetchTemplateId != Guid.Empty)
				{
					guid = this.m_fetchTemplateId;
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, splist.InternalName);
				request2.GetListItemWorkflowsAsSafeArray(parentWeb.Url, splist.InternalName, (this.m_item != null) ? Convert.ToInt32(this.m_item.ID) : (-1), ref empty3, ref guid, (int)this.m_inclusiveFilterStates, (int)this.m_exclusiveFilterStates, this.m_rowCountLimit, this.m_rowLimitFlags, out num, out num2, out obj);
			}
			this.InitFromArrData(num, num2, obj);
		}

		// Token: 0x060173D2 RID: 95186 RVA: 0x008E23F8 File Offset: 0x008E05F8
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

		// Token: 0x17006EF9 RID: 28409
		// (get) Token: 0x060173D3 RID: 95187 RVA: 0x008E2424 File Offset: 0x008E0624
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bDataInitialized)
				{
					try
					{
						this.FetchData();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(946303797U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "SPWorkflowCollection.Count: {0}", new object[] { ex.ToString() });
						this.m_dwCount = 0U;
					}
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x17006EFA RID: 28410
		// (get) Token: 0x060173D4 RID: 95188 RVA: 0x008E2488 File Offset: 0x008E0688
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bDataInitialized;
			}
		}

		// Token: 0x060173D5 RID: 95189 RVA: 0x008E2493 File Offset: 0x008E0693
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x060173D6 RID: 95190 RVA: 0x008E249C File Offset: 0x008E069C
		internal override void Undirty()
		{
			if (!this.m_bDataInitialized)
			{
				this.FetchData();
			}
		}

		// Token: 0x060173D7 RID: 95191 RVA: 0x008E24AC File Offset: 0x008E06AC
		internal void MakeDirty()
		{
			this.m_bDataInitialized = false;
			this.m_workflowDict = null;
			this.m_instanceIDs = null;
			this.m_arrData = null;
			this.m_dwCount = 0U;
		}

		// Token: 0x060173D8 RID: 95192 RVA: 0x008E24D1 File Offset: 0x008E06D1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPWorkflow[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17006EFB RID: 28411
		public SPWorkflow this[Guid instanceId]
		{
			get
			{
				if (this.IsDirty)
				{
					SPList splist = ((this.m_item != null) ? this.m_item.ParentList : this.m_list);
					if (splist != null && splist.ParentWeb != null)
					{
						SPWeb parentWeb = splist.ParentWeb;
						SPWorkflow spworkflow = null;
						if (this.m_workflowDict == null)
						{
							this.m_workflowDict = new HybridDictionary();
						}
						else if (this.m_workflowDict.Contains(instanceId))
						{
							spworkflow = (SPWorkflow)this.m_workflowDict[instanceId];
						}
						if (spworkflow == null)
						{
							spworkflow = new SPWorkflow(parentWeb, instanceId);
							this.m_workflowDict.Add(instanceId, spworkflow);
						}
						return spworkflow;
					}
				}
				if (this.m_workflowDict == null)
				{
					this.m_workflowDict = new HybridDictionary();
					foreach (object obj in this)
					{
						SPWorkflow spworkflow2 = (SPWorkflow)obj;
						this.m_workflowDict.Add(spworkflow2.InstanceId, spworkflow2);
					}
				}
				return (SPWorkflow)this.m_workflowDict[instanceId];
			}
		}

		// Token: 0x0400F07A RID: 61562
		private bool m_bDataInitialized;

		// Token: 0x0400F07B RID: 61563
		private uint m_dwCount;

		// Token: 0x0400F07C RID: 61564
		private object[,] m_arrData;

		// Token: 0x0400F07D RID: 61565
		private Collection<Guid> m_instanceIDs;

		// Token: 0x0400F07E RID: 61566
		private SPListItem m_item;

		// Token: 0x0400F07F RID: 61567
		private SPList m_list;

		// Token: 0x0400F080 RID: 61568
		private SPWeb m_fetchWeb;

		// Token: 0x0400F081 RID: 61569
		private Guid m_fetchTemplateId = Guid.Empty;

		// Token: 0x0400F082 RID: 61570
		private HybridDictionary m_workflowDict;

		// Token: 0x0400F083 RID: 61571
		private SPWorkflowState m_inclusiveFilterStates = SPWorkflowState.All;

		// Token: 0x0400F084 RID: 61572
		private SPWorkflowState m_exclusiveFilterStates;

		// Token: 0x0400F085 RID: 61573
		private int m_rowCountLimit;

		// Token: 0x0400F086 RID: 61574
		private int m_rowLimitFlags;

		// Token: 0x0200250F RID: 9487
		internal enum Schema
		{
			// Token: 0x0400F088 RID: 61576
			Id,
			// Token: 0x0400F089 RID: 61577
			TemplateId,
			// Token: 0x0400F08A RID: 61578
			ListId,
			// Token: 0x0400F08B RID: 61579
			SiteId,
			// Token: 0x0400F08C RID: 61580
			WebId,
			// Token: 0x0400F08D RID: 61581
			ItemId,
			// Token: 0x0400F08E RID: 61582
			ItemGUID,
			// Token: 0x0400F08F RID: 61583
			TaskListId,
			// Token: 0x0400F090 RID: 61584
			AdminTaskListId,
			// Token: 0x0400F091 RID: 61585
			Author,
			// Token: 0x0400F092 RID: 61586
			Modified,
			// Token: 0x0400F093 RID: 61587
			Created,
			// Token: 0x0400F094 RID: 61588
			StatusVersion,
			// Token: 0x0400F095 RID: 61589
			Status1,
			// Token: 0x0400F096 RID: 61590
			Status2,
			// Token: 0x0400F097 RID: 61591
			Status3,
			// Token: 0x0400F098 RID: 61592
			Status4,
			// Token: 0x0400F099 RID: 61593
			Status5,
			// Token: 0x0400F09A RID: 61594
			Status6,
			// Token: 0x0400F09B RID: 61595
			Status7,
			// Token: 0x0400F09C RID: 61596
			Status8,
			// Token: 0x0400F09D RID: 61597
			Status9,
			// Token: 0x0400F09E RID: 61598
			Status10,
			// Token: 0x0400F09F RID: 61599
			TextStatus1,
			// Token: 0x0400F0A0 RID: 61600
			TextStatus2,
			// Token: 0x0400F0A1 RID: 61601
			TextStatus3,
			// Token: 0x0400F0A2 RID: 61602
			TextStatus4,
			// Token: 0x0400F0A3 RID: 61603
			TextStatus5,
			// Token: 0x0400F0A4 RID: 61604
			Modifications,
			// Token: 0x0400F0A5 RID: 61605
			ActivityDetails,
			// Token: 0x0400F0A6 RID: 61606
			CorrelationId,
			// Token: 0x0400F0A7 RID: 61607
			InstanceData,
			// Token: 0x0400F0A8 RID: 61608
			InstanceDataSize,
			// Token: 0x0400F0A9 RID: 61609
			InternalState,
			// Token: 0x0400F0AA RID: 61610
			ProcessingId,
			// Token: 0x0400F0AB RID: 61611
			Max
		}
	}
}
