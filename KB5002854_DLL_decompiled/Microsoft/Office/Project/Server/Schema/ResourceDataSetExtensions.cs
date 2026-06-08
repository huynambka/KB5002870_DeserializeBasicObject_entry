using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Microsoft.Office.Project.Server.Schema;

public static class ResourceDataSetExtensions
{
	public static bool IsUser(this ResourceDataSet.ResourcesRow row)
	{
		if (row.Table.Columns.Contains("WRES_ACCOUNT"))
		{
			return !string.IsNullOrEmpty(row.Field<string>("WRES_ACCOUNT"));
		}
		return false;
	}

	public static bool MsxFlagSet(this ResourceDataSet.ResourcesRow row, bool hasCalOofColumn)
	{
		if (hasCalOofColumn && !row.IsRES_CAL_OOF_EXCHANGE_SYNCNull())
		{
			return row.RES_CAL_OOF_EXCHANGE_SYNC;
		}
		return false;
	}

	public static IEnumerable<ResourceDataSet.ResourceCustomFieldsRow> FindResourceCustomFieldsRowsByRES_UID(this ResourceDataSet ds, Guid RES_UID)
	{
		ResourceDataSet.ResourcesRow resourcesRow = ds.Resources.FindByRES_UID(RES_UID);
		if (resourcesRow == null)
		{
			return new List<ResourceDataSet.ResourceCustomFieldsRow>();
		}
		if (!ds.Resources.ChildRelations.Contains("ResourcesResourceCustomFields"))
		{
			throw new ArgumentException("'ResourcesResourceCustomFields' relation missing from ResourceDataSet", "ds");
		}
		return resourcesRow.GetChildRows("ResourcesResourceCustomFields").OfType<ResourceDataSet.ResourceCustomFieldsRow>();
	}
}
