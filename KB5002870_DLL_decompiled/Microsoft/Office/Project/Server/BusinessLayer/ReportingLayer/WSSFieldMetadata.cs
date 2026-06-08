using System.Data;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class WSSFieldMetadata
{
	private string m_SPInternalName;

	private string m_DBColumnName;

	private SPFieldType m_SPType;

	private SqlDbType m_SQLType;

	private bool m_isOptional;

	private bool m_isPresentOnSPList;

	private SPToSQLTypeCombination m_typeCombination;

	internal string SPInternalName => m_SPInternalName;

	internal SPFieldType SPType => m_SPType;

	internal SqlDbType SQLType => m_SQLType;

	internal bool IsOptional => m_isOptional;

	internal SPToSQLTypeCombination TypeCombination => m_typeCombination;

	internal string DBColumnName => m_DBColumnName;

	internal bool IsPresentOnSPList
	{
		get
		{
			return m_isPresentOnSPList;
		}
		set
		{
			m_isPresentOnSPList = value;
		}
	}

	internal WSSFieldMetadata(int spListType, ReportingWSSFieldMetadataDataSet.WSSFieldMetadataRow fieldRow)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		m_SPInternalName = fieldRow.SPInternalName;
		m_DBColumnName = fieldRow.DBColumnName;
		m_SPType = GetSPTypeFromString(spListType, m_SPInternalName, fieldRow.SPType);
		m_SQLType = GetSQLTypeFromString(spListType, m_SPInternalName, fieldRow.SQLType);
		m_isOptional = fieldRow.IsOptional;
		m_typeCombination = GetSPToSQLTypeCombination(spListType, m_SPInternalName, m_SPType, m_SQLType);
	}

	private static SPFieldType GetSPTypeFromString(int spListType, string strFieldName, string strSPType)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		return (SPFieldType)(strSPType.ToUpperInvariant() switch
		{
			"ATTACHMENTS" => 19, 
			"BOOLEAN" => 8, 
			"CALCULATED" => 17, 
			"CHOICE" => 6, 
			"COUNTER" => 5, 
			"CURRENCY" => 10, 
			"DATETIME" => 4, 
			"GUID" => 14, 
			"INTEGER" => 1, 
			"LOOKUP" => 7, 
			"NOTE" => 3, 
			"NUMBER" => 9, 
			"TEXT" => 2, 
			"USER" => 20, 
			_ => throw new ReportException("Validation of WSS transfer metadata for list " + spListType + " failed. Field " + strFieldName + " has a SP Type of " + strSPType + " which is not supported. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB"), 
		});
	}

	private static SqlDbType GetSQLTypeFromString(int spListType, string strFieldName, string strSQLType)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		return strSQLType.ToUpperInvariant() switch
		{
			"UNIQUEIDENTIFIER" => SqlDbType.UniqueIdentifier, 
			"BIT" => SqlDbType.Bit, 
			"NVARCHAR" => SqlDbType.NVarChar, 
			"INT" => SqlDbType.Int, 
			"DATETIME" => SqlDbType.DateTime, 
			"FLOAT" => SqlDbType.Float, 
			_ => throw new ReportException("Validation of WSS transfer metadata for list " + spListType + " failed. Field " + strFieldName + " has a SQL Type of " + strSQLType + " which is not supported. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB"), 
		};
	}

	private static SPToSQLTypeCombination GetSPToSQLTypeCombination(int spListType, string strFieldName, SPFieldType spType, SqlDbType sqlType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Invalid comparison between Unknown and I4
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if ((int)spType == 19 && sqlType == SqlDbType.Int)
		{
			return SPToSQLTypeCombination.AttachmentsToInt;
		}
		if ((int)spType == 8 && sqlType == SqlDbType.Bit)
		{
			return SPToSQLTypeCombination.BooleanToBit;
		}
		if ((int)spType == 17 && sqlType == SqlDbType.NVarChar)
		{
			return SPToSQLTypeCombination.CalculatedToNVarChar;
		}
		if ((int)spType == 17 && sqlType == SqlDbType.Float)
		{
			return SPToSQLTypeCombination.CalculatedToFloat;
		}
		if ((int)spType == 6 && sqlType == SqlDbType.NVarChar)
		{
			return SPToSQLTypeCombination.ChoiceToNVarChar;
		}
		if ((int)spType == 5 && sqlType == SqlDbType.Int)
		{
			return SPToSQLTypeCombination.CounterToInt;
		}
		if ((int)spType == 10 && sqlType == SqlDbType.Float)
		{
			return SPToSQLTypeCombination.CurrencyToFloat;
		}
		if ((int)spType == 4 && sqlType == SqlDbType.DateTime)
		{
			if (strFieldName == "Created" || strFieldName == "Modified")
			{
				return SPToSQLTypeCombination.DatetimeToUTC;
			}
			return SPToSQLTypeCombination.DatetimeToDatetime;
		}
		if ((int)spType == 14 && sqlType == SqlDbType.UniqueIdentifier)
		{
			return SPToSQLTypeCombination.GuidToUniqueidentifier;
		}
		if ((int)spType == 1 && sqlType == SqlDbType.Int)
		{
			return SPToSQLTypeCombination.IntegerToInt;
		}
		if ((int)spType == 7 && sqlType == SqlDbType.NVarChar)
		{
			return SPToSQLTypeCombination.LookupToNVarChar;
		}
		if ((int)spType == 9 && sqlType == SqlDbType.Float)
		{
			return SPToSQLTypeCombination.NumberToFloat;
		}
		if ((int)spType == 2 && sqlType == SqlDbType.NVarChar)
		{
			return SPToSQLTypeCombination.TextToNVarChar;
		}
		if ((int)spType == 20 && sqlType == SqlDbType.NVarChar)
		{
			return SPToSQLTypeCombination.UserToNVarChar;
		}
		if ((int)spType == 3 && sqlType == SqlDbType.NVarChar)
		{
			return SPToSQLTypeCombination.NoteToNVarChar;
		}
		throw new ReportException("Validation of WSS transfer metadata for list " + spListType + " failed. Field " + strFieldName + " has a SP Type of " + ((object)spType).ToString() + " and a SQL Type of " + sqlType.ToString() + ". This is not a supported combination. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB");
	}
}
