using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal static class SPFieldTypeToNetTypeMapping
{
	private static Dictionary<SPFieldType, Type> ColumnToSPFieldMappingTable = new Dictionary<SPFieldType, Type>
	{
		{
			(SPFieldType)19,
			typeof(bool)
		},
		{
			(SPFieldType)8,
			typeof(bool)
		},
		{
			(SPFieldType)17,
			null
		},
		{
			(SPFieldType)6,
			typeof(string)
		},
		{
			(SPFieldType)12,
			null
		},
		{
			(SPFieldType)5,
			typeof(int)
		},
		{
			(SPFieldType)22,
			typeof(bool)
		},
		{
			(SPFieldType)10,
			typeof(double)
		},
		{
			(SPFieldType)4,
			typeof(DateTime)
		},
		{
			(SPFieldType)16,
			typeof(string)
		},
		{
			(SPFieldType)14,
			typeof(Guid)
		},
		{
			(SPFieldType)1,
			typeof(int)
		},
		{
			(SPFieldType)0,
			null
		},
		{
			(SPFieldType)7,
			typeof(string)
		},
		{
			(SPFieldType)33,
			typeof(int)
		},
		{
			(SPFieldType)23,
			typeof(int)
		},
		{
			(SPFieldType)15,
			typeof(string)
		},
		{
			(SPFieldType)3,
			typeof(string)
		},
		{
			(SPFieldType)9,
			typeof(double)
		},
		{
			(SPFieldType)21,
			typeof(bool)
		},
		{
			(SPFieldType)2,
			typeof(string)
		},
		{
			(SPFieldType)13,
			typeof(string)
		},
		{
			(SPFieldType)11,
			typeof(string)
		},
		{
			(SPFieldType)20,
			typeof(string)
		}
	};

	internal static Type GetNetTypeForSPFieldType(SPFieldType fieldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)fieldType == 0)
		{
			ULS.SendTraceTag(21001694u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "SPFieldTypeToNetTypeMapping.GetNetTypeForSPFieldType: specified SPFieldType.Invalid.");
		}
		if (ColumnToSPFieldMappingTable.ContainsKey(fieldType))
		{
			return ColumnToSPFieldMappingTable[fieldType];
		}
		ULS.SendTraceTag(21001695u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SPFieldTypeToNetTypeMapping.GetNetTypeForSPFieldType: There's no entry for SPFieldType '{0}' on the mapping table.", fieldType);
		return null;
	}
}
