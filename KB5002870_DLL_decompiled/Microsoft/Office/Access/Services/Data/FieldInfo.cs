using System;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal class FieldInfo
{
	private FieldInfo m_terminalNodeObject;

	public string FieldName { get; private set; }

	public string CurrentTableName { get; private set; }

	public bool IsLookupDisplayField { get; private set; }

	public string ForeignKeyField { get; private set; }

	public string RowSource { get; private set; }

	public string RowSourceBoundField { get; private set; }

	public string RowSourceDisplayField { get; private set; }

	public SqlDbType FieldType { get; private set; }

	public bool FullTextSearchEligible { get; private set; }

	public bool IsTableQueryLookup { get; private set; }

	public bool IsImage { get; private set; }

	public string JoinedTableForLookupField { get; private set; }

	public string TableIdentifierForTerminalField { get; set; }

	public string TerminalDisplayFieldName { get; set; }

	public string Format { get; set; }

	public string CurrencySymbol { get; set; }

	public int DecimalPlaces { get; set; }

	public FieldInfo TerminalNodeObject
	{
		get
		{
			return m_terminalNodeObject;
		}
		set
		{
			m_terminalNodeObject = value;
			TableIdentifierForTerminalField = ((m_terminalNodeObject.JoinedTableForLookupField == null) ? m_terminalNodeObject.JoinedTableIdentifier : (m_terminalNodeObject.JoinedTableForLookupField + ":" + m_terminalNodeObject.JoinedTableIdentifier));
			TerminalDisplayFieldName = m_terminalNodeObject.RowSourceDisplayField;
			FieldType = m_terminalNodeObject.FieldType;
			FullTextSearchEligible = m_terminalNodeObject.FullTextSearchEligible;
		}
	}

	public string JoinedTableIdentifier
	{
		get
		{
			if (!IsLookupDisplayField)
			{
				ULS.SendTraceTag(1681164u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "We should never ask for a joined table identifier for a field that isn't a lookup (i.e., one that has a joined table).");
				throw new NotSupportedException("JoinedTableIdentifier not valid on non-lookups.");
			}
			return MakeJoinedTableIdentifier(RowSource, ForeignKeyField, RowSourceBoundField);
		}
	}

	public static FieldInfo GetInformationForField(string fieldName, AccessObjectSchema currentObjectSchema, AccessObjectSchemaStore objectSchemaStore, string joinedtableforlookup)
	{
		if (fieldName == null)
		{
			return null;
		}
		return new FieldInfo(fieldName, currentObjectSchema, objectSchemaStore, joinedtableforlookup);
	}

	public SqlString GetFullyQualifiedDisplayField(bool aliasLookups)
	{
		SqlString result;
		if (IsLookupDisplayField && m_terminalNodeObject != null)
		{
			result = SqlString.QualifiedIdentifier(TableIdentifierForTerminalField, TerminalDisplayFieldName);
			if (aliasLookups)
			{
				result += SqlString.Constant(" AS ") + SqlString.Identifier(FieldName);
			}
		}
		else
		{
			result = SqlString.QualifiedIdentifier(CurrentTableName, FieldName);
		}
		return result;
	}

	public static string MakeJoinedTableIdentifier(string rowSource, string foreignKeyField, string rowSourceBoundField)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}->{2}", new object[3] { rowSource, foreignKeyField, rowSourceBoundField });
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FieldInfo fieldInfo))
		{
			return false;
		}
		if (FieldName == fieldInfo.FieldName && CurrentTableName == fieldInfo.CurrentTableName && IsLookupDisplayField == fieldInfo.IsLookupDisplayField && ForeignKeyField == fieldInfo.ForeignKeyField && RowSource == fieldInfo.RowSource && RowSourceBoundField == fieldInfo.RowSourceBoundField && RowSourceDisplayField == fieldInfo.RowSourceDisplayField && FieldType == fieldInfo.FieldType)
		{
			return FullTextSearchEligible == fieldInfo.FullTextSearchEligible;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 0;
		num ^= (FieldName ?? string.Empty).GetHashCode();
		num ^= (CurrentTableName ?? string.Empty).GetHashCode();
		num ^= IsLookupDisplayField.GetHashCode();
		num ^= (ForeignKeyField ?? string.Empty).GetHashCode();
		num ^= (RowSource ?? string.Empty).GetHashCode();
		num ^= (RowSourceBoundField ?? string.Empty).GetHashCode();
		num ^= (RowSourceDisplayField ?? string.Empty).GetHashCode();
		num ^= FieldType.GetHashCode();
		return num ^ FullTextSearchEligible.GetHashCode();
	}

	private FieldInfo(string fieldName, AccessObjectSchema currentObjectSchema, AccessObjectSchemaStore objectSchemaStore)
	{
		FieldName = fieldName;
		CurrentTableName = currentObjectSchema.ObjectName;
		IsLookupDisplayField = fieldName.Contains(':');
		if (IsLookupDisplayField)
		{
			string[] array = FieldName.Split(new char[1] { ':' }, 4);
			ForeignKeyField = array[0];
			RowSource = array[1];
			RowSourceBoundField = array[2];
			RowSourceDisplayField = array[3];
			AccessObjectSchema objectSchema = objectSchemaStore.GetObjectSchema(RowSource);
			if (objectSchema != null && objectSchema.Columns.ContainsKey(RowSourceDisplayField))
			{
				FieldType = objectSchema.Columns[RowSourceDisplayField].SqlType;
				FullTextSearchEligible = FieldType == SqlDbType.NVarChar && objectSchema.Type == SqlSourceType.Table;
			}
			return;
		}
		IsTableQueryLookup = currentObjectSchema.Columns[fieldName].Properties.Lookup.LookupType == LookupType.TableOrQuery;
		IsImage = currentObjectSchema.Columns[fieldName].Properties.Image;
		if (IsTableQueryLookup)
		{
			ColumnLookup lookup = currentObjectSchema.Columns[fieldName].Properties.Lookup;
			ForeignKeyField = fieldName;
			RowSource = lookup.ReferencedTable;
			RowSourceBoundField = lookup.BoundColumn;
			RowSourceDisplayField = lookup.DisplayColumn ?? lookup.BoundColumn;
		}
		Format = currentObjectSchema.Columns[fieldName].Properties.Format;
		CurrencySymbol = currentObjectSchema.Columns[fieldName].Properties.CurrencySymbol;
		DecimalPlaces = currentObjectSchema.Columns[fieldName].Properties.DecimalPlacesToShow;
		FieldType = currentObjectSchema.Columns[fieldName].SqlType;
		FullTextSearchEligible = FieldType == SqlDbType.NVarChar && currentObjectSchema.Type == SqlSourceType.Table;
	}

	private FieldInfo(string fieldName, AccessObjectSchema currentObjectSchema, AccessObjectSchemaStore objectSchemaStore, string joinedTableForLookup)
		: this(fieldName, currentObjectSchema, objectSchemaStore)
	{
		if (IsLookupDisplayField && joinedTableForLookup != null)
		{
			JoinedTableForLookupField = joinedTableForLookup;
		}
	}
}
