using System;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XDDataSrcDefTable
{
	internal sealed class XDDataSrcDefColumn
	{
		internal string _name;

		internal string _table;

		internal string _schema;

		internal string _alias;

		internal bool _isSelected;

		internal XDDataSrcDefColumn _nextSibling;

		internal bool _isIsPKey;

		internal bool _isUsedInRelation;

		internal XDDataSrcDefColumn()
		{
		}
	}

	internal sealed class XDDataSrcDefColumnSort
	{
		internal string _name;

		internal bool _isDescending;

		internal XDDataSrcDefColumnSort _nextSibling;

		internal XDDataSrcDefColumnSort()
		{
		}
	}

	internal sealed class XDDataSrcDefColumnLink
	{
		internal XDDataSrcDefColumn _parentColumn;

		internal XDDataSrcDefColumn _childColumn;

		internal XDDataSrcDefColumnLink _nextSibling;

		internal XDDataSrcDefColumnLink()
		{
		}
	}

	internal class ParserCallbackStruct
	{
		internal XDDataSrcDefTable _parent;

		internal XDDataSrcDefTable _current;

		internal XDDataSrcDefColumn _column;

		internal XDDataSrcDefColumnSort _columnSort;

		internal XDDataSrcDefColumnLink _columnLink;

		internal DbLiteralInfo _structDbLiteralInfo;
	}

	internal const string adoDBMS_MSSqlServer = "Microsoft SQL Server";

	internal const string adoDBMS_Oracle = "Oracle";

	internal const string adoDBMS_Access = "ACCESS";

	internal const string adoDBMS_Jet = "MS Jet";

	private string _name;

	private string _schema;

	private string _alias;

	private string _shapeParentAlias;

	private string _shapeChildAlias;

	private string _relationshipAlias;

	private string _where;

	private bool _isDistinct;

	private XDDataSrcDefTable _parent;

	private XDDataSrcDefTable _firstChild;

	private XDDataSrcDefTable _nextSibling;

	private XDDataSrcDefColumn _column;

	private XDDataSrcDefColumnSort _columnSort;

	private XDDataSrcDefColumnLink _columnLink;

	private ParserCallbackStruct _cData;

	internal ParserCallbackStruct CallbackStruct
	{
		get
		{
			if (_cData == null)
			{
				_cData = new ParserCallbackStruct();
			}
			return _cData;
		}
	}

	internal XDDataSrcDefTable()
	{
	}

	internal void PutName(string name)
	{
		_name = name;
	}

	internal string GetName()
	{
		return _name;
	}

	internal void PutSchema(string schema)
	{
		_schema = schema;
	}

	internal string GetSchema()
	{
		return _schema;
	}

	internal void PutAlias(string alias)
	{
		_alias = alias;
	}

	internal string GetAlias()
	{
		return _alias;
	}

	internal void PutShapeParentAlias(string bstrShapeAlias)
	{
		_shapeParentAlias = bstrShapeAlias;
	}

	internal string GetShapeParentAlias()
	{
		return _shapeParentAlias;
	}

	internal void PutShapeChildAlias(string bstrShapeAlias)
	{
		_shapeChildAlias = bstrShapeAlias;
	}

	internal string GetShapeChildAlias()
	{
		return _shapeChildAlias;
	}

	internal void PutRelationshipAlias(string bstrRelationshipAlias)
	{
		_relationshipAlias = bstrRelationshipAlias;
	}

	internal string GetRelationshipAlias()
	{
		return _relationshipAlias;
	}

	internal void PutWhere(string bstrWhere)
	{
		_where = bstrWhere;
	}

	internal string GetWhere()
	{
		return _where;
	}

	internal XDDataSrcDefTable GetNext()
	{
		XDDataSrcDefTable xDDataSrcDefTable = _firstChild;
		if (xDDataSrcDefTable == null)
		{
			xDDataSrcDefTable = _nextSibling;
		}
		if (xDDataSrcDefTable == null)
		{
			xDDataSrcDefTable = _parent;
			while (xDDataSrcDefTable != null && xDDataSrcDefTable._nextSibling == null)
			{
				xDDataSrcDefTable = xDDataSrcDefTable._parent;
			}
			if (xDDataSrcDefTable != null)
			{
				xDDataSrcDefTable = xDDataSrcDefTable._nextSibling;
			}
		}
		return xDDataSrcDefTable;
	}

	internal XDDataSrcDefTable GetRoot()
	{
		if (_parent == null)
		{
			return this;
		}
		return _parent.GetRoot();
	}

	internal XDDataSrcDefTable GetParent()
	{
		return _parent;
	}

	internal XDDataSrcDefTable GetFirstChild()
	{
		return _firstChild;
	}

	internal XDDataSrcDefTable GetNextSibling()
	{
		return _nextSibling;
	}

	internal XDDataSrcDefColumn GetFirstColumn()
	{
		return _column;
	}

	internal XDDataSrcDefColumnSort GetFirstSortColumn()
	{
		return _columnSort;
	}

	internal XDDataSrcDefColumnLink GetFirstLinkColumn()
	{
		return _columnLink;
	}

	internal void PutFirstColumn(XDDataSrcDefColumn pColumn)
	{
		if (pColumn != _column)
		{
			_column = pColumn;
		}
	}

	internal void PutFirstSortColumn(XDDataSrcDefColumnSort pColumn)
	{
		if (pColumn != _columnSort)
		{
			_columnSort = pColumn;
		}
	}

	internal void PutFirstLinkColumn(XDDataSrcDefColumnLink pColumn)
	{
		if (pColumn != _columnLink)
		{
			_columnLink = pColumn;
		}
	}

	internal XDDataSrcDefTable NewChild()
	{
		XDDataSrcDefTable xDDataSrcDefTable = new XDDataSrcDefTable();
		if (_firstChild == null)
		{
			_firstChild = xDDataSrcDefTable;
		}
		else
		{
			XDDataSrcDefTable xDDataSrcDefTable2 = _firstChild;
			while (xDDataSrcDefTable2._nextSibling != null)
			{
				xDDataSrcDefTable2 = xDDataSrcDefTable2._nextSibling;
			}
			xDDataSrcDefTable2._nextSibling = xDDataSrcDefTable;
		}
		xDDataSrcDefTable._parent = this;
		return xDDataSrcDefTable;
	}

	internal static void AppendEscapedToken(DbLiteralInfo dbLiteralInfo, string token, StringBuilder sqlBuilder)
	{
		string value = char.ToString(dbLiteralInfo.QuotedIdSuffix[0]);
		sqlBuilder.Append(dbLiteralInfo.QuotedIdPrefix[0]);
		if (!string.IsNullOrEmpty(token))
		{
			int num = 0;
			int num2 = 0;
			while ((num = token.IndexOf(value, num2, StringComparison.OrdinalIgnoreCase)) != -1)
			{
				sqlBuilder.Append(token.Substring(num2, num + 1 - num2));
				sqlBuilder.Append(value);
				num2 = num + 1;
			}
			sqlBuilder.Append(token.Substring(num2));
		}
		sqlBuilder.Append(value);
	}

	internal void AppendSQLSelect(DbLiteralInfo pStructDbLiteralInfo, StringBuilder sqlBuilder)
	{
		sqlBuilder.Append("select ");
		if (_isDistinct)
		{
			sqlBuilder.Append("distinct ");
		}
		XDDataSrcDefColumn xDDataSrcDefColumn = _column;
		while (xDDataSrcDefColumn != null && !xDDataSrcDefColumn._isSelected)
		{
			xDDataSrcDefColumn = xDDataSrcDefColumn._nextSibling;
		}
		while (xDDataSrcDefColumn != null)
		{
			AppendEscapedToken(pStructDbLiteralInfo, xDDataSrcDefColumn._name, sqlBuilder);
			if (!string.IsNullOrEmpty(xDDataSrcDefColumn._alias) && xDDataSrcDefColumn._alias != xDDataSrcDefColumn._name)
			{
				sqlBuilder.Append(" as ");
				AppendEscapedToken(pStructDbLiteralInfo, xDDataSrcDefColumn._alias, sqlBuilder);
			}
			xDDataSrcDefColumn = xDDataSrcDefColumn._nextSibling;
			while (xDDataSrcDefColumn != null && !xDDataSrcDefColumn._isSelected)
			{
				xDDataSrcDefColumn = xDDataSrcDefColumn._nextSibling;
			}
			if (xDDataSrcDefColumn != null)
			{
				sqlBuilder.Append(",");
			}
		}
		sqlBuilder.Append(" from ");
		AppendQualifiedTableName(pStructDbLiteralInfo, _name, _schema, sqlBuilder);
		if (!string.IsNullOrEmpty(_alias))
		{
			sqlBuilder.Append(" as ");
			AppendEscapedToken(pStructDbLiteralInfo, _alias, sqlBuilder);
		}
		else if (!string.IsNullOrEmpty(_schema))
		{
			sqlBuilder.Append(" as ");
			AppendEscapedToken(pStructDbLiteralInfo, _name, sqlBuilder);
		}
		if (!string.IsNullOrEmpty(_where))
		{
			sqlBuilder.Append(" where ");
			sqlBuilder.Append(_where);
		}
		XDDataSrcDefColumnSort xDDataSrcDefColumnSort = _columnSort;
		if (xDDataSrcDefColumnSort != null)
		{
			sqlBuilder.Append(" order by ");
		}
		while (xDDataSrcDefColumnSort != null)
		{
			AppendEscapedToken(pStructDbLiteralInfo, xDDataSrcDefColumnSort._name, sqlBuilder);
			if (xDDataSrcDefColumnSort._isDescending)
			{
				sqlBuilder.Append(" desc");
			}
			xDDataSrcDefColumnSort = xDDataSrcDefColumnSort._nextSibling;
			if (xDDataSrcDefColumnSort != null)
			{
				sqlBuilder.Append(",");
			}
		}
	}

	internal void AppendSQLShape(DbLiteralInfo pStructDbLiteralInfo, string bstrNewLineIn, StringBuilder sqlBuilder)
	{
		StringBuilder stringBuilder = new StringBuilder(bstrNewLineIn);
		XDDataSrcDefTable xDDataSrcDefTable;
		for (xDDataSrcDefTable = _firstChild; xDDataSrcDefTable != null; xDDataSrcDefTable = xDDataSrcDefTable.GetNextSibling())
		{
			for (XDDataSrcDefColumnLink xDDataSrcDefColumnLink = xDDataSrcDefTable.GetFirstLinkColumn(); xDDataSrcDefColumnLink != null; xDDataSrcDefColumnLink = xDDataSrcDefColumnLink._nextSibling)
			{
				xDDataSrcDefColumnLink._parentColumn._isSelected = true;
				xDDataSrcDefColumnLink._childColumn._isSelected = true;
			}
		}
		stringBuilder.Append("\t");
		sqlBuilder.Append("shape");
		sqlBuilder.Append(stringBuilder);
		AppendSQLSelectClause(pStructDbLiteralInfo, sqlBuilder);
		sqlBuilder.Append(stringBuilder);
		stringBuilder.Append("\t");
		sqlBuilder.Append("append");
		sqlBuilder.Append(stringBuilder);
		xDDataSrcDefTable = _firstChild;
		while (xDDataSrcDefTable != null)
		{
			sqlBuilder.Append("(");
			xDDataSrcDefTable.AppendSQLShapeClause(pStructDbLiteralInfo, stringBuilder.ToString(), sqlBuilder);
			sqlBuilder.Append(stringBuilder);
			sqlBuilder.Append("\t");
			sqlBuilder.Append("relate ");
			XDDataSrcDefColumnLink xDDataSrcDefColumnLink = xDDataSrcDefTable._columnLink;
			while (xDDataSrcDefColumnLink != null)
			{
				string token = (string.IsNullOrEmpty(xDDataSrcDefColumnLink._parentColumn._alias) ? xDDataSrcDefColumnLink._parentColumn._name : xDDataSrcDefColumnLink._parentColumn._alias);
				string token2 = (string.IsNullOrEmpty(xDDataSrcDefColumnLink._childColumn._alias) ? xDDataSrcDefColumnLink._childColumn._name : xDDataSrcDefColumnLink._childColumn._alias);
				AppendEscapedToken(pStructDbLiteralInfo, token, sqlBuilder);
				sqlBuilder.Append(" TO ");
				AppendEscapedToken(pStructDbLiteralInfo, token2, sqlBuilder);
				xDDataSrcDefColumnLink = xDDataSrcDefColumnLink._nextSibling;
				if (xDDataSrcDefColumnLink != null)
				{
					sqlBuilder.Append(",");
				}
			}
			sqlBuilder.Append(")");
			if (!string.IsNullOrEmpty(xDDataSrcDefTable._relationshipAlias))
			{
				sqlBuilder.Append(" as ");
				AppendEscapedToken(pStructDbLiteralInfo, xDDataSrcDefTable._relationshipAlias, sqlBuilder);
			}
			xDDataSrcDefTable = xDDataSrcDefTable._nextSibling;
			if (xDDataSrcDefTable != null)
			{
				sqlBuilder.Append(", ");
				sqlBuilder.Append(stringBuilder);
			}
		}
	}

	internal void AppendSQLShapeClause(DbLiteralInfo pStructDbLiteralInfo, string bstrNewLine, StringBuilder sqlBuilder)
	{
		if (_firstChild == null)
		{
			AppendSQLSelectClause(pStructDbLiteralInfo, sqlBuilder);
			return;
		}
		sqlBuilder.Append("(");
		AppendSQLShape(pStructDbLiteralInfo, bstrNewLine, sqlBuilder);
		sqlBuilder.Append(")");
		if (!string.IsNullOrEmpty(_shapeChildAlias))
		{
			sqlBuilder.Append(" as ");
			AppendEscapedToken(pStructDbLiteralInfo, _shapeChildAlias, sqlBuilder);
		}
	}

	internal void AppendSQLSelectClause(DbLiteralInfo pStructDbLiteralInfo, StringBuilder sqlBuilder)
	{
		sqlBuilder.Append("{");
		AppendSQLSelect(pStructDbLiteralInfo, sqlBuilder);
		sqlBuilder.Append("}");
		if (!string.IsNullOrEmpty(_shapeParentAlias))
		{
			sqlBuilder.Append(" as ");
			AppendEscapedToken(pStructDbLiteralInfo, _shapeParentAlias, sqlBuilder);
		}
	}

	internal static XDDataSrcDefTable ParseSQL(DbLiteralInfo pStructDbLiteralInfo, string bstrSQL)
	{
		SqlCommandTextParser sqlCommandTextParser = new SqlCommandTextParser();
		XDDataSrcDefTable xDDataSrcDefTable = new XDDataSrcDefTable();
		XDDataSrcDefTable result = null;
		xDDataSrcDefTable.CallbackStruct._structDbLiteralInfo = pStructDbLiteralInfo;
		if (!string.IsNullOrEmpty(bstrSQL))
		{
			SqlCommandTextParser.ParserCallback callback = xDDataSrcDefTable.SqlParserCallback;
			if (sqlCommandTextParser.Parse(bstrSQL, callback, null))
			{
				result = xDDataSrcDefTable.CallbackStruct._current;
			}
		}
		return result;
	}

	internal bool SqlParserCallback(SqlCommandTextParser.SqlCommandTextToken token, string pwzFragment, int iLength, int tokenStart, SqlParserCallbackStructure parseCallbackStruct)
	{
		switch (token)
		{
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECT:
			if (_cData._parent == null)
			{
				_cData._current = new XDDataSrcDefTable();
			}
			else
			{
				_cData._current = _cData._parent.NewChild();
			}
			_cData._column = null;
			_cData._columnLink = null;
			_cData._columnSort = null;
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_DISTINCT:
			_cData._current._isDistinct = true;
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_APPEND:
			_cData._parent = _cData._current;
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_END_SHAPE:
			if (_cData._parent != null)
			{
				_cData._current = _cData._parent;
				_cData._parent = _cData._current._parent;
			}
			_cData._column = null;
			_cData._columnLink = null;
			_cData._columnSort = null;
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_ASTERISK:
			if (_cData._current._column != null)
			{
				return false;
			}
			iLength = 1;
			goto case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_COLUMN;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_COLUMN:
		{
			XDDataSrcDefColumn xDDataSrcDefColumn = new XDDataSrcDefColumn();
			string bstrQName = pwzFragment.Substring(0, iLength);
			if (!ParseQualifiedColumnName(_cData._structDbLiteralInfo, bstrQName, out xDDataSrcDefColumn._name, out xDDataSrcDefColumn._table, out xDDataSrcDefColumn._schema))
			{
				return false;
			}
			xDDataSrcDefColumn._isSelected = true;
			if (_cData._column != null)
			{
				_cData._column._nextSibling = xDDataSrcDefColumn;
			}
			else
			{
				_cData._current._column = xDDataSrcDefColumn;
			}
			_cData._column = xDDataSrcDefColumn;
			break;
		}
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_COLUMN_ALIAS:
			_cData._column._alias = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_TABLE:
		{
			if (!string.IsNullOrEmpty(_cData._current._name))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(_cData._current._schema))
			{
				return false;
			}
			string bstrQName = pwzFragment.Substring(0, iLength);
			if (!ParseQualifiedTableName(_cData._structDbLiteralInfo, bstrQName, out _cData._current._name, out _cData._current._schema))
			{
				return false;
			}
			break;
		}
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_TABLE_ALIAS:
			_cData._current._alias = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_PARENT_ALIAS:
			_cData._current._shapeParentAlias = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_CHILD_ALIAS:
			_cData._current._shapeChildAlias = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_COLUMN_ALIAS:
			_cData._current._relationshipAlias = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_PARENT_COLUMN:
			if (_cData._current._columnLink == null)
			{
				_cData._columnLink = new XDDataSrcDefColumnLink();
				_cData._current._columnLink = _cData._columnLink;
			}
			else
			{
				_cData._columnLink._nextSibling = new XDDataSrcDefColumnLink();
				_cData._columnLink = _cData._columnLink._nextSibling;
			}
			_cData._columnLink._nextSibling = null;
			goto case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_CHILD_COLUMN;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_CHILD_COLUMN:
		{
			string bstrQName = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			XDDataSrcDefColumn xDDataSrcDefColumn = ((token == SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_PARENT_COLUMN) ? _cData._parent._column : _cData._current._column);
			while (xDDataSrcDefColumn != null && string.Compare(bstrQName, string.IsNullOrEmpty(xDDataSrcDefColumn._alias) ? xDDataSrcDefColumn._name : xDDataSrcDefColumn._alias, StringComparison.OrdinalIgnoreCase) != 0)
			{
				xDDataSrcDefColumn = xDDataSrcDefColumn._nextSibling;
			}
			if (xDDataSrcDefColumn == null)
			{
				XDDataSrcDefColumn nextSibling = ((token == SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_PARENT_COLUMN) ? _cData._parent._column : _cData._current._column);
				xDDataSrcDefColumn = new XDDataSrcDefColumn();
				xDDataSrcDefColumn._name = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
				xDDataSrcDefColumn._isSelected = false;
				xDDataSrcDefColumn._nextSibling = nextSibling;
				nextSibling = xDDataSrcDefColumn;
			}
			if (xDDataSrcDefColumn == null)
			{
				return false;
			}
			if (token == SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE_PARENT_COLUMN)
			{
				_cData._columnLink._parentColumn = xDDataSrcDefColumn;
			}
			else
			{
				_cData._columnLink._childColumn = xDDataSrcDefColumn;
			}
			xDDataSrcDefColumn._isUsedInRelation = true;
			break;
		}
		case SqlCommandTextParser.SqlCommandTextToken.SQL_ORDER_BY_COLUMN:
			if (_cData._columnSort == null)
			{
				_cData._columnSort = new XDDataSrcDefColumnSort();
				_cData._current._columnSort = _cData._columnSort;
			}
			else
			{
				_cData._columnSort._nextSibling = new XDDataSrcDefColumnSort();
				_cData._columnSort = _cData._columnSort._nextSibling;
			}
			_cData._columnSort._isDescending = false;
			_cData._columnSort._nextSibling = null;
			_cData._columnSort._name = SetBstrWithoutDelimiters(_cData._structDbLiteralInfo, pwzFragment, iLength);
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_ORDER_BY_DESCENDING:
			_cData._columnSort._isDescending = true;
			break;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_WHERE_EXPRESSION:
			_cData._current._where = pwzFragment.Substring(0, iLength);
			break;
		default:
			return false;
		case SqlCommandTextParser.SqlCommandTextToken.SQL_MISC:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_END_RELATE:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_END_SELECT:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_END_COL:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_SELECTED_END_TABLE:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_WHERE:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_NO_WHERE:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_ORDER_BY_ASCENDING:
			break;
		}
		return true;
	}

	internal static string SetBstrWithoutDelimiters(DbLiteralInfo pStructDbLiteralInfo, string pwzFragment, int iLength)
	{
		string text = pwzFragment.Substring(0, iLength);
		string rest;
		string text2 = UnEscapeToken(pStructDbLiteralInfo, text, out rest);
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		return text;
	}

	private static string UnEscapeToken(DbLiteralInfo pDbLiteralInfo, string token, out string rest)
	{
		StringBuilder stringBuilder = new StringBuilder();
		rest = null;
		if (string.IsNullOrEmpty(token) || !DatabaseHelper.CharEqualIgnoreCase(token[0], pDbLiteralInfo.QuotedIdPrefix[0]))
		{
			return null;
		}
		string value = char.ToString(pDbLiteralInfo.QuotedIdSuffix[0]);
		int num = 1;
		int num2;
		while ((num2 = token.IndexOf(value, num, StringComparison.OrdinalIgnoreCase)) != -1)
		{
			stringBuilder.Append(token.Substring(num, num2 - num));
			num2++;
			if (num2 < token.Length - 1 && DatabaseHelper.CharEqualIgnoreCase(token[num2], pDbLiteralInfo.QuotedIdSuffix[0]))
			{
				stringBuilder.Append(value);
				num2++;
				num = num2;
				continue;
			}
			num = num2;
			break;
		}
		if (num < token.Length)
		{
			rest = token.Substring(num);
		}
		else
		{
			rest = string.Empty;
		}
		return stringBuilder.ToString();
	}

	internal static string UnescapeToken(DbLiteralInfo pDbLiteralInfo, string token, out string rest)
	{
		StringBuilder stringBuilder = new StringBuilder();
		rest = null;
		if (string.IsNullOrEmpty(token) || !DatabaseHelper.CharEqualIgnoreCase(token[0], pDbLiteralInfo.QuotedIdPrefix[0]))
		{
			return null;
		}
		string value = char.ToString(pDbLiteralInfo.QuotedIdSuffix[0]);
		int num = 1;
		int num2;
		while ((num2 = token.IndexOf(value, num, StringComparison.OrdinalIgnoreCase)) != -1)
		{
			stringBuilder.Append(token.Substring(num, num2 - num));
			num2++;
			if (num2 < token.Length - 1 && DatabaseHelper.CharEqualIgnoreCase(token[num2], pDbLiteralInfo.QuotedIdSuffix[0]))
			{
				stringBuilder.Append(value);
				num2++;
				num = num2;
				continue;
			}
			num = num2;
			break;
		}
		if (num < token.Length)
		{
			rest = token.Substring(num);
		}
		else
		{
			rest = string.Empty;
		}
		return stringBuilder.ToString();
	}

	internal static string AppendQualifiedTableName(DbLiteralInfo pStructDbLiteralInfo, string bstrTableName, string bstrSchemaName, StringBuilder bstrQualifiedName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!pStructDbLiteralInfo.IsAccess && !string.IsNullOrEmpty(bstrSchemaName))
		{
			AppendEscapedToken(pStructDbLiteralInfo, bstrSchemaName, stringBuilder);
			bstrQualifiedName.Append(stringBuilder);
			bstrQualifiedName.Append(pStructDbLiteralInfo.SchemaSeparator);
		}
		AppendEscapedToken(pStructDbLiteralInfo, bstrTableName, stringBuilder);
		bstrQualifiedName.Append(stringBuilder);
		return bstrQualifiedName.ToString();
	}

	internal static bool ParseQualifiedColumnName(DbLiteralInfo pStructDbLiteralInfo, string bstrQName, out string pbstrColumnName, out string pbstrTableName, out string pbstrSchemaName)
	{
		string pbstrToken = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		string pbstrToken2 = null;
		GetNameToken(pStructDbLiteralInfo, bstrQName, out pbstrToken, out var ppwzRest);
		while (ppwzRest.Length > 0 && ppwzRest[0] == pStructDbLiteralInfo.SchemaSeparator[0])
		{
			pbstrToken2 = text3;
			text3 = text2;
			text2 = text;
			text = pbstrToken;
			ppwzRest = ppwzRest.Substring(1, ppwzRest.Length - 1);
			GetNameToken(pStructDbLiteralInfo, ppwzRest, out pbstrToken, out ppwzRest);
		}
		if (ppwzRest.Length > 0 && ppwzRest[0] == pStructDbLiteralInfo.CatalogSeparator[0])
		{
			ppwzRest = ppwzRest.Substring(1, ppwzRest.Length - 1);
			GetNameToken(pStructDbLiteralInfo, ppwzRest, out pbstrToken2, out ppwzRest);
		}
		pbstrSchemaName = text2;
		pbstrTableName = text;
		pbstrColumnName = pbstrToken;
		if (ppwzRest.Length != 0)
		{
			return false;
		}
		return true;
	}

	internal static bool ParseQualifiedTableName(DbLiteralInfo pStructDbLiteralInfo, string bstrQName, out string pbstrTableName, out string pbstrSchemaName)
	{
		string pbstrToken = null;
		string text = null;
		string text2 = null;
		string pbstrToken2 = null;
		GetNameToken(pStructDbLiteralInfo, bstrQName, out pbstrToken, out var ppwzRest);
		while (ppwzRest.Length > 0 && ppwzRest[0] == pStructDbLiteralInfo.SchemaSeparator[0])
		{
			pbstrToken2 = text2;
			text2 = text;
			text = pbstrToken;
			ppwzRest = ppwzRest.Substring(1, ppwzRest.Length - 1);
			GetNameToken(pStructDbLiteralInfo, ppwzRest, out pbstrToken, out ppwzRest);
		}
		if (ppwzRest.Length > 0 && ppwzRest[0] == pStructDbLiteralInfo.CatalogSeparator[0])
		{
			ppwzRest = ppwzRest.Substring(1, ppwzRest.Length - 1);
			GetNameToken(pStructDbLiteralInfo, ppwzRest, out pbstrToken2, out ppwzRest);
		}
		pbstrSchemaName = text;
		pbstrTableName = pbstrToken;
		if (ppwzRest.Length != 0)
		{
			return false;
		}
		return true;
	}

	internal static void GetNameToken(DbLiteralInfo pStructDbLiteralInfo, string token, out string pbstrToken, out string ppwzRest)
	{
		pbstrToken = null;
		ppwzRest = null;
		string text = UnEscapeToken(pStructDbLiteralInfo, token, out ppwzRest);
		if (text == null)
		{
			int num = token.IndexOf(char.ToString(pStructDbLiteralInfo.SchemaSeparator[0]), StringComparison.OrdinalIgnoreCase);
			int num2 = token.IndexOf(char.ToString(pStructDbLiteralInfo.CatalogSeparator[0]), StringComparison.OrdinalIgnoreCase);
			int num3 = ((num != -1 && num2 != -1 && num < num2) ? num : num2);
			if (num3 == -1)
			{
				text = token;
				ppwzRest = string.Empty;
			}
			else
			{
				text += token.Substring(0, num3);
				ppwzRest = token.Substring(num3, token.Length - num3);
			}
		}
		pbstrToken = text;
	}
}
