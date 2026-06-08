using System.Globalization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SqlCommandTextParser
{
	internal enum SqlCommandTextToken
	{
		SQL_MISC,
		SQL_SHAPE,
		SQL_APPEND,
		SQL_END_RELATE,
		SQL_END_SHAPE,
		SQL_SHAPE_PARENT_ALIAS,
		SQL_SHAPE_CHILD_ALIAS,
		SQL_SHAPE_PARENT_COLUMN,
		SQL_SHAPE_CHILD_COLUMN,
		SQL_SHAPE_COLUMN_ALIAS,
		SQL_SELECT,
		SQL_END_SELECT,
		SQL_ASTERISK,
		SQL_SELECTED_COLUMN,
		SQL_SELECTED_COLUMN_ALIAS,
		SQL_SELECTED_COLUMN_ALIAS_PREFIX,
		SQL_SELECTED_COLUMN_EXPRESSION,
		SQL_SELECTED_END_COL,
		SQL_SELECTED_TABLE_BEGIN_EXPR,
		SQL_SELECTED_TABLE_END_EXPR,
		SQL_SELECTED_TABLE,
		SQL_SELECTED_TABLE_ALIAS,
		SQL_SELECTED_TABLE_EXPRESSION,
		SQL_SELECTED_END_TABLE,
		SQL_WHERE,
		SQL_WHERE_EXPRESSION,
		SQL_NO_WHERE,
		SQL_ORDER_BY_COLUMN,
		SQL_ORDER_BY_ASCENDING,
		SQL_ORDER_BY_DESCENDING,
		SQL_DISTINCT,
		SQL_EXEC,
		SQL_JOIN,
		SQL_UNION,
		SQL_GROUP_BY,
		SQL_HAVING,
		SQL_MAX_TOKEN
	}

	internal enum SqlToken
	{
		ST_ERROR,
		ST_EOS,
		ST_ID,
		ST_LOCAL,
		ST_LC,
		ST_RC,
		ST_AST,
		ST_EQ,
		ST_COMP,
		ST_DOT,
		ST_CM,
		ST_LITERAL,
		ST_SUBQUERYOP,
		ST_OPERATOR,
		ST_JOINKIND,
		ST_MINUS,
		ST_PLUS,
		ST_LP,
		ST_RP,
		ST_ALL,
		ST_APPEND,
		ST_AS,
		ST_ASC,
		ST_BY,
		ST_CAST,
		ST_DESC,
		ST_DISTINCT,
		ST_EXEC,
		ST_FROM,
		ST_GROUP,
		ST_HAVING,
		ST_IN,
		ST_INNER,
		ST_JOIN,
		ST_NOT,
		ST_ON,
		ST_ORDER,
		ST_OUTER,
		ST_RECOMPILE,
		ST_RELATE,
		ST_SELECT,
		ST_SHAPE,
		ST_TO,
		ST_UNION,
		ST_WHERE,
		ST_WITH
	}

	private struct KeywordEntry
	{
		internal string _keyword;

		internal SqlToken _token;

		internal bool _isKeywordInSelect;

		internal KeywordEntry(string keyword, SqlToken token, bool isKeywordInSelect)
		{
			_keyword = keyword;
			_token = token;
			_isKeywordInSelect = isKeywordInSelect;
		}
	}

	internal delegate bool ParserCallback(SqlCommandTextToken token, string fragment, int length, int tokenStart, SqlParserCallbackStructure parseCallbackStruct);

	private static readonly KeywordEntry[] rgKeywordTable = new KeywordEntry[39]
	{
		new KeywordEntry("all", SqlToken.ST_ALL, isKeywordInSelect: true),
		new KeywordEntry("and", SqlToken.ST_OPERATOR, isKeywordInSelect: true),
		new KeywordEntry("any", SqlToken.ST_SUBQUERYOP, isKeywordInSelect: true),
		new KeywordEntry("append", SqlToken.ST_APPEND, isKeywordInSelect: false),
		new KeywordEntry("as", SqlToken.ST_AS, isKeywordInSelect: true),
		new KeywordEntry("asc", SqlToken.ST_ASC, isKeywordInSelect: true),
		new KeywordEntry("between", SqlToken.ST_OPERATOR, isKeywordInSelect: true),
		new KeywordEntry("by", SqlToken.ST_BY, isKeywordInSelect: true),
		new KeywordEntry("cast", SqlToken.ST_CAST, isKeywordInSelect: true),
		new KeywordEntry("desc", SqlToken.ST_DESC, isKeywordInSelect: true),
		new KeywordEntry("distinct", SqlToken.ST_DISTINCT, isKeywordInSelect: true),
		new KeywordEntry("exec", SqlToken.ST_EXEC, isKeywordInSelect: true),
		new KeywordEntry("execute", SqlToken.ST_EXEC, isKeywordInSelect: true),
		new KeywordEntry("exists", SqlToken.ST_SUBQUERYOP, isKeywordInSelect: true),
		new KeywordEntry("from", SqlToken.ST_FROM, isKeywordInSelect: true),
		new KeywordEntry("full", SqlToken.ST_JOINKIND, isKeywordInSelect: true),
		new KeywordEntry("group", SqlToken.ST_GROUP, isKeywordInSelect: true),
		new KeywordEntry("having", SqlToken.ST_HAVING, isKeywordInSelect: true),
		new KeywordEntry("in", SqlToken.ST_IN, isKeywordInSelect: true),
		new KeywordEntry("inner", SqlToken.ST_INNER, isKeywordInSelect: true),
		new KeywordEntry("is", SqlToken.ST_OPERATOR, isKeywordInSelect: true),
		new KeywordEntry("join", SqlToken.ST_JOIN, isKeywordInSelect: true),
		new KeywordEntry("left", SqlToken.ST_JOINKIND, isKeywordInSelect: true),
		new KeywordEntry("like", SqlToken.ST_OPERATOR, isKeywordInSelect: true),
		new KeywordEntry("not", SqlToken.ST_NOT, isKeywordInSelect: true),
		new KeywordEntry("on", SqlToken.ST_ON, isKeywordInSelect: true),
		new KeywordEntry("or", SqlToken.ST_OPERATOR, isKeywordInSelect: true),
		new KeywordEntry("order", SqlToken.ST_ORDER, isKeywordInSelect: true),
		new KeywordEntry("outer", SqlToken.ST_OUTER, isKeywordInSelect: true),
		new KeywordEntry("recompile", SqlToken.ST_RECOMPILE, isKeywordInSelect: true),
		new KeywordEntry("relate", SqlToken.ST_RELATE, isKeywordInSelect: false),
		new KeywordEntry("right", SqlToken.ST_JOINKIND, isKeywordInSelect: true),
		new KeywordEntry("select", SqlToken.ST_SELECT, isKeywordInSelect: true),
		new KeywordEntry("shape", SqlToken.ST_SHAPE, isKeywordInSelect: false),
		new KeywordEntry("some", SqlToken.ST_SUBQUERYOP, isKeywordInSelect: true),
		new KeywordEntry("to", SqlToken.ST_TO, isKeywordInSelect: true),
		new KeywordEntry("union", SqlToken.ST_UNION, isKeywordInSelect: true),
		new KeywordEntry("where", SqlToken.ST_WHERE, isKeywordInSelect: true),
		new KeywordEntry("with", SqlToken.ST_WITH, isKeywordInSelect: true)
	};

	private string _commandText;

	private ParserCallback _callback;

	private SqlParserCallbackStructure _parseCallbackStruct;

	private int _text;

	private int _tokenStart;

	private int _nonWhite;

	private int _current;

	private SqlToken _backup;

	private int _backedUpCurrent;

	private bool _isInSelect;

	private bool _isQualifiedName;

	private char Current
	{
		get
		{
			if (_current >= _commandText.Length)
			{
				return '\0';
			}
			return _commandText[_current];
		}
	}

	private char Next
	{
		get
		{
			if (_current + 1 >= _commandText.Length)
			{
				return '\0';
			}
			return _commandText[_current + 1];
		}
	}

	private void Advance()
	{
		_current++;
	}

	private char CurrentAndAdvance()
	{
		char current = Current;
		Advance();
		return current;
	}

	private bool CurrentIsEndOfString()
	{
		return _current >= _commandText.Length;
	}

	internal SqlCommandTextParser()
	{
	}

	internal bool Parse(string bstrCommandText, ParserCallback callback, SqlParserCallbackStructure parseCallbackStruct)
	{
		_callback = callback;
		_parseCallbackStruct = parseCallbackStruct;
		_commandText = bstrCommandText;
		_current = 0;
		_text = _current;
		_isInSelect = false;
		_backup = SqlToken.ST_ERROR;
		if (string.IsNullOrEmpty(_commandText))
		{
			return false;
		}
		SqlToken sqlToken = Scan();
		switch (sqlToken)
		{
		case SqlToken.ST_SHAPE:
			Pushback(sqlToken);
			if (!ParseShape())
			{
				return false;
			}
			break;
		case SqlToken.ST_SELECT:
			Pushback(sqlToken);
			if (!ParseSelect(fInWhere: false))
			{
				return false;
			}
			break;
		case SqlToken.ST_EXEC:
			if (!ParseExec())
			{
				return false;
			}
			break;
		}
		SkipWhiteSpace();
		if (_current < _commandText.Length)
		{
			BailOut();
			return false;
		}
		return true;
	}

	private bool ParseShapeOrSelect()
	{
		switch (Scan())
		{
		case SqlToken.ST_LC:
			if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			if (!ParseSelect(fInWhere: false))
			{
				return false;
			}
			if (Scan() != SqlToken.ST_RC)
			{
				return false;
			}
			if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			break;
		case SqlToken.ST_LP:
			if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			if (!ParseShape())
			{
				return false;
			}
			if (Scan() != SqlToken.ST_RP)
			{
				return false;
			}
			if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private bool ParseExec()
	{
		if (!FlushWhite(SqlCommandTextToken.SQL_EXEC))
		{
			return false;
		}
		SqlToken sqlToken = Scan();
		if (sqlToken != SqlToken.ST_ID)
		{
			return false;
		}
		sqlToken = Scan();
		if (sqlToken != SqlToken.ST_EOS && sqlToken != SqlToken.ST_WITH)
		{
			while (true)
			{
				if (sqlToken == SqlToken.ST_LOCAL)
				{
					if (Scan() != SqlToken.ST_EQ)
					{
						return false;
					}
				}
				else
				{
					Pushback(sqlToken);
				}
				if (!ParseExpression())
				{
					return false;
				}
				sqlToken = Scan();
				switch (sqlToken)
				{
				default:
					return false;
				case SqlToken.ST_CM:
					goto IL_0060;
				case SqlToken.ST_EOS:
				case SqlToken.ST_WITH:
					break;
				}
				break;
				IL_0060:
				sqlToken = Scan();
			}
		}
		if (sqlToken == SqlToken.ST_WITH && (Scan() != SqlToken.ST_RECOMPILE || Scan() != SqlToken.ST_EOS))
		{
			return false;
		}
		if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
		{
			return false;
		}
		return true;
	}

	private bool ParseShape()
	{
		if (Scan() != SqlToken.ST_SHAPE)
		{
			return false;
		}
		if (!FlushWhite(SqlCommandTextToken.SQL_SHAPE))
		{
			return false;
		}
		if (!ParseShapeOrSelect())
		{
			return false;
		}
		SqlToken sqlToken = Scan();
		switch (sqlToken)
		{
		case SqlToken.ST_AS:
			if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_ID)
			{
				return false;
			}
			if (!Flush(SqlCommandTextToken.SQL_SHAPE_PARENT_ALIAS))
			{
				return false;
			}
			sqlToken = Scan();
			break;
		case SqlToken.ST_ID:
			if (!Flush(SqlCommandTextToken.SQL_SHAPE_PARENT_ALIAS))
			{
				return false;
			}
			sqlToken = Scan();
			break;
		}
		if (sqlToken == SqlToken.ST_APPEND)
		{
			if (!FlushWhite(SqlCommandTextToken.SQL_APPEND))
			{
				return false;
			}
			while (true)
			{
				if (Scan() != SqlToken.ST_LP)
				{
					return false;
				}
				if (!ParseShapeOrSelect())
				{
					return false;
				}
				sqlToken = Scan();
				switch (sqlToken)
				{
				case SqlToken.ST_AS:
					if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_ID)
					{
						return false;
					}
					if (!Flush(SqlCommandTextToken.SQL_SHAPE_CHILD_ALIAS))
					{
						return false;
					}
					sqlToken = Scan();
					break;
				case SqlToken.ST_ID:
					if (!Flush(SqlCommandTextToken.SQL_SHAPE_CHILD_ALIAS))
					{
						return false;
					}
					sqlToken = Scan();
					break;
				}
				if (sqlToken != SqlToken.ST_RELATE)
				{
					return false;
				}
				if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
				{
					return false;
				}
				while (true)
				{
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_ID)
					{
						return false;
					}
					if (!Flush(SqlCommandTextToken.SQL_SHAPE_PARENT_COLUMN))
					{
						return false;
					}
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_TO)
					{
						return false;
					}
					if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_ID)
					{
						return false;
					}
					if (!Flush(SqlCommandTextToken.SQL_SHAPE_CHILD_COLUMN))
					{
						return false;
					}
					switch (Scan())
					{
					case SqlToken.ST_CM:
						break;
					default:
						return false;
					case SqlToken.ST_RP:
						if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
						{
							return false;
						}
						if (!Flush(SqlCommandTextToken.SQL_END_RELATE))
						{
							return false;
						}
						sqlToken = Scan();
						if (sqlToken == SqlToken.ST_AS)
						{
							if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
							{
								return false;
							}
							sqlToken = Scan();
							if (sqlToken != SqlToken.ST_ID)
							{
								return false;
							}
						}
						if (sqlToken == SqlToken.ST_ID)
						{
							if (!Flush(SqlCommandTextToken.SQL_SHAPE_COLUMN_ALIAS))
							{
								return false;
							}
							sqlToken = Scan();
						}
						if (sqlToken == SqlToken.ST_CM)
						{
							goto end_IL_00f8;
						}
						goto end_IL_0082;
					}
					if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
					continue;
					end_IL_00f8:
					break;
				}
				continue;
				end_IL_0082:
				break;
			}
		}
		Pushback(sqlToken);
		if (!Flush(SqlCommandTextToken.SQL_END_SHAPE))
		{
			return false;
		}
		return true;
	}

	private bool ParseSelect(bool fInWhere)
	{
		_isInSelect = true;
		if (Scan() != SqlToken.ST_SELECT)
		{
			return false;
		}
		if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_SELECT))
		{
			return false;
		}
		SqlToken sqlToken = Scan();
		switch (sqlToken)
		{
		case SqlToken.ST_ALL:
			if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			break;
		case SqlToken.ST_DISTINCT:
			if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_DISTINCT))
			{
				return false;
			}
			break;
		default:
			Pushback(sqlToken);
			break;
		}
		while (true)
		{
			if (!ParseColumn(fInWhere))
			{
				return false;
			}
			sqlToken = Scan();
			switch (sqlToken)
			{
			case SqlToken.ST_CM:
				if (fInWhere || FlushWhite(SqlCommandTextToken.SQL_MISC))
				{
					continue;
				}
				return false;
			case SqlToken.ST_FROM:
				if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
				{
					return false;
				}
				do
				{
					if (!ParseTable(fInWhere))
					{
						return false;
					}
					sqlToken = Scan();
				}
				while (sqlToken == SqlToken.ST_CM);
				if (sqlToken == SqlToken.ST_WHERE)
				{
					if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_WHERE))
					{
						return false;
					}
					if (!ParseExpression())
					{
						return false;
					}
					if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_WHERE_EXPRESSION))
					{
						return false;
					}
					sqlToken = Scan();
				}
				else
				{
					Pushback(sqlToken);
					if (!fInWhere && !Flush(SqlCommandTextToken.SQL_NO_WHERE))
					{
						return false;
					}
					sqlToken = Scan();
				}
				if (sqlToken == SqlToken.ST_GROUP)
				{
					if (Scan() != SqlToken.ST_BY)
					{
						return false;
					}
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_ALL)
					{
						Pushback(sqlToken);
					}
					do
					{
						if (!ParseExpression())
						{
							return false;
						}
						sqlToken = Scan();
					}
					while (sqlToken == SqlToken.ST_CM);
				}
				if (sqlToken == SqlToken.ST_HAVING)
				{
					if (!ParseExpression())
					{
						return false;
					}
					sqlToken = Scan();
				}
				if (sqlToken != SqlToken.ST_ORDER)
				{
					break;
				}
				sqlToken = Scan();
				if (sqlToken != SqlToken.ST_BY)
				{
					return false;
				}
				if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
				{
					return false;
				}
				while (true)
				{
					int cur = Checkpoint();
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_ID)
					{
						return false;
					}
					sqlToken = Scan();
					if (sqlToken != SqlToken.ST_DOT)
					{
						Pushback(sqlToken);
					}
					else
					{
						Restore(cur);
						if (!ParseExpression())
						{
							return false;
						}
					}
					if (!fInWhere && !Flush(SqlCommandTextToken.SQL_ORDER_BY_COLUMN))
					{
						return false;
					}
					sqlToken = Scan();
					switch (sqlToken)
					{
					case SqlToken.ST_ASC:
						if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_ORDER_BY_ASCENDING))
						{
							return false;
						}
						sqlToken = Scan();
						break;
					case SqlToken.ST_DESC:
						if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_ORDER_BY_DESCENDING))
						{
							return false;
						}
						sqlToken = Scan();
						break;
					}
					if (sqlToken != SqlToken.ST_CM)
					{
						break;
					}
					if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
				}
				break;
			}
			break;
		}
		if (sqlToken == SqlToken.ST_UNION)
		{
			if (!fInWhere)
			{
				if (!Flush(SqlCommandTextToken.SQL_END_SELECT))
				{
					return false;
				}
				if (!FlushWhite(SqlCommandTextToken.SQL_UNION))
				{
					return false;
				}
			}
			if (!ParseSelect(fInWhere))
			{
				return false;
			}
		}
		else
		{
			Pushback(sqlToken);
			if (!fInWhere && !Flush(SqlCommandTextToken.SQL_END_SELECT))
			{
				return false;
			}
			_isInSelect = false;
		}
		return true;
	}

	private bool ParseColumn(bool fInWhere)
	{
		int cur = Checkpoint();
		bool flag = true;
		SqlToken sqlToken = Scan();
		switch (sqlToken)
		{
		case SqlToken.ST_AST:
			if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_ASTERISK))
			{
				return false;
			}
			flag = false;
			break;
		case SqlToken.ST_ID:
		{
			int num = Checkpoint();
			switch (Scan())
			{
			case SqlToken.ST_EQ:
				if (!fInWhere)
				{
					Restore(num);
					if (!Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_ALIAS_PREFIX))
					{
						return false;
					}
					Scan();
					if (!FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
				}
				return ParseColumn(fInWhere);
			case SqlToken.ST_DOT:
				sqlToken = Scan();
				if (sqlToken == SqlToken.ST_AST)
				{
					flag = false;
					if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_EXPRESSION))
					{
						return false;
					}
					break;
				}
				Restore(cur);
				_isQualifiedName = true;
				if (!ParseExpression())
				{
					return false;
				}
				if (fInWhere)
				{
					break;
				}
				if (_isQualifiedName)
				{
					if (!Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN))
					{
						return false;
					}
				}
				else if (!Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_EXPRESSION))
				{
					return false;
				}
				break;
			default:
				Restore(cur);
				if (!ParseExpression())
				{
					return false;
				}
				if (fInWhere)
				{
					break;
				}
				if (SameLocation(num, Checkpoint()))
				{
					if (!Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN))
					{
						return false;
					}
				}
				else if (!Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_EXPRESSION))
				{
					return false;
				}
				break;
			}
			break;
		}
		default:
			Pushback(sqlToken);
			if (!ParseExpression())
			{
				return false;
			}
			if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_EXPRESSION))
			{
				return false;
			}
			break;
		}
		if (flag)
		{
			sqlToken = Scan();
			if (sqlToken == SqlToken.ST_AS)
			{
				if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
				{
					return false;
				}
				sqlToken = Scan();
				if (sqlToken != SqlToken.ST_ID && (sqlToken != SqlToken.ST_LITERAL || _commandText[_nonWhite] != '\''))
				{
					return false;
				}
				if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_ALIAS))
				{
					return false;
				}
			}
			else if (sqlToken == SqlToken.ST_ID || (sqlToken == SqlToken.ST_LITERAL && _commandText[_nonWhite] == '\''))
			{
				if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_COLUMN_ALIAS))
				{
					return false;
				}
			}
			else
			{
				Pushback(sqlToken);
			}
		}
		if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_END_COL))
		{
			return false;
		}
		return true;
	}

	private bool ParseTable(bool fInWhere)
	{
		SqlToken sqlToken = Scan();
		if (sqlToken == SqlToken.ST_LP)
		{
			sqlToken = Scan();
			switch (sqlToken)
			{
			case SqlToken.ST_SELECT:
				Pushback(sqlToken);
				if (!Flush(SqlCommandTextToken.SQL_SELECTED_TABLE_BEGIN_EXPR))
				{
					return false;
				}
				if (!ParseSelect(fInWhere))
				{
					return false;
				}
				if (Scan() != SqlToken.ST_RP)
				{
					return false;
				}
				if (!FlushWhite(SqlCommandTextToken.SQL_SELECTED_TABLE_END_EXPR))
				{
					return false;
				}
				sqlToken = Scan();
				if (sqlToken == SqlToken.ST_AS)
				{
					if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
					sqlToken = Scan();
				}
				if (sqlToken != SqlToken.ST_ID)
				{
					return false;
				}
				if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_TABLE_ALIAS))
				{
					return false;
				}
				sqlToken = Scan();
				if (sqlToken == SqlToken.ST_LP)
				{
					do
					{
						if (Scan() != SqlToken.ST_ID)
						{
							return false;
						}
						sqlToken = Scan();
					}
					while (sqlToken == SqlToken.ST_CM);
					if (sqlToken != SqlToken.ST_RP)
					{
						return false;
					}
					if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
					{
						return false;
					}
				}
				else
				{
					Pushback(sqlToken);
				}
				if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_END_TABLE))
				{
					return false;
				}
				return true;
			default:
				return false;
			case SqlToken.ST_ID:
			case SqlToken.ST_LP:
				break;
			}
			Pushback(sqlToken);
			if (!ParseTable(fInWhere))
			{
				return false;
			}
			if (Scan() != SqlToken.ST_RP)
			{
				return false;
			}
			if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
		}
		else
		{
			Pushback(sqlToken);
			_isQualifiedName = true;
			if (!ParseExpression())
			{
				return false;
			}
			if (!fInWhere)
			{
				if (_isQualifiedName)
				{
					if (!Flush(SqlCommandTextToken.SQL_SELECTED_TABLE))
					{
						return false;
					}
				}
				else if (!Flush(SqlCommandTextToken.SQL_SELECTED_TABLE_EXPRESSION))
				{
					return false;
				}
			}
		}
		if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
		{
			return false;
		}
		sqlToken = Scan();
		switch (sqlToken)
		{
		case SqlToken.ST_AS:
			if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
			{
				return false;
			}
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_ID)
			{
				return false;
			}
			if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_TABLE_ALIAS))
			{
				return false;
			}
			break;
		case SqlToken.ST_ID:
			if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_TABLE_ALIAS))
			{
				return false;
			}
			break;
		default:
			Pushback(sqlToken);
			break;
		}
		if (!fInWhere && !Flush(SqlCommandTextToken.SQL_SELECTED_END_TABLE))
		{
			return false;
		}
		while (true)
		{
			sqlToken = Scan();
			switch (sqlToken)
			{
			case SqlToken.ST_INNER:
				if (!ParseJoinClause(fInWhere))
				{
					return false;
				}
				break;
			case SqlToken.ST_JOINKIND:
				sqlToken = Scan();
				if (sqlToken != SqlToken.ST_OUTER)
				{
					Pushback(sqlToken);
				}
				if (!ParseJoinClause(fInWhere))
				{
					return false;
				}
				break;
			case SqlToken.ST_JOIN:
				Pushback(sqlToken);
				if (!ParseJoinClause(fInWhere))
				{
					return false;
				}
				break;
			default:
				Pushback(sqlToken);
				return true;
			}
		}
	}

	private bool ParseJoinClause(bool fInWhere)
	{
		if (Scan() != SqlToken.ST_JOIN)
		{
			return false;
		}
		if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_JOIN))
		{
			return false;
		}
		if (!ParseTable(fInWhere))
		{
			return false;
		}
		if (Scan() != SqlToken.ST_ON)
		{
			return false;
		}
		if (!ParseExpression())
		{
			return false;
		}
		if (!fInWhere && !FlushWhite(SqlCommandTextToken.SQL_MISC))
		{
			return false;
		}
		return true;
	}

	private bool ParseExpression()
	{
		if (!ParseTerm())
		{
			return false;
		}
		SqlToken sqlToken;
		while (true)
		{
			sqlToken = Scan();
			if (sqlToken == SqlToken.ST_NOT)
			{
				_isQualifiedName = false;
				sqlToken = Scan();
			}
			if (sqlToken != SqlToken.ST_OPERATOR && sqlToken != SqlToken.ST_PLUS && sqlToken != SqlToken.ST_EQ && sqlToken != SqlToken.ST_AST && sqlToken != SqlToken.ST_MINUS && sqlToken != SqlToken.ST_DOT)
			{
				break;
			}
			if (sqlToken != SqlToken.ST_DOT)
			{
				_isQualifiedName = false;
			}
			else
			{
				sqlToken = Scan();
				if (sqlToken != SqlToken.ST_DOT)
				{
					Pushback(sqlToken);
				}
			}
			if (!ParseTerm())
			{
				return false;
			}
		}
		Pushback(sqlToken);
		return true;
	}

	private bool ParseTerm()
	{
		SqlToken sqlToken = Scan();
		while (sqlToken == SqlToken.ST_NOT || sqlToken == SqlToken.ST_MINUS || sqlToken == SqlToken.ST_PLUS || sqlToken == SqlToken.ST_COMP)
		{
			_isQualifiedName = false;
			sqlToken = Scan();
		}
		switch (sqlToken)
		{
		case SqlToken.ST_LITERAL:
			_isQualifiedName = false;
			break;
		case SqlToken.ST_LP:
			_isQualifiedName = false;
			sqlToken = Scan();
			if (sqlToken == SqlToken.ST_SELECT)
			{
				Pushback(sqlToken);
				bool isInSelect = _isInSelect;
				if (!ParseSelect(fInWhere: true))
				{
					return false;
				}
				_isInSelect = isInSelect;
			}
			else
			{
				Pushback(sqlToken);
				if (!ParseExpression())
				{
					return false;
				}
			}
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_RP)
			{
				return false;
			}
			break;
		case SqlToken.ST_SUBQUERYOP:
		case SqlToken.ST_ALL:
		{
			_isQualifiedName = false;
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_LP)
			{
				return false;
			}
			bool isInSelect = _isInSelect;
			if (!ParseSelect(fInWhere: true))
			{
				return false;
			}
			_isInSelect = isInSelect;
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_RP)
			{
				return false;
			}
			break;
		}
		case SqlToken.ST_CAST:
			_isQualifiedName = false;
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_LP)
			{
				return false;
			}
			if (!ParseExpression())
			{
				return false;
			}
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_AS)
			{
				return false;
			}
			if (!ParseExpression())
			{
				return false;
			}
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_RP)
			{
				return false;
			}
			break;
		default:
			return false;
		case SqlToken.ST_ID:
			break;
		}
		sqlToken = Scan();
		switch (sqlToken)
		{
		case SqlToken.ST_LP:
			_isQualifiedName = false;
			sqlToken = Scan();
			if (sqlToken == SqlToken.ST_AST)
			{
				if (Scan() != SqlToken.ST_RP)
				{
					return false;
				}
			}
			else
			{
				if (sqlToken == SqlToken.ST_RP)
				{
					break;
				}
				if (sqlToken != SqlToken.ST_ALL && sqlToken != SqlToken.ST_DISTINCT)
				{
					Pushback(sqlToken);
				}
				while (true)
				{
					if (!ParseExpression())
					{
						return false;
					}
					sqlToken = Scan();
					if (sqlToken == SqlToken.ST_RP)
					{
						break;
					}
					if (sqlToken != SqlToken.ST_CM)
					{
						return false;
					}
				}
			}
			break;
		case SqlToken.ST_IN:
		{
			_isQualifiedName = false;
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_LP)
			{
				return false;
			}
			bool isInSelect = _isInSelect;
			if (!ParseSelect(fInWhere: true))
			{
				return false;
			}
			_isInSelect = isInSelect;
			sqlToken = Scan();
			if (sqlToken != SqlToken.ST_RP)
			{
				return false;
			}
			break;
		}
		default:
			Pushback(sqlToken);
			break;
		}
		return true;
	}

	private SqlToken Scan()
	{
		if (_backup != SqlToken.ST_ERROR)
		{
			SqlToken backup = _backup;
			_backup = SqlToken.ST_ERROR;
			_current = _backedUpCurrent;
			return backup;
		}
		_tokenStart = _current;
		while (true)
		{
			SkipWhiteSpace();
			_nonWhite = _current;
			if (char.IsLetter(Current) || Current == '_' || Current == '@')
			{
				break;
			}
			switch (CurrentAndAdvance())
			{
			case '\0':
				_current--;
				return SqlToken.ST_EOS;
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				while (char.IsNumber(Current) || Current == '.')
				{
					Advance();
				}
				return SqlToken.ST_LITERAL;
			case '{':
				if (_isInSelect)
				{
					while (!CurrentIsEndOfString() && Current != '}')
					{
						Advance();
					}
					if (!CurrentIsEndOfString())
					{
						Advance();
						return SqlToken.ST_LITERAL;
					}
					return SqlToken.ST_ERROR;
				}
				return SqlToken.ST_LC;
			case '}':
				return SqlToken.ST_RC;
			case '(':
				return SqlToken.ST_LP;
			case ')':
				return SqlToken.ST_RP;
			case '*':
				return SqlToken.ST_AST;
			case ',':
				return SqlToken.ST_CM;
			case '=':
				return SqlToken.ST_EQ;
			case '+':
				return SqlToken.ST_PLUS;
			case '~':
				return SqlToken.ST_COMP;
			case '.':
				return SqlToken.ST_DOT;
			case '/':
				if (Current == '*')
				{
					int num = 0;
					while (true)
					{
						if (!CurrentIsEndOfString())
						{
							if (Current == '*' && Next == '/')
							{
								_current += 2;
								if (num == 0)
								{
									break;
								}
								num--;
							}
							else if (Current == '/' && Next == '*')
							{
								num++;
							}
							continue;
						}
						return SqlToken.ST_ERROR;
					}
					break;
				}
				return SqlToken.ST_OPERATOR;
			case '-':
				if (Current == '-')
				{
					while (!CurrentIsEndOfString() && Current != '\n')
					{
						Advance();
					}
					if (!CurrentIsEndOfString())
					{
						Advance();
					}
					break;
				}
				return SqlToken.ST_MINUS;
			case '#':
				while (!CurrentIsEndOfString())
				{
					if (Current == '#')
					{
						if (Next != '#')
						{
							break;
						}
						Advance();
					}
					Advance();
				}
				if (Current == '#')
				{
					Advance();
					return SqlToken.ST_LITERAL;
				}
				return SqlToken.ST_ERROR;
			case '!':
				if (Current == '=' || Current == '<' || Current == '>')
				{
					Advance();
				}
				return SqlToken.ST_OPERATOR;
			case '>':
				if (Current == '=')
				{
					Advance();
				}
				return SqlToken.ST_OPERATOR;
			case '<':
				if (Current == '=' || Current == '>')
				{
					Advance();
				}
				return SqlToken.ST_OPERATOR;
			case '[':
				while (!CurrentIsEndOfString())
				{
					if (Current == ']')
					{
						if (Next != ']')
						{
							break;
						}
						Advance();
					}
					Advance();
				}
				if (Current == ']')
				{
					Advance();
					return SqlToken.ST_ID;
				}
				return SqlToken.ST_ERROR;
			case '"':
			case '\'':
			case '`':
				while (!CurrentIsEndOfString())
				{
					if (Current == _commandText[_nonWhite])
					{
						if (Next != _commandText[_nonWhite])
						{
							break;
						}
						Advance();
					}
					Advance();
				}
				if (Current == _commandText[_nonWhite])
				{
					Advance();
					if (_commandText[_nonWhite] == '"' || _commandText[_nonWhite] == '`')
					{
						return SqlToken.ST_ID;
					}
					return SqlToken.ST_LITERAL;
				}
				return SqlToken.ST_ERROR;
			default:
				return SqlToken.ST_ERROR;
			}
		}
		do
		{
			Advance();
		}
		while (char.IsLetterOrDigit(Current) || Current == '_' || Current == '$' || Current == '@' || Current == '#');
		int num2 = 0;
		int num3 = rgKeywordTable.Length;
		while (num2 < num3)
		{
			int num4 = 0;
			int num5 = (num3 + num2) / 2;
			int num6 = _current - _nonWhite;
			for (int i = 0; i < num6 && i < rgKeywordTable[num5]._keyword.Length; i++)
			{
				num4 = rgKeywordTable[num5]._keyword[i] - char.ToLower(_commandText[_nonWhite + i], CultureInfo.InvariantCulture);
				if (num4 != 0)
				{
					break;
				}
			}
			if (num4 > 0 || (num4 == 0 && num6 < rgKeywordTable[num5]._keyword.Length))
			{
				num3 = num5;
				continue;
			}
			if (num4 < 0 || (num4 == 0 && num6 > rgKeywordTable[num5]._keyword.Length))
			{
				num2 = num5 + 1;
				continue;
			}
			if (_isInSelect && !rgKeywordTable[num5]._isKeywordInSelect)
			{
				return SqlToken.ST_ID;
			}
			return rgKeywordTable[num5]._token;
		}
		if (_commandText[_nonWhite] == '@')
		{
			return SqlToken.ST_LOCAL;
		}
		return SqlToken.ST_ID;
	}

	private void SkipWhiteSpace()
	{
		while (char.IsWhiteSpace(Current))
		{
			Advance();
		}
	}

	private bool BailOut()
	{
		_current = _commandText.Length;
		return Flush(SqlCommandTextToken.SQL_MISC);
	}

	private bool Flush(SqlCommandTextToken token)
	{
		int num = _current - _text;
		bool result = true;
		if (num >= 0)
		{
			if (_callback != null)
			{
				result = _callback(token, _commandText.Substring(_text, num), num, _text, _parseCallbackStruct);
			}
			_text = _current;
		}
		return result;
	}

	private int Checkpoint()
	{
		return _current;
	}

	private void Restore(int cur)
	{
		_current = cur;
		_backup = SqlToken.ST_ERROR;
	}

	private static bool SameLocation(int chk1, int chk2)
	{
		return chk1 == chk2;
	}

	private void Pushback(SqlToken token)
	{
		_backedUpCurrent = _current;
		_current = _tokenStart;
		_backup = token;
	}

	private bool FlushWhite(SqlCommandTextToken token)
	{
		SkipWhiteSpace();
		return Flush(token);
	}
}
