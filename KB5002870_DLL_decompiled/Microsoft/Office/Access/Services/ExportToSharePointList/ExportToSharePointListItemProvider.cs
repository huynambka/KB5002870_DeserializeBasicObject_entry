using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListItemProvider
{
	internal enum ListItemForDataRowStatus
	{
		NotExist,
		PartialDataExists,
		AllDataExists,
		UnableToDecide
	}

	private bool m_alwaysCreateNewItem;

	private SPList m_spListForTable;

	private List<DataColumn> m_listIndexColumns;

	public ExportToSharePointListItemProvider(SPList spListForTable, ExportToSharePointListAppDataManager AppDataManager, DataTableIdentifier tableIdentifier)
	{
		m_spListForTable = spListForTable;
		if (spListForTable.ItemCount == 0)
		{
			ULS.SendTraceTag(22630682u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.CTor. For Table {0}, empty SharePoint List is ready '{1}'; ListId='{2}'.", tableIdentifier.TableName, spListForTable.Title, spListForTable.ID);
			m_alwaysCreateNewItem = true;
			return;
		}
		ULS.SendTraceTag(22630683u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.CTor. For Table {0}, SharePoint List has been already prepared '{1}'; ListId='{2}'.", tableIdentifier.TableName, spListForTable.Title, spListForTable.ID);
		m_listIndexColumns = new List<DataColumn>();
		DataTable tableData = AppDataManager.GetTableData(tableIdentifier);
		foreach (DataColumn column in tableData.Columns)
		{
			if (AppDataManager.IsIdentityColumn(tableIdentifier, column))
			{
				ULS.SendTraceTag(22630684u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.CTor. For Table {0}, Index column {1} is idetified.", tableIdentifier.TableName, column.ColumnName);
				m_listIndexColumns.Add(column);
			}
		}
		ULS.SendTraceTag(22630685u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.CTor. For Table {0}, Number of index column identified:{1}.", tableIdentifier.TableName, m_listIndexColumns.Count);
		if (m_listIndexColumns.Count == 0)
		{
			ULS.SendTraceTag(22630686u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListItemProvider.CTor. For Table {0}, no index column identified. Since it is unable to check data sanity, always provide new SharePoint List Item for SharePoint List '{1}'; ListId='{2}'", tableIdentifier.TableName, spListForTable.Title, spListForTable.ID);
			m_alwaysCreateNewItem = true;
		}
		if (m_listIndexColumns.Count > 1)
		{
			ULS.SendTraceTag(22630687u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListItemProvider.CTor. For Table {0}, multple index columns identified. Count [{1}]. Since it is unable to check data sanity without major chages, for nw, always provide new SharePoint List Item for SharePoint List '{2}'; ListId='{3}'", tableIdentifier.TableName, m_listIndexColumns.Count, spListForTable.Title, spListForTable.ID);
			m_alwaysCreateNewItem = true;
		}
	}

	public SPListItem ProvideSPListItemToAddOrUpdate(DataRow dataRow, out ListItemForDataRowStatus listItemStatus)
	{
		listItemStatus = ListItemForDataRowStatus.NotExist;
		if (!m_alwaysCreateNewItem)
		{
			SPListItem result = IdentifyExistingListItemForDataRow(dataRow, m_listIndexColumns, m_spListForTable, out listItemStatus);
			if (listItemStatus == ListItemForDataRowStatus.PartialDataExists || listItemStatus == ListItemForDataRowStatus.AllDataExists)
			{
				return result;
			}
		}
		ULS.SendTraceTag(22630688u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.ProvideSPListItemToAddOrUpdate. returning new Item has created for SharePoint List '{0}'; ListId='{1}'.", m_spListForTable.Title, m_spListForTable.ID);
		return m_spListForTable.AddItem();
	}

	private static SPListItem IdentifyExistingListItemForDataRow(DataRow dataRow, List<DataColumn> listIndexColumns, SPList spListForTable, out ListItemForDataRowStatus listItemStatus)
	{
		listItemStatus = ListItemForDataRowStatus.NotExist;
		if (listIndexColumns.Count != 1)
		{
			ULS.SendTraceTag(22630689u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. Unable to identify existing list item for given row due to the index column. There are [{0}] index columns out of [{1}] columns of the data row to be transferred to SharePoint List '{2}'; ListId='{3}'.", listIndexColumns.Count, dataRow.Table.Columns.Count, spListForTable.Title, spListForTable.ID);
			listItemStatus = ListItemForDataRowStatus.UnableToDecide;
			return null;
		}
		try
		{
			string sPFieldNameFromColumnName = ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(listIndexColumns[0].ColumnName);
			int num = (int)dataRow[listIndexColumns[0].ColumnName];
			ULS.SendTraceTag(22630690u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. Checking Index Column [{0}], Value [{1}] for Table [{2}] find corresponding List Item from SharePoint List '{3}'; ListId='{4}'.", listIndexColumns[0].ColumnName, num, dataRow.Table.TableName, spListForTable.Title, spListForTable.ID);
			SPListItem val = ExportToSharePointListSPObjectManager.FindItemByFieldValue(spListForTable, sPFieldNameFromColumnName, num);
			if (val == null)
			{
				ULS.SendTraceTag(22630691u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. No SharePoint List Item identified for Index Column [{0}], Value [{1}] for Table [{2}] from SharePoint List '{3}'; ListId='{4}'.", listIndexColumns[0].ColumnName, num, dataRow.Table.TableName, spListForTable.Title, spListForTable.ID);
				listItemStatus = ListItemForDataRowStatus.NotExist;
			}
			else
			{
				ULS.SendTraceTag(22630720u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. Found SharePoint List Item with Id {0} for Index Column [{1}], Value [{2}] for Table [{3}] from SharePoint List '{4}'; ListId='{5}'.", ((SPItem)val).ID, listIndexColumns[0].ColumnName, num, dataRow.Table.TableName, spListForTable.Title, spListForTable.ID);
				if (ConfirmAllDataExistsForSharePointListItem(dataRow, val))
				{
					ULS.SendTraceTag(22630721u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. All Data Exists on SharePoint List Item with Id {0} for Index Column [{1}], Value [{2}] for Table [{3}] from SharePoint List '{4}'; ListId='{5}'.", ((SPItem)val).ID, listIndexColumns[0].ColumnName, num, dataRow.Table.TableName, spListForTable.Title, spListForTable.ID);
					listItemStatus = ListItemForDataRowStatus.AllDataExists;
				}
				else
				{
					ULS.SendTraceTag(22630722u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. Partial Data Exists and needs furher update for SharePoint List Item with Id {0} for Index Column [{1}], Value [{2}] for Table [{3}] from SharePoint List '{4}'; ListId='{5}'.", ((SPItem)val).ID, listIndexColumns[0].ColumnName, num, dataRow.Table.TableName, spListForTable.Title, spListForTable.ID);
					listItemStatus = ListItemForDataRowStatus.PartialDataExists;
				}
			}
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22630723u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListItemProvider.IdentifyExistingListItemForDataRow. Failed to check and compare existing item value");
			return null;
		}
	}

	private static bool ConfirmAllDataExistsForSharePointListItem(DataRow dataRow, SPListItem spListItemExisting)
	{
		foreach (DataColumn column in dataRow.Table.Columns)
		{
			try
			{
				if (!Convert.IsDBNull(dataRow[column.ColumnName]))
				{
					string sPFieldNameFromColumnName = ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(column.ColumnName);
					SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItemExisting, sPFieldNameFromColumnName);
					if (val != null && spListItemExisting[val.Id] == null)
					{
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22630724u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListItemProvider.ConfirmAllDataExistsForSharePointListItem. Failed to check and compare DataRow and SharePoint List Item");
				return false;
			}
		}
		return true;
	}
}
