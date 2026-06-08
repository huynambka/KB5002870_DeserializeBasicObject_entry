using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Utility;

public class CustomFieldUtility
{
	internal static readonly Dictionary<ConversionType, CustomFieldPivotInfo> CustomFieldPivotMap = new Dictionary<ConversionType, CustomFieldPivotInfo>
	{
		{
			ConversionType.Date,
			new CustomFieldPivotInfo
			{
				ValueColName = "DATE_VALUE",
				LookupTableValue1ColName = "LT_VALUE_DATE"
			}
		},
		{
			ConversionType.FinishDate,
			new CustomFieldPivotInfo
			{
				ValueColName = "DATE_VALUE",
				LookupTableValue1ColName = "LT_VALUE_DATE"
			}
		},
		{
			ConversionType.StartDate,
			new CustomFieldPivotInfo
			{
				ValueColName = "DATE_VALUE",
				LookupTableValue1ColName = "LT_VALUE_DATE"
			}
		},
		{
			ConversionType.Duration,
			new CustomFieldPivotInfo
			{
				ValueColName = "DUR_VALUE",
				FormatColName = "DUR_FMT",
				LookupTableValue1ColName = "LT_VALUE_DUR",
				LookupTableFormatColName = "LT_VALUE_DUR_FMT"
			}
		},
		{
			ConversionType.YesNo,
			new CustomFieldPivotInfo
			{
				ValueColName = "FLAG_VALUE"
			}
		},
		{
			ConversionType.Number,
			new CustomFieldPivotInfo
			{
				ValueColName = "NUM_VALUE",
				LookupTableValue1ColName = "LT_VALUE_NUM"
			}
		},
		{
			ConversionType.String,
			new CustomFieldPivotInfo
			{
				ValueColName = "TEXT_VALUE",
				LookupTableValue1ColName = "LT_VALUE_FULL",
				LookupTableValue2ColName = "LT_VALUE_TEXT"
			}
		},
		{
			ConversionType.Cost,
			new CustomFieldPivotInfo
			{
				ValueColName = "NUM_VALUE",
				LookupTableValue1ColName = "LT_VALUE_NUM"
			}
		}
	};

	private IPlatformContext _context;

	private DAL.StoreDal _dal;

	internal static CustomFieldDefinition GetDefaultLocalCustomFieldDefinition(Guid mdPropUid)
	{
		return new CustomFieldDefinition(new DefaultLocalCustomFieldDefinition(mdPropUid), null);
	}

	internal CustomFieldUtility(IPlatformContext context, DataStoreEnum store)
	{
		_context = context;
		_dal = ((store == DataStoreEnum.WorkingStore) ? _context.Dal.Working : _context.Dal.Operational);
	}

	internal CustomFieldDefinitionCollection LoadCustomFieldDefinitionsForProjects(IEnumerable<Guid> projectUids, IEnumerable<Guid> mdPropUids)
	{
		return BuildEnterpriseCustomFieldDefinitions(mdPropUids).AppendCollection(BuildLocalCustomFieldDefinitions(projectUids, mdPropUids));
	}

	internal CustomFieldDefinitionCollection LoadEnterpriseCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
	{
		return BuildEnterpriseCustomFieldDefinitions(mdPropUids);
	}

	private CustomFieldDefinitionCollection BuildEnterpriseCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
	{
		IEnumerable<EnterpriseCustomViewField> source = from uid in mdPropUids
			select _context.GetEnterpriseViewFieldByMdPropUid(uid) into cfInfo
			where cfInfo != null
			select cfInfo;
		Guid[] array = (from entCFInfo in source
			where entCFInfo.LookupTableUid.HasValue
			select entCFInfo.LookupTableUid.Value).ToArray();
		Dictionary<Guid, CustomFieldLookupTable> lookupTableMap = new Dictionary<Guid, CustomFieldLookupTable>();
		if (array.Any())
		{
			LookupTableDataSet lookupTableDataSet = new LookupTable(_context).ReadLookupTablesByUids(array, autoCheckOut: false, _context.LCID);
			Dictionary<Guid, IGrouping<Guid, LookupTableDataSet.LookupTableTreesRow>> ltValuesMap = (from dr in lookupTableDataSet.LookupTableTrees.Rows.OfType<LookupTableDataSet.LookupTableTreesRow>()
				group dr by dr.LT_UID).ToDictionary((IGrouping<Guid, LookupTableDataSet.LookupTableTreesRow> group) => group.Key);
			lookupTableMap = lookupTableDataSet.LookupTables.Rows.OfType<LookupTableDataSet.LookupTablesRow>().ToDictionary((LookupTableDataSet.LookupTablesRow dr) => dr.LT_UID, (LookupTableDataSet.LookupTablesRow dr) => (!ltValuesMap.ContainsKey(dr.LT_UID)) ? new CustomFieldLookupTable(dr, new LookupTableDataSet.LookupTableTreesRow[0]) : new CustomFieldLookupTable(dr, ltValuesMap[dr.LT_UID].AsEnumerable()));
		}
		CustomFieldDefinitionCollection customFieldDefinitionCollection = new CustomFieldDefinitionCollection();
		customFieldDefinitionCollection.AddEnterpriseCFDefinitions(source.Select((EnterpriseCustomViewField entCFInfo) => new CustomFieldDefinition(entCFInfo, entCFInfo.LookupTableUid.HasValue ? lookupTableMap[entCFInfo.LookupTableUid.Value] : null)));
		return customFieldDefinitionCollection;
	}

