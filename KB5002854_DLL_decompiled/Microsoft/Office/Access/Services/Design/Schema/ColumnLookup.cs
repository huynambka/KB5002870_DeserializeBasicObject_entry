using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Schema;

[DataContract]
public class ColumnLookup
{
	private AccessProperty<LookupType> m_lookupType;

	private AccessProperty<string> m_values;

	private AccessProperty<string> m_boundColumn;

	private AccessProperty<string> m_displayColumn;

	private AccessProperty<string> m_referencedTable;

	private AccessProperty<SortType> m_sortType;

	private AccessProperty<string> m_terminalLookupFormatInfo;

	private AccessProperty<string> m_terminalLookupCurrencySymbol;

	private AccessProperty<int> m_terminalLookupDecimalPlacesToShow;

	[DataMember]
	public LookupType LookupType
	{
		get
		{
			return m_lookupType.Value;
		}
		set
		{
			if (m_lookupType == null)
			{
				AccessPropertiesFlag flag = null;
				m_lookupType = new AccessProperty<LookupType>(AccessPropertiesEnum.Lookup, LookupType.None, LookupType.None, AccessProperties.LookupTypeComparer, ref flag);
			}
			m_lookupType.Value = value;
		}
	}

	[DataMember]
	public string Values
	{
		get
		{
			return m_values.Value;
		}
		set
		{
			if (m_values == null)
			{
				AccessPropertiesFlag flag = null;
				m_values = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
			}
			m_values.Value = value;
		}
	}

	[DataMember]
	public string BoundColumn
	{
		get
		{
			return m_boundColumn.Value;
		}
		set
		{
			if (m_boundColumn == null)
			{
				AccessPropertiesFlag flag = null;
				m_boundColumn = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
			}
			m_boundColumn.Value = value;
		}
	}

	[DataMember]
	public string DisplayColumn
	{
		get
		{
			return m_displayColumn.Value;
		}
		set
		{
			if (m_displayColumn == null)
			{
				AccessPropertiesFlag flag = null;
				m_displayColumn = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
			}
			m_displayColumn.Value = value;
		}
	}

	[DataMember]
	public string ReferencedTable
	{
		get
		{
			return m_referencedTable.Value;
		}
		set
		{
			if (m_referencedTable == null)
			{
				AccessPropertiesFlag flag = null;
				m_referencedTable = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
			}
			m_referencedTable.Value = value;
		}
	}

	public string TerminalLookupFormatInfo
	{
		get
		{
			return m_terminalLookupFormatInfo.Value;
		}
		set
		{
			m_terminalLookupFormatInfo.Value = value;
		}
	}

	public string TerminalLookupCurrencySymbol
	{
		get
		{
			return m_terminalLookupCurrencySymbol.Value;
		}
		set
		{
			m_terminalLookupCurrencySymbol.Value = value;
		}
	}

	public int TerminalLookupDecimalPlacesToShow
	{
		get
		{
			return m_terminalLookupDecimalPlacesToShow.Value;
		}
		set
		{
			m_terminalLookupDecimalPlacesToShow.Value = value;
		}
	}

	[DataMember]
	public SortType SortType
	{
		get
		{
			return m_sortType.Value;
		}
		set
		{
			if (m_sortType == null)
			{
				AccessPropertiesFlag flag = null;
				m_sortType = new AccessProperty<SortType>(AccessPropertiesEnum.Lookup, SortType.NoSort, SortType.NoSort, AccessProperties.SortTypeComparer, ref flag);
			}
			m_sortType.Value = value;
		}
	}

	public string TypeString
	{
		get
		{
			if (m_lookupType.Value != LookupType.None)
			{
				return m_lookupType.ToString();
			}
			return null;
		}
		set
		{
			m_lookupType.Value = (Enum.TryParse<LookupType>(value, out var result) ? result : LookupType.None);
		}
	}

	internal ColumnLookup()
		: this(null)
	{
	}

	internal ColumnLookup(AccessPropertiesFlag flag)
	{
		m_lookupType = new AccessProperty<LookupType>(AccessPropertiesEnum.Lookup, LookupType.None, LookupType.None, AccessProperties.LookupTypeComparer, ref flag);
		m_values = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
		m_boundColumn = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
		m_displayColumn = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
		m_referencedTable = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
		m_sortType = new AccessProperty<SortType>(AccessPropertiesEnum.Lookup, SortType.NoSort, SortType.NoSort, AccessProperties.SortTypeComparer, ref flag);
		m_terminalLookupFormatInfo = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
		m_terminalLookupCurrencySymbol = new AccessProperty<string>(AccessPropertiesEnum.Lookup, null, null, AccessProperties.StringComparer, ref flag);
		m_terminalLookupDecimalPlacesToShow = new AccessProperty<int>(AccessPropertiesEnum.Lookup, -1, -1, AccessProperties.IntComparer, ref flag);
	}

	internal static bool EqualsDefinition(ColumnLookup columnLookupLhs, ColumnLookup columnLookupRhs)
	{
		if (columnLookupLhs == null || columnLookupRhs == null)
		{
			if (columnLookupLhs == null)
			{
				return columnLookupRhs == null;
			}
			return false;
		}
		if (AccessProperty<LookupType>.EqualsDefinition(columnLookupLhs.m_lookupType, columnLookupRhs.m_lookupType) && AccessProperty<string>.EqualsDefinition(columnLookupLhs.m_values, columnLookupRhs.m_values) && AccessProperty<string>.EqualsDefinition(columnLookupLhs.m_boundColumn, columnLookupRhs.m_boundColumn) && AccessProperty<string>.EqualsDefinition(columnLookupLhs.m_displayColumn, columnLookupRhs.m_displayColumn) && AccessProperty<string>.EqualsDefinition(columnLookupLhs.m_referencedTable, columnLookupRhs.m_referencedTable))
		{
			return AccessProperty<SortType>.EqualsDefinition(columnLookupLhs.m_sortType, columnLookupRhs.m_sortType);
		}
		return false;
	}

