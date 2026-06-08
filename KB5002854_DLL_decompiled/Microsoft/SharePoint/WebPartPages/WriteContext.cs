using System.Collections;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class WriteContext
{
	private struct OutputTokenStruct
	{
		public SubString str;

		public TokenType tt;

		public OutputTokenStruct(string st, TokenType t)
		{
			str = new SubString(st);
			tt = t;
		}
	}

	private Stack _nodeStack;

	private bool _bIncrdToEnd;

	private string _wsErrExpected;

	private string _wsErrFound;

	private StringBuilder _wsOutput;

	private static OutputTokenStruct[] tokenStrings = new OutputTokenStruct[137]
	{
		new OutputTokenStruct("[!NULL!]", TokenType.Null),
		new OutputTokenStruct("(", TokenType.LeftParen),
		new OutputTokenStruct(")", TokenType.RightParen),
		new OutputTokenStruct("[", TokenType.LeftBracket),
		new OutputTokenStruct("]", TokenType.RightBracket),
		new OutputTokenStruct(".", TokenType.Dot),
		new OutputTokenStruct("@", TokenType.AtSign),
		new OutputTokenStruct(",", TokenType.Comma),
		new OutputTokenStruct(":", TokenType.Colon),
		new OutputTokenStruct(";", TokenType.Semicolon),
		new OutputTokenStruct("?", TokenType.Question),
		new OutputTokenStruct("[!!NAME!!]", TokenType.Name),
		new OutputTokenStruct("*", TokenType.Star),
		new OutputTokenStruct("/", TokenType.Slash),
		new OutputTokenStruct("%", TokenType.Modulo),
		new OutputTokenStruct("|", TokenType.Or),
		new OutputTokenStruct("^", TokenType.Exclude),
		new OutputTokenStruct("&", TokenType.And),
		new OutputTokenStruct("+", TokenType.Plus),
		new OutputTokenStruct("-", TokenType.Minus),
		new OutputTokenStruct("~", TokenType.UnaryNot),
		new OutputTokenStruct("=", TokenType.Equals),
		new OutputTokenStruct("<>", TokenType.NotEquals),
		new OutputTokenStruct("!=", TokenType.NotEquals2),
		new OutputTokenStruct("<", TokenType.LessThan),
		new OutputTokenStruct("<=", TokenType.LessOrEquals),
		new OutputTokenStruct(">", TokenType.GreaterThan),
		new OutputTokenStruct(">=", TokenType.GreaterOrEquals),
		new OutputTokenStruct("@@", TokenType.SQLAt),
		new OutputTokenStruct("[!!STRING!!]", TokenType.String),
		new OutputTokenStruct("[!!NUMBER!!]", TokenType.Number),
		new OutputTokenStruct("ADA", TokenType.KWADA),
		new OutputTokenStruct("ALL", TokenType.KWALL),
		new OutputTokenStruct("AND", TokenType.KWAND),
		new OutputTokenStruct("AVG", TokenType.KWAVG),
		new OutputTokenStruct("ANY", TokenType.KWANY),
		new OutputTokenStruct("AS", TokenType.KWAS),
		new OutputTokenStruct("ASC", TokenType.KWASC),
		new OutputTokenStruct("AUTHORIZATION", TokenType.KWAUTHORIZATION),
		new OutputTokenStruct("BETWEEN", TokenType.KWBETWEEN),
		new OutputTokenStruct("BY", TokenType.KWBY),
		new OutputTokenStruct("C", TokenType.KWC),
		new OutputTokenStruct("CHARACTER", TokenType.KcharACTER),
		new OutputTokenStruct("CHECK", TokenType.KWCHECK),
		new OutputTokenStruct("CLOSE", TokenType.KWCLOSE),
		new OutputTokenStruct("COBOL", TokenType.KWCOBOL),
		new OutputTokenStruct("COMMIT", TokenType.KWCOMMIT),
		new OutputTokenStruct("CONTINUE", TokenType.KWCONTINUE),
		new OutputTokenStruct("COUNT", TokenType.KWCOUNT),
		new OutputTokenStruct("CREATE", TokenType.KWCREATE),
		new OutputTokenStruct("CROSS", TokenType.KWCROSS),
		new OutputTokenStruct("CURRENT", TokenType.KWCURRENT),
		new OutputTokenStruct("CURSOR", TokenType.KWCURSOR),
		new OutputTokenStruct("DECIMAL", TokenType.KWDECIMAL),
		new OutputTokenStruct("DECLARE", TokenType.KWDECLARE),
		new OutputTokenStruct("DEFAULT", TokenType.KWDEFAULT),
		new OutputTokenStruct("DELETE", TokenType.KWDELETE),
		new OutputTokenStruct("DESC", TokenType.KWDESC),
		new OutputTokenStruct("DISTINCT", TokenType.KWDISTINCT),
		new OutputTokenStruct("DOUBLE", TokenType.KWDOUBLE),
		new OutputTokenStruct("ESCAPE", TokenType.KWESCAPE),
		new OutputTokenStruct("EXISTS", TokenType.KWEXISTS),
		new OutputTokenStruct("FETCH", TokenType.KWFETCH),
		new OutputTokenStruct("FLOAT", TokenType.KWFLOAT),
		new OutputTokenStruct("FOR", TokenType.KWFOR),
		new OutputTokenStruct("FOREIGN", TokenType.KWFOREIGN),
		new OutputTokenStruct("FORTRAN", TokenType.KWFORTRAN),
		new OutputTokenStruct("FOUND", TokenType.KWFOUND),
		new OutputTokenStruct("FROM", TokenType.KWFROM),
		new OutputTokenStruct("FULL", TokenType.KWFULL),
		new OutputTokenStruct("GOTO", TokenType.KWGOTO),
		new OutputTokenStruct("GRANT", TokenType.KWGRANT),
		new OutputTokenStruct("GROUP", TokenType.KWGROUP),
		new OutputTokenStruct("HAVING", TokenType.KWHAVING),
		new OutputTokenStruct("IN", TokenType.KWIN),
		new OutputTokenStruct("INDICATOR", TokenType.KWINDICATOR),
		new OutputTokenStruct("INNER", TokenType.KWINNER),
		new OutputTokenStruct("INSERT", TokenType.KWINSERT),
		new OutputTokenStruct("INTEGER", TokenType.KWINTEGER),
		new OutputTokenStruct("INTO", TokenType.KWINTO),
		new OutputTokenStruct("IS", TokenType.KWIS),
		new OutputTokenStruct("JOIN", TokenType.KWJOIN),
		new OutputTokenStruct("KEY", TokenType.KWKEY),
		new OutputTokenStruct("LANGUAGE", TokenType.KWLANGUAGE),
		new OutputTokenStruct("LEFT", TokenType.KWLEFT),
		new OutputTokenStruct("LIKE", TokenType.KWLIKE),
		new OutputTokenStruct("MAX", TokenType.KWMAX),
		new OutputTokenStruct("MIN", TokenType.KWMIN),
		new OutputTokenStruct("MODULE", TokenType.KWMODULE),
		new OutputTokenStruct("NOT", TokenType.KWNOT),
		new OutputTokenStruct("NULL", TokenType.KWNULL),
		new OutputTokenStruct("NUMERIC", TokenType.KWNUMERIC),
		new OutputTokenStruct("OF", TokenType.KWOF),
		new OutputTokenStruct("ON", TokenType.KWON),
		new OutputTokenStruct("OPEN", TokenType.KWOPEN),
		new OutputTokenStruct("OPTION", TokenType.KWOPTION),
		new OutputTokenStruct("OR", TokenType.KWOR),
		new OutputTokenStruct("ORDER", TokenType.KWORDER),
		new OutputTokenStruct("OUTER", TokenType.KWOUTER),
		new OutputTokenStruct("PASCAL", TokenType.KWPASCAL),
		new OutputTokenStruct("PLI", TokenType.KWPLI),
		new OutputTokenStruct("PRECISION", TokenType.KWPRECISION),
		new OutputTokenStruct("PRIMARY", TokenType.KWPRIMARY),
		new OutputTokenStruct("PRIVILEGES", TokenType.KWPRIVILEGES),
		new OutputTokenStruct("PROCEDURE", TokenType.KWPROCEDURE),
		new OutputTokenStruct("PUBLIC", TokenType.KWPUBLIC),
		new OutputTokenStruct("REAL", TokenType.KWREAL),
		new OutputTokenStruct("REFERENCES", TokenType.KWREFERENCES),
		new OutputTokenStruct("RIGHT", TokenType.KWRIGHT),
		new OutputTokenStruct("ROLLBACK", TokenType.KWROLLBACK),
		new OutputTokenStruct("SCHEMA", TokenType.KWSCHEMA),
		new OutputTokenStruct("SELECT", TokenType.KWSELECT),
		new OutputTokenStruct("SET", TokenType.KWSET),
		new OutputTokenStruct("SMALLINT", TokenType.KWSMALLINT),
		new OutputTokenStruct("SOME", TokenType.KWSOME),
		new OutputTokenStruct("SQLCODE", TokenType.KWSQLCODE),
		new OutputTokenStruct("SUM", TokenType.KWSUM),
		new OutputTokenStruct("TABLE", TokenType.KWTABLE),
		new OutputTokenStruct("TO", TokenType.KWTO),
		new OutputTokenStruct("UNION", TokenType.KWUNION),
		new OutputTokenStruct("UNIQUE", TokenType.KWUNIQUE),
		new OutputTokenStruct("UPDATE", TokenType.KWUPDATE),
		new OutputTokenStruct("USER", TokenType.KWUSER),
		new OutputTokenStruct("VALUES", TokenType.KWVALUES),
		new OutputTokenStruct("VIEW", TokenType.KWVIEW),
		new OutputTokenStruct("WHENEVER", TokenType.KWWHENEVER),
		new OutputTokenStruct("WHERE", TokenType.KWWHERE),
		new OutputTokenStruct("WITH", TokenType.KWWITH),
		new OutputTokenStruct("WORK", TokenType.KWWORK),
		new OutputTokenStruct("TOP", TokenType.KWTOP),
		new OutputTokenStruct("PERCENT", TokenType.KWPERCENT),
		new OutputTokenStruct("TIES", TokenType.KWTIES),
		new OutputTokenStruct("IDENTITYCO", TokenType.KWIDENTITYCOL),
		new OutputTokenStruct("ROWGUIDCO", TokenType.KWROWGUIDCOL),
		new OutputTokenStruct("INDEX", TokenType.KWINDEX),
		new OutputTokenStruct("[!!!EOF!!!]", TokenType.EOF),
		new OutputTokenStruct("[!!!Error!!!]", TokenType.Error)
	};

	private static int intokenStrings = tokenStrings.Length;

	internal void writeValuedToken(TokenType ttype, string wzValue)
	{
		switch (ttype)
		{
		case TokenType.String:
			_wsOutput.Append(wzValue);
			_wsOutput.Append(" ");
			break;
		case TokenType.Name:
		case TokenType.Number:
			_wsOutput.Append(wzValue);
			_wsOutput.Append(" ");
			break;
		default:
			writeToken(ttype);
			break;
		}
	}

	internal void logError(string wzFound, string wzExpected)
	{
		_wsErrExpected = wzExpected;
		_wsErrFound = wzFound;
	}

	internal bool errorLogged()
	{
		if (_wsErrExpected != null)
		{
			return _wsErrExpected.Length != 0;
		}
		return false;
	}

	internal string errExpected()
	{
		return _wsErrExpected;
	}

	internal string errFound()
	{
		return _wsErrFound;
	}

	internal string output()
	{
		return _wsOutput.ToString();
	}

	internal WriteContext(XmlNode root)
	{
		if (root != null && root.ChildNodes != null)
		{
			_wsOutput = new StringBuilder();
			_nodeStack = new Stack();
			_nodeStack.Push(root.ChildNodes[0]);
		}
	}

	internal XmlNode getCurNode()
	{
		return (XmlNode)_nodeStack.Peek();
	}

	internal void pushCurNode()
	{
		_nodeStack.Push(((XmlElement)_nodeStack.Peek()).ChildNodes[0]);
		_bIncrdToEnd = _nodeStack.Peek() == null;
	}

	internal bool incrCurNode()
	{
		XmlNode xmlNode = (XmlNode)_nodeStack.Peek();
		xmlNode = xmlNode.NextSibling;
		if (xmlNode != null)
		{
			_bIncrdToEnd = false;
			_nodeStack.Pop();
			_nodeStack.Push(xmlNode);
			return true;
		}
		_bIncrdToEnd = true;
		return false;
	}

	internal bool incrdToEnd()
	{
		return _bIncrdToEnd;
	}

	internal void push(XmlElement node)
	{
		_nodeStack.Push(node);
		_bIncrdToEnd = (XmlElement)_nodeStack.Peek() == null;
	}

	internal void pop()
	{
		_nodeStack.Pop();
		_bIncrdToEnd = false;
	}

	internal void writeToken(TokenType ttype)
	{
		_wsOutput.Append(tokenStrings[(int)ttype].str.ProperSubstring());
		if (ttype != TokenType.AtSign)
		{
			_wsOutput.Append(" ");
		}
	}
}
