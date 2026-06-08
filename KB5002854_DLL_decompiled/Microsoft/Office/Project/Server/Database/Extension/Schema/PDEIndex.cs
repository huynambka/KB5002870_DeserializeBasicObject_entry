using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Project.Server.Database.Extension.Schema;

internal class PDEIndex
{
	public static Index GetInstance(IIndexDefinition source, Table table, Dictionary<string, Column> columns)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrEmpty(source.Name))
		{
			throw new ArgumentException("Cannot create an IIndex object with an empty name.", "source");
		}
		if (source.Columns == null || !source.Columns.Any())
		{
			throw new ArgumentException("Cannot create an IIndex object with no columns.", "source");
		}
		if (!PDEColumn.CheckDuplicateColumns(source.Columns))
		{
			throw new ArgumentException("Cannot create an IIndex object with duplicate columns.", "source");
		}
		IndexType val = (IndexType)5;
		val = (source.IsPrimaryKey ? ((IndexType)(!source.IsClustered)) : ((!source.IsUnique) ? ((IndexType)(source.IsClustered ? 2 : 4)) : ((IndexType)(source.IsClustered ? 3 : 5))));
		List<Column> list = new List<Column>();
		try
		{
			list = new List<Column>(source.Columns.Select((string c) => columns[c]));
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException("Cannot create an IIndex object with unknown columns.", "source");
		}
		return new Index(source.Name, table, val, (IEnumerable<Column>)list);
	}
}
