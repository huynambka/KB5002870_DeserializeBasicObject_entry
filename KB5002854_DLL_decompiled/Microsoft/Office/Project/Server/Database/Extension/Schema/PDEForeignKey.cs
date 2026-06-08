using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Project.Server.Database.Extension.Schema;

internal class PDEForeignKey
{
	public static ForeignKeyConstraint GetInstance(IForeignKeyDefinition source, Table primaryTable, Table foreignTable, Dictionary<string, Column> primaryColumns, Dictionary<string, Column> foreignColumns)
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrEmpty(source.Name))
		{
			throw new ArgumentException("Cannot create an IForeignKey object with an empty name.", "source");
		}
		if (string.IsNullOrEmpty(source.PrimaryTable))
		{
			throw new ArgumentNullException("source", "Cannot create an IForeignKey object with no primary table.");
		}
		if (string.IsNullOrEmpty(source.ReferencedTable))
		{
			throw new ArgumentNullException("source", "Cannot create an IForeignKey object with no foreign table.");
		}
		if (source.PrimaryColumns == null || !source.PrimaryColumns.Any())
		{
			throw new ArgumentNullException("source", "Cannot create an IForeignKey object with no primary columns.");
		}
		if (source.ReferencedColumns == null || !source.ReferencedColumns.Any())
		{
			throw new ArgumentNullException("source", "Cannot create an IForeignKey object with no referenced columns.");
		}
		if (source.PrimaryColumns.Count() != source.ReferencedColumns.Count())
		{
			throw new ArgumentException("Cannot create an IForeignKey object with different number of primary and foreign columns.", "source");
		}
		if (!PDEColumn.CheckDuplicateColumns(source.PrimaryColumns))
		{
			throw new ArgumentException("Cannot create an IForeignKey object with duplicate primary columns.", "source");
		}
		if (!PDEColumn.CheckDuplicateColumns(source.ReferencedColumns))
		{
			throw new ArgumentException("Cannot create an IForeignKey object with duplicate foreign columns.", "source");
		}
		IList<Column> list = null;
		IList<Column> list2 = null;
		try
		{
			list = new List<Column>(source.PrimaryColumns.Select((string c) => primaryColumns[c]));
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException("Cannot create an IForeignKey object with unknown primary columns.", "source");
		}
		try
		{
			list2 = new List<Column>(source.ReferencedColumns.Select((string c) => foreignColumns[c]));
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException("Cannot create an IForeignKey object with unknown foreign columns.", "source");
		}
		return new ForeignKeyConstraint(source.Name, primaryTable, (IEnumerable<Column>)list, foreignTable, (IEnumerable<Column>)list2);
	}

	public static string RemoveSchemaFromTableName(IForeignKeyDefinition source, bool primaryTable = false)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrEmpty(source.PrimaryTable) || string.IsNullOrEmpty(source.ReferencedTable) || string.IsNullOrEmpty(source.Schema))
		{
			throw new ArgumentException("Invalid foreign key tables or schema", "source");
		}
		string text = (primaryTable ? source.PrimaryTable : source.ReferencedTable);
		if (!text.StartsWith(source.Schema + "."))
		{
			return text;
		}
		return text.Substring(source.Schema.Length + 1);
	}
}
