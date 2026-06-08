using System;
using System.Collections;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F46 RID: 12102
	internal class WriteContext
	{
		// Token: 0x0601D5A3 RID: 120227 RVA: 0x00A0EAE4 File Offset: 0x00A0CCE4
		internal void writeValuedToken(TokenType ttype, string wzValue)
		{
			if (ttype != TokenType.Name)
			{
				switch (ttype)
				{
				case TokenType.String:
					this._wsOutput.Append(wzValue);
					this._wsOutput.Append(" ");
					return;
				case TokenType.Number:
					break;
				default:
					this.writeToken(ttype);
					return;
				}
			}
			this._wsOutput.Append(wzValue);
			this._wsOutput.Append(" ");
		}

		// Token: 0x0601D5A4 RID: 120228 RVA: 0x00A0EB50 File Offset: 0x00A0CD50
		internal void logError(string wzFound, string wzExpected)
		{
			this._wsErrExpected = wzExpected;
			this._wsErrFound = wzFound;
		}

		// Token: 0x0601D5A5 RID: 120229 RVA: 0x00A0EB60 File Offset: 0x00A0CD60
		internal bool errorLogged()
		{
			return this._wsErrExpected != null && this._wsErrExpected.Length != 0;
		}

		// Token: 0x0601D5A6 RID: 120230 RVA: 0x00A0EB7D File Offset: 0x00A0CD7D
		internal string errExpected()
		{
			return this._wsErrExpected;
		}

		// Token: 0x0601D5A7 RID: 120231 RVA: 0x00A0EB85 File Offset: 0x00A0CD85
		internal string errFound()
		{
			return this._wsErrFound;
		}

		// Token: 0x0601D5A8 RID: 120232 RVA: 0x00A0EB8D File Offset: 0x00A0CD8D
		internal string output()
		{
			return this._wsOutput.ToString();
		}

		// Token: 0x0601D5A9 RID: 120233 RVA: 0x00A0EB9C File Offset: 0x00A0CD9C
		internal WriteContext(XmlNode root)
		{
			if (root == null || root.ChildNodes == null)
			{
				return;
			}
			this._wsOutput = new StringBuilder();
			this._nodeStack = new Stack();
			this._nodeStack.Push(root.ChildNodes[0]);
		}

		// Token: 0x0601D5AA RID: 120234 RVA: 0x00A0EBE8 File Offset: 0x00A0CDE8
		internal XmlNode getCurNode()
		{
			return (XmlNode)this._nodeStack.Peek();
		}

		// Token: 0x0601D5AB RID: 120235 RVA: 0x00A0EBFA File Offset: 0x00A0CDFA
		internal void pushCurNode()
		{
			this._nodeStack.Push(((XmlElement)this._nodeStack.Peek()).ChildNodes[0]);
			this._bIncrdToEnd = this._nodeStack.Peek() == null;
		}

		// Token: 0x0601D5AC RID: 120236 RVA: 0x00A0EC38 File Offset: 0x00A0CE38
		internal bool incrCurNode()
		{
			XmlNode xmlNode = (XmlNode)this._nodeStack.Peek();
			xmlNode = xmlNode.NextSibling;
			if (xmlNode != null)
			{
				this._bIncrdToEnd = false;
				this._nodeStack.Pop();
				this._nodeStack.Push(xmlNode);
				return true;
			}
			this._bIncrdToEnd = true;
			return false;
		}

		// Token: 0x0601D5AD RID: 120237 RVA: 0x00A0EC89 File Offset: 0x00A0CE89
		internal bool incrdToEnd()
		{
			return this._bIncrdToEnd;
		}

		// Token: 0x0601D5AE RID: 120238 RVA: 0x00A0EC91 File Offset: 0x00A0CE91
		internal void push(XmlElement node)
		{
			this._nodeStack.Push(node);
			this._bIncrdToEnd = (XmlElement)this._nodeStack.Peek() == null;
		}

		// Token: 0x0601D5AF RID: 120239 RVA: 0x00A0ECB8 File Offset: 0x00A0CEB8
		internal void pop()
		{
			this._nodeStack.Pop();
			this._bIncrdToEnd = false;
		}

		// Token: 0x0601D5B0 RID: 120240 RVA: 0x00A0ECCD File Offset: 0x00A0CECD
		internal void writeToken(TokenType ttype)
		{
			this._wsOutput.Append(WriteContext.tokenStrings[(int)ttype].str.ProperSubstring());
			if (ttype != TokenType.AtSign)
			{
				this._wsOutput.Append(" ");
			}
		}

		// Token: 0x040189DA RID: 100826
		private Stack _nodeStack;

		// Token: 0x040189DB RID: 100827
		private bool _bIncrdToEnd;

		// Token: 0x040189DC RID: 100828
		private string _wsErrExpected;

		// Token: 0x040189DD RID: 100829
		private string _wsErrFound;

		// Token: 0x040189DE RID: 100830
		private StringBuilder _wsOutput;

		// Token: 0x040189DF RID: 100831
		private static WriteContext.OutputTokenStruct[] tokenStrings = new WriteContext.OutputTokenStruct[]
		{
			new WriteContext.OutputTokenStruct("[!NULL!]", TokenType.Null),
			new WriteContext.OutputTokenStruct("(", TokenType.LeftParen),
			new WriteContext.OutputTokenStruct(")", TokenType.RightParen),
			new WriteContext.OutputTokenStruct("[", TokenType.LeftBracket),
			new WriteContext.OutputTokenStruct("]", TokenType.RightBracket),
			new WriteContext.OutputTokenStruct(".", TokenType.Dot),
			new WriteContext.OutputTokenStruct("@", TokenType.AtSign),
			new WriteContext.OutputTokenStruct(",", TokenType.Comma),
			new WriteContext.OutputTokenStruct(":", TokenType.Colon),
			new WriteContext.OutputTokenStruct(";", TokenType.Semicolon),
			new WriteContext.OutputTokenStruct("?", TokenType.Question),
			new WriteContext.OutputTokenStruct("[!!NAME!!]", TokenType.Name),
			new WriteContext.OutputTokenStruct("*", TokenType.Star),
			new WriteContext.OutputTokenStruct("/", TokenType.Slash),
			new WriteContext.OutputTokenStruct("%", TokenType.Modulo),
			new WriteContext.OutputTokenStruct("|", TokenType.Or),
			new WriteContext.OutputTokenStruct("^", TokenType.Exclude),
			new WriteContext.OutputTokenStruct("&", TokenType.And),
			new WriteContext.OutputTokenStruct("+", TokenType.Plus),
			new WriteContext.OutputTokenStruct("-", TokenType.Minus),
			new WriteContext.OutputTokenStruct("~", TokenType.UnaryNot),
			new WriteContext.OutputTokenStruct("=", TokenType.Equals),
			new WriteContext.OutputTokenStruct("<>", TokenType.NotEquals),
			new WriteContext.OutputTokenStruct("!=", TokenType.NotEquals2),
			new WriteContext.OutputTokenStruct("<", TokenType.LessThan),
			new WriteContext.OutputTokenStruct("<=", TokenType.LessOrEquals),
			new WriteContext.OutputTokenStruct(">", TokenType.GreaterThan),
			new WriteContext.OutputTokenStruct(">=", TokenType.GreaterOrEquals),
			new WriteContext.OutputTokenStruct("@@", TokenType.SQLAt),
			new WriteContext.OutputTokenStruct("[!!STRING!!]", TokenType.String),
			new WriteContext.OutputTokenStruct("[!!NUMBER!!]", TokenType.Number),
			new WriteContext.OutputTokenStruct("ADA", TokenType.KWADA),
			new WriteContext.OutputTokenStruct("ALL", TokenType.KWALL),
			new WriteContext.OutputTokenStruct("AND", TokenType.KWAND),
			new WriteContext.OutputTokenStruct("AVG", TokenType.KWAVG),
			new WriteContext.OutputTokenStruct("ANY", TokenType.KWANY),
			new WriteContext.OutputTokenStruct("AS", TokenType.KWAS),
			new WriteContext.OutputTokenStruct("ASC", TokenType.KWASC),
			new WriteContext.OutputTokenStruct("AUTHORIZATION", TokenType.KWAUTHORIZATION),
			new WriteContext.OutputTokenStruct("BETWEEN", TokenType.KWBETWEEN),
			new WriteContext.OutputTokenStruct("BY", TokenType.KWBY),
			new WriteContext.OutputTokenStruct("C", TokenType.KWC),
			new WriteContext.OutputTokenStruct("CHARACTER", TokenType.KcharACTER),
			new WriteContext.OutputTokenStruct("CHECK", TokenType.KWCHECK),
			new WriteContext.OutputTokenStruct("CLOSE", TokenType.KWCLOSE),
			new WriteContext.OutputTokenStruct("COBOL", TokenType.KWCOBOL),
			new WriteContext.OutputTokenStruct("COMMIT", TokenType.KWCOMMIT),
			new WriteContext.OutputTokenStruct("CONTINUE", TokenType.KWCONTINUE),
			new WriteContext.OutputTokenStruct("COUNT", TokenType.KWCOUNT),
			new WriteContext.OutputTokenStruct("CREATE", TokenType.KWCREATE),
			new WriteContext.OutputTokenStruct("CROSS", TokenType.KWCROSS),
			new WriteContext.OutputTokenStruct("CURRENT", TokenType.KWCURRENT),
			new WriteContext.OutputTokenStruct("CURSOR", TokenType.KWCURSOR),
			new WriteContext.OutputTokenStruct("DECIMAL", TokenType.KWDECIMAL),
			new WriteContext.OutputTokenStruct("DECLARE", TokenType.KWDECLARE),
			new WriteContext.OutputTokenStruct("DEFAULT", TokenType.KWDEFAULT),
			new WriteContext.OutputTokenStruct("DELETE", TokenType.KWDELETE),
			new WriteContext.OutputTokenStruct("DESC", TokenType.KWDESC),
			new WriteContext.OutputTokenStruct("DISTINCT", TokenType.KWDISTINCT),
			new WriteContext.OutputTokenStruct("DOUBLE", TokenType.KWDOUBLE),
			new WriteContext.OutputTokenStruct("ESCAPE", TokenType.KWESCAPE),
			new WriteContext.OutputTokenStruct("EXISTS", TokenType.KWEXISTS),
			new WriteContext.OutputTokenStruct("FETCH", TokenType.KWFETCH),
			new WriteContext.OutputTokenStruct("FLOAT", TokenType.KWFLOAT),
			new WriteContext.OutputTokenStruct("FOR", TokenType.KWFOR),
			new WriteContext.OutputTokenStruct("FOREIGN", TokenType.KWFOREIGN),
			new WriteContext.OutputTokenStruct("FORTRAN", TokenType.KWFORTRAN),
			new WriteContext.OutputTokenStruct("FOUND", TokenType.KWFOUND),
			new WriteContext.OutputTokenStruct("FROM", TokenType.KWFROM),
			new WriteContext.OutputTokenStruct("FULL", TokenType.KWFULL),
			new WriteContext.OutputTokenStruct("GOTO", TokenType.KWGOTO),
			new WriteContext.OutputTokenStruct("GRANT", TokenType.KWGRANT),
			new WriteContext.OutputTokenStruct("GROUP", TokenType.KWGROUP),
			new WriteContext.OutputTokenStruct("HAVING", TokenType.KWHAVING),
			new WriteContext.OutputTokenStruct("IN", TokenType.KWIN),
			new WriteContext.OutputTokenStruct("INDICATOR", TokenType.KWINDICATOR),
			new WriteContext.OutputTokenStruct("INNER", TokenType.KWINNER),
			new WriteContext.OutputTokenStruct("INSERT", TokenType.KWINSERT),
			new WriteContext.OutputTokenStruct("INTEGER", TokenType.KWINTEGER),
			new WriteContext.OutputTokenStruct("INTO", TokenType.KWINTO),
			new WriteContext.OutputTokenStruct("IS", TokenType.KWIS),
			new WriteContext.OutputTokenStruct("JOIN", TokenType.KWJOIN),
			new WriteContext.OutputTokenStruct("KEY", TokenType.KWKEY),
			new WriteContext.OutputTokenStruct("LANGUAGE", TokenType.KWLANGUAGE),
			new WriteContext.OutputTokenStruct("LEFT", TokenType.KWLEFT),
			new WriteContext.OutputTokenStruct("LIKE", TokenType.KWLIKE),
			new WriteContext.OutputTokenStruct("MAX", TokenType.KWMAX),
			new WriteContext.OutputTokenStruct("MIN", TokenType.KWMIN),
			new WriteContext.OutputTokenStruct("MODULE", TokenType.KWMODULE),
			new WriteContext.OutputTokenStruct("NOT", TokenType.KWNOT),
			new WriteContext.OutputTokenStruct("NULL", TokenType.KWNULL),
			new WriteContext.OutputTokenStruct("NUMERIC", TokenType.KWNUMERIC),
			new WriteContext.OutputTokenStruct("OF", TokenType.KWOF),
			new WriteContext.OutputTokenStruct("ON", TokenType.KWON),
			new WriteContext.OutputTokenStruct("OPEN", TokenType.KWOPEN),
			new WriteContext.OutputTokenStruct("OPTION", TokenType.KWOPTION),
			new WriteContext.OutputTokenStruct("OR", TokenType.KWOR),
			new WriteContext.OutputTokenStruct("ORDER", TokenType.KWORDER),
			new WriteContext.OutputTokenStruct("OUTER", TokenType.KWOUTER),
			new WriteContext.OutputTokenStruct("PASCAL", TokenType.KWPASCAL),
			new WriteContext.OutputTokenStruct("PLI", TokenType.KWPLI),
			new WriteContext.OutputTokenStruct("PRECISION", TokenType.KWPRECISION),
			new WriteContext.OutputTokenStruct("PRIMARY", TokenType.KWPRIMARY),
			new WriteContext.OutputTokenStruct("PRIVILEGES", TokenType.KWPRIVILEGES),
			new WriteContext.OutputTokenStruct("PROCEDURE", TokenType.KWPROCEDURE),
			new WriteContext.OutputTokenStruct("PUBLIC", TokenType.KWPUBLIC),
			new WriteContext.OutputTokenStruct("REAL", TokenType.KWREAL),
			new WriteContext.OutputTokenStruct("REFERENCES", TokenType.KWREFERENCES),
			new WriteContext.OutputTokenStruct("RIGHT", TokenType.KWRIGHT),
			new WriteContext.OutputTokenStruct("ROLLBACK", TokenType.KWROLLBACK),
			new WriteContext.OutputTokenStruct("SCHEMA", TokenType.KWSCHEMA),
			new WriteContext.OutputTokenStruct("SELECT", TokenType.KWSELECT),
			new WriteContext.OutputTokenStruct("SET", TokenType.KWSET),
			new WriteContext.OutputTokenStruct("SMALLINT", TokenType.KWSMALLINT),
			new WriteContext.OutputTokenStruct("SOME", TokenType.KWSOME),
			new WriteContext.OutputTokenStruct("SQLCODE", TokenType.KWSQLCODE),
			new WriteContext.OutputTokenStruct("SUM", TokenType.KWSUM),
			new WriteContext.OutputTokenStruct("TABLE", TokenType.KWTABLE),
			new WriteContext.OutputTokenStruct("TO", TokenType.KWTO),
			new WriteContext.OutputTokenStruct("UNION", TokenType.KWUNION),
			new WriteContext.OutputTokenStruct("UNIQUE", TokenType.KWUNIQUE),
			new WriteContext.OutputTokenStruct("UPDATE", TokenType.KWUPDATE),
			new WriteContext.OutputTokenStruct("USER", TokenType.KWUSER),
			new WriteContext.OutputTokenStruct("VALUES", TokenType.KWVALUES),
			new WriteContext.OutputTokenStruct("VIEW", TokenType.KWVIEW),
			new WriteContext.OutputTokenStruct("WHENEVER", TokenType.KWWHENEVER),
			new WriteContext.OutputTokenStruct("WHERE", TokenType.KWWHERE),
			new WriteContext.OutputTokenStruct("WITH", TokenType.KWWITH),
			new WriteContext.OutputTokenStruct("WORK", TokenType.KWWORK),
			new WriteContext.OutputTokenStruct("TOP", TokenType.KWTOP),
			new WriteContext.OutputTokenStruct("PERCENT", TokenType.KWPERCENT),
			new WriteContext.OutputTokenStruct("TIES", TokenType.KWTIES),
			new WriteContext.OutputTokenStruct("IDENTITYCO", TokenType.KWIDENTITYCOL),
			new WriteContext.OutputTokenStruct("ROWGUIDCO", TokenType.KWROWGUIDCOL),
			new WriteContext.OutputTokenStruct("INDEX", TokenType.KWINDEX),
			new WriteContext.OutputTokenStruct("[!!!EOF!!!]", TokenType.EOF),
			new WriteContext.OutputTokenStruct("[!!!Error!!!]", TokenType.Error)
		};

		// Token: 0x040189E0 RID: 100832
		private static int intokenStrings = WriteContext.tokenStrings.Length;

		// Token: 0x02002F47 RID: 12103
		private struct OutputTokenStruct
		{
			// Token: 0x0601D5B2 RID: 120242 RVA: 0x00A0FAB7 File Offset: 0x00A0DCB7
			public OutputTokenStruct(string st, TokenType t)
			{
				this.str = new SubString(st);
				this.tt = t;
			}

			// Token: 0x040189E1 RID: 100833
			public SubString str;

			// Token: 0x040189E2 RID: 100834
			public TokenType tt;
		}
	}
}
