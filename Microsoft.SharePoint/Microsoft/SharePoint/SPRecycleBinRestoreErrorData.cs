using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020015D7 RID: 5591
	internal class SPRecycleBinRestoreErrorData
	{
		// Token: 0x0600E3EB RID: 58347 RVA: 0x005998C4 File Offset: 0x00597AC4
		internal static SPRecycleBinRestoreErrorData GetErrorData(SPException ex, SPRecycleBinItem lastItem, SP2DSafeArrayWriter restoreRecycleBinCallback)
		{
			SPRecycleBinRestoreErrorData sprecycleBinRestoreErrorData = new SPRecycleBinRestoreErrorData();
			sprecycleBinRestoreErrorData.m_exceptionCode = ex.ErrorCode;
			sprecycleBinRestoreErrorData.m_exceptionMessage = ex.Message;
			sprecycleBinRestoreErrorData.m_lastItemWeb = lastItem.Web;
			sprecycleBinRestoreErrorData.m_isCascadeRestoreOperation = lastItem.ItemType == SPRecycleBinItemType.CascadeParent;
			if (sprecycleBinRestoreErrorData.m_isCascadeRestoreOperation)
			{
				sprecycleBinRestoreErrorData.m_cascadeParent = lastItem;
			}
			if (SPRecycleBinRestoreErrorData.HasData(restoreRecycleBinCallback.DataArray))
			{
				sprecycleBinRestoreErrorData.DeserializeFromSafeArray(restoreRecycleBinCallback.DataArray);
			}
			else
			{
				sprecycleBinRestoreErrorData.m_ItemType = lastItem.ItemType;
				sprecycleBinRestoreErrorData.m_ItemDirName = lastItem.DirName;
				sprecycleBinRestoreErrorData.m_ItemLeafName = lastItem.LeafName;
				sprecycleBinRestoreErrorData.m_ItemTitle = lastItem.Title;
			}
			return sprecycleBinRestoreErrorData;
		}

		// Token: 0x0600E3EC RID: 58348 RVA: 0x00599968 File Offset: 0x00597B68
		internal static bool HasData(object[,] failureInfo)
		{
			if (failureInfo == null || failureInfo.Rank != 2)
			{
				return false;
			}
			int length = failureInfo.GetLength(0);
			return length == 6;
		}

		// Token: 0x0600E3ED RID: 58349 RVA: 0x00599994 File Offset: 0x00597B94
		internal void DeserializeFromSafeArray(object[,] failureInfo)
		{
			int length = failureInfo.GetLength(1);
			if (length <= 0)
			{
				return;
			}
			this.m_ItemType = (SPRecycleBinItemType)((byte)failureInfo[0, 0]);
			this.m_containerId = (Guid)failureInfo[1, 0];
			this.m_itemId = (int)failureInfo[2, 0];
			this.m_ItemDirName = (string)failureInfo[3, 0];
			this.m_ItemLeafName = (string)failureInfo[4, 0];
			this.m_ItemTitle = (string)failureInfo[5, 0];
			if (length > 1)
			{
				this.m_invalidFieldIds = new List<Guid>();
				for (int i = 1; i < length; i++)
				{
					Guid guid = (Guid)failureInfo[0, i];
					this.m_invalidFieldIds.Add(guid);
				}
			}
		}

		// Token: 0x1700458F RID: 17807
		// (get) Token: 0x0600E3EE RID: 58350 RVA: 0x00599A55 File Offset: 0x00597C55
		public int ExceptionCode
		{
			get
			{
				return this.m_exceptionCode;
			}
		}

		// Token: 0x17004590 RID: 17808
		// (get) Token: 0x0600E3EF RID: 58351 RVA: 0x00599A5D File Offset: 0x00597C5D
		public string ExceptionMessage
		{
			get
			{
				return this.m_exceptionMessage;
			}
		}

		// Token: 0x17004591 RID: 17809
		// (get) Token: 0x0600E3F0 RID: 58352 RVA: 0x00599A65 File Offset: 0x00597C65
		public SPRecycleBinItemType ItemType
		{
			get
			{
				return this.m_ItemType;
			}
		}

		// Token: 0x17004592 RID: 17810
		// (get) Token: 0x0600E3F1 RID: 58353 RVA: 0x00599A6D File Offset: 0x00597C6D
		public SPWeb LastItemWeb
		{
			get
			{
				return this.m_lastItemWeb;
			}
		}

		// Token: 0x17004593 RID: 17811
		// (get) Token: 0x0600E3F2 RID: 58354 RVA: 0x00599A75 File Offset: 0x00597C75
		public Guid ContainerId
		{
			get
			{
				return this.m_containerId;
			}
		}

		// Token: 0x17004594 RID: 17812
		// (get) Token: 0x0600E3F3 RID: 58355 RVA: 0x00599A7D File Offset: 0x00597C7D
		public int ItemId
		{
			get
			{
				return this.m_itemId;
			}
		}

		// Token: 0x17004595 RID: 17813
		// (get) Token: 0x0600E3F4 RID: 58356 RVA: 0x00599A85 File Offset: 0x00597C85
		public string ItemDirName
		{
			get
			{
				return this.m_ItemDirName;
			}
		}

		// Token: 0x17004596 RID: 17814
		// (get) Token: 0x0600E3F5 RID: 58357 RVA: 0x00599A8D File Offset: 0x00597C8D
		public string ItemLeafName
		{
			get
			{
				return this.m_ItemLeafName;
			}
		}

		// Token: 0x17004597 RID: 17815
		// (get) Token: 0x0600E3F6 RID: 58358 RVA: 0x00599A95 File Offset: 0x00597C95
		public string ItemTitle
		{
			get
			{
				return this.m_ItemTitle;
			}
		}

		// Token: 0x17004598 RID: 17816
		// (get) Token: 0x0600E3F7 RID: 58359 RVA: 0x00599A9D File Offset: 0x00597C9D
		public List<Guid> InvalidFieldIds
		{
			get
			{
				return this.m_invalidFieldIds;
			}
		}

		// Token: 0x17004599 RID: 17817
		// (get) Token: 0x0600E3F8 RID: 58360 RVA: 0x00599AA5 File Offset: 0x00597CA5
		public bool IsCascadeRestoreOperation
		{
			get
			{
				return this.m_isCascadeRestoreOperation;
			}
		}

		// Token: 0x1700459A RID: 17818
		// (get) Token: 0x0600E3F9 RID: 58361 RVA: 0x00599AAD File Offset: 0x00597CAD
		public SPRecycleBinItem CascadeParent
		{
			get
			{
				return this.m_cascadeParent;
			}
		}

		// Token: 0x04008FA7 RID: 36775
		public const int INT_E_ERROR_NOT_FOUND = -2147023728;

		// Token: 0x04008FA8 RID: 36776
		public const int INT_E_ERROR_UNRESTORABLE = -2147022917;

		// Token: 0x04008FA9 RID: 36777
		public const int INT_E_ERROR_ALREADY_EXISTS = -2147024713;

		// Token: 0x04008FAA RID: 36778
		public const int INT_E_ERROR_FILE_EXISTS = -2147024816;

		// Token: 0x04008FAB RID: 36779
		public const int INT_E_ERROR_DUPLICATE_VALUE = -2130575168;

		// Token: 0x04008FAC RID: 36780
		public const int INT_E_ERROR_INVALID_LOOKUPPARENT = -2130575156;

		// Token: 0x04008FAD RID: 36781
		private int m_exceptionCode;

		// Token: 0x04008FAE RID: 36782
		private string m_exceptionMessage;

		// Token: 0x04008FAF RID: 36783
		private SPRecycleBinItemType m_ItemType;

		// Token: 0x04008FB0 RID: 36784
		private SPWeb m_lastItemWeb;

		// Token: 0x04008FB1 RID: 36785
		private Guid m_containerId;

		// Token: 0x04008FB2 RID: 36786
		private int m_itemId;

		// Token: 0x04008FB3 RID: 36787
		private string m_ItemDirName;

		// Token: 0x04008FB4 RID: 36788
		private string m_ItemLeafName;

		// Token: 0x04008FB5 RID: 36789
		private string m_ItemTitle;

		// Token: 0x04008FB6 RID: 36790
		private List<Guid> m_invalidFieldIds;

		// Token: 0x04008FB7 RID: 36791
		private bool m_isCascadeRestoreOperation;

		// Token: 0x04008FB8 RID: 36792
		private SPRecycleBinItem m_cascadeParent;
	}
}
