using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.WebPartPages;

internal static class SqlCharacter
{
	private struct KeyWord
	{
		public string str;

		public TokenType tt;

		public KeyWord(string st, TokenType t)
		{
			str = st;
			tt = t;
		}
	}

	private static KeyWord[] keywords = new KeyWord[101]
	{
		new KeyWord("ADA", TokenType.KWADA),
		new KeyWord("ALL", TokenType.KWALL),
		new KeyWord("AND", TokenType.KWAND),
		new KeyWord("ANY", TokenType.KWANY),
		new KeyWord("AS", TokenType.KWAS),
		new KeyWord("ASC", TokenType.KWASC),
		new KeyWord("AUTHORIZATION", TokenType.KWAUTHORIZATION),
		new KeyWord("BETWEEN", TokenType.KWBETWEEN),
		new KeyWord("BY", TokenType.KWBY),
		new KeyWord("C", TokenType.KWC),
		new KeyWord("CHAR", TokenType.KcharACTER),
		new KeyWord("CHARACTER", TokenType.KcharACTER),
		new KeyWord("CHECK", TokenType.KWCHECK),
		new KeyWord("CLOSE", TokenType.KWCLOSE),
		new KeyWord("COBOL", TokenType.KWCOBOL),
		new KeyWord("COMMIT", TokenType.KWCOMMIT),
		new KeyWord("CONTINUE", TokenType.KWCONTINUE),
		new KeyWord("CREATE", TokenType.KWCREATE),
		new KeyWord("CROSS", TokenType.KWCROSS),
		new KeyWord("CURRENT", TokenType.KWCURRENT),
		new KeyWord("CURSOR", TokenType.KWCURSOR),
		new KeyWord("DECIMA", TokenType.KWDECIMAL),
		new KeyWord("DECLARE", TokenType.KWDECLARE),
		new KeyWord("DEFAULT", TokenType.KWDEFAULT),
		new KeyWord("DELETE", TokenType.KWDELETE),
		new KeyWord("DESC", TokenType.KWDESC),
		new KeyWord("DISTINCT", TokenType.KWDISTINCT),
		new KeyWord("DOUBLE", TokenType.KWDOUBLE),
		new KeyWord("ESCAPE", TokenType.KWESCAPE),
		new KeyWord("EXISTS", TokenType.KWEXISTS),
		new KeyWord("FETCH", TokenType.KWFETCH),
		new KeyWord("FLOAT", TokenType.KWFLOAT),
		new KeyWord("FOR", TokenType.KWFOR),
		new KeyWord("FOREIGN", TokenType.KWFOREIGN),
		new KeyWord("FORTRAN", TokenType.KWFORTRAN),
		new KeyWord("FOUND", TokenType.KWFOUND),
		new KeyWord("FROM", TokenType.KWFROM),
		new KeyWord("FULL", TokenType.KWFULL),
		new KeyWord("GOTO", TokenType.KWGOTO),
		new KeyWord("GRANT", TokenType.KWGRANT),
		new KeyWord("GROUP", TokenType.KWGROUP),
		new KeyWord("HAVING", TokenType.KWHAVING),
		new KeyWord("IDENTITYCOL", TokenType.KWIDENTITYCOL),
		new KeyWord("IN", TokenType.KWIN),
		new KeyWord("INDEX", TokenType.KWINDEX),
		new KeyWord("INDICATOR", TokenType.KWINDICATOR),
		new KeyWord("INNER", TokenType.KWINNER),
		new KeyWord("INSERT", TokenType.KWINSERT),
		new KeyWord("INT", TokenType.KWINTEGER),
		new KeyWord("INTEGER", TokenType.KWINTEGER),
		new KeyWord("INTO", TokenType.KWINTO),
		new KeyWord("IS", TokenType.KWIS),
		new KeyWord("JOIN", TokenType.KWJOIN),
		new KeyWord("KEY", TokenType.KWKEY),
		new KeyWord("LANGUAGE", TokenType.KWLANGUAGE),
		new KeyWord("LEFT", TokenType.KWLEFT),
		new KeyWord("LIKE", TokenType.KWLIKE),
		new KeyWord("MODULE", TokenType.KWMODULE),
		new KeyWord("NOT", TokenType.KWNOT),
		new KeyWord("NULL", TokenType.KWNULL),
		new KeyWord("NUMERIC", TokenType.KWNUMERIC),
		new KeyWord("OF", TokenType.KWOF),
		new KeyWord("ON", TokenType.KWON),
		new KeyWord("OPEN", TokenType.KWOPEN),
		new KeyWord("OPTION", TokenType.KWOPTION),
		new KeyWord("OR", TokenType.KWOR),
		new KeyWord("ORDER", TokenType.KWORDER),
		new KeyWord("OUTER", TokenType.KWOUTER),
		new KeyWord("PASCAL", TokenType.KWPASCAL),
		new KeyWord("PERCENT", TokenType.KWPERCENT),
		new KeyWord("PLI", TokenType.KWPLI),
		new KeyWord("PRECISION", TokenType.KWPRECISION),
		new KeyWord("PRIMARY", TokenType.KWPRIMARY),
		new KeyWord("PRIVILEGES", TokenType.KWPRIVILEGES),
		new KeyWord("PROCEDURE", TokenType.KWPROCEDURE),
		new KeyWord("PUBLIC", TokenType.KWPUBLIC),
		new KeyWord("REAL", TokenType.KWREAL),
		new KeyWord("REFERENCES", TokenType.KWREFERENCES),
		new KeyWord("RIGHT", TokenType.KWRIGHT),
		new KeyWord("ROLLBACK", TokenType.KWROLLBACK),
		new KeyWord("ROWGUIDCOL", TokenType.KWROWGUIDCOL),
		new KeyWord("SCHEMA", TokenType.KWSCHEMA),
		new KeyWord("SELECT", TokenType.KWSELECT),
		new KeyWord("SET", TokenType.KWSET),
		new KeyWord("SMALLINT", TokenType.KWSMALLINT),
		new KeyWord("SOME", TokenType.KWSOME),
		new KeyWord("SQLCODE", TokenType.KWSQLCODE),
		new KeyWord("TABLE", TokenType.KWTABLE),
		new KeyWord("TIES", TokenType.KWTIES),
		new KeyWord("TO", TokenType.KWTO),
		new KeyWord("TOP", TokenType.KWTOP),
		new KeyWord("UNION", TokenType.KWUNION),
		new KeyWord("UNIQUE", TokenType.KWUNIQUE),
		new KeyWord("UPDATE", TokenType.KWUPDATE),
		new KeyWord("USER", TokenType.KWUSER),
		new KeyWord("VALUES", TokenType.KWVALUES),
		new KeyWord("VIEW", TokenType.KWVIEW),
		new KeyWord("WHENEVER", TokenType.KWWHENEVER),
		new KeyWord("WHERE", TokenType.KWWHERE),
		new KeyWord("WITH", TokenType.KWWITH),
		new KeyWord("WORK", TokenType.KWWORK)
	};