	internal IEnumerable<XAttribute> GetLookupAsXAttributes()
	{
		List<XAttribute> list = new List<XAttribute>();
		switch (m_lookupType.Value)
		{
		case LookupType.TableOrQuery:
			list.Add(new XAttribute(TableDefinition.AxlLookupTypeAttribute, "TableOrQuery"));
			list.Add(new XAttribute(TableDefinition.AxlBoundColumnAttribute, BoundColumn));
			list.Add(new XAttribute(TableDefinition.AxlReferencedTableAttribute, ReferencedTable));
			if (!string.IsNullOrEmpty(DisplayColumn))
			{
				list.Add(new XAttribute(TableDefinition.AxlDisplayColumnAttribute, DisplayColumn));
			}
			if (SortType == SortType.SortDescending)
			{
				list.Add(new XAttribute(TableDefinition.AxlDirectionAttribute, "Descending"));
			}
			else if (SortType == SortType.SortAscending)
			{
				list.Add(new XAttribute(TableDefinition.AxlDirectionAttribute, "Ascending"));
			}
			break;
		case LookupType.ValueList:
			list.Add(new XAttribute(TableDefinition.AxlLookupTypeAttribute, "ValueList"));
			list.Add(new XAttribute(TableDefinition.AxlValuesAttribute, Values));
			break;
		default:
			return null;
		}
		return list;
	}

	internal bool ValidateLookupProperties(bool validateUnenforcedLookups, SecureSqlCommand command = null)
	{
		switch (m_lookupType.Value)
		{
		case LookupType.TableOrQuery:
			if (!m_values.IsDefaultValueSet())
			{
				ULS.SendTraceTag(2103011u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateLookupProperties: Values property set for a Table/Query lookup with invalid value : '{0}'", Values);
				return false;
			}
			if (m_boundColumn.IsDefaultValueSet() || m_referencedTable.IsDefaultValueSet())
			{
				ULS.SendTraceTag(2103040u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateLookupProperties: Missing required TableOrQuery Lookup properties.");
				return false;
			}
			if (validateUnenforcedLookups)
			{
				ApplicationCommandScope applicationCommandScope = null;
				if (command == null)
				{
					applicationCommandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Read);
					command = applicationCommandScope.CreateCommand();
				}
				int num = 2;
				command.SetCommandText(SqlString.Constant("SELECT(AccessSystem.ColumnExists(@tableOrQueryName, @boundColumn)"), CommandType.Text);
				command.Parameters.AddWithValue("@tableOrQueryName", m_referencedTable.Value);
				command.Parameters.AddWithValue("@boundColumn", m_boundColumn.Value);
				if (!string.IsNullOrEmpty(m_displayColumn.Value))
				{
					command.CommandText += SqlString.Constant(" + AccessSystem.ColumnExists(@tableOrQueryName, @displayColumn))");
					command.Parameters.AddWithValue("@displayColumn", m_displayColumn.Value);
				}
				else
				{
					num = 1;
					command.CommandText += SqlString.Constant(")");
				}
				int num2 = (int)command.ExecuteScalarLogged(applicationCommandScope);
				if (num2 < num)
				{
					ULS.SendTraceTag(2213091u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateLookupProperties: Table {0}, column {1} or column {2} was invalid.", m_referencedTable.Value, m_boundColumn.Value, m_displayColumn.Value);
					return false;
				}
			}
			break;
		case LookupType.ValueList:
			if (!m_boundColumn.IsDefaultValueSet() || !m_referencedTable.IsDefaultValueSet() || !m_displayColumn.IsDefaultValueSet() || !m_sortType.IsDefaultValueSet())
			{
				ULS.SendTraceTag(2103041u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateLookupProperties: Invalid ValueList Lookup property set.");
				return false;
			}
			if (m_values.IsDefaultValueSet())
			{
				ULS.SendTraceTag(2103042u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateLookupProperties: Missing required Valuelist Lookup properties");
				return false;
			}
			break;
		case LookupType.None:
			if (!m_values.IsDefaultValueSet() || !m_boundColumn.IsDefaultValueSet() || !m_referencedTable.IsDefaultValueSet() || !m_displayColumn.IsDefaultValueSet() || !m_sortType.IsDefaultValueSet())
			{
				ULS.SendTraceTag(2103043u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateLookupProperties: Invalid Lookup properties set for a non-lookup column.");
				return false;
			}
			break;
		}
		return true;
	}

	internal bool ProcessAxlColumnLookupAttribute(XAttribute attribute)
	{
		if (attribute == null)
		{
			return false;
		}
		if (attribute.Name == TableDefinition.AxlLookupTypeAttribute)
		{
			TypeString = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlValuesAttribute)
		{
			Values = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlBoundColumnAttribute)
		{
			BoundColumn = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlDisplayColumnAttribute)
		{
			DisplayColumn = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlReferencedTableAttribute)
		{
			ReferencedTable = attribute.Value;
		}
		else
		{
			if (!(attribute.Name == TableDefinition.AxlDirectionAttribute))
			{
				return false;
			}
			switch (attribute.Value)
			{
			case "Descending":
				SortType = SortType.SortDescending;
				break;
			case "Ascending":
				SortType = SortType.SortAscending;
				break;
			default:
				ULS.SendTraceTag(2103044u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Incorrect Sort attribute {0} provided.", attribute.Value);
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
		}
		return true;
	}
}