	private CustomFieldDefinitionCollection BuildLocalCustomFieldDefinitions(IEnumerable<Guid> projectUids, IEnumerable<Guid> mdPropUids)
	{
		IEnumerable<Guid> enumerable = from mdPropUid in mdPropUids.Select(delegate(Guid mdPropUid)
			{
				Guid? localCFMdPropUidFromSeconaryUid = CustomFields.GetLocalCFMdPropUidFromSeconaryUid(mdPropUid);
				return (!localCFMdPropUidFromSeconaryUid.HasValue) ? mdPropUid : localCFMdPropUidFromSeconaryUid.Value;
			}).Distinct()
			where CustomFields.IsLocalCustomField(mdPropUid)
			select mdPropUid;
		if (!enumerable.Any())
		{
			return new CustomFieldDefinitionCollection();
		}
		CustomFieldDataSet customFieldDataSet = _dal.Project.ReadProjectsLocalCustomFieldDefinitionsTyped(projectUids, enumerable);
		IEnumerable<Guid> enumerable2 = (from dr in customFieldDataSet.CustomFields.Rows.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where !dr.IsMD_LOOKUP_TABLE_UIDNull()
			select dr.MD_LOOKUP_TABLE_UID).ToArray();
		Dictionary<Tuple<Guid, Guid>, CustomFieldLookupTable> lookupTableMap = new Dictionary<Tuple<Guid, Guid>, CustomFieldLookupTable>();
		if (enumerable2.Any())
		{
			LookupTableDataSet lookupTableDataSet = _dal.Project.ReadProjectLookupTablesSimpleByUidsTyped(PSDBUtility.EnumerableToString(enumerable2), (projectUids != null) ? PSDBUtility.EnumerableToString(projectUids) : null);
			DataColumn projUidCol = lookupTableDataSet.LookupTableTrees.Columns["PROJ_UID"];
			_ = lookupTableDataSet.LookupTableTrees.Columns["LT_UID"];
			Dictionary<Tuple<Guid, Guid>, IGrouping<Tuple<Guid, Guid>, LookupTableDataSet.LookupTableTreesRow>> ltValuesMap = (from dr in lookupTableDataSet.LookupTableTrees.Rows.OfType<LookupTableDataSet.LookupTableTreesRow>()
				group dr by new Tuple<Guid, Guid>((Guid)dr[projUidCol], dr.LT_UID)).ToDictionary((IGrouping<Tuple<Guid, Guid>, LookupTableDataSet.LookupTableTreesRow> group) => group.Key);
			lookupTableMap = lookupTableDataSet.LookupTables.Rows.OfType<LookupTableDataSet.LookupTablesRow>().ToDictionary((LookupTableDataSet.LookupTablesRow dr) => new Tuple<Guid, Guid>((Guid)dr["PROJ_UID"], dr.LT_UID), delegate(LookupTableDataSet.LookupTablesRow dr)
			{
				Tuple<Guid, Guid> key = new Tuple<Guid, Guid>((Guid)dr["PROJ_UID"], dr.LT_UID);
				return (!ltValuesMap.ContainsKey(key)) ? null : new CustomFieldLookupTable(dr, ltValuesMap[key].AsEnumerable());
			});
		}
		new HashSet<Guid>(mdPropUids);
		CustomFieldDefinitionCollection customFieldDefinitionCollection = new CustomFieldDefinitionCollection();
		customFieldDefinitionCollection.AddLocalCFDefinitions(customFieldDataSet.CustomFields.Rows.OfType<CustomFieldDataSet.CustomFieldsRow>().Select(delegate(CustomFieldDataSet.CustomFieldsRow dr)
		{
			Guid item = (Guid)dr["PROJ_UID"];
			Tuple<Guid, Guid> tuple = (dr.IsMD_LOOKUP_TABLE_UIDNull() ? null : new Tuple<Guid, Guid>(item, dr.MD_LOOKUP_TABLE_UID));
			CustomFieldLookupTable lookupTable = ((tuple == null || !lookupTableMap.ContainsKey(tuple)) ? null : lookupTableMap[tuple]);
			return new Tuple<Guid, CustomFieldDefinition>(item, new CustomFieldDefinition(new DataRowCustomFieldDataProvider(dr, isEnterprise: false), lookupTable));
		}));
		return customFieldDefinitionCollection;
	}