	private static int size_keywords = keywords.Length;

	internal static bool isWhitespace(char ch)
	{
		if (ch <= '\r')
		{
			return ch >= '\t';
		}
		if (char.IsWhiteSpace(ch))
		{
			return true;
		}
		return false;
	}

	internal static bool isAsciiDigit(char ch)
	{
		if (ch <= '9')
		{
			return ch >= '0';
		}
		return false;
	}

	internal static bool isHexChar(char ch)
	{
		if (!isAsciiDigit(ch) && (ch > 'f' || ch < 'a'))
		{
			if (ch <= 'F')
			{
				return ch >= 'A';
			}
			return false;
		}
		return true;
	}

	internal static bool isNameChar(char ch)
	{
		if (!isStartNameChar(ch) && !char.IsDigit(ch))
		{
			return ch == '_';
		}
		return true;
	}

	internal static bool isStartNameChar(char ch)
	{
		if (ch < 'À')
		{
			return char.IsLetter(ch);
		}
		return false;
	}

	internal static TokenType isSqlKeyword(SubString str, int len)
	{
		if (str == null || len == 0)
		{
			return TokenType.Null;
		}
		StringBuilder stringBuilder = new StringBuilder(len + 1);
		for (int i = 0; i < len; i++)
		{
			stringBuilder.Append(char.ToUpper(str[i], CultureInfo.InvariantCulture));
		}
		stringBuilder.Append('\0');
		int num = 0;
		int num2 = size_keywords - 1;
		int num3 = size_keywords / 2;
		if (num3 > num2)
		{
			num3 = num2;
		}
		while (num <= num2)
		{
			int num4 = string.Compare(keywords[num3].str, stringBuilder.ToString(), ignoreCase: false, CultureInfo.InvariantCulture);
			if (num4 < 0)
			{
				num = num3 + 1;
			}
			else
			{
				if (num4 <= 0)
				{
					return keywords[num3].tt;
				}
				num2 = num3 - 1;
			}
			num3 = (num + num2) / 2;
		}
		return TokenType.Null;
	}
}
