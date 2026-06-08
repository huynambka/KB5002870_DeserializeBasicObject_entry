using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class LookupTableConfig
{
	private class ExistingLookupTables
	{
		private LookupTableDataSet existingDataSet;

		internal static ExistingLookupTables GetInstance(LookupTable lookupTableProxy)
		{
			return new ExistingLookupTables(lookupTableProxy.ReadLookupTables(string.Empty, autoCheckOut: false, -1));
		}

		protected ExistingLookupTables(LookupTableDataSet existing)
		{
			existingDataSet = existing;
		}

		public bool DoesLookupTableExist(Guid lookupTableUid)
		{
			return null != existingDataSet.LookupTables.FindByLT_UID(lookupTableUid);
		}
	}

	internal static void CreateLookupTables(IPlatformContext context, bool suppressPreviouslyExistingErrors, params LookupTableDefinition[] lookupTables)
	{
		LookupTable lookupTableProxy = new LookupTable(context);
		ExistingLookupTables instance = ExistingLookupTables.GetInstance(lookupTableProxy);
		foreach (LookupTableDefinition lookupTableDefinition in lookupTables)
		{
			if (instance.DoesLookupTableExist(lookupTableDefinition.Uid))
			{
				context.Error.SendTraceTag(1664628835u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Lookup table {0} already exists.", lookupTableDefinition.Name);
			}
			else
			{
				CreateLookupTable(context, lookupTableProxy, suppressPreviouslyExistingErrors, lookupTableDefinition);
			}
		}
	}

	private static void CreateLookupTable(IPlatformContext context, LookupTable lookupTableProxy, bool suppressPreviouslyExistingErrors, LookupTableDefinition table)
	{
		if (context.Error.HasErrors && suppressPreviouslyExistingErrors)
		{
			context.Error.SendTraceTag(1664628836u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "An error has occurred; the lookup table {0} will not be created.", table.Name);
			return;
		}
		LookupTableDataSet ltds = CreateLookupTableDataSet(table, context.DefaultLCID);
		lookupTableProxy.CreateLookupTables(ltds, validateOnly: false, autoCheckIn: true);
		if (suppressPreviouslyExistingErrors)
		{
			SuppressPreviouslyExisingErrorIfPresent(context, table.Name);
		}
	}

	internal static LookupTableDataSet CreateLookupTableDataSet(LookupTableDefinition table, int tableLCID)
	{
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		AddLookupTableRow(lookupTableDataSet, table, tableLCID);
		AddLookupTableMaskRow(lookupTableDataSet, table);
		int num = 0;
		LookupTableItem[] items = table.Items;
		foreach (LookupTableItem item in items)
		{
			num++;
			AddLookupTableItemRow(lookupTableDataSet, table, num, item);
		}
		return lookupTableDataSet;
	}

	private static void AddLookupTableRow(LookupTableDataSet dataSet, LookupTableDefinition table, int tableLCID)
	{
		LookupTableDataSet.LookupTablesRow lookupTablesRow = dataSet.LookupTables.NewLookupTablesRow();
		lookupTablesRow.LT_PRIMARY_LCID = tableLCID;
		lookupTablesRow.LT_SORT_ORDER_ENUM = 0;
		lookupTablesRow.LT_UID = table.Uid;
		lookupTablesRow.LT_NAME = table.Name;
		dataSet.LookupTables.AddLookupTablesRow(lookupTablesRow);
	}

	private static void AddLookupTableMaskRow(LookupTableDataSet dataSet, LookupTableDefinition table)
	{
		LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = dataSet.LookupTableMasks.NewLookupTableMasksRow();
		lookupTableMasksRow.LT_UID = table.Uid;
		lookupTableMasksRow.LT_MASK_STRUCT_LENGTH = 0;
		lookupTableMasksRow.LT_MASK_STRUCT_LEVEL = 1;
		lookupTableMasksRow.LT_MASK_STRUCT_TYPE_ENUM = 3;
		lookupTableMasksRow.LT_MASK_VALUE_SEPARATOR = ".";
		dataSet.LookupTableMasks.AddLookupTableMasksRow(lookupTableMasksRow);
	}

	private static void AddLookupTableItemRow(LookupTableDataSet dataSet, LookupTableDefinition table, int sortIndex, LookupTableItem item)
	{
		LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = dataSet.LookupTableTrees.NewLookupTableTreesRow();
		lookupTableTreesRow.LT_UID = table.Uid;
		lookupTableTreesRow.SetLT_PARENT_STRUCT_UIDNull();
		lookupTableTreesRow.LT_STRUCT_UID = item.UniqueId;
		if (!string.IsNullOrEmpty(item.Name))
		{
			lookupTableTreesRow.LT_VALUE_TEXT = item.Name;
		}
		if (item.DefaultWeight.HasValue)
		{
			lookupTableTreesRow.LT_VALUE_DEFAULT_WEIGHT = System.Convert.ToDouble(item.DefaultWeight, CultureInfo.InvariantCulture);
		}
		if (item.DefaultBackColor.HasValue)
		{
			lookupTableTreesRow.LT_VALUE_DEFAULT_BACK_COLOR = System.Convert.ToInt32(item.DefaultBackColor, CultureInfo.InvariantCulture);
		}
		if (item.DefaultForeColor.HasValue)
		{
			lookupTableTreesRow.LT_VALUE_DEFAULT_FORE_COLOR = System.Convert.ToInt32(item.DefaultForeColor, CultureInfo.InvariantCulture);
		}
		lookupTableTreesRow.LT_VALUE_SORT_INDEX = sortIndex;
		dataSet.LookupTableTrees.AddLookupTableTreesRow(lookupTableTreesRow);
	}

	private static void SuppressPreviouslyExisingErrorIfPresent(IPlatformContext context, string tableName)
	{
		if (context.Error.HasErrors && PSErrorID.LookupTableInvalidUID == context.Error.LastError)
		{
			context.Error.SendTraceTag(1664628837u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "The lookup table {0} was previously deleted on this system and will not be recreated.", tableName);
			context.Error.ClearAllErrors();
		}
	}
}
