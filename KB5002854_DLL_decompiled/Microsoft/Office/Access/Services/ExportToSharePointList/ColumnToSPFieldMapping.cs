using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal static class ColumnToSPFieldMapping
{
	private static Dictionary<SqlDbType, SPFieldType> ColumnToSPFieldMappingTable = new Dictionary<SqlDbType, SPFieldType>
	{
		{
			SqlDbType.BigInt,
			(SPFieldType)9
		},
		{
			SqlDbType.Binary,
			(SPFieldType)0
		},
		{
			SqlDbType.Bit,
			(SPFieldType)8
		},
		{
			SqlDbType.Char,
			(SPFieldType)2
		},
		{
			SqlDbType.Date,
			(SPFieldType)4
		},
		{
			SqlDbType.DateTime,
			(SPFieldType)4
		},
		{
			SqlDbType.DateTime2,
			(SPFieldType)4
		},
		{
			SqlDbType.DateTimeOffset,
			(SPFieldType)0
		},
		{
			SqlDbType.Decimal,
			(SPFieldType)9
		},
		{
			SqlDbType.Float,
			(SPFieldType)9
		},
		{
			SqlDbType.Image,
			(SPFieldType)0
		},
		{
			SqlDbType.Int,
			(SPFieldType)9
		},
		{
			SqlDbType.Money,
			(SPFieldType)10
		},
		{
			SqlDbType.NChar,
			(SPFieldType)3
		},
		{
			SqlDbType.NText,
			(SPFieldType)3
		},
		{
			SqlDbType.NVarChar,
			(SPFieldType)3
		},
		{
			SqlDbType.Real,
			(SPFieldType)9
		},
		{
			SqlDbType.SmallDateTime,
			(SPFieldType)4
		},
		{
			SqlDbType.SmallInt,
			(SPFieldType)9
		},
		{
			SqlDbType.SmallMoney,
			(SPFieldType)10
		},
		{
			SqlDbType.Structured,
			(SPFieldType)0
		},
		{
			SqlDbType.Text,
			(SPFieldType)3
		},
		{
			SqlDbType.Time,
			(SPFieldType)4
		},
		{
			SqlDbType.Timestamp,
			(SPFieldType)0
		},
		{
			SqlDbType.TinyInt,
			(SPFieldType)9
		},
		{
			SqlDbType.Udt,
			(SPFieldType)0
		},
		{
			SqlDbType.UniqueIdentifier,
			(SPFieldType)14
		},
		{
			SqlDbType.Variant,
			(SPFieldType)0
		},
		{
			SqlDbType.VarBinary,
			(SPFieldType)0
		},
		{
			SqlDbType.VarChar,
			(SPFieldType)0
		},
		{
			SqlDbType.Xml,
			(SPFieldType)3
		}
	};

	internal static SPFieldType GetSPFieldType(string columnDataType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (Enum.TryParse<SqlDbType>(columnDataType, ignoreCase: true, out var result))
		{
			return GetSPFieldType(result);
		}
		ULS.SendTraceTag(21001633u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldMapping.GetSPFieldType: Unable to parse '{0}' into SqlDbType.", columnDataType);
		return (SPFieldType)0;
	}

	internal static SPFieldType GetSPFieldType(SqlDbType sqlDbType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ColumnToSPFieldMappingTable.ContainsKey(sqlDbType))
		{
			return ColumnToSPFieldMappingTable[sqlDbType];
		}
		ULS.SendTraceTag(21001635u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldMapping.GetSPFieldType: There's no entry for Column Data Type '{0}' on the mapping table.", sqlDbType);
		return (SPFieldType)0;
	}

	internal static bool MatchSqlDbTypeToSPFieldType(SqlDbType sqlDbType, SPFieldType spFieldType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetSPFieldType(sqlDbType) == spFieldType;
	}
}
