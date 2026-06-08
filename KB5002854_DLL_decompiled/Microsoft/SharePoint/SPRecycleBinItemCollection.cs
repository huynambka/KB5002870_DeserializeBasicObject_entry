using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RecycleBinItemCollection", ServerTypeId = "{9bfb60cf-1aca-484c-a845-5f2d4ef20865}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPRecycleBinItem), SampleUrl = "{apiroot}/web/RecycleBin")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRecycleBinItemCollection : SPBaseCollection
{
	private delegate void RecycleBinItemsBatchHandler(SPRecycleBinItemCollection items);

	private readonly SPWeb m_web;

	private readonly SPSite m_site;

	internal object[,] m_properties;

	private bool m_bContentInited;

	private int m_numberOfItems;

	private readonly SPRecycleBinType m_binType;

	private bool m_fromUI;

	private SPRecycleBinItemCollectionPosition m_itemCollectionPosition;

	private bool m_bShowOnlyMyItems = true;

	internal Dictionary<Guid, SPWeb> m_dictWebs = new Dictionary<Guid, SPWeb>();

	private Guid m_LastProcessedId;

	public SPWeb Web => m_web;

	public SPSite Site
	{
		get
		{
			if (m_site != null)
			{
				return m_site;
			}
			return m_web.Site;
		}
	}

	private SPWebApplication WebApplication
	{
		get
		{
			if (Site != null)
			{
				return Site.WebApplication;
			}
			return Web.Site.WebApplication;
		}
	}

	public SPRecycleBinType BinType => m_binType;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureContent();
			return m_numberOfItems;
		}
	}

	public SPRecycleBinItemCollectionPosition ItemCollectionPosition => m_itemCollectionPosition;

	internal override bool IsDirty => !m_bContentInited;

	internal bool ShowOnlyMyItems => m_bShowOnlyMyItems;

	public SPRecycleBinItem this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new SPRecycleBinItem(this, index);
		}
	}

	public Guid LastProcessedId => m_LastProcessedId;

	internal SPRecycleBinItemCollection(SPWeb web)
	{
		m_web = web;
		m_binType = SPRecycleBinType.RecycleBin;
	}

	internal SPRecycleBinItemCollection(SPWeb web, bool showOnlyMyItems)
	{
		m_web = web;
		m_binType = SPRecycleBinType.RecycleBin;
		m_bShowOnlyMyItems = showOnlyMyItems;
	}

	internal SPRecycleBinItemCollection(SPSite site, SPRecycleBinType binType)
	{
		m_site = site;
		m_binType = binType;
	}

	internal SPRecycleBinItemCollection(SPWeb web, object[,] properties, int itemCount, SPRecycleBinItemCollectionPosition itemCollectionPosition, bool showOnlyMyItems)
	{
		m_web = web;
		m_binType = SPRecycleBinType.RecycleBin;
		m_properties = properties;
		m_numberOfItems = itemCount;
		m_fromUI = true;
		m_bContentInited = true;
		m_itemCollectionPosition = itemCollectionPosition;
		m_bShowOnlyMyItems = showOnlyMyItems;
	}

	internal SPRecycleBinItemCollection(SPSite site, object[,] properties, int itemCount, SPRecycleBinItemCollectionPosition itemCollectionPosition)
	{
		m_site = site;
		m_binType = SPRecycleBinType.SiteRecycleBin;
		m_properties = properties;
		m_numberOfItems = itemCount;
		m_fromUI = true;
		m_bContentInited = true;
		m_itemCollectionPosition = itemCollectionPosition;
	}

	internal void EnsureContent()
	{
		if (!m_bContentInited)
		{
			object pvarItems = null;
			uint pdwNumberOfItems = 0u;
			if (BinType == SPRecycleBinType.SiteRecycleBin)
			{
				m_site.Request.GetAdminRecycleBinItems(m_site.Url, out pvarItems, out pdwNumberOfItems);
			}
			else
			{
				m_web.Request.GetRecycleBinItems(m_web.Url, out pvarItems, out pdwNumberOfItems);
			}
			m_properties = (object[,])pvarItems;
			m_numberOfItems = (int)pdwNumberOfItems;
			m_bContentInited = true;
		}
	}

	internal void SetAsDirty()
	{
		if (!m_fromUI)
		{
			m_bContentInited = false;
		}
	}

	internal override void Undirty()
	{
		EnsureContent();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	private int FindRowIndex(Guid id)
	{
		for (int i = 0; i < Count; i++)
		{
			if (id == new Guid((byte[])m_properties[11, i]))
			{
				return i;
			}
		}
		return -1;
	}

	[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
	public SPRecycleBinItem GetItemById(Guid id)
	{
		int num = FindRowIndex(id);
		if (num >= 0)
		{
			return new SPRecycleBinItem(this, num);
		}
		throw new ArgumentException();
	}

	private Guid[] GetSortedIds(out SPRecycleBinItemType[] itemTypes)
	{
		Guid[] array = new Guid[Count];
		itemTypes = new SPRecycleBinItemType[Count];
		SPRecycleBinItem[] array2 = new SPRecycleBinItem[Count];
		for (int i = 0; i < Count; i++)
		{
			ref Guid reference = ref array[i];
			reference = new Guid((byte[])m_properties[11, i]);
			array2[i] = this[i];
		}
		Array.Sort(array2, array, null);
		for (int j = 0; j < array2.Length; j++)
		{
			itemTypes[j] = array2[j].ItemType;
		}
		return array;
	}

	private Guid[] GetSortedIds(Guid[] ids, out SPRecycleBinItemType[] itemTypes)
	{
		itemTypes = new SPRecycleBinItemType[ids.Length];
		if (ids.Length < 1)
		{
			return ids;
		}
		if (ids.Length == 1)
		{
			SPRecycleBinItem itemById = GetItemById(ids[0]);
			if (itemById != null)
			{
				itemTypes[0] = itemById.ItemType;
			}
			return ids;
		}
		SPRecycleBinItem[] array = new SPRecycleBinItem[ids.Length];
		for (int i = 0; i < ids.Length; i++)
		{
			int num = FindRowIndex(ids[i]);
			if (num == -1)
			{
				throw new ArgumentException("ids");
			}
			array[i] = this[num];
		}
		Array.Sort(array, ids, null);
		for (int j = 0; j < array.Length; j++)
		{
			itemTypes[j] = array[j].ItemType;
		}
		return ids;
	}

	private Guid[] GetSortedFirstStageIds()
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < Count; i++)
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
			ref Guid reference = ref array[j];
			reference = ((SPRecycleBinItem)arrayList[j]).ID;
		}
		return array;
	}

	private Guid[] GetSortedSecondStageIds()
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < Count; i++)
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
			ref Guid reference = ref array[j];
			reference = ((SPRecycleBinItem)arrayList[j]).ID;
		}
		return array;
	}

	internal Guid[] GetItemIds()
	{
		Guid[] array = new Guid[Count];
		for (int i = 0; i < Count; i++)
		{
			ref Guid reference = ref array[i];
			reference = this[i].ID;
		}
		return array;
	}

	public void MoveToSecondStage(Guid[] ids)
	{
		MoveToSecondStage(ids, deleteIfTooBig: false);
	}

	public void MoveToSecondStage(Guid[] ids, bool deleteIfTooBig)
	{
		if (BinType != SPRecycleBinType.RecycleBin && BinType != SPRecycleBinType.SiteRecycleBin)
		{
			throw new InvalidOperationException();
		}
		if (WebApplication.SecondStageRecycleBinQuota == 0)
		{
			throw new InvalidOperationException();
		}
		if (!SPRecycleBinUtility.IsDisallowRBOpWhenReadOnlyKillSwitchActive && Site.ReadOnly)
		{
			throw new SPException(SPResource.GetString("SiteStatusBarMessageReadOnly"));
		}
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		if (SPUtility.ShouldSecurityTrimRecycleBin(Web))
		{
			SPRecycleBinUtility.MoveToSecondStage(Site, Web, ids, skipSecurityCheck: false, m_bShowOnlyMyItems);
		}
		else
		{
			for (int i = 0; i < ids.Length; i++)
			{
				m_LastProcessedId = ids[i];
				SPRecycleBinUtility.MoveToSecondStage(Site, Web, ids[i]);
			}
		}
		SetAsDirty();
	}

	[ClientCallableMethod(Name = "MoveAllToSecondStage")]
	internal void MoveAllToSecondStage_Client()
	{
		if (WebApplication.SecondStageRecycleBinQuota == 0)
		{
			DeleteAll();
		}
		else
		{
			MoveAllToSecondStage();
		}
	}

	public void MoveAllToSecondStage()
	{
		if (WebApplication.SecondStageRecycleBinQuota == 0)
		{
			throw new InvalidOperationException();
		}
		if (!SPRecycleBinUtility.IsDisallowRBOpWhenReadOnlyKillSwitchActive && Site.ReadOnly)
		{
			throw new SPException(SPResource.GetString("SiteStatusBarMessageReadOnly"));
		}
		if (SPUtility.ShouldSecurityTrimRecycleBin(Web) && !m_bShowOnlyMyItems)
		{
			ProcessAllWebRecycleBinItemsInBatches(MoveToSecondStageAllWebRecycleBinHandler);
			return;
		}
		Guid[] sortedFirstStageIds = GetSortedFirstStageIds();
		if (sortedFirstStageIds.Length > 0)
		{
			for (int i = 0; i < sortedFirstStageIds.Length; i++)
			{
				m_LastProcessedId = sortedFirstStageIds[i];
				SPRecycleBinUtility.MoveToSecondStage(Site, Web, sortedFirstStageIds[i]);
			}
			SetAsDirty();
		}
	}

	public void Delete(Guid[] ids)
	{
		Delete(ids, null, skipSecurityCheck: false);
	}

	internal void Delete(Guid[] ids, SPWeb scopedWeb, bool skipSecurityCheck)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		if (Site.ContentDatabase.SupportsRecycleBin3Functions && !m_bContentInited)
		{
			SPRecycleBinItemCollection recycleBinItemsByIds = SPRecycleBinUtility.GetRecycleBinItemsByIds(Site, Web, ids, m_bShowOnlyMyItems);
			if (!recycleBinItemsByIds.m_bContentInited)
			{
				throw new InvalidOperationException("pre-emptive exit of recursive loop");
			}
			if (recycleBinItemsByIds.Count != ids.Length)
			{
				ULS.SendTraceTag(22913305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin operation Delete error: itemsToDelete.Count ({0}) != ids.Length ({1})", recycleBinItemsByIds.Count, ids.Length);
			}
			recycleBinItemsByIds.Delete(ids, scopedWeb, skipSecurityCheck: true);
		}
		else
		{
			if (ids.Length > 1)
			{
				ids = GetSortedIds(ids, out var _);
				Array.Reverse(ids);
			}
			DeleteCore(ids, ignoreNotFound: false, scopedWeb, skipSecurityCheck);
		}
	}

	private void DeleteCore(Guid[] ids, bool ignoreNotFound)
	{
		DeleteCore(ids, ignoreNotFound, null, skipSecurityCheck: false);
	}

	private void DeleteCore(Guid[] ids, bool ignoreNotFound, SPWeb scopedWeb, bool skipSecurityCheck)
	{
		if (ids != null && ids.Length != 0)
		{
			foreach (Guid id in ids)
			{
				DeleteApp(id, scopedWeb);
			}
			SPRecycleBinUtility.Delete(Site, Web, ids, ignoreNotFound, out var returnValue, out m_LastProcessedId, m_bShowOnlyMyItems, skipSecurityCheck);
			SetAsDirty();
			if ((-2147024896 | returnValue) == -2147024860)
			{
				throw new SPQueryThrottledException();
			}
			if (returnValue != 0)
			{
				throw new ArgumentOutOfRangeException("ids");
			}
		}
	}

	internal void RestoreApp(Guid id)
	{
		SPRecycleBinItem itemById = GetItemById(id);
		if (itemById != null && itemById.ItemType == SPRecycleBinItemType.App)
		{
			itemById.Restore();
		}
	}

	internal void DeleteApp(Guid id)
	{
		DeleteApp(id, null);
	}

	internal void DeleteApp(Guid id, SPWeb scopedWeb)
	{
		SPRecycleBinItem itemById = GetItemById(id);
		if (itemById != null && itemById.ItemType == SPRecycleBinItemType.App)
		{
			itemById.DeleteApp(scopedWeb);
		}
	}

	public void Restore(Guid[] ids)
	{
		Restore(ids, bIgnoreExistingItems: false, bRenameExistingItems: false, skipSecurityCheck: false);
	}

	internal void Restore(Guid[] ids, bool bIgnoreExistingItems, bool bRenameExistingItems, bool skipSecurityCheck)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		if (Site.ContentDatabase.SupportsRecycleBin3Functions && (!m_bContentInited || (!m_bShowOnlyMyItems && !skipSecurityCheck && SPUtility.ShouldSecurityTrimRecycleBin(Web))))
		{
			SPRecycleBinItemCollection recycleBinItemsByIds = SPRecycleBinUtility.GetRecycleBinItemsByIds(Site, Web, ids, m_bShowOnlyMyItems);
			if (!recycleBinItemsByIds.m_bContentInited)
			{
				throw new InvalidOperationException("pre-emptive exit of recursive loop");
			}
			if (recycleBinItemsByIds.Count != ids.Length)
			{
				ULS.SendTraceTag(22913306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin operation Restore error: itemsToRestore.Count ({0}) != ids.Length ({1})", recycleBinItemsByIds.Count, ids.Length);
			}
			recycleBinItemsByIds.Restore(ids, bIgnoreExistingItems, bRenameExistingItems, skipSecurityCheck: true);
		}
		else
		{
			ids = GetSortedIds(ids, out var itemTypes);
			RestoreCore(ids, itemTypes, bIgnoreExistingItems, bRenameExistingItems);
		}
	}

	private void RestoreCore(Guid[] ids, SPRecycleBinItemType[] types, bool bIgnoreExistingItems, bool bRenameExistingItems)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		bool flag = false;
		try
		{
			if (ids.Length > 1)
			{
				if (BinType == SPRecycleBinType.SiteRecycleBin)
				{
					for (int i = 0; i < ids.Length; i++)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORES);
						if (Site != null)
						{
							ULS.SendTraceTag(18212801u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", types[i].ToString(), ids[i].ToString("B"), BinType.ToString(), Site.ID.ToString("B"));
						}
						m_LastProcessedId = ids[i];
						int num = 1;
						for (int j = 0; j < num; j++)
						{
							try
							{
								if (types[i] == SPRecycleBinItemType.App)
								{
									RestoreApp(ids[i]);
									continue;
								}
								if (types[i] == SPRecycleBinItemType.Web)
								{
									flag = true;
								}
								Site.Request.RestoreAdminRecycleBinItem(Site.Url, ids[i], (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
							}
							catch (SPException ex)
							{
								if (ex.ErrorCode != -2147024816)
								{
									throw;
								}
								if (bRenameExistingItems && j == 0)
								{
									if (FRenameExistingItem(m_LastProcessedId))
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
						if (Site != null)
						{
							ULS.SendTraceTag(18212802u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", types[k].ToString(), ids[k].ToString("B"), BinType.ToString(), Site.ID.ToString("B"));
						}
						m_LastProcessedId = ids[k];
						int num2 = 1;
						for (int l = 0; l < num2; l++)
						{
							try
							{
								if (types[k] == SPRecycleBinItemType.App)
								{
									RestoreApp(ids[k]);
									continue;
								}
								if (types[k] == SPRecycleBinItemType.Web)
								{
									flag = true;
								}
								Web.Request.RestoreRecycleBinItem(Web.Url, ids[k], (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, m_bShowOnlyMyItems);
							}
							catch (SPException ex2)
							{
								if (ex2.ErrorCode != -2147024816)
								{
									throw;
								}
								if (bRenameExistingItems && l == 0)
								{
									if (FRenameExistingItem(m_LastProcessedId))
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
				if (Site != null)
				{
					ULS.SendTraceTag(18212803u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", types[0].ToString(), ids[0].ToString("B"), BinType.ToString(), Site.ID.ToString("B"));
				}
				m_LastProcessedId = ids[0];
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
							RestoreApp(m_LastProcessedId);
						}
						else if (BinType == SPRecycleBinType.SiteRecycleBin)
						{
							Site.Request.RestoreAdminRecycleBinItem(Site.Url, m_LastProcessedId, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
						}
						else
						{
							Web.Request.RestoreRecycleBinItem(Web.Url, m_LastProcessedId, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, m_bShowOnlyMyItems);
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
							if (FRenameExistingItem(m_LastProcessedId))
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
				ULS.SendTraceTag(1975833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Items restored. Checking if parent site collection {0} needs upgrade", Site.Url);
				if (Site.NeedsUpgradeByType(versionUpgrade: false, recursive: true))
				{
					ULS.SendTraceTag(1975834u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site collection {0} needs upgrade. Running B2B upgrade on it.", Site.Url);
					Site.RunUpgradeSiteSession(versionUpgrade: false, queueOnly: false, sendEmail: false);
				}
			}
		}
		catch (SPQueryThrottledException)
		{
			throw;
		}
		catch (SPException ex5)
		{
			if (ids.Length == 1 && ex5.ErrorCode == -2147023728)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTOREOTHERCONFLICTS);
				throw new ArgumentOutOfRangeException("ids");
			}
			SPRecycleBinRestoreErrorData errorData = SPRecycleBinRestoreErrorData.GetErrorData(ex5, GetItemById(m_LastProcessedId), sP2DSafeArrayWriter);
			SPRecycleBinUtility.ThrowAppropriateRestoreException(errorData);
			throw;
		}
		SetAsDirty();
	}

	private bool FRenameExistingItem(Guid id)
	{
		if (!Site.ContentDatabase.SupportsPrefixSuffixForUniqueFileName)
		{
			return false;
		}
		int num = FindRowIndex(id);
		if (num >= 0)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPRecycleBinItem sPRecycleBinItem = new SPRecycleBinItem(this, num);
					if (sPRecycleBinItem.ItemType == SPRecycleBinItemType.File)
					{
						SPResourcePath path = SPUtility.StoreUrlComponentsToServerUrl(sPRecycleBinItem.DirNamePath, sPRecycleBinItem.LeafNamePath);
						SPFile file = sPRecycleBinItem.Web.GetFile(path);
						if (file.Exists)
						{
							ULS.SendTraceTag(7354273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting file rename to allow restore from the recycle bin. File {0} in Site {1}", file.UniqueId.ToString("B"), Site.ID.ToString("B"));
							SPResourcePath uniqueFilename = file.ParentFolder.GetUniqueFilename(sPRecycleBinItem.LeafNamePath, SPResourcePath.FromDecodedUrl("("), SPResourcePath.FromDecodedUrl(")"));
							SPResourcePath newPath = SPUtility.StoreUrlComponentsToServerUrl(sPRecycleBinItem.DirNamePath, uniqueFilename);
							file.MoveTo(newPath, SPMoveOperations.None);
							return true;
						}
					}
					else if (sPRecycleBinItem.ItemType == SPRecycleBinItemType.Folder)
					{
						SPResourcePath path2 = SPUtility.StoreUrlComponentsToServerUrl(sPRecycleBinItem.DirNamePath, sPRecycleBinItem.LeafNamePath);
						SPFolder folder = sPRecycleBinItem.Web.GetFolder(path2);
						if (folder.Exists)
						{
							ULS.SendTraceTag(7354274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting folder rename to allow restore from the recycle bin. Folder {0} in Site {1}", folder.UniqueId.ToString("B"), Site.ID.ToString("B"));
							SPResourcePath uniqueFilename2 = folder.ParentFolder.GetUniqueFilename(sPRecycleBinItem.LeafNamePath, SPResourcePath.FromDecodedUrl("("), SPResourcePath.FromDecodedUrl(")"));
							SPResourcePath newPath2 = SPUtility.StoreUrlComponentsToServerUrl(sPRecycleBinItem.DirNamePath, uniqueFilename2);
							folder.MoveTo(newPath2);
							return true;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7354275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception thrown attempting to rename the file or folder for recycle bin item {0} in Site {1}. Details: {2}", id.ToString("B"), Site.ID.ToString("B"), ex.Message);
				}
			}
		}
		return false;
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "EmptyCollectionData();")]
	public void DeleteAll()
	{
		if (SPUtility.ShouldSecurityTrimRecycleBin(Web) && !m_bShowOnlyMyItems)
		{
			ProcessAllWebRecycleBinItemsInBatches(DeleteAllWebRecycleBinHandler);
			return;
		}
		SPRecycleBinItemType[] itemTypes;
		Guid[] sortedIds = GetSortedIds(out itemTypes);
		Array.Reverse(sortedIds);
		DeleteCore(sortedIds, ignoreNotFound: true);
	}

	[ClientCallableExceptionConstraint(FixedId = "ex2", ErrorCode = -2147024713, Condition = "Another list with the same name already exists in the original location.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "ex3", ErrorCode = -2130575168, Condition = "Recycle Bin item contains duplicate field values for a field where Field.EnforceUniqueValues is TRUE.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "ex4", ErrorCode = -2147024816, Condition = "Another file or folder with the same name already exists in the original location.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(ClientMethodEndCodeSnippet = "EmptyCollectionData();")]
	public void RestoreAll()
	{
		RestoreAll(ignoreExistingItems: false);
	}

	public void RestoreAll(bool ignoreExistingItems)
	{
		if (SPUtility.ShouldSecurityTrimRecycleBin(Web) && !m_bShowOnlyMyItems)
		{
			ProcessAllWebRecycleBinItemsInBatches(RestoreAllWebRecycleBinHandler);
			return;
		}
		SPRecycleBinItemType[] itemTypes;
		Guid[] sortedIds = GetSortedIds(out itemTypes);
		RestoreCore(sortedIds, itemTypes, ignoreExistingItems, bRenameExistingItems: false);
	}

	[ClientCallableMethod]
	internal void DeleteAllSecondStageItems()
	{
		if (BinType != SPRecycleBinType.SiteRecycleBin)
		{
			throw new InvalidOperationException();
		}
		Guid[] sortedSecondStageIds = GetSortedSecondStageIds();
		Array.Reverse(sortedSecondStageIds);
		DeleteCore(sortedSecondStageIds, ignoreNotFound: true);
	}

	private void ProcessAllWebRecycleBinItemsInBatches(RecycleBinItemsBatchHandler handler)
	{
		SPRecycleBinQuery sPRecycleBinQuery = new SPRecycleBinQuery();
		sPRecycleBinQuery.ShowOnlyMyItems = false;
		SPRecycleBinItemCollection recycleBinItems;
		do
		{
			recycleBinItems = SPRecycleBinUtility.GetRecycleBinItems(null, Web, sPRecycleBinQuery);
			handler(recycleBinItems);
		}
		while (recycleBinItems.Count > 0);
	}

	private void MoveToSecondStageAllWebRecycleBinHandler(SPRecycleBinItemCollection items)
	{
		Guid[] sortedFirstStageIds = items.GetSortedFirstStageIds();
		SPRecycleBinUtility.MoveToSecondStage(Site, Web, sortedFirstStageIds, skipSecurityCheck: true, showOnlyMyItems: false);
	}

	private void RestoreAllWebRecycleBinHandler(SPRecycleBinItemCollection items)
	{
		SPRecycleBinItemType[] itemTypes;
		Guid[] sortedIds = items.GetSortedIds(out itemTypes);
		items.RestoreCore(sortedIds, itemTypes, bIgnoreExistingItems: true, bRenameExistingItems: false);
	}

	private void DeleteAllWebRecycleBinHandler(SPRecycleBinItemCollection items)
	{
		SPRecycleBinItemType[] itemTypes;
		Guid[] sortedIds = items.GetSortedIds(out itemTypes);
		items.DeleteCore(sortedIds, ignoreNotFound: true, Web, skipSecurityCheck: true);
	}
}
