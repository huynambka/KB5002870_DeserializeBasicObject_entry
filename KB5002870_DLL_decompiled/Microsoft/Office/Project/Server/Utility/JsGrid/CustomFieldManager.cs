using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class CustomFieldManager
{
	private class AggregateCustomFieldDefintion : ICustomFieldDefinitionDataProvider
	{
		public bool IsMultiValue { get; set; }

		public bool IsGraphicalIndicator { get; set; }

		public bool ShowGraphicalIndicatorToolTip { get; set; }

		public bool IsLeafOnly { get; set; }

		public bool IsRequired { get; set; }

		public ConversionType? ConvType { get; set; }

		public Guid Uid { get; set; }

		public Guid? SecondaryUid { get; set; }

		public Guid? LookupTableUid => null;

		public string Formula => null;

		public CustomField.SummaryRollup SummaryRollup => CustomField.SummaryRollup.None;

		public bool IsEnterprise => false;

		public bool IsAggregate => true;

		public string Name { get; set; }

		public object DefaultValue => null;

		public CustomFieldEntityType EntityType { get; set; }

		public bool HasDefaultValue => false;

		public int PropId { get; set; }

		public int? SecondaryPropId { get; set; }
	}

	public static CustomFieldDefinition GetAggregateCustomFieldDefinition(Guid fieldUid, CustomFieldDefinitionCollection originalCfDefs)
	{
		if (CustomFields.IsLocalCustomField(fieldUid))
		{
			IDictionary<Guid, CustomFieldDefinition> localCFDefinitions = originalCfDefs.GetLocalCFDefinitions(fieldUid);
			if (!localCFDefinitions.Any())
			{
				return CustomFieldUtility.GetDefaultLocalCustomFieldDefinition(fieldUid);
			}
			CustomFieldDefinition value = localCFDefinitions.First().Value;
			if (!localCFDefinitions.Skip(1).Any())
			{
				return value;
			}
			AggregateCustomFieldDefintion aggregateCustomFieldDefintion = new AggregateCustomFieldDefintion();
			aggregateCustomFieldDefintion.IsMultiValue = localCFDefinitions.Values.Any((CustomFieldDefinition cfdef) => cfdef.IsMultiValue);
			aggregateCustomFieldDefintion.IsGraphicalIndicator = localCFDefinitions.Values.All((CustomFieldDefinition cfdef) => cfdef.IsGraphicalIndicator);
			aggregateCustomFieldDefintion.ShowGraphicalIndicatorToolTip = localCFDefinitions.Values.All((CustomFieldDefinition cfdef) => cfdef.ShowGraphicalIndicatorToolTip);
			aggregateCustomFieldDefintion.IsLeafOnly = value.IsLeafOnly;
			aggregateCustomFieldDefintion.IsRequired = value.IsRequired;
			aggregateCustomFieldDefintion.ConvType = value.ConvType;
			aggregateCustomFieldDefintion.Uid = value.Uid;
			aggregateCustomFieldDefintion.SecondaryUid = value.SecondaryUid;
			aggregateCustomFieldDefintion.PropId = value.PropId;
			aggregateCustomFieldDefintion.SecondaryPropId = value.SecondaryPropId;
			aggregateCustomFieldDefintion.Name = value.Name;
			aggregateCustomFieldDefintion.EntityType = value.EntityType;
			return new CustomFieldDefinition(aggregateCustomFieldDefintion, null);
		}
		return originalCfDefs.GetEnterpriseCFDefinition(fieldUid);
	}

	public static void PopulateCustomFields(DataTable cfTable, TableQueryInfo tableInfo, IDictionary<Guid, CustomFieldDefinition> aggregateCfDefs, CustomFieldDefinitionCollection originalCfDefs)
	{
		DataColumn cfUidCol = null;
		IDictionary<Guid, IGrouping<Guid, DataRow>> cfValueTableIdx = null;
		foreach (Guid key in aggregateCfDefs.Keys)
		{
			string text = key.ToString(string.Empty, CultureInfo.InvariantCulture);
			CustomFieldDefinition customFieldDefinition = aggregateCfDefs[key];
			if (!tableInfo.PostSliceCustomFieldNames.Contains(text))
			{
				ConversionType conversionType = tableInfo.GetConversionType(text);
				Type dataType = (customFieldDefinition.IsMultiValue ? typeof(IEnumerable<object>) : ((customFieldDefinition.LookupTable != null) ? typeof(Guid) : ((conversionType == ConversionType.Invalid) ? typeof(object) : TextConverter.GetSystemType(conversionType))));
				tableInfo.MainTable.Columns.Add(new DataColumn(text, dataType));
				if (customFieldDefinition.IsGraphicalIndicator && tableInfo.ShowGraphicalIndicators)
				{
					tableInfo.MainTable.Columns.Add(new DataColumn(text + "_GI", typeof(int)));
				}
			}
			if (tableInfo.PostSliceCustomFieldNames.Contains(text))
			{
				continue;
			}
			if (cfUidCol == null)
			{
				cfUidCol = cfTable.Columns["MD_PROP_UID"];
				cfValueTableIdx = cfTable.BuildChainedIndex((DataRow dr) => (Guid)dr[cfUidCol]);
			}
			DePivotCustomFieldValues(customFieldDefinition, cfValueTableIdx, tableInfo, originalCfDefs, text, new TableInfoFieldValueWriter(tableInfo));
		}
	}

	public static void DePivotCustomFieldValues(CustomFieldDefinition cfDef, IDictionary<Guid, IGrouping<Guid, DataRow>> cfValueTableIdx, TableQueryInfo tableInfo, CustomFieldDefinitionCollection cfDefs, string fieldName, IFieldValueWriter valueWriter)
	{
		if (cfDef == null)
		{
			throw new ArgumentNullException("cfDef");
		}
		if (cfValueTableIdx == null)
		{
			throw new ArgumentNullException("cfValueTableIdx");
		}
		if (tableInfo == null)
		{
			throw new ArgumentNullException("tableInfo");
		}
		if (cfDefs == null)
		{
			throw new ArgumentNullException("cfDefs");
		}
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		if (valueWriter == null)
		{
			throw new ArgumentNullException("valueWriter");
		}
		try
		{
			Guid guid = ((tableInfo.UseSecondaryCustomFieldUid && cfDef.SecondaryUid.HasValue) ? cfDef.SecondaryUid.Value : cfDef.Uid);
			if (!cfValueTableIdx.TryGetValue(guid, out var value) || value == null || !value.Any())
			{
				return;
			}
			string fieldKey = fieldName + "_GI";
			DataRow dataRow = value.First();
			if (dataRow == null)
			{
				throw new InvalidOperationException("cfValue.First() is null.");
			}
			DataTable table = dataRow.Table;
			if (table == null)
			{
				throw new InvalidOperationException("cfValueTable is null");
			}
			DataColumn dataColumn = (cfDef.IsEnterprise ? null : table.Columns["PROJ_UID"]);
			if (tableInfo.ImportantColumnNames == null || tableInfo.ImportantColumnNames.Count <= 0)
			{
				throw new InvalidOperationException("tableInfo.ImportantColumnNames is null or empty");
			}
			string text = tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.UidKey];
			if (text == null)
			{
				throw new InvalidOperationException("tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.UidKey] is null.");
			}
			DataColumn column = table.Columns[text];
			foreach (DataRow item in value)
			{
				Guid recordKey = item.Field<Guid>(column);
				object obj = null;
				if (cfDef.IsAggregate && dataColumn != null)
				{
					CustomFieldDefinition localCFDefinition = cfDefs.GetLocalCFDefinition(item.Field<Guid>(dataColumn), guid);
					if (localCFDefinition == null)
					{
						throw new InvalidOperationException("localCustomFieldDefinition is null");
					}
					obj = localCFDefinition.GetDataValueWithLookup(item);
				}
				else
				{
					obj = cfDef.GetDataValue(item);
				}
				valueWriter.WriteFieldValue(recordKey, fieldName, obj, cfDef.IsMultiValue);
				if (cfDef.IsGraphicalIndicator && tableInfo.ShowGraphicalIndicators)
				{
					valueWriter.WriteFieldValue(recordKey, fieldKey, item.Field<object>("INDICATOR_VALUE"), cfDef.IsMultiValue);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20709570u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "DePivotCustomFieldValues threw exception for Custom field name = {0}. Exception: {1}", fieldName, ex);
			throw;
		}
	}
}
