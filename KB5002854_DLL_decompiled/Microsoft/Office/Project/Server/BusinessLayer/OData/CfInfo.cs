using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class CfInfo
{
	public string Name { get; private set; }

	public Guid EntityTypeUid { get; private set; }

	public string ColumnPoolTableName { get; private set; }

	public string ColumnPoolColumnName { get; private set; }

	public bool IsMultiValue { get; private set; }

	public Guid? LookupTableUid { get; private set; }

	public Type DataType { get; private set; }

	public SqlDbType SqlType { get; private set; }

	public Guid CustomFieldUID { get; private set; }

	public string ValueTableAlias
	{
		get
		{
			if (!LookupTableUid.HasValue)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { ValueTableName, CustomFieldUID });
		}
	}

	public string ValueTableName
	{
		get
		{
			if (!LookupTableUid.HasValue)
			{
				return ColumnPoolTableName;
			}
			return "MSP_EpmLookupTable";
		}
	}

	public string ValueColumnName
	{
		get
		{
			if (!LookupTableUid.HasValue)
			{
				return ColumnPoolColumnName;
			}
			if (!LookupTableHasMultipleLevels)
			{
				return "MemberValue";
			}
			return "MemberFullValue";
		}
	}

	public string AssociationTableName { get; private set; }

	public string AssociationTableAlias
	{
		get
		{
			if (!IsMultiValue)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { AssociationTableName, CustomFieldUID });
		}
	}

	public CfInfo PrimaryCustomField { get; set; }

	public bool AssignmentRollDown { get; private set; }

	public bool LookupTableHasMultipleLevels { get; private set; }

	protected CfInfo()
	{
	}

	public static CfInfo GetInstance(CustomField cf)
	{
		if (cf.m_fCustomFieldIsMultiValueEnabled && cf.m_fIsScalar)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid custom field metadata for '{0}': NON lookup table custom fields cannot be multi-value enabled", new object[1] { cf.CustomFieldName }));
		}
		CfInfo result = new CfInfo();
		result.Name = cf.CustomFieldName;
		result.CustomFieldUID = cf.m_customFieldTypeGuid;
		result.ColumnPoolTableName = cf.m_strColumnPoolTableName;
		result.EntityTypeUid = cf.m_parentEntityTypeGuid;
		result.ColumnPoolColumnName = cf.m_strColumnNameInPoolTable;
		result.IsMultiValue = cf.m_fCustomFieldIsMultiValueEnabled;
		result.LookupTableUid = (cf.m_fIsScalar ? ((Guid?)null) : new Guid?(cf.m_lookupTableUID));
		result.LookupTableHasMultipleLevels = cf.m_fLookupTableHasMultipleLevels;
		result.AssociationTableName = GetAssociationTableName(cf);
		result.AssignmentRollDown = cf.m_fAssignmentRollDown;
		FillDataTypes(cf.m_customFieldDataType, ref result);
		return result;
	}

	private static void FillDataTypes(CustomField.Type customFieldType, ref CfInfo result)
	{
		if (result.LookupTableUid.HasValue)
		{
			result.DataType = typeof(string);
			result.SqlType = SqlDbType.NVarChar;
			return;
		}
		switch (customFieldType)
		{
		case CustomField.Type.DURATION:
		case CustomField.Type.COST:
		case CustomField.Type.NUMBER:
			result.DataType = typeof(decimal?);
			result.SqlType = SqlDbType.Decimal;
			break;
		case CustomField.Type.DATE:
		case CustomField.Type.FINISHDATE:
			result.DataType = typeof(DateTime?);
			result.SqlType = SqlDbType.DateTime;
			break;
		case CustomField.Type.FLAG:
			result.DataType = typeof(bool?);
			result.SqlType = SqlDbType.Bit;
			break;
		default:
			result.DataType = typeof(string);
			result.SqlType = SqlDbType.NVarChar;
			break;
		}
	}

	private static string GetAssociationTableName(CustomField cf)
	{
		if (cf.m_fCustomFieldIsMultiValueEnabled)
		{
			if (cf.m_parentEntityTypeGuid == Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID)
			{
				return "MSP_TimesheetCustomFieldAssociation";
			}
			return "MSP_EpmCustomFieldAssociation";
		}
		return null;
	}
}
