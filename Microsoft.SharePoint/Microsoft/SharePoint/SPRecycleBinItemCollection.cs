using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E2 RID: 5602
	[SubsetCallableType]
	[ClientCallableType(Name = "RecycleBinItemCollection", ServerTypeId = "{9bfb60cf-1aca-484c-a845-5f2d4ef20865}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPRecycleBinItem), SampleUrl = "{apiroot}/web/RecycleBin")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRecycleBinItemCollection : SPBaseCollection
	{
		// Token: 0x0600E47B RID: 58491 RVA: 0x0059D329 File Offset: 0x0059B529
		internal SPRecycleBinItemCollection(SPWeb web)
		{
			this.m_web = web;
			this.m_binType = SPRecycleBinType.RecycleBin;
		}

		// Token: 0x0600E47C RID: 58492 RVA: 0x0059D351 File Offset: 0x0059B551
		internal SPRecycleBinItemCollection(SPWeb web, bool showOnlyMyItems)
		{
			this.m_web = web;
			this.m_binType = SPRecycleBinType.RecycleBin;
			this.m_bShowOnlyMyItems = showOnlyMyItems;
		}

		// Token: 0x0600E47D RID: 58493 RVA: 0x0059D380 File Offset: 0x0059B580
		internal SPRecycleBinItemCollection(SPSite site, SPRecycleBinType binType)
		{
			this.m_site = site;
			this.m_binType = binType;
		}

		// Token: 0x0600E47E RID: 58494 RVA: 0x0059D3A8 File Offset: 0x0059B5A8
		internal SPRecycleBinItemCollection(SPWeb web, object[,] properties, int itemCount, SPRecycleBinItemCollectionPosition itemCollectionPosition, bool showOnlyMyItems)
		{
			this.m_web = web;
			this.m_binType = SPRecycleBinType.RecycleBin;
			this.m_properties = properties;
			this.m_numberOfItems = itemCount;
			this.m_fromUI = true;
			this.m_bContentInited = true;
			this.m_itemCollectionPosition = itemCollectionPosition;
			this.m_bShowOnlyMyItems = showOnlyMyItems;
		}

		// Token: 0x0600E47F RID: 58495 RVA: 0x0059D408 File Offset: 0x0059B608
		internal SPRecycleBinItemCollection(SPSite site, object[,] properties, int itemCount, SPRecycleBinItemCollectionPosition itemCollectionPosition)
		{
			this.m_site = site;
			this.m_binType = SPRecycleBinType.SiteRecycleBin;
			this.m_properties = properties;
			this.m_numberOfItems = itemCount;
			this.m_fromUI = true;
			this.m_bContentInited = true;
			this.m_itemCollectionPosition = itemCollectionPosition;
		}

		// Token: 0x170045CE RID: 17870
		// (get) Token: 0x0600E480 RID: 58496 RVA: 0x0059D45F File Offset: 0x0059B65F
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x170045CF RID: 17871
		// (get) Token: 0x0600E481 RID: 58497 RVA: 0x0059D467 File Offset: 0x0059B667
		public SPSite Site
		{
			get
			{
				if (this.m_site != null)
				{
					return this.m_site;
				}
				return this.m_web.Site;
			}
		}

		// Token: 0x170045D0 RID: 17872
		// (get) Token: 0x0600E482 RID: 58498 RVA: 0x0059D483 File Offset: 0x0059B683
		private SPWebApplication WebApplication
		{
			get
			{
				if (this.Site != null)
				{
					return this.Site.WebApplication;
				}
				return this.Web.Site.WebApplication;
			}
		}

		// Token: 0x170045D1 RID: 17873
		// (get) Token: 0x0600E483 RID: 58499 RVA: 0x0059D4A9 File Offset: 0x0059B6A9
		public SPRecycleBinType BinType
		{
			get
			{
				return this.m_binType;
			}
		}

		// Token: 0x170045D2 RID: 17874
		// (get) Token: 0x0600E484 RID: 58500 RVA: 0x0059D4B1 File Offset: 0x0059B6B1
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureContent();
				return this.m_numberOfItems;
			}
		}

		// Token: 0x170045D3 RID: 17875
		// (get) Token: 0x0600E485 RID: 58501 RVA: 0x0059D4BF File Offset: 0x0059B6BF
		public SPRecycleBinItemCollectionPosition ItemCollectionPosition
		{
			get
			{
				return this.m_itemCollectionPosition;
			}
		}

		// Token: 0x170045D4 RID: 17876
		// (get) Token: 0x0600E486 RID: 58502 RVA: 0x0059D4C7 File Offset: 0x0059B6C7
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bContentInited;
			}
		}

		// Token: 0x170045D5 RID: 17877
		// (get) Token: 0x0600E487 RID: 58503 RVA: 0x0059D4D2 File Offset: 0x0059B6D2
		internal bool ShowOnlyMyItems
		{
			get
			{
				return this.m_bShowOnlyMyItems;
			}
		}

		// Token: 0x0600E488 RID: 58504 RVA: 0x0059D4DC File Offset: 0x0059B6DC
		internal void EnsureContent()
		{
			if (!this.m_bContentInited)
			{
				object obj = null;
				uint num = 0U;
				if (this.BinType == SPRecycleBinType.SiteRecycleBin)
				{
					this.m_site.Request.GetAdminRecycleBinItems(this.m_site.Url, out obj, out num);
				}
				else
				{
					this.m_web.Request.GetRecycleBinItems(this.m_web.Url, out obj, out num);
				}
				this.m_properties = (object[,])obj;
				this.m_numberOfItems = (int)num;
				this.m_bContentInited = true;
			}
		}

		// Token: 0x0600E489 RID: 58505 RVA: 0x0059D558 File Offset: 0x0059B758
		internal void SetAsDirty()
		{
			if (!this.m_fromUI)
			{
				this.m_bContentInited = false;
			}
		}

		// Token: 0x0600E48A RID: 58506 RVA: 0x0059D569 File Offset: 0x0059B769
		internal override void Undirty()
		{
			this.EnsureContent();
		}

		// Token: 0x0600E48B RID: 58507 RVA: 0x0059D571 File Offset: 0x0059B771
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x170045D6 RID: 17878
		public SPRecycleBinItem this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return new SPRecycleBinItem(this, index);
			}
		}

		// Token: 0x0600E48D RID: 58509 RVA: 0x0059D59C File Offset: 0x0059B79C
		private int FindRowIndex(Guid id)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (id == new Guid((byte[])this.m_properties[11, i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600E48E RID: 58510 RVA: 0x0059D5E0 File Offset: 0x0059B7E0
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		public SPRecycleBinItem GetItemById(Guid id)
		{
			int num = this.FindRowIndex(id);
			if (num >= 0)
			{
				return new SPRecycleBinItem(this, num);
			}
			throw new ArgumentException();
		}

		// Token: 0x0600E48F RID: 58511 RVA: 0x0059D608 File Offset: 0x0059B808
		private Guid[] GetSortedIds(out SPRecycleBinItemType[] itemTypes)
		{
			Guid[] array = new Guid[this.Count];
			itemTypes = new SPRecycleBinItemType[this.Count];
			SPRecycleBinItem[] array2 = new SPRecycleBinItem[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = new Guid((byte[])this.m_properties[11, i]);
				array2[i] = this[i];
			}
			Array.Sort<SPRecycleBinItem, Guid>(array2, array, null);
			for (int j = 0; j < array2.Length; j++)
			{
				itemTypes[j] = array2[j].ItemType;
			}
			return array;
		}

		// Token: 0x0600E490 RID: 58512 RVA: 0x0059D69C File Offset: 0x0059B89C
		private Guid[] GetSortedIds(Guid[] ids, out SPRecycleBinItemType[] itemTypes)
		{
			itemTypes = new SPRecycleBinItemType[ids.Length];
			if (ids.Length < 1)
			{
				return ids;
			}
			if (ids.Length == 1)
			{
				SPRecycleBinItem itemById = this.GetItemById(ids[0]);
				if (itemById != null)
				{
					itemTypes[0] = itemById.ItemType;
				}
				return ids;
			}
			SPRecycleBinItem[] array = new SPRecycleBinItem[ids.Length];
			for (int i = 0; i < ids.Length; i++)
			{
				int num = this.FindRowIndex(ids[i]);
				if (num == -1)
				{
					throw new ArgumentException("ids");
				}
				array[i] = this[num];
			}
			Array.Sort<SPRecycleBinItem, Guid>(array, ids, null);
			for (int j = 0; j < array.Length; j++)
			{
				itemTypes[j] = array[j].ItemType;
			}
			return ids;
		}

		// Token: 0x0600E491 RID: 58513 RVA: 0x0059D750 File Offset: 0x0059B950
		private Guid[] GetSortedFirstStageIds()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].ItemState == SPRecycleBinItemState.FirstStageRecycleBin)
				{
					arrayList.Add(this[i]);
				}
			}
			arrayList.Sort();
			Guid[] array = new Guid[arrayList.Count];
			for (int j = 0; j < arrayList.Count; j++)
			{
				array[j] = ((SPRecycleBinItem)arrayList[j]).ID;
			}
			return array;
		}

		// Token: 0x0600E492 RID: 58514 RVA: 0x0059D7D4 File Offset: 0x0059B9D4
		private Guid[] GetSortedSecondStageIds()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].ItemState == SPRecycleBinItemState.SecondStageRecycleBin)
				{
					arrayList.Add(this[i]);
				}
			}
			arrayList.Sort();
			Guid[] array = new Guid[arrayList.Count];
			for (int j = 0; j < arrayList.Count; j++)
			{
				array[j] = ((SPRecycleBinItem)arrayList[j]).ID;
			}
			return array;
		}

		// Token: 0x0600E493 RID: 58515 RVA: 0x0059D858 File Offset: 0x0059BA58
		internal Guid[] GetItemIds()
		{
			Guid[] array = new Guid[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = this[i].ID;
			}
			return array;
		}

		// Token: 0x170045D7 RID: 17879
		// (get) Token: 0x0600E494 RID: 58516 RVA: 0x0059D89B File Offset: 0x0059BA9B
		public Guid LastProcessedId
		{
			get
			{
				return this.m_LastProcessedId;
			}
		}

		// Token: 0x0600E495 RID: 58517 RVA: 0x0059D8A3 File Offset: 0x0059BAA3
		public void MoveToSecondStage(Guid[] ids)
		{
			this.MoveToSecondStage(ids, false);
		}

		// Token: 0x0600E496 RID: 58518 RVA: 0x0059D8B0 File Offset: 0x0059BAB0
		public void MoveToSecondStage(Guid[] ids, bool deleteIfTooBig)
		{
			if (this.BinType != SPRecycleBinType.RecycleBin && this.BinType != SPRecycleBinType.SiteRecycleBin)
			{
				throw new InvalidOperationException();
			}
			if (this.WebApplication.SecondStageRecycleBinQuota == 0)
			{
				throw new InvalidOperationException();
			}
			if (!SPRecycleBinUtility.IsDisallowRBOpWhenReadOnlyKillSwitchActive && this.Site.ReadOnly)
			{
				throw new SPException(SPResource.GetString("SiteStatusBarMessageReadOnly", new object[0]));
			}
			if (ids == null || ids.Length == 0)
			{
				return;
			}
			if (SPUtility.ShouldSecurityTrimRecycleBin(this.Web))
			{
				SPRecycleBinUtility.MoveToSecondStage(this.Site, this.Web, ids, false, this.m_bShowOnlyMyItems);
			}
			else
			{
				for (int i = 0; i < ids.Length; i++)
				{
					this.m_LastProcessedId = ids[i];
					SPRecycleBinUtility.MoveToSecondStage(this.Site, this.Web, ids[i]);
				}
			}
			this.SetAsDirty();
		}

		// Token: 0x0600E497 RID: 58519 RVA: 0x0059D988 File Offset: 0x0059BB88
		[ClientCallableMethod(Name = "MoveAllToSecondStage")]
		internal void MoveAllToSecondStage_Client()
		{
			if (this.WebApplication.SecondStageRecycleBinQuota == 0)
			{
				this.DeleteAll();
				return;
			}
			this.MoveAllToSecondStage();
		}

		// Token: 0x0600E498 RID: 58520 RVA: 0x0059D9A4 File Offset: 0x0059BBA4
		public void MoveAllToSecondStage()
		{
			if (this.WebApplication.SecondStageRecycleBinQuota == 0)
			{
				throw new InvalidOperationException();
			}
			if (!SPRecycleBinUtility.IsDisallowRBOpWhenReadOnlyKillSwitchActive && this.Site.ReadOnly)
			{
				throw new SPException(SPResource.GetString("SiteStatusBarMessageReadOnly", new object[0]));
			}
			if (SPUtility.ShouldSecurityTrimRecycleBin(this.Web) && !this.m_bShowOnlyMyItems)
			{
				this.ProcessAllWebRecycleBinItemsInBatches(new SPRecycleBinItemCollection.RecycleBinItemsBatchHandler(this.MoveToSecondStageAllWebRecycleBinHandler));
				return;
			}
			Guid[] sortedFirstStageIds = this.GetSortedFirstStageIds();
			if (sortedFirstStageIds.Length > 0)
			{
				for (int i = 0; i < sortedFirstStageIds.Length; i++)
				{
					this.m_LastProcessedId = sortedFirstStageIds[i];
					SPRecycleBinUtility.MoveToSecondStage(this.Site, this.Web, sortedFirstStageIds[i]);
				}
				this.SetAsDirty();
			}
		}

		// Token: 0x0600E499 RID: 58521 RVA: 0x0059DA67 File Offset: 0x0059BC67
		public void Delete(Guid[] ids)
		{
			this.Delete(ids, null, false);
		}

		// Token: 0x0600E49A RID: 58522 RVA: 0x0059DA74 File Offset: 0x0059BC74
		internal void Delete(Guid[] ids, SPWeb scopedWeb, bool skipSecurityCheck)
		{
			if (ids == null || ids.Length == 0)
			{
				return;
			}
			if (!this.Site.ContentDatabase.SupportsRecycleBin3Functions || this.m_bContentInited)
			{
				if (ids.Length > 1)
				{
					SPRecycleBinItemType[] array;
					ids = this.GetSortedIds(ids, out array);
					Array.Reverse(ids);
				}
				this.DeleteCore(ids, false, scopedWeb, skipSecurityCheck);
				return;
			}
			SPRecycleBinItemCollection recycleBinItemsByIds = SPRecycleBinUtility.GetRecycleBinItemsByIds(this.Site, this.Web, ids, this.m_bShowOnlyMyItems);
			if (!recycleBinItemsByIds.m_bContentInited)
			{
				throw new InvalidOperationException("pre-emptive exit of recursive loop");
			}
			if (recycleBinItemsByIds.Count != ids.Length)
			{
				ULS.SendTraceTag(22913305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin operation Delete error: itemsToDelete.Count ({0}) != ids.Length ({1})", new object[] { recycleBinItemsByIds.Count, ids.Length });
			}
			recycleBinItemsByIds.Delete(ids, scopedWeb, true);
		}

		// Token: 0x0600E49B RID: 58523 RVA: 0x0059DB40 File Offset: 0x0059BD40
		private void DeleteCore(Guid[] ids, bool ignoreNotFound)
		{
			this.DeleteCore(ids, ignoreNotFound, null, false);
		}

		// Token: 0x0600E49C RID: 58524 RVA: 0x0059DB4C File Offset: 0x0059BD4C
		private void DeleteCore(Guid[] ids, bool ignoreNotFound, SPWeb scopedWeb, bool skipSecurityCheck)
		{
			if (ids == null || ids.Length == 0)
			{
				return;
			}
			foreach (Guid guid in ids)
			{
				this.DeleteApp(guid, scopedWeb);
			}
			int num;
			SPRecycleBinUtility.Delete(this.Site, this.Web, ids, ignoreNotFound, out num, out this.m_LastProcessedId, this.m_bShowOnlyMyItems, skipSecurityCheck);
			this.SetAsDirty();
			if ((-2147024896 | num) == -2147024860)
			{
				throw new SPQueryThrottledException();
			}
			if (num != 0)
			{
				throw new ArgumentOutOfRangeException("ids");
			}
		}

		// Token: 0x0600E49D RID: 58525 RVA: 0x0059DBD4 File Offset: 0x0059BDD4
		internal void RestoreApp(Guid id)
		{
			SPRecycleBinItem itemById = this.GetItemById(id);
			if (itemById != null && itemById.ItemType == SPRecycleBinItemType.App)
			{
				itemById.Restore();
			}
		}

		// Token: 0x0600E49E RID: 58526 RVA: 0x0059DBFC File Offset: 0x0059BDFC
		internal void DeleteApp(Guid id)
		{
			this.DeleteApp(id, null);
		}

		// Token: 0x0600E49F RID: 58527 RVA: 0x0059DC08 File Offset: 0x0059BE08
		internal void DeleteApp(Guid id, SPWeb scopedWeb)
		{
			SPRecycleBinItem itemById = this.GetItemById(id);
			if (itemById != null && itemById.ItemType == SPRecycleBinItemType.App)
			{
				itemById.DeleteApp(scopedWeb);
			}
		}

		// Token: 0x0600E4A0 RID: 58528 RVA: 0x0059DC31 File Offset: 0x0059BE31
		public void Restore(Guid[] ids)
		{
			this.Restore(ids, false, false, false);
		}

		// Token: 0x0600E4A1 RID: 58529 RVA: 0x0059DC40 File Offset: 0x0059BE40
		internal void Restore(Guid[] ids, bool bIgnoreExistingItems, bool bRenameExistingItems, bool skipSecurityCheck)
		{
			if (ids == null || ids.Length == 0)
			{
				return;
			}
			if (!this.Site.ContentDatabase.SupportsRecycleBin3Functions || (this.m_bContentInited && (this.m_bShowOnlyMyItems || skipSecurityCheck || !SPUtility.ShouldSecurityTrimRecycleBin(this.Web))))
			{
				SPRecycleBinItemType[] array;
				ids = this.GetSortedIds(ids, out array);
				this.RestoreCore(ids, array, bIgnoreExistingItems, bRenameExistingItems);
				return;
			}
			SPRecycleBinItemCollection recycleBinItemsByIds = SPRecycleBinUtility.GetRecycleBinItemsByIds(this.Site, this.Web, ids, this.m_bShowOnlyMyItems);
			if (!recycleBinItemsByIds.m_bContentInited)
			{
				throw new InvalidOperationException("pre-emptive exit of recursive loop");
			}
			if (recycleBinItemsByIds.Count != ids.Length)
			{
				ULS.SendTraceTag(22913306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin operation Restore error: itemsToRestore.Count ({0}) != ids.Length ({1})", new object[] { recycleBinItemsByIds.Count, ids.Length });
			}
			recycleBinItemsByIds.Restore(ids, bIgnoreExistingItems, bRenameExistingItems, true);
		}

		// Token: 0x0600E4A2 RID: 58530 RVA: 0x0059DD20 File Offset: 0x0059BF20
		private void RestoreCore(Guid[] ids, SPRecycleBinItemType[] types, bool bIgnoreExistingItems, bool bRenameExistingItems)
		{
			if (ids == null || ids.Length == 0)
			{
				return;
			}
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			bool flag = false;
			try
			{
				if (ids.Length > 1)
				{
					if (this.BinType == SPRecycleBinType.SiteRecycleBin)
					{
						for (int i = 0; i < ids.Length; i++)
						{
							SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORES);
							if (this.Site != null)
							{
								ULS.SendTraceTag(18212801U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", new object[]
								{
									types[i].ToString(),
									ids[i].ToString("B"),
									this.BinType.ToString(),
									this.Site.ID.ToString("B")
								});
							}
							this.m_LastProcessedId = ids[i];
							int num = 1;
							for (int j = 0; j < num; j++)
							{
								try
								{
									if (types[i] == SPRecycleBinItemType.App)
									{
										this.RestoreApp(ids[i]);
									}
									else
									{
										if (types[i] == SPRecycleBinItemType.Web)
										{
											flag = true;
										}
										this.Site.Request.RestoreAdminRecycleBinItem(this.Site.Url, ids[i], sp2DSafeArrayWriter);
									}
								}
								catch (SPException ex)
								{
									if (ex.ErrorCode != -2147024816)
									{
										throw;
									}
									if (bRenameExistingItems && j == 0)
									{
										if (this.FRenameExistingItem(this.m_LastProcessedId))
										{
											num = 2;
										}
										else if (!bIgnoreExistingItems)
										{
											throw;
										}
									}
									else if (!bIgnoreExistingItems)
									{
										throw;
									}
								}
							}
						}
					}
					else
					{
						for (int k = 0; k < ids.Length; k++)
						{
							SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORES);
							if (this.Site != null)
							{
								ULS.SendTraceTag(18212802U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", new object[]
								{
									types[k].ToString(),
									ids[k].ToString("B"),
									this.BinType.ToString(),
									this.Site.ID.ToString("B")
								});
							}
							this.m_LastProcessedId = ids[k];
							int num2 = 1;
							for (int l = 0; l < num2; l++)
							{
								try
								{
									if (types[k] == SPRecycleBinItemType.App)
									{
										this.RestoreApp(ids[k]);
									}
									else
									{
										if (types[k] == SPRecycleBinItemType.Web)
										{
											flag = true;
										}
										this.Web.Request.RestoreRecycleBinItem(this.Web.Url, ids[k], sp2DSafeArrayWriter, this.m_bShowOnlyMyItems);
									}
								}
								catch (SPException ex2)
								{
									if (ex2.ErrorCode != -2147024816)
									{
										throw;
									}
									if (bRenameExistingItems && l == 0)
									{
										if (this.FRenameExistingItem(this.m_LastProcessedId))
										{
											num2 = 2;
										}
										else if (!bIgnoreExistingItems)
										{
											throw;
										}
									}
									else if (!bIgnoreExistingItems)
									{
										throw;
									}
								}
							}
						}
					}
				}
				else if (ids.Length == 1)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORES);
					if (this.Site != null)
					{
						ULS.SendTraceTag(18212803U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", new object[]
						{
							types[0].ToString(),
							ids[0].ToString("B"),
							this.BinType.ToString(),
							this.Site.ID.ToString("B")
						});
					}
					this.m_LastProcessedId = ids[0];
					if (types[0] == SPRecycleBinItemType.Web)
					{
						flag = true;
					}
					int num3 = 1;
					for (int m = 0; m < num3; m++)
					{
						try
						{
							if (types[0] == SPRecycleBinItemType.App)
							{
								this.RestoreApp(this.m_LastProcessedId);
							}
							else if (this.BinType == SPRecycleBinType.SiteRecycleBin)
							{
								this.Site.Request.RestoreAdminRecycleBinItem(this.Site.Url, this.m_LastProcessedId, sp2DSafeArrayWriter);
							}
							else
							{
								this.Web.Request.RestoreRecycleBinItem(this.Web.Url, this.m_LastProcessedId, sp2DSafeArrayWriter, this.m_bShowOnlyMyItems);
							}
						}
						catch (SPException ex3)
						{
							if (ex3.ErrorCode != -2147024816)
							{
								throw;
							}
							if (bRenameExistingItems && m == 0)
							{
								if (this.FRenameExistingItem(this.m_LastProcessedId))
								{
									num3 = 2;
								}
								else if (!bIgnoreExistingItems)
								{
									throw;
								}
							}
							else if (!bIgnoreExistingItems)
							{
								throw;
							}
						}
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(1975833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Items restored. Checking if parent site collection {0} needs upgrade", new object[] { this.Site.Url });
					if (this.Site.NeedsUpgradeByType(false, true))
					{
						ULS.SendTraceTag(1975834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site collection {0} needs upgrade. Running B2B upgrade on it.", new object[] { this.Site.Url });
						this.Site.RunUpgradeSiteSession(false, false, false);
					}
				}
			}
			catch (SPQueryThrottledException)
			{
				throw;
			}
			catch (SPException ex4)
			{
				if (ids.Length == 1 && ex4.ErrorCode == -2147023728)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTOREOTHERCONFLICTS);
					throw new ArgumentOutOfRangeException("ids");
				}
				SPRecycleBinRestoreErrorData errorData = SPRecycleBinRestoreErrorData.GetErrorData(ex4, this.GetItemById(this.m_LastProcessedId), sp2DSafeArrayWriter);
				SPRecycleBinUtility.ThrowAppropriateRestoreException(errorData);
				throw;
			}
			this.SetAsDirty();
		}

		// Token: 0x0600E4A3 RID: 58531 RVA: 0x0059E2C8 File Offset: 0x0059C4C8
		private bool FRenameExistingItem(Guid id)
		{
			if (!this.Site.ContentDatabase.SupportsPrefixSuffixForUniqueFileName)
			{
				return false;
			}
			int num = this.FindRowIndex(id);
			if (num >= 0)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPRecycleBinItem sprecycleBinItem = new SPRecycleBinItem(this, num);
						if (sprecycleBinItem.ItemType == SPRecycleBinItemType.File)
						{
							SPResourcePath spresourcePath = SPUtility.StoreUrlComponentsToServerUrl(sprecycleBinItem.DirNamePath, sprecycleBinItem.LeafNamePath);
							SPFile file = sprecycleBinItem.Web.GetFile(spresourcePath);
							if (file.Exists)
							{
								ULS.SendTraceTag(7354273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting file rename to allow restore from the recycle bin. File {0} in Site {1}", new object[]
								{
									file.UniqueId.ToString("B"),
									this.Site.ID.ToString("B")
								});
								SPResourcePath uniqueFilename = file.ParentFolder.GetUniqueFilename(sprecycleBinItem.LeafNamePath, SPResourcePath.FromDecodedUrl("("), SPResourcePath.FromDecodedUrl(")"));
								SPResourcePath spresourcePath2 = SPUtility.StoreUrlComponentsToServerUrl(sprecycleBinItem.DirNamePath, uniqueFilename);
								file.MoveTo(spresourcePath2, SPMoveOperations.None);
								return true;
							}
						}
						else if (sprecycleBinItem.ItemType == SPRecycleBinItemType.Folder)
						{
							SPResourcePath spresourcePath3 = SPUtility.StoreUrlComponentsToServerUrl(sprecycleBinItem.DirNamePath, sprecycleBinItem.LeafNamePath);
							SPFolder folder = sprecycleBinItem.Web.GetFolder(spresourcePath3);
							if (folder.Exists)
							{
								ULS.SendTraceTag(7354274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting folder rename to allow restore from the recycle bin. Folder {0} in Site {1}", new object[]
								{
									folder.UniqueId.ToString("B"),
									this.Site.ID.ToString("B")
								});
								SPResourcePath uniqueFilename2 = folder.ParentFolder.GetUniqueFilename(sprecycleBinItem.LeafNamePath, SPResourcePath.FromDecodedUrl("("), SPResourcePath.FromDecodedUrl(")"));
								SPResourcePath spresourcePath4 = SPUtility.StoreUrlComponentsToServerUrl(sprecycleBinItem.DirNamePath, uniqueFilename2);
								folder.MoveTo(spresourcePath4);
								return true;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7354275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception thrown attempting to rename the file or folder for recycle bin item {0} in Site {1}. Details: {2}", new object[]
						{
							id.ToString("B"),
							this.Site.ID.ToString("B"),
							ex.Message
						});
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600E4A4 RID: 58532 RVA: 0x0059E554 File Offset: 0x0059C754
		[ClientCallableMethod(ClientMethodEndCodeSnippet = "EmptyCollectionData();")]
		public void DeleteAll()
		{
			if (SPUtility.ShouldSecurityTrimRecycleBin(this.Web) && !this.m_bShowOnlyMyItems)
			{
				this.ProcessAllWebRecycleBinItemsInBatches(new SPRecycleBinItemCollection.RecycleBinItemsBatchHandler(this.DeleteAllWebRecycleBinHandler));
				return;
			}
			SPRecycleBinItemType[] array;
			Guid[] sortedIds = this.GetSortedIds(out array);
			Array.Reverse(sortedIds);
			this.DeleteCore(sortedIds, true);
		}

		// Token: 0x0600E4A5 RID: 58533 RVA: 0x0059E5A0 File Offset: 0x0059C7A0
		[ClientCallableMethod(ClientMethodEndCodeSnippet = "EmptyCollectionData();")]
		[ClientCallableExceptionConstraint(FixedId = "ex3", ErrorCode = -2130575168, Condition = "Recycle Bin item contains duplicate field values for a field where Field.EnforceUniqueValues is TRUE.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "ex4", ErrorCode = -2147024816, Condition = "Another file or folder with the same name already exists in the original location.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "ex2", ErrorCode = -2147024713, Condition = "Another list with the same name already exists in the original location.", ErrorType = typeof(SPException))]
		public void RestoreAll()
		{
			this.RestoreAll(false);
		}

		// Token: 0x0600E4A6 RID: 58534 RVA: 0x0059E5AC File Offset: 0x0059C7AC
		public void RestoreAll(bool ignoreExistingItems)
		{
			if (SPUtility.ShouldSecurityTrimRecycleBin(this.Web) && !this.m_bShowOnlyMyItems)
			{
				this.ProcessAllWebRecycleBinItemsInBatches(new SPRecycleBinItemCollection.RecycleBinItemsBatchHandler(this.RestoreAllWebRecycleBinHandler));
				return;
			}
			SPRecycleBinItemType[] array;
			Guid[] sortedIds = this.GetSortedIds(out array);
			this.RestoreCore(sortedIds, array, ignoreExistingItems, false);
		}

		// Token: 0x0600E4A7 RID: 58535 RVA: 0x0059E5F4 File Offset: 0x0059C7F4
		[ClientCallableMethod]
		internal void DeleteAllSecondStageItems()
		{
			if (this.BinType != SPRecycleBinType.SiteRecycleBin)
			{
				throw new InvalidOperationException();
			}
			Guid[] sortedSecondStageIds = this.GetSortedSecondStageIds();
			Array.Reverse(sortedSecondStageIds);
			this.DeleteCore(sortedSecondStageIds, true);
		}

		// Token: 0x0600E4A8 RID: 58536 RVA: 0x0059E628 File Offset: 0x0059C828
		private void ProcessAllWebRecycleBinItemsInBatches(SPRecycleBinItemCollection.RecycleBinItemsBatchHandler handler)
		{
			SPRecycleBinQuery sprecycleBinQuery = new SPRecycleBinQuery();
			sprecycleBinQuery.ShowOnlyMyItems = false;
			SPRecycleBinItemCollection recycleBinItems;
			do
			{
				recycleBinItems = SPRecycleBinUtility.GetRecycleBinItems(null, this.Web, sprecycleBinQuery);
				handler(recycleBinItems);
			}
			while (recycleBinItems.Count > 0);
		}

		// Token: 0x0600E4A9 RID: 58537 RVA: 0x0059E660 File Offset: 0x0059C860
		private void MoveToSecondStageAllWebRecycleBinHandler(SPRecycleBinItemCollection items)
		{
			Guid[] sortedFirstStageIds = items.GetSortedFirstStageIds();
			SPRecycleBinUtility.MoveToSecondStage(this.Site, this.Web, sortedFirstStageIds, true, false);
		}

		// Token: 0x0600E4AA RID: 58538 RVA: 0x0059E68C File Offset: 0x0059C88C
		private void RestoreAllWebRecycleBinHandler(SPRecycleBinItemCollection items)
		{
			SPRecycleBinItemType[] array;
			Guid[] sortedIds = items.GetSortedIds(out array);
			items.RestoreCore(sortedIds, array, true, false);
		}

		// Token: 0x0600E4AB RID: 58539 RVA: 0x0059E6AC File Offset: 0x0059C8AC
		private void DeleteAllWebRecycleBinHandler(SPRecycleBinItemCollection items)
		{
			SPRecycleBinItemType[] array;
			Guid[] sortedIds = items.GetSortedIds(out array);
			items.DeleteCore(sortedIds, true, this.Web, true);
		}

		// Token: 0x04008FDC RID: 36828
		private readonly SPWeb m_web;

		// Token: 0x04008FDD RID: 36829
		private readonly SPSite m_site;

		// Token: 0x04008FDE RID: 36830
		internal object[,] m_properties;

		// Token: 0x04008FDF RID: 36831
		private bool m_bContentInited;

		// Token: 0x04008FE0 RID: 36832
		private int m_numberOfItems;

		// Token: 0x04008FE1 RID: 36833
		private readonly SPRecycleBinType m_binType;

		// Token: 0x04008FE2 RID: 36834
		private bool m_fromUI;

		// Token: 0x04008FE3 RID: 36835
		private SPRecycleBinItemCollectionPosition m_itemCollectionPosition;

		// Token: 0x04008FE4 RID: 36836
		private bool m_bShowOnlyMyItems = true;

		// Token: 0x04008FE5 RID: 36837
		internal Dictionary<Guid, SPWeb> m_dictWebs = new Dictionary<Guid, SPWeb>();

		// Token: 0x04008FE6 RID: 36838
		private Guid m_LastProcessedId;

		// Token: 0x020015E3 RID: 5603
		// (Invoke) Token: 0x0600E4AD RID: 58541
		private delegate void RecycleBinItemsBatchHandler(SPRecycleBinItemCollection items);
	}
}
