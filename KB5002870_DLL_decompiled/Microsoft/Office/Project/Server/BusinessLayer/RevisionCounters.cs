using System;
using System.Collections;
using System.Data;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RevisionCounters
{
	public static void MergeRevisionCounterDataSet(DataTable dtDest, DataTable dtRevisionCounter, int indexResourceUid)
	{
		dtDest.BeginLoadData();
		DataColumn dataColumn = (dtDest.HasColumn("MOD_REV_COUNTER") ? dtDest.Columns["MOD_REV_COUNTER"] : dtDest.Columns.Add("MOD_REV_COUNTER", typeof(int)));
		DataColumn dataColumn2 = (dtDest.HasColumn("CREATED_REV_COUNTER") ? dtDest.Columns["CREATED_REV_COUNTER"] : dtDest.Columns.Add("CREATED_REV_COUNTER", typeof(int)));
		int ordinal = dataColumn.Ordinal;
		int ordinal2 = dataColumn2.Ordinal;
		int num = -1;
		if (dtRevisionCounter != null && dtRevisionCounter.Rows.Count > 0)
		{
			num = dtRevisionCounter.Columns["REV_NEXT_SEED"].Ordinal;
		}
		foreach (DataRow row in dtDest.Rows)
		{
			bool flag = false;
			if (row.RowState == DataRowState.Deleted)
			{
				flag = true;
				row.RejectChanges();
			}
			else if (row.RowState != DataRowState.Modified && row.RowState != DataRowState.Added)
			{
				continue;
			}
			row[ordinal] = 0;
			row[ordinal2] = 0;
			if (num != -1)
			{
				Guid guid = (Guid)row[indexResourceUid];
				DataRow dataRow2 = dtRevisionCounter.Rows.Find(guid);
				if (dataRow2 != null)
				{
					row[ordinal] = dataRow2[num];
					row[ordinal2] = dataRow2[num];
				}
			}
			if (flag)
			{
				row.AcceptChanges();
				row.Delete();
			}
		}
		dtDest.EndLoadData();
	}

	public static void AddGuidsToHashTable(Hashtable resourceHashTable, DataTable dataTable, int rscGuidIndex)
	{
		DataRowCollection rows = dataTable.Rows;
		for (int i = 0; i < rows.Count; i++)
		{
			if (rows[i].RowState == DataRowState.Modified || (rows[i].RowState == DataRowState.Added && rows[i][rscGuidIndex] != DBNull.Value))
			{
				Guid guid = (Guid)rows[i][rscGuidIndex];
				resourceHashTable[guid] = true;
			}
			else if (rows[i].RowState == DataRowState.Deleted && rows[i][rscGuidIndex, DataRowVersion.Original] != DBNull.Value)
			{
				Guid guid2 = (Guid)rows[i][rscGuidIndex, DataRowVersion.Original];
				resourceHashTable[guid2] = true;
			}
		}
	}

	public static void RemoveDeletedElementsFromRevsionCounterDataset(DataTable revisionCounterTable, DataTable dataTable, int guidIndex)
	{
		DataRowCollection rows = dataTable.Rows;
		DataRowCollection rows2 = revisionCounterTable.Rows;
		for (int i = 0; i < rows.Count; i++)
		{
			if (rows[i].RowState == DataRowState.Deleted && rows[i][guidIndex, DataRowVersion.Original] != DBNull.Value)
			{
				DataRow dataRow = rows2.Find(rows[i][guidIndex, DataRowVersion.Original]);
				if (dataRow != null)
				{
					rows2.Remove(dataRow);
				}
			}
		}
	}

	public static void AddGuidsToHashTable(Hashtable hashTable, Guid[] guids)
	{
		if (guids != null)
		{
			for (int i = 0; i < guids.Length; i++)
			{
				hashTable[guids[i]] = true;
			}
		}
	}

	public static void PrepareToSetCurrentRevCounter(DataTable dtRevisionCounter, string currentRevCounter, string currentRank)
	{
		dtRevisionCounter.Columns["REV_RANK"].ColumnName = currentRank;
		DataColumn dataColumn = dtRevisionCounter.Columns["REV_NEXT_SEED"];
		dataColumn.ColumnName = currentRevCounter;
		DataColumn dataColumn2 = dtRevisionCounter.Columns.Add("MOD_REV_COUNTER", typeof(int));
		foreach (DataRow row in dtRevisionCounter.Rows)
		{
			row[dataColumn2.Ordinal] = row[dataColumn.Ordinal];
		}
	}
}
