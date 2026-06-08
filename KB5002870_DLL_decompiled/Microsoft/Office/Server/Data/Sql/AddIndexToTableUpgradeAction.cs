using System;
using System.IO;

namespace Microsoft.Office.Server.Data.Sql;

internal class AddIndexToTableUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private string Name { get; set; }

	private IndexType Type { get; set; }

	private FillFactor Ffactor { get; set; }

	private string[] Columns { get; set; }

	private bool[] SortAscs { get; set; }

	private string[] IncludeCols { get; set; }

	private string WhereClause { get; set; }

	private string SchemaName { get; set; }

	private bool CreateOnline { get; set; }

	public AddIndexToTableUpgradeAction(string tableName, string indexname, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause, bool createOnline)
	{
		TableName = tableName;
		Name = indexname;
		Type = type;
		Ffactor = ffactor;
		Columns = columns;
		SortAscs = sortAsc;
		IncludeCols = includeCols;
		WhereClause = whereClause;
		CreateOnline = createOnline;
	}

	public AddIndexToTableUpgradeAction(string tableName, string indexname, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause)
		: this(tableName, indexname, type, ffactor, columns, sortAsc, includeCols, whereClause, createOnline: false)
	{
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		if (Index.IsIndexTypePK(Type) || Index.IsIndexTypeClustered(Type))
		{
			throw new ArgumentException("Cannot add new PK, clustered, unique, or non-filtered index " + Name);
		}
		if (Index.IsIndexTypeUnique(Type))
		{
			if (string.IsNullOrEmpty(WhereClause))
			{
				throw new ArgumentException("Cannot add a unique index without a where-clause filter: " + Name);
			}
			bool flag = false;
			foreach (Column value in table.SchemaColumns.Values)
			{
				if (value.Nullable && WhereClause.IndexOf(value.Name, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentException("The index has no NULLable columns in the where-clause filter - cannot allow creation of unique index: " + Name);
			}
		}
		string text = string.Empty;
		for (int i = 0; i < Columns.Length; i = checked(i + 1))
		{
			if (text.Length != 0)
			{
				text += ", ";
			}
			text = text + "[" + Columns[i] + "]";
			if (SortAscs != null && SortAscs[i])
			{
				text += " DESC";
			}
		}
		tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[{2}].[{0}]') AND name = '{1}') ", table.Name, Name, schema.SchemaName);
		tw.WriteLine("BEGIN");
		tw.WriteLine("\r\nCREATE {9} {2}{3} INDEX [{1}] ON [{7}].[{0}] ({4}) {5}{6} {8} ", table.Name, Name, "", "NONCLUSTERED", text, (IncludeCols == null) ? "" : ("INCLUDE (" + SqlSchema.ArrayToDelimitedString(IncludeCols, ",") + ")"), string.IsNullOrEmpty(WhereClause) ? "" : (" WHERE " + WhereClause), schema.SchemaName, CreateOnline ? " WITH (ONLINE = ON)" : "", Index.IsIndexTypeUnique(Type) ? "UNIQUE" : "");
		tw.WriteLine("END");
		tw.WriteLine("GO");
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		Index index = new Index(Name, table, Type, Ffactor, Columns, SortAscs, IncludeCols, WhereClause, CreateOnline);
		schema.AddIndex(index);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
