using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Project.Server.Library;

public static class PSDataSet
{
	public static IEnumerable<TDataSet> SplitChanges<TDataSet>(this TDataSet ds, DataTable dt) where TDataSet : DataSet
	{
		foreach (DataRow row in dt.Rows)
		{
			DataRowVersion[] relatedVersions;
			switch (row.RowState)
			{
			case DataRowState.Unchanged:
			case DataRowState.Modified:
				relatedVersions = new DataRowVersion[2]
				{
					DataRowVersion.Original,
					DataRowVersion.Current
				};
				break;
			case DataRowState.Added:
				relatedVersions = new DataRowVersion[1] { DataRowVersion.Current };
				break;
			case DataRowState.Deleted:
				relatedVersions = new DataRowVersion[1] { DataRowVersion.Original };
				break;
			default:
				continue;
			}
			TDataSet result = (TDataSet)ds.Clone();
			foreach (DataRelation parentRelation in dt.ParentRelations)
			{
				DataTable dataTable = result.Tables[parentRelation.ParentTable.TableName];
				DataRowVersion[] array = relatedVersions;
				foreach (DataRowVersion version in array)
				{
					DataTable dataTable2 = dataTable.Clone();
					DataRow[] parentRows = row.GetParentRows(parentRelation, version);
					foreach (DataRow row2 in parentRows)
					{
						dataTable2.ImportRow(row2);
					}
					dataTable.Merge(dataTable2);
				}
			}
			result.Tables[dt.TableName].ImportRow(row);
			foreach (DataRelation childRelation in dt.ChildRelations)
			{
				DataTable dataTable3 = result.Tables[childRelation.ChildTable.TableName];
				DataRowVersion[] array2 = relatedVersions;
				foreach (DataRowVersion version2 in array2)
				{
					DataTable dataTable4 = dataTable3.Clone();
					DataRow[] childRows = row.GetChildRows(childRelation, version2);
					foreach (DataRow row3 in childRows)
					{
						dataTable4.ImportRow(row3);
					}
					dataTable3.Merge(dataTable4);
				}
			}
			if (result.HasChanges())
			{
				yield return result;
			}
		}
	}
}
