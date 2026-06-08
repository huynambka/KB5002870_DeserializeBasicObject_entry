using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class TableSchemaDiff
{
	internal enum SqlAction
	{
		CREATE,
		ADD,
		ALTER,
		DROP
	}

	private class ComputedColumnSorter : IComparer<Column>
	{
		public int Compare(Column column1, Column column2)
		{
			if (column1.ComputedValue == null)
			{
				if (column2.ComputedValue == null)
				{
					return 0;
				}
				return -1;
			}
			if (column2.ComputedValue == null)
			{
				return 1;
			}
			return 0;
		}
	}

	private Table m_oldTable;

	private Table m_newTable;

	private IList<Column> m_addedColumns;

	private List<Column> m_addedNonnullDefaultColumns;

	private IList<Column> m_alteredColumns;

	private IList<Column> m_droppedColumns;

	private IList<Column> m_renamedColumns;

	private IList<Column> m_addFTSColumns;

	private IList<Column> m_dropFTSColumns;

	private IList<AccessConstraint> m_addConstraints;

	private IList<AccessConstraint> m_dropConstraints;

	private List<KeyValuePair<string, string>> m_renameConstraints;

	private bool? m_keyConstraintDropped;

	private bool? m_keyConstraintAdded;

	private string m_addedKeyConstraintName;

	private IList<Column> m_propertiesChangedColumns;

	private IDictionary<DataMacro, SqlAction> m_changedDataMacros;

	private IList<KeyValuePair<string, string>> m_renameColumnSequence;

	internal string TableName => m_newTable.Name;

	internal Table OldTable => m_oldTable;

	internal Table NewTable => m_newTable;

	internal bool ColumnOrderingPreserved { get; set; }

	internal IList<Column> AddedColumns => m_addedColumns;

	internal IList<Column> AddedNonnullDefaultColumns => m_addedNonnullDefaultColumns;

	internal IList<Column> AlteredColumns => m_alteredColumns;

	internal IList<Column> DroppedColumns => m_droppedColumns;

	internal IList<Column> PropertiesChangedColumns => m_propertiesChangedColumns;

	internal IList<Column> RenamedColumns => m_renamedColumns;

	internal IList<Column> AddFullTextColumns => m_addFTSColumns;

	internal IList<Column> DropFullTextColumns => m_dropFTSColumns;

	internal IList<AccessConstraint> AddConstraints
	{
		get
		{
			if (m_addConstraints == null)
			{
				m_addConstraints = new List<AccessConstraint>();
			}
			return m_addConstraints;
		}
	}

	internal IList<AccessConstraint> DropConstraints
	{
		get
		{
			if (m_dropConstraints == null)
			{
				m_dropConstraints = new List<AccessConstraint>();
			}
			return m_dropConstraints;
		}
	}

	internal bool KeyConstraintDropped
	{
		get
		{
			if (!m_keyConstraintDropped.HasValue)
			{
				m_keyConstraintDropped = KeyConstraintName(DropConstraints) != null;
			}
			return m_keyConstraintDropped ?? false;
		}
	}

	internal bool KeyConstraintAdded
	{
		get
		{
			if (!m_keyConstraintAdded.HasValue)
			{
				m_addedKeyConstraintName = KeyConstraintName(AddConstraints);
				m_keyConstraintAdded = m_addedKeyConstraintName != null;
			}
			return m_keyConstraintAdded ?? false;
		}
	}

	internal string AddedKeyConstraintName
	{
		get
		{
			if (m_addedKeyConstraintName == null)
			{
				m_addedKeyConstraintName = KeyConstraintName(AddConstraints);
			}
			return m_addedKeyConstraintName;
		}
	}

	internal IList<KeyValuePair<string, string>> RenameConstraints
	{
		get
		{
			if (m_renameConstraints == null)
			{
				m_renameConstraints = new List<KeyValuePair<string, string>>();
			}
			return m_renameConstraints;
		}
	}

	internal IDictionary<DataMacro, SqlAction> ChangedDataMacros => m_changedDataMacros;

	internal IList<KeyValuePair<string, string>> RenameColumnSequence => m_renameColumnSequence;

	internal TableSchemaDiff(Table oldTable, Table newTable)
	{
		try
		{
			m_oldTable = oldTable;
			m_newTable = newTable;
			m_keyConstraintDropped = null;
			m_keyConstraintAdded = null;
			m_addedKeyConstraintName = null;
			m_addedColumns = new List<Column>(newTable.Columns.Count);
			m_addedNonnullDefaultColumns = new List<Column>(newTable.Columns.Count);
			m_alteredColumns = new List<Column>(oldTable.Columns.Count);
			m_droppedColumns = new List<Column>(oldTable.Columns.Count);
			m_propertiesChangedColumns = new List<Column>(oldTable.Columns.Count);
			m_renamedColumns = new List<Column>(oldTable.Columns.Count);
			m_changedDataMacros = new Dictionary<DataMacro, SqlAction>(3);
			m_renameColumnSequence = new List<KeyValuePair<string, string>>();
			m_renameConstraints = new List<KeyValuePair<string, string>>();
			m_addFTSColumns = new List<Column>(oldTable.Columns.Count);
			m_dropFTSColumns = new List<Column>(oldTable.Columns.Count);
			DetectConstraintChanges(m_oldTable.Constraints.Values.ToList(), m_newTable.Constraints.Values.ToList(), AddConstraints, DropConstraints, RenameConstraints);
			DetectColumnChanges();
			DetectDataMacroChanges();
		}
		catch (TableException)
		{
			throw;
		}
		catch (ApplicationDesignException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(836744u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TableSchemaDiff: Error processing diff of the two tables. Exception: {{{0}}}.", ex3);
			throw;
		}
	}

	internal static void DetectConstraintChanges(IList<AccessConstraint> oldConstraints, IList<AccessConstraint> newConstraints, IList<AccessConstraint> AddConstraints, IList<AccessConstraint> DropConstraints, IList<KeyValuePair<string, string>> RenameConstraints)
	{
		foreach (AccessConstraint newConstraint in newConstraints)
		{
			if (newConstraint.ID == null && !(newConstraint is Key))
			{
				AddConstraints.Add(newConstraint);
				continue;
			}
			AccessConstraint accessConstraint = oldConstraints.SingleOrDefault((AccessConstraint a) => a.ID == newConstraint.ID);
			if (accessConstraint == null)
			{
				if (newConstraint is CheckConstraint)
				{
					AddConstraints.Add(newConstraint);
					continue;
				}
				ULS.SendTraceTag(836745u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TableSchemaDiff.DetectConstraintChanges: Invalid constraint id '{0}'.", newConstraint.ID);
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
			if (!accessConstraint.EqualsDefinition(newConstraint))
			{
				DropConstraints.Add(accessConstraint);
				AddConstraints.Add(newConstraint);
			}
			else if (!SqlIdentifierComparer.Comparer.Equals(accessConstraint.ID, newConstraint.Name) && !(newConstraint is Key))
			{
				RenameConstraints.Add(new KeyValuePair<string, string>(accessConstraint.Name, newConstraint.Name));
			}
			oldConstraints.Remove(accessConstraint);
		}
		foreach (AccessConstraint oldConstraint in oldConstraints)
		{
			DropConstraints.Add(oldConstraint);
		}
		ResolveCircularRename(ref RenameConstraints);
	}

	internal static string KeyConstraintName(ICollection<AccessConstraint> constraints)
	{
		foreach (AccessConstraint constraint in constraints)
		{
			if (constraint is Key key)
			{
				return key.Name;
			}
		}
		return null;
	}

	internal IList<KeyValuePair<string, string>> GetRenameColumnSequenceForAllRenamedColumns()
	{
		IList<KeyValuePair<string, string>> renameSequence = new List<KeyValuePair<string, string>>();
		foreach (Column value in m_newTable.Columns.Values)
		{
			if (!string.IsNullOrEmpty(value.ID) && value.ID != value.Name)
			{
				renameSequence.Add(new KeyValuePair<string, string>(value.ID, value.Name));
			}
		}
		ResolveCircularRename(ref renameSequence);
		return renameSequence;
	}

	private void DetectColumnChanges()
	{
		DetectColumnOrderingChanges();
		foreach (Column value in m_newTable.Columns.Values)
		{
			if (string.IsNullOrEmpty(value.ID))
			{
				if (!value.IsNullable && value.DefaultValue != null)
				{
					m_addedNonnullDefaultColumns.Add(value);
				}
				else
				{
					m_addedColumns.Add(value);
				}
				continue;
			}
			if (!m_oldTable.Columns.ContainsKey(value.ID))
			{
				ULS.SendTraceTag(836746u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TableSchemaDiff.DetectColumnChanges: Invalid column id '{0}'.", value.ID);
				throw new TableException(AccessServerMessageId.AccessSqlException_InvalidFieldName, value.ID);
			}
			Column column = m_oldTable.Columns[value.ID];
			if (column.ComputedValue != null || value.ComputedValue != null)
			{
				if (!column.EqualsSqlDefintion(value) || value.ID != value.Name)
				{
					m_addedColumns.Add(value);
					continue;
				}
			}
			else
			{
				if (!column.EqualsSqlDefintion(value))
				{
					UpdateFTSIndexes(column, value);
					m_alteredColumns.Add(value);
					DetectColumnChangeSideEffects(value);
				}
				if (value.ID != value.Name)
				{
					m_renamedColumns.Add(value);
					m_renameColumnSequence.Add(new KeyValuePair<string, string>(value.ID, value.Name));
				}
			}
			if (!column.EqualsCustomDefintion(value) || !ColumnValue.EqualsDefinition(column.DefaultValue, value.DefaultValue) || !ColumnValue.EqualsDefinition(column.ComputedValue, value.ComputedValue))
			{
				m_propertiesChangedColumns.Add(value);
			}
			m_oldTable.Columns.Remove(value.ID);
		}
		m_droppedColumns = m_oldTable.Columns.Values.ToList();
		ResolveColumnDependencies();
		FixSideEffectsFromCalculatedColumnChanges();
		UpdateFTSIndexes();
		ResolveCircularRename(ref m_renameColumnSequence);
		ResolveColumnOrderConflicts();
	}

	private void DetectColumnOrderingChanges()
	{
		ColumnOrderingPreserved = false;
		if (m_oldTable.Columns.Count != m_newTable.Columns.Count)
		{
			return;
		}
		for (int i = 0; i < m_oldTable.Columns.Count; i++)
		{
			Column column = m_oldTable.Columns.Values.ElementAt(i);
			Column column2 = m_newTable.Columns.Values.ElementAt(i);
			if (!SqlIdentifierComparer.Comparer.Equals(column.Name, column2.Name) || !SqlIdentifierComparer.Comparer.Equals(column.ID, column2.ID))
			{
				return;
			}
		}
		ColumnOrderingPreserved = true;
	}

	private void UpdateFTSIndexes(Column oldColumn, Column newColumn)
	{
		if (oldColumn.SqlType == SqlDbType.NVarChar)
		{
			m_dropFTSColumns.Add(newColumn);
		}
		if (newColumn.SqlType == SqlDbType.NVarChar)
		{
			m_addFTSColumns.Add(newColumn);
		}
	}

	private void UpdateFTSIndexes()
	{
		foreach (Column item in m_addedColumns.Where((Column col) => col.SqlType == SqlDbType.NVarChar))
		{
			m_addFTSColumns.Add(item);
		}
		foreach (Column item2 in m_droppedColumns.Where((Column col) => col.SqlType == SqlDbType.NVarChar))
		{
			m_dropFTSColumns.Add(item2);
		}
	}

	private void ResolveColumnDependencies()
	{
		foreach (Column item in m_newTable.Columns.Values.Where((Column col) => col.ComputedValue != null))
		{
			if (m_addedColumns.Contains(item))
			{
				continue;
			}
			bool flag = false;
			foreach (string parentColumn in item.ComputedValue.ParentColumns)
			{
				IList<Column> alteredColumns = m_alteredColumns;
				Func<Column, bool> predicate = (Column col) => SqlIdentifierComparer.Comparer.Equals(col.Name, parentColumn);
				if (alteredColumns.Any(predicate))
				{
					flag = true;
					break;
				}
				if (m_droppedColumns.Any((Column col) => SqlIdentifierComparer.Comparer.Equals(col.Name, parentColumn)) && (m_addedColumns.Any((Column col) => SqlIdentifierComparer.Comparer.Equals(col.Name, parentColumn)) || m_addedNonnullDefaultColumns.Any((Column col) => SqlIdentifierComparer.Comparer.Equals(col.Name, parentColumn))))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				m_droppedColumns.Add(item);
				m_addedColumns.Add(item);
			}
		}
	}

	private void FixSideEffectsFromCalculatedColumnChanges()
	{
		foreach (Column computedColumn in m_newTable.Columns.Values.Where((Column col) => col.ComputedValue != null))
		{
			if (m_addedColumns.Contains(computedColumn) && m_droppedColumns.Any((Column col) => SqlIdentifierComparer.Comparer.Equals(col.Name, computedColumn.ID)))
			{
				if (m_propertiesChangedColumns.Contains(computedColumn))
				{
					m_propertiesChangedColumns.Remove(computedColumn);
				}
				DetectColumnChangeSideEffects(computedColumn);
			}
		}
	}

	private void DetectColumnChangeSideEffects(Column column)
	{
		foreach (AccessConstraint value in m_oldTable.Constraints.Values)
		{
			if (value.IsDependent(column.ID) && !DropConstraints.Contains(value))
			{
				DropConstraints.Add(value);
				AddConstraints.Add(m_newTable.Constraints[value.ID]);
			}
		}
	}

	private void DetectDataMacroChanges()
	{
		Dictionary<string, AccessObject> dictionary = m_oldTable.ChildObjects.ToDictionary((AccessObject a) => a.Name);
		foreach (AccessObject childObject in m_newTable.ChildObjects)
		{
			DataMacro dataMacro = (DataMacro)childObject;
			string eventMacroName = MacroCompilationUtility.GetEventMacroName(m_newTable.Name, dataMacro.EventType);
			if (!dictionary.ContainsKey(eventMacroName))
			{
				m_changedDataMacros.Add(dataMacro, SqlAction.CREATE);
				continue;
			}
			AccessObject accessObject = dictionary[eventMacroName];
			dataMacro.ID = accessObject.ID;
			dataMacro.Name = accessObject.Name;
			if (string.IsNullOrEmpty(dataMacro.Definition))
			{
				m_changedDataMacros.Add(dataMacro, SqlAction.DROP);
			}
			else if (ColumnDeletedOrAltered() || !string.Equals(accessObject.Definition, dataMacro.Definition, StringComparison.Ordinal))
			{
				m_changedDataMacros.Add(dataMacro, SqlAction.ALTER);
			}
			dictionary.Remove(eventMacroName);
		}
		if (dictionary.Count > 0)
		{
			throw new ApplicationDesignException(AccessServerMessageId.WebService_ObjectSaveConflict, dictionary.Keys.First());
		}
	}

	private bool ColumnDeletedOrAltered()
	{
		if (m_alteredColumns.Count > 0)
		{
			return true;
		}
		foreach (Column column in m_droppedColumns)
		{
			if (column.ComputedValue == null || !m_addedColumns.Any((Column c) => SqlIdentifierComparer.Comparer.Equals(c.ID, column.ID)))
			{
				return true;
			}
		}
		return false;
	}

	private static void ResolveCircularRename(ref IList<KeyValuePair<string, string>> renameSequence)
	{
		int count = renameSequence.Count;
		if (count == 0)
		{
			return;
		}
		IList<string> list = renameSequence.Select((KeyValuePair<string, string> col) => col.Key).ToList();
		IList<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>(count);
		IList<KeyValuePair<string, string>> list3 = new List<KeyValuePair<string, string>>(count);
		int num = 0;
		foreach (KeyValuePair<string, string> item in renameSequence)
		{
			string key = item.Key;
			string value = item.Value;
			list.Remove(key);
			if (list.Contains(value))
			{
				string text = "?temp" + num;
				num++;
				list2.Add(new KeyValuePair<string, string>(key, text));
				list3.Add(new KeyValuePair<string, string>(text, value));
			}
			else
			{
				list2.Add(new KeyValuePair<string, string>(key, value));
			}
		}
		renameSequence = list2.Concat(list3).ToList();
	}

	private void ResolveColumnOrderConflicts()
	{
		m_addedColumns = m_addedColumns.OrderBy((Column c) => c, new ComputedColumnSorter()).ToList();
		m_alteredColumns = m_alteredColumns.OrderBy((Column c) => c, new ComputedColumnSorter()).ToList();
		m_droppedColumns = m_droppedColumns.OrderByDescending((Column c) => c, new ComputedColumnSorter()).ToList();
	}
}
