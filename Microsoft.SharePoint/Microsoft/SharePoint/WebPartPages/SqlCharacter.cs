using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F48 RID: 12104
	internal static class SqlCharacter
	{
		// Token: 0x0601D5B3 RID: 120243 RVA: 0x00A0FACC File Offset: 0x00A0DCCC
		internal static bool isWhitespace(char ch)
		{
			if (ch <= '\r')
			{
				return ch >= '\t';
			}
			return char.IsWhiteSpace(ch);
		}

		// Token: 0x0601D5B4 RID: 120244 RVA: 0x00A0FAE7 File Offset: 0x00A0DCE7
		internal static bool isAsciiDigit(char ch)
		{
			return ch <= '9' && ch >= '0';
		}

		// Token: 0x0601D5B5 RID: 120245 RVA: 0x00A0FAF8 File Offset: 0x00A0DCF8
		internal static bool isHexChar(char ch)
		{
			return SqlCharacter.isAsciiDigit(ch) || (ch <= 'f' && ch >= 'a') || (ch <= 'F' && ch >= 'A');
		}

		// Token: 0x0601D5B6 RID: 120246 RVA: 0x00A0FB1D File Offset: 0x00A0DD1D
		internal static bool isNameChar(char ch)
		{
			return SqlCharacter.isStartNameChar(ch) || char.IsDigit(ch) || ch == '_';
		}

		// Token: 0x0601D5B7 RID: 120247 RVA: 0x00A0FB36 File Offset: 0x00A0DD36
		internal static bool isStartNameChar(char ch)
		{
			return ch < 'À' && char.IsLetter(ch);
		}

		// Token: 0x0601D5B8 RID: 120248 RVA: 0x00A0FB48 File Offset: 0x00A0DD48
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
			int j = 0;
			int num = SqlCharacter.size_keywords - 1;
			int num2 = SqlCharacter.size_keywords / 2;
			if (num2 > num)
			{
				num2 = num;
			}
			while (j <= num)
			{
				int num3 = string.Compare(SqlCharacter.keywords[num2].str, stringBuilder.ToString(), false, CultureInfo.InvariantCulture);
				if (num3 < 0)
				{
					j = num2 + 1;
				}
				else
				{
					if (num3 <= 0)
					{
						return SqlCharacter.keywords[num2].tt;
					}
					num = num2 - 1;
				}
				num2 = (j + num) / 2;
			}
			return TokenType.Null;
		}

		// Token: 0x040189E3 RID: 100835
		private static SqlCharacter.KeyWord[] keywords = new SqlCharacter.KeyWord[]
		{
			new SqlCharacter.KeyWord("ADA", TokenType.KWADA),
			new SqlCharacter.KeyWord("ALL", TokenType.KWALL),
			new SqlCharacter.KeyWord("AND", TokenType.KWAND),
			new SqlCharacter.KeyWord("ANY", TokenType.KWANY),
			new SqlCharacter.KeyWord("AS", TokenType.KWAS),
			new SqlCharacter.KeyWord("ASC", TokenType.KWASC),
			new SqlCharacter.KeyWord("AUTHORIZATION", TokenType.KWAUTHORIZATION),
			new SqlCharacter.KeyWord("BETWEEN", TokenType.KWBETWEEN),
			new SqlCharacter.KeyWord("BY", TokenType.KWBY),
			new SqlCharacter.KeyWord("C", TokenType.KWC),
			new SqlCharacter.KeyWord("CHAR", TokenType.KcharACTER),
			new SqlCharacter.KeyWord("CHARACTER", TokenType.KcharACTER),
			new SqlCharacter.KeyWord("CHECK", TokenType.KWCHECK),
			new SqlCharacter.KeyWord("CLOSE", TokenType.KWCLOSE),
			new SqlCharacter.KeyWord("COBOL", TokenType.KWCOBOL),
			new SqlCharacter.KeyWord("COMMIT", TokenType.KWCOMMIT),
			new SqlCharacter.KeyWord("CONTINUE", TokenType.KWCONTINUE),
			new SqlCharacter.KeyWord("CREATE", TokenType.KWCREATE),
			new SqlCharacter.KeyWord("CROSS", TokenType.KWCROSS),
			new SqlCharacter.KeyWord("CURRENT", TokenType.KWCURRENT),
			new SqlCharacter.KeyWord("CURSOR", TokenType.KWCURSOR),
			new SqlCharacter.KeyWord("DECIMA", TokenType.KWDECIMAL),
			new SqlCharacter.KeyWord("DECLARE", TokenType.KWDECLARE),
			new SqlCharacter.KeyWord("DEFAULT", TokenType.KWDEFAULT),
			new SqlCharacter.KeyWord("DELETE", TokenType.KWDELETE),
			new SqlCharacter.KeyWord("DESC", TokenType.KWDESC),
			new SqlCharacter.KeyWord("DISTINCT", TokenType.KWDISTINCT),
			new SqlCharacter.KeyWord("DOUBLE", TokenType.KWDOUBLE),
			new SqlCharacter.KeyWord("ESCAPE", TokenType.KWESCAPE),
			new SqlCharacter.KeyWord("EXISTS", TokenType.KWEXISTS),
			new SqlCharacter.KeyWord("FETCH", TokenType.KWFETCH),
			new SqlCharacter.KeyWord("FLOAT", TokenType.KWFLOAT),
			new SqlCharacter.KeyWord("FOR", TokenType.KWFOR),
			new SqlCharacter.KeyWord("FOREIGN", TokenType.KWFOREIGN),
			new SqlCharacter.KeyWord("FORTRAN", TokenType.KWFORTRAN),
			new SqlCharacter.KeyWord("FOUND", TokenType.KWFOUND),
			new SqlCharacter.KeyWord("FROM", TokenType.KWFROM),
			new SqlCharacter.KeyWord("FULL", TokenType.KWFULL),
			new SqlCharacter.KeyWord("GOTO", TokenType.KWGOTO),
			new SqlCharacter.KeyWord("GRANT", TokenType.KWGRANT),
			new SqlCharacter.KeyWord("GROUP", TokenType.KWGROUP),
			new SqlCharacter.KeyWord("HAVING", TokenType.KWHAVING),
			new SqlCharacter.KeyWord("IDENTITYCOL", TokenType.KWIDENTITYCOL),
			new SqlCharacter.KeyWord("IN", TokenType.KWIN),
			new SqlCharacter.KeyWord("INDEX", TokenType.KWINDEX),
			new SqlCharacter.KeyWord("INDICATOR", TokenType.KWINDICATOR),
			new SqlCharacter.KeyWord("INNER", TokenType.KWINNER),
			new SqlCharacter.KeyWord("INSERT", TokenType.KWINSERT),
			new SqlCharacter.KeyWord("INT", TokenType.KWINTEGER),
			new SqlCharacter.KeyWord("INTEGER", TokenType.KWINTEGER),
			new SqlCharacter.KeyWord("INTO", TokenType.KWINTO),
			new SqlCharacter.KeyWord("IS", TokenType.KWIS),
			new SqlCharacter.KeyWord("JOIN", TokenType.KWJOIN),
			new SqlCharacter.KeyWord("KEY", TokenType.KWKEY),
			new SqlCharacter.KeyWord("LANGUAGE", TokenType.KWLANGUAGE),
			new SqlCharacter.KeyWord("LEFT", TokenType.KWLEFT),
			new SqlCharacter.KeyWord("LIKE", TokenType.KWLIKE),
			new SqlCharacter.KeyWord("MODULE", TokenType.KWMODULE),
			new SqlCharacter.KeyWord("NOT", TokenType.KWNOT),
			new SqlCharacter.KeyWord("NULL", TokenType.KWNULL),
			new SqlCharacter.KeyWord("NUMERIC", TokenType.KWNUMERIC),
			new SqlCharacter.KeyWord("OF", TokenType.KWOF),
			new SqlCharacter.KeyWord("ON", TokenType.KWON),
			new SqlCharacter.KeyWord("OPEN", TokenType.KWOPEN),
			new SqlCharacter.KeyWord("OPTION", TokenType.KWOPTION),
			new SqlCharacter.KeyWord("OR", TokenType.KWOR),
			new SqlCharacter.KeyWord("ORDER", TokenType.KWORDER),
			new SqlCharacter.KeyWord("OUTER", TokenType.KWOUTER),
			new SqlCharacter.KeyWord("PASCAL", TokenType.KWPASCAL),
			new SqlCharacter.KeyWord("PERCENT", TokenType.KWPERCENT),
			new SqlCharacter.KeyWord("PLI", TokenType.KWPLI),
			new SqlCharacter.KeyWord("PRECISION", TokenType.KWPRECISION),
			new SqlCharacter.KeyWord("PRIMARY", TokenType.KWPRIMARY),
			new SqlCharacter.KeyWord("PRIVILEGES", TokenType.KWPRIVILEGES),
			new SqlCharacter.KeyWord("PROCEDURE", TokenType.KWPROCEDURE),
			new SqlCharacter.KeyWord("PUBLIC", TokenType.KWPUBLIC),
			new SqlCharacter.KeyWord("REAL", TokenType.KWREAL),
			new SqlCharacter.KeyWord("REFERENCES", TokenType.KWREFERENCES),
			new SqlCharacter.KeyWord("RIGHT", TokenType.KWRIGHT),
			new SqlCharacter.KeyWord("ROLLBACK", TokenType.KWROLLBACK),
			new SqlCharacter.KeyWord("ROWGUIDCOL", TokenType.KWROWGUIDCOL),
			new SqlCharacter.KeyWord("SCHEMA", TokenType.KWSCHEMA),
			new SqlCharacter.KeyWord("SELECT", TokenType.KWSELECT),
			new SqlCharacter.KeyWord("SET", TokenType.KWSET),
			new SqlCharacter.KeyWord("SMALLINT", TokenType.KWSMALLINT),
			new SqlCharacter.KeyWord("SOME", TokenType.KWSOME),
			new SqlCharacter.KeyWord("SQLCODE", TokenType.KWSQLCODE),
			new SqlCharacter.KeyWord("TABLE", TokenType.KWTABLE),
			new SqlCharacter.KeyWord("TIES", TokenType.KWTIES),
			new SqlCharacter.KeyWord("TO", TokenType.KWTO),
			new SqlCharacter.KeyWord("TOP", TokenType.KWTOP),
			new SqlCharacter.KeyWord("UNION", TokenType.KWUNION),
			new SqlCharacter.KeyWord("UNIQUE", TokenType.KWUNIQUE),
			new SqlCharacter.KeyWord("UPDATE", TokenType.KWUPDATE),
			new SqlCharacter.KeyWord("USER", TokenType.KWUSER),
			new SqlCharacter.KeyWord("VALUES", TokenType.KWVALUES),
			new SqlCharacter.KeyWord("VIEW", TokenType.KWVIEW),
			new SqlCharacter.KeyWord("WHENEVER", TokenType.KWWHENEVER),
			new SqlCharacter.KeyWord("WHERE", TokenType.KWWHERE),
			new SqlCharacter.KeyWord("WITH", TokenType.KWWITH),
			new SqlCharacter.KeyWord("WORK", TokenType.KWWORK)
		};

		// Token: 0x040189E4 RID: 100836
		private static int size_keywords = SqlCharacter.keywords.Length;

		// Token: 0x02002F49 RID: 12105
		private struct KeyWord
		{
			// Token: 0x0601D5BA RID: 120250 RVA: 0x00A1061C File Offset: 0x00A0E81C
			public KeyWord(string st, TokenType t)
			{
				this.str = st;
				this.tt = t;
			}

			// Token: 0x040189E5 RID: 100837
			public string str;

			// Token: 0x040189E6 RID: 100838
			public TokenType tt;
		}
	}
}
