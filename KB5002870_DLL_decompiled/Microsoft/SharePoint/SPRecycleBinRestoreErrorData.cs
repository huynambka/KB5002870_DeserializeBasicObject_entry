using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPRecycleBinRestoreErrorData
{
	public const int INT_E_ERROR_NOT_FOUND = -2147023728;

	public const int INT_E_ERROR_UNRESTORABLE = -2147022917;

	public const int INT_E_ERROR_ALREADY_EXISTS = -2147024713;

	public const int INT_E_ERROR_FILE_EXISTS = -2147024816;

	public const int INT_E_ERROR_DUPLICATE_VALUE = -2130575168;

	public const int INT_E_ERROR_INVALID_LOOKUPPARENT = -2130575156;

	private int m_exceptionCode;

	private string m_exceptionMessage;

	private SPRecycleBinItemType m_ItemType;

	private SPWeb m_lastItemWeb;

	private Guid m_containerId;

	private int m_itemId;

	private string m_ItemDirName;

	private string m_ItemLeafName;

	private string m_ItemTitle;

	private List<Guid> m_invalidFieldIds;

	private bool m_isCascadeRestoreOperation;

	private SPRecycleBinItem m_cascadeParent;

	public int ExceptionCode => m_exceptionCode;

	public string ExceptionMessage => m_exceptionMessage;

	public SPRecycleBinItemType ItemType => m_ItemType;

	public SPWeb LastItemWeb => m_lastItemWeb;

	public Guid ContainerId => m_containerId;

	public int ItemId => m_itemId;

	public string ItemDirName => m_ItemDirName;

	public string ItemLeafName => m_ItemLeafName;

	public string ItemTitle => m_ItemTitle;

	public List<Guid> InvalidFieldIds => m_invalidFieldIds;

	public bool IsCascadeRestoreOperation => m_isCascadeRestoreOperation;

	public SPRecycleBinItem CascadeParent => m_cascadeParent;

	internal static SPRecycleBinRestoreErrorData GetErrorData(SPException ex, SPRecycleBinItem lastItem, SP2DSafeArrayWriter restoreRecycleBinCallback)
	{
		SPRecycleBinRestoreErrorData sPRecycleBinRestoreErrorData = new SPRecycleBinRestoreErrorData();
		sPRecycleBinRestoreErrorData.m_exceptionCode = ex.ErrorCode;
		sPRecycleBinRestoreErrorData.m_exceptionMessage = ex.Message;
		sPRecycleBinRestoreErrorData.m_lastItemWeb = lastItem.Web;
		sPRecycleBinRestoreErrorData.m_isCascadeRestoreOperation = lastItem.ItemType == SPRecycleBinItemType.CascadeParent;
		if (sPRecycleBinRestoreErrorData.m_isCascadeRestoreOperation)
		{
			sPRecycleBinRestoreErrorData.m_cascadeParent = lastItem;
		}
		if (HasData(restoreRecycleBinCallback.DataArray))
		{
			sPRecycleBinRestoreErrorData.DeserializeFromSafeArray(restoreRecycleBinCallback.DataArray);
		}
		else
		{
			sPRecycleBinRestoreErrorData.m_ItemType = lastItem.ItemType;
			sPRecycleBinRestoreErrorData.m_ItemDirName = lastItem.DirName;
			sPRecycleBinRestoreErrorData.m_ItemLeafName = lastItem.LeafName;
			sPRecycleBinRestoreErrorData.m_ItemTitle = lastItem.Title;
		}
		return sPRecycleBinRestoreErrorData;
	}

	internal static bool HasData(object[,] failureInfo)
	{
		if (failureInfo == null || failureInfo.Rank != 2)
		{
			return false;
		}
		int length = failureInfo.GetLength(0);
		if (length == 6)
		{
			return true;
		}
		return false;
	}

	internal void DeserializeFromSafeArray(object[,] failureInfo)
	{
		int length = failureInfo.GetLength(1);
		if (length <= 0)
		{
			return;
		}
		m_ItemType = (SPRecycleBinItemType)(byte)failureInfo[0, 0];
		m_containerId = (Guid)failureInfo[1, 0];
		m_itemId = (int)failureInfo[2, 0];
		m_ItemDirName = (string)failureInfo[3, 0];
		m_ItemLeafName = (string)failureInfo[4, 0];
		m_ItemTitle = (string)failureInfo[5, 0];
		if (length > 1)
		{
			m_invalidFieldIds = new List<Guid>();
			for (int i = 1; i < length; i++)
			{
				Guid item = (Guid)failureInfo[0, i];
				m_invalidFieldIds.Add(item);
			}
		}
	}
}