	public static CustomField.Type GetCFType(LookupTableDataSet.LookupTablesRow lt)
	{
		if (lt == null)
		{
			throw new ArgumentException("lt cannot be null");
		}
		CustomField.Type result = CustomField.Type.TEXT;
		LookupTableDataSet.LookupTableMasksRow[] lookupTableMasksRows = lt.GetLookupTableMasksRows();
		if (lookupTableMasksRows.Length > 0)
		{
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = lookupTableMasksRows[lookupTableMasksRows.Length - 1];
			switch (lookupTableMasksRow.LT_MASK_STRUCT_TYPE_ENUM)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				result = CustomField.Type.TEXT;
				break;
			case 5:
				result = CustomField.Type.COST;
				break;
			case 4:
			case 9:
			case 18:
				result = CustomField.Type.DATE;
				break;
			case 6:
				result = CustomField.Type.DURATION;
				break;
			case 7:
				result = CustomField.Type.NUMBER;
				break;
			}
		}
		return result;
	}

	public static LookupTables.MaskSequence GetSequenceFromCFType(CustomField.Type type)
	{
		return type switch
		{
			CustomField.Type.TEXT => LookupTables.MaskSequence.CHARACTERS, 
			CustomField.Type.DATE => LookupTables.MaskSequence.DATE, 
			CustomField.Type.COST => LookupTables.MaskSequence.COST, 
			CustomField.Type.DURATION => LookupTables.MaskSequence.DURATION, 
			CustomField.Type.NUMBER => LookupTables.MaskSequence.NUMBER_DECIMAL, 
			_ => LookupTables.MaskSequence.CHARACTERS, 
		};
	}

	public static string GetLookupTableRowValue(LookupTableDataSet.LookupTableTreesRow lttr, LookupTables.MaskSequence seq, string currency, DateFormatType dateFormat, TextConverter textConv)
	{
		if (lttr == null)
		{
			throw new ArgumentNullException("lttr");
		}
		string text = "";
		switch (seq)
		{
		case LookupTables.MaskSequence.NUMBER_TEXT:
		case LookupTables.MaskSequence.UPPERCASE:
		case LookupTables.MaskSequence.LOWERCASE:
		case LookupTables.MaskSequence.CHARACTERS:
			return lttr.IsLT_VALUE_TEXTNull() ? "" : textConv.String.ToString(lttr.LT_VALUE_TEXT);
		case LookupTables.MaskSequence.COST:
			textConv.SetCurrency(currency);
			return lttr.IsLT_VALUE_NUMNull() ? "" : (textConv.Cost.ToString(lttr.LT_VALUE_NUM) ?? "");
		case LookupTables.MaskSequence.DATE:
			return lttr.IsLT_VALUE_DATENull() ? "" : textConv.ToString(ConversionType.Date, (int)dateFormat, lttr.LT_VALUE_DATE);
		case LookupTables.MaskSequence.DURATION:
			return lttr.IsLT_VALUE_DURNull() ? "" : (textConv.Duration.ToString(lttr.LT_VALUE_DUR, (DurationFormatType)lttr.LT_VALUE_DUR_FMT) ?? "");
		case LookupTables.MaskSequence.NUMBER_DECIMAL:
			return lttr.IsLT_VALUE_NUMNull() ? "" : (textConv.Number.ToString(lttr.LT_VALUE_NUM) ?? "");
		default:
			throw new ArgumentException("Invalid mask");
		}
	}

	public static TPModelProducer BuildTreePickerModelProducerFromLookupTable(LookupTableDataSet ltds, Guid ltUid, TextConverter textConv, string currency, DateFormatType dateFormat)
	{
		if (ltds == null)
		{
			return null;
		}
		LookupTableDataSet.LookupTablesRow lookupTablesRow = (from dr in ltds.LookupTables.AsEnumerable().OfType<LookupTableDataSet.LookupTablesRow>()
			where dr.Field<Guid>("LT_UID") == ltUid
			select dr).FirstOrDefault();
		if (lookupTablesRow == null)
		{
			return null;
		}
		TPModelProducer tPModelProducer = new TPModelProducer();
		CustomField.Type cFType = GetCFType(lookupTablesRow);
		LookupTableDataSet.LookupTableTreesRow[] lookupTableTreesRows = lookupTablesRow.GetLookupTableTreesRows();
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow in lookupTableTreesRows)
		{
			if (lookupTableTreesRow.LT_UID == ltUid)
			{
				string text = ((lookupTableTreesRow.IsLT_VALUE_DESCNull() || string.IsNullOrEmpty(lookupTableTreesRow.LT_VALUE_DESC)) ? "" : (text = " - " + textConv.String.ToString(lookupTableTreesRow.LT_VALUE_DESC)));
				string displayString = GetLookupTableRowValue(lookupTableTreesRow, GetSequenceFromCFType(cFType), currency, dateFormat, textConv) + text;
				string text2 = "";
				text2 = ((cFType == CustomField.Type.TEXT && !lookupTableTreesRow.IsLT_VALUE_FULLNull()) ? lookupTableTreesRow.LT_VALUE_FULL : GetLookupTableRowValue(lookupTableTreesRow, GetSequenceFromCFType(cFType), currency, dateFormat, textConv));
				string parentId = (lookupTableTreesRow.IsLT_PARENT_STRUCT_UIDNull() ? null : (parentId = lookupTableTreesRow.LT_PARENT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture)));
				tPModelProducer.Insert(displayString, text2, lookupTableTreesRow.LT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture), parentId);
			}
		}
		return tPModelProducer;
	}
}
