using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Project.Server.Database.Extension.Schema;

internal class PDEColumn
{
	public static Column GetInstance(IColumnDefinition source, IEnumerable<IUserDefinedDataTypeDefinition> userDefinedTypes)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrEmpty(source.ColumnIdentifier))
		{
			throw new ArgumentException("Cannot create an IColumn object with an empty name.", "source");
		}
		if (source.DataType == null || string.IsNullOrEmpty(source.DataType.Name))
		{
			throw new ArgumentException("Cannot create an IColumn object with an empty type.", "source");
		}
		SqlParameter sqlParameter = ConvertDataTypeToSqlParameter(source.ColumnIdentifier, source.DataType, userDefinedTypes);
		bool isNullable = true;
		bool hasDefaultExpression = false;
		if (source.Constraints != null)
		{
			source.Constraints.Apply(delegate(IConstraint c)
			{
				if (c is INullableConstraint nullableConstraint)
				{
					isNullable = nullableConstraint.Nullable;
				}
				if (c is IDefaultConstraint)
				{
					hasDefaultExpression = true;
				}
			});
		}
		if (sqlParameter.SqlDbType != SqlDbType.Decimal)
		{
			return new Column(source.ColumnIdentifier, sqlParameter.SqlDbType, sqlParameter.Size, isNullable, hasDefaultExpression);
		}
		return new Column(source.ColumnIdentifier, sqlParameter.SqlDbType, isNullable, hasDefaultExpression, sqlParameter.Precision, sqlParameter.Scale);
	}

	public static bool CheckDuplicateColumns(IEnumerable<string> cols)
	{
		HashSet<string> hashSet = new HashSet<string>(cols);
		return hashSet.Count == cols.Count();
	}

	private static SqlParameter ConvertDataTypeToSqlParameter(string name, IDataType originalType, IEnumerable<IUserDefinedDataTypeDefinition> userDefinedTypes)
	{
		if (originalType == null)
		{
			throw new ArgumentNullException("originalType");
		}
		ISqlDataType baseType = originalType as ISqlDataType;
		if (baseType == null)
		{
			IUserDefinedDataTypeDefinition userDefinedDataTypeDefinition = userDefinedTypes.SingleOrDefault((IUserDefinedDataTypeDefinition type) => type.Name == originalType.Name);
			if (userDefinedDataTypeDefinition == null)
			{
				throw new ArgumentException("Cannot find user defined type for name " + originalType.Name, "originalType");
			}
			baseType = userDefinedDataTypeDefinition.DataType as ISqlDataType;
			if (baseType == null)
			{
				throw new ArgumentException("Cannot find base SQL type for user defined type " + originalType.Name, "originalType");
			}
		}
		if (!Enum.TryParse<SqlDbType>(baseType.Name, ignoreCase: true, out var result))
		{
			if (!(baseType.Name.ToLowerInvariant() == "sql_variant"))
			{
				throw new ArgumentException("Cannot find SQL type for type name " + originalType.Name, "originalType");
			}
			result = SqlDbType.Variant;
		}
		SqlParameter sqlParameter = new SqlParameter(name, result);
		List<int> list = new List<int>();
		if (baseType.Parameters != null)
		{
			list.AddRange(new List<int>(baseType.Parameters.Select(delegate(string p)
			{
				int result2 = 0;
				if (int.TryParse(p, out result2))
				{
					return result2;
				}
				if (p.ToUpperInvariant() == "MAX")
				{
					return -1;
				}
				throw new ArgumentException("Invalid parameter value '" + p + "' for base type " + baseType.Name, "p");
			})));
		}
		switch (result)
		{
		case SqlDbType.Image:
		case SqlDbType.NText:
		case SqlDbType.Text:
			throw new ArgumentException("Obsolete type text/ntext/image encountered.");
		case SqlDbType.Char:
		case SqlDbType.NChar:
		case SqlDbType.NVarChar:
		case SqlDbType.VarBinary:
		case SqlDbType.VarChar:
			if (list.Count < 1)
			{
				throw new ArgumentException("Cannot create SQL type nchar/nvarchar with no size.");
			}
			sqlParameter.Size = list[0];
			break;
		case SqlDbType.Decimal:
			if (list.Count < 2)
			{
				throw new ArgumentException("Cannot create SQL type decimal with no precision and scale.");
			}
			sqlParameter.Precision = (byte)list[0];
			sqlParameter.Scale = (byte)list[1];
			break;
		}
		return sqlParameter;
	}
}
