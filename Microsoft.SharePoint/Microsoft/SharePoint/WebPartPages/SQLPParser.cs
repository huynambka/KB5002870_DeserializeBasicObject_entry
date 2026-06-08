using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F53 RID: 12115
	internal static class SQLPParser
	{
		// Token: 0x0601D5DE RID: 120286 RVA: 0x00A10CE4 File Offset: 0x00A0EEE4
		internal static void parseSqlList(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:SqlList");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseSqlStmt(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Semicolon)
				{
					goto Block_4;
				}
			}
			return;
			Block_4:
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5DF RID: 120287 RVA: 0x00A10DA4 File Offset: 0x00A0EFA4
		internal static void parseSqlStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCLOSE)
			{
				SQLPParser.parseCloseStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCOMMIT)
			{
				SQLPParser.parseCommitStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWDELETE)
			{
				SQLPParser.parseDeleteStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINSERT)
			{
				SQLPParser.parseInsertStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOPEN)
			{
				SQLPParser.parseOpenStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWROLLBACK)
			{
				SQLPParser.parseRollbackStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWSELECT && ((Token)arrayList[1]).SqlTokenType == TokenType.SQLAt)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWSELECT)
				{
					ctx.logErrTokenExpected(TokenType.KWSELECT);
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.SQLAt)
				{
					ctx.logErrTokenExpected(TokenType.SQLAt);
					return;
				}
				XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:SQLAt");
				xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
				ctx.ParentStack.Push(xmlElement);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				return;
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWSELECT)
			{
				SQLPParser.parseSelectStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				SQLPParser.parseUpdateStmt(ctx);
				ctx.errorLogged();
			}
		}

		// Token: 0x0601D5E0 RID: 120288 RVA: 0x00A1101C File Offset: 0x00A0F21C
		internal static void parseCloseStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:CloseStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWCLOSE)
			{
				ctx.logErrTokenExpected(TokenType.KWCLOSE);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Cursor");
			xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			ctx.ParentStack.Push(xmlElement2);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E1 RID: 120289 RVA: 0x00A1114C File Offset: 0x00A0F34C
		internal static void parseCommitStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:CommitStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWCOMMIT)
			{
				ctx.logErrTokenExpected(TokenType.KWCOMMIT);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWORK)
			{
				ctx.logErrTokenExpected(TokenType.KWWORK);
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E2 RID: 120290 RVA: 0x00A1120C File Offset: 0x00A0F40C
		internal static void parseDeleteStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:DeleteStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDELETE)
			{
				ctx.logErrTokenExpected(TokenType.KWDELETE);
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E3 RID: 120291 RVA: 0x00A112A4 File Offset: 0x00A0F4A4
		internal static void parseInsertStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:InsertStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWINSERT)
			{
				ctx.logErrTokenExpected(TokenType.KWINSERT);
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E4 RID: 120292 RVA: 0x00A1133C File Offset: 0x00A0F53C
		internal static void parseOpenStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:OpenStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWOPEN)
			{
				ctx.logErrTokenExpected(TokenType.KWOPEN);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Cursor");
			xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			ctx.ParentStack.Push(xmlElement2);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E5 RID: 120293 RVA: 0x00A1146C File Offset: 0x00A0F66C
		internal static void parseRollbackStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:RollbackStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWROLLBACK)
			{
				ctx.logErrTokenExpected(TokenType.KWROLLBACK);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWORK)
			{
				ctx.logErrTokenExpected(TokenType.KWWORK);
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E6 RID: 120294 RVA: 0x00A1152C File Offset: 0x00A0F72C
		internal static void parseSelectStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:SelectStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			SQLPParser.parseSelectStmtHelper(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWORDER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWBY)
			{
				SQLPParser.parseOrderByClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E7 RID: 120295 RVA: 0x00A1160C File Offset: 0x00A0F80C
		internal static void parseSelectStmtHelper(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("Tmp");
			ctx.ParentStack.Push(xmlElement);
			SQLPParser.parseQuery(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.KWUNION && (((Token)arrayList[0]).SqlTokenType != TokenType.KWUNION || ((Token)arrayList[1]).SqlTokenType != TokenType.KWALL))
			{
				ctx.ParentStack.Pop();
				XmlNodeList childNodes = xmlElement.ChildNodes;
				foreach (object obj in childNodes)
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(true));
				}
				return;
			}
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
			}
			XmlElement xmlElement3 = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Union");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:UnionAll");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			foreach (object obj2 in childNodes2)
			{
				XmlElement xmlElement4 = (XmlElement)obj2;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4.CloneNode(true));
			}
			SQLPParser.parseQuery(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			while (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION || (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL))
			{
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
				}
				XmlElement xmlElement5 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Union");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:UnionAll");
				}
				XmlElement xmlElement6 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement5.AppendChild(xmlElement6.ParentNode.RemoveChild(xmlElement6));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5));
				SQLPParser.parseQuery(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E8 RID: 120296 RVA: 0x00A11A8C File Offset: 0x00A0FC8C
		internal static void parseQuery(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Query");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWSELECT)
			{
				ctx.logErrTokenExpected(TokenType.KWSELECT);
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWALL || ((Token)arrayList[0]).SqlTokenType == TokenType.KWDISTINCT)
			{
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWALL)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWALL)
					{
						ctx.logErrTokenExpected(TokenType.KWALL);
						return;
					}
					XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:All");
					xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
				}
				else
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDISTINCT)
					{
						ctx.logErrTokenExpected(TokenType.KWDISTINCT);
						return;
					}
					XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Distinct");
					xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
				}
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWTOP)
			{
				SQLPParser.parseTopness(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Selection");
			xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
			ctx.ParentStack.Push(xmlElement4);
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseSelectionField(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
				{
					goto Block_11;
				}
			}
			return;
			Block_11:
			ctx.ParentStack.Pop();
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINTO)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWINTO)
				{
					ctx.logErrTokenExpected(TokenType.KWINTO);
					return;
				}
				XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Into");
				xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
				ctx.ParentStack.Push(xmlElement5);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFROM)
			{
				SQLPParser.parseFromClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWWHERE)
			{
				SQLPParser.parseWhereClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWGROUP && ((Token)arrayList[1]).SqlTokenType == TokenType.KWBY)
			{
				SQLPParser.parseGroupByClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWHAVING)
			{
				SQLPParser.parseHavingClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5E9 RID: 120297 RVA: 0x00A11F10 File Offset: 0x00A10110
		internal static void parseUpdateStmt(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:UpdateStmt");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWUPDATE)
			{
				ctx.logErrTokenExpected(TokenType.KWUPDATE);
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5EA RID: 120298 RVA: 0x00A11FA8 File Offset: 0x00A101A8
		internal static void parseFromClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:From");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWFROM)
			{
				ctx.logErrTokenExpected(TokenType.KWFROM);
				return;
			}
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseJoinness(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
				{
					goto Block_5;
				}
			}
			return;
			Block_5:
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5EB RID: 120299 RVA: 0x00A1208C File Offset: 0x00A1028C
		internal static void parseJoinness(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("Tmp");
			ctx.ParentStack.Push(xmlElement);
			SQLPParser.parseTableSpecifier(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.KWJOIN && (((Token)arrayList[0]).SqlTokenType != TokenType.KWINNER || ((Token)arrayList[1]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWLEFT || ((Token)arrayList[1]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWLEFT || ((Token)arrayList[1]).SqlTokenType != TokenType.KWOUTER || ((Token)arrayList[2]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWRIGHT || ((Token)arrayList[1]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWRIGHT || ((Token)arrayList[1]).SqlTokenType != TokenType.KWOUTER || ((Token)arrayList[2]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWCROSS || ((Token)arrayList[1]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWFULL || ((Token)arrayList[1]).SqlTokenType != TokenType.KWJOIN) && (((Token)arrayList[0]).SqlTokenType != TokenType.KWFULL || ((Token)arrayList[1]).SqlTokenType != TokenType.KWOUTER || ((Token)arrayList[2]).SqlTokenType != TokenType.KWJOIN))
			{
				ctx.ParentStack.Pop();
				XmlNodeList childNodes = xmlElement.ChildNodes;
				foreach (object obj in childNodes)
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(true));
				}
				return;
			}
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
				ctx.TokStr.getNext((Token)arrayList[2]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
				ctx.TokStr.getNext((Token)arrayList[2]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
				ctx.TokStr.getNext((Token)arrayList[1]);
				ctx.TokStr.getNext((Token)arrayList[2]);
			}
			XmlElement xmlElement3 = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Join");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:InnerJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:LeftJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:LeftOuterJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:RightJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:RightOuterJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:CrossJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:FullJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:FullOuterJoin");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			foreach (object obj2 in childNodes2)
			{
				XmlElement xmlElement4 = (XmlElement)obj2;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4.CloneNode(true));
			}
			SQLPParser.parseTableSpecifier(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
			while (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN || (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN))
			{
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
					ctx.TokStr.getNext((Token)arrayList[2]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
					ctx.TokStr.getNext((Token)arrayList[2]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
					ctx.TokStr.getNext((Token)arrayList[1]);
					ctx.TokStr.getNext((Token)arrayList[2]);
				}
				XmlElement xmlElement5 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Join");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:InnerJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:LeftJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:LeftOuterJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:RightJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:RightOuterJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:CrossJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:FullJoin");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:FullOuterJoin");
				}
				XmlElement xmlElement6 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement5.AppendChild(xmlElement6.ParentNode.RemoveChild(xmlElement6));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5));
				SQLPParser.parseTableSpecifier(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5EC RID: 120300 RVA: 0x00A13274 File Offset: 0x00A11474
		internal static void parseTableSpecifier(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.LeftParen)
			{
				XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:TableOrView");
				xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
				ctx.ParentStack.Push(xmlElement);
				bool flag = true;
				for (;;)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						ctx.TokStr.getNext((Token)arrayList[0]);
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
					{
						break;
					}
					XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Name");
					xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
					ctx.ParentStack.Push(xmlElement2);
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
					if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Dot)
					{
						goto Block_17;
					}
				}
				ctx.logErrTokenExpected(TokenType.Name);
				return;
				Block_17:
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAS)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWAS)
					{
						ctx.logErrTokenExpected(TokenType.KWAS);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
					{
						ctx.logErrTokenExpected(TokenType.Name);
						return;
					}
					XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Alias");
					xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
					ctx.ParentStack.Push(xmlElement3);
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
				}
				ctx.ParentStack.Pop();
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWON)
				{
					SQLPParser.parseOnClause(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWWITH)
				{
					SQLPParser.parseWithClause(ctx);
					ctx.errorLogged();
				}
				return;
			}
			XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:DerivedTable");
			xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
			ctx.ParentStack.Push(xmlElement4);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			SQLPParser.parseSelectStmt(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
			{
				ctx.logErrTokenExpected(TokenType.RightParen);
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAS)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWAS)
				{
					ctx.logErrTokenExpected(TokenType.KWAS);
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Alias");
				xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
				ctx.ParentStack.Push(xmlElement5);
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
				{
					ctx.logErrTokenExpected(TokenType.LeftParen);
					return;
				}
				XmlElement xmlElement6 = ctx.ParentDoc.CreateElement("ot:ColumnAliases");
				xmlElement6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement6);
				ctx.ParentStack.Push(xmlElement6);
				bool flag2 = true;
				for (;;)
				{
					if (flag2)
					{
						flag2 = false;
					}
					else
					{
						ctx.TokStr.getNext((Token)arrayList[0]);
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
					{
						break;
					}
					XmlElement xmlElement7 = ctx.ParentDoc.CreateElement("ot:ColumnAlias");
					xmlElement7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement7);
					ctx.ParentStack.Push(xmlElement7);
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
					if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
					{
						goto Block_13;
					}
				}
				ctx.logErrTokenExpected(TokenType.Name);
				return;
				Block_13:
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5ED RID: 120301 RVA: 0x00A13870 File Offset: 0x00A11A70
		internal static void parseWithClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:With");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWITH)
			{
				ctx.logErrTokenExpected(TokenType.KWWITH);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseWithExpression(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
				{
					goto Block_6;
				}
			}
			return;
			Block_6:
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
			{
				ctx.logErrTokenExpected(TokenType.RightParen);
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5EE RID: 120302 RVA: 0x00A13998 File Offset: 0x00A11B98
		internal static void parseWithExpression(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINDEX)
			{
				XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Index");
				xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
				ctx.ParentStack.Push(xmlElement);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWINDEX)
				{
					ctx.logErrTokenExpected(TokenType.KWINDEX);
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
				{
					ctx.logErrTokenExpected(TokenType.LeftParen);
					return;
				}
				bool flag = true;
				for (;;)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						ctx.TokStr.getNext((Token)arrayList[0]);
					}
					XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Number");
					xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
					ctx.ParentStack.Push(xmlElement2);
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Number)
					{
						break;
					}
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
					if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
					{
						goto Block_7;
					}
				}
				ctx.logErrTokenExpected(TokenType.Number);
				return;
				Block_7:
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
				ctx.ParentStack.Pop();
				return;
			}
			else
			{
				XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:WithValue");
				xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
				ctx.ParentStack.Push(xmlElement3);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Name");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				ctx.ParentStack.Pop();
				return;
			}
		}

		// Token: 0x0601D5EF RID: 120303 RVA: 0x00A13C68 File Offset: 0x00A11E68
		internal static void parseOnClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:On");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWON)
			{
				ctx.logErrTokenExpected(TokenType.KWON);
				return;
			}
			SQLPParser.parseCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F0 RID: 120304 RVA: 0x00A13D10 File Offset: 0x00A11F10
		internal static void parseGroupByClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWGROUP)
			{
				ctx.logErrTokenExpected(TokenType.KWGROUP);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWBY)
			{
				ctx.logErrTokenExpected(TokenType.KWBY);
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWALL)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWALL)
				{
					ctx.logErrTokenExpected(TokenType.KWALL);
					return;
				}
				XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:All");
				xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			}
			XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:GroupBy");
			xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			ctx.ParentStack.Push(xmlElement2);
			XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:List");
			xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
			ctx.ParentStack.Push(xmlElement3);
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
				{
					goto Block_8;
				}
			}
			return;
			Block_8:
			ctx.ParentStack.Pop();
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F1 RID: 120305 RVA: 0x00A13EE4 File Offset: 0x00A120E4
		internal static void parseHavingClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Having");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWHAVING)
			{
				ctx.logErrTokenExpected(TokenType.KWHAVING);
				return;
			}
			SQLPParser.parseCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F2 RID: 120306 RVA: 0x00A13F8C File Offset: 0x00A1218C
		internal static void parseWhereClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Where");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWHERE)
			{
				ctx.logErrTokenExpected(TokenType.KWWHERE);
				return;
			}
			SQLPParser.parseCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F3 RID: 120307 RVA: 0x00A14034 File Offset: 0x00A12234
		internal static void parseOrderByClause(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:OrderBy");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWORDER)
			{
				ctx.logErrTokenExpected(TokenType.KWORDER);
				return;
			}
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWBY)
			{
				ctx.logErrTokenExpected(TokenType.KWBY);
				return;
			}
			XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:List");
			xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			ctx.ParentStack.Push(xmlElement2);
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWASC || ((Token)arrayList[0]).SqlTokenType == TokenType.KWDESC)
				{
					ctx.TokStr.peekNext1((Token)arrayList[0]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.KWASC)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWASC)
						{
							goto Block_8;
						}
						XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Asc");
						xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
					}
					else
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDESC)
						{
							goto Block_9;
						}
						XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Desc");
						xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
					}
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
				{
					goto Block_10;
				}
			}
			return;
			Block_8:
			ctx.logErrTokenExpected(TokenType.KWASC);
			return;
			Block_9:
			ctx.logErrTokenExpected(TokenType.KWDESC);
			return;
			Block_10:
			ctx.ParentStack.Pop();
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F4 RID: 120308 RVA: 0x00A142A4 File Offset: 0x00A124A4
		internal static void parseCondition(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			SQLPParser.parseBinBoolCondition(ctx);
			ctx.errorLogged();
		}

		// Token: 0x0601D5F5 RID: 120309 RVA: 0x00A142E0 File Offset: 0x00A124E0
		internal static void parseBinBoolCondition(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("Tmp");
			ctx.ParentStack.Push(xmlElement);
			SQLPParser.parseUnaryBoolCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.KWAND && ((Token)arrayList[0]).SqlTokenType != TokenType.KWOR)
			{
				ctx.ParentStack.Pop();
				XmlNodeList childNodes = xmlElement.ChildNodes;
				foreach (object obj in childNodes)
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(true));
				}
				return;
			}
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			XmlElement xmlElement3 = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:And");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Or");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			foreach (object obj2 in childNodes2)
			{
				XmlElement xmlElement4 = (XmlElement)obj2;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4.CloneNode(true));
			}
			SQLPParser.parseUnaryBoolCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			while (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND || ((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
			{
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				XmlElement xmlElement5 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:And");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Or");
				}
				XmlElement xmlElement6 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement5.AppendChild(xmlElement6.ParentNode.RemoveChild(xmlElement6));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5));
				SQLPParser.parseUnaryBoolCondition(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F6 RID: 120310 RVA: 0x00A1468C File Offset: 0x00A1288C
		internal static void parseUnaryBoolCondition(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.KWNOT)
			{
				SQLPParser.parsePredicate(ctx);
				ctx.errorLogged();
				return;
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Not");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNOT)
			{
				ctx.logErrTokenExpected(TokenType.KWNOT);
				return;
			}
			SQLPParser.parsePredicate(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F7 RID: 120311 RVA: 0x00A1476C File Offset: 0x00A1296C
		internal static void parsePredicate(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Predicate");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
				{
					ctx.logErrTokenExpected(TokenType.LeftParen);
					return;
				}
				XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Paren");
				xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
				ctx.ParentStack.Push(xmlElement2);
				SQLPParser.parseCondition(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWEXISTS)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWEXISTS)
				{
					ctx.logErrTokenExpected(TokenType.KWEXISTS);
					return;
				}
				XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Exists");
				xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
				ctx.ParentStack.Push(xmlElement3);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
				{
					ctx.logErrTokenExpected(TokenType.LeftParen);
					return;
				}
				SQLPParser.parseSelectStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
				ctx.ParentStack.Pop();
			}
			else
			{
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Left");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.ParentStack.Pop();
				ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.LessThan || ((Token)arrayList[0]).SqlTokenType == TokenType.GreaterThan || ((Token)arrayList[0]).SqlTokenType == TokenType.LessOrEquals || ((Token)arrayList[0]).SqlTokenType == TokenType.GreaterOrEquals || ((Token)arrayList[0]).SqlTokenType == TokenType.Equals || ((Token)arrayList[0]).SqlTokenType == TokenType.NotEquals || ((Token)arrayList[0]).SqlTokenType == TokenType.NotEquals2)
				{
					XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Relop");
					xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
					ctx.ParentStack.Push(xmlElement5);
					ctx.TokStr.peekNext1((Token)arrayList[0]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.LessThan)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LessThan)
						{
							ctx.logErrTokenExpected(TokenType.LessThan);
							return;
						}
						XmlElement xmlElement6 = ctx.ParentDoc.CreateElement("ot:Lt");
						xmlElement6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement6);
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.GreaterThan)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.GreaterThan)
						{
							ctx.logErrTokenExpected(TokenType.GreaterThan);
							return;
						}
						XmlElement xmlElement7 = ctx.ParentDoc.CreateElement("ot:Gt");
						xmlElement7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement7);
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.LessOrEquals)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LessOrEquals)
						{
							ctx.logErrTokenExpected(TokenType.LessOrEquals);
							return;
						}
						XmlElement xmlElement8 = ctx.ParentDoc.CreateElement("ot:LtEq");
						xmlElement8 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement8);
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.GreaterOrEquals)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.GreaterOrEquals)
						{
							ctx.logErrTokenExpected(TokenType.GreaterOrEquals);
							return;
						}
						XmlElement xmlElement9 = ctx.ParentDoc.CreateElement("ot:GtEq");
						xmlElement9 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement9);
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.Equals)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Equals)
						{
							ctx.logErrTokenExpected(TokenType.Equals);
							return;
						}
						XmlElement xmlElement10 = ctx.ParentDoc.CreateElement("ot:Eq");
						xmlElement10 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement10);
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.NotEquals)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.NotEquals)
						{
							ctx.logErrTokenExpected(TokenType.NotEquals);
							return;
						}
						XmlElement xmlElement11 = ctx.ParentDoc.CreateElement("ot:Neq");
						xmlElement11 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement11);
					}
					else
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.NotEquals2)
						{
							ctx.logErrTokenExpected(TokenType.NotEquals2);
							return;
						}
						XmlElement xmlElement12 = ctx.ParentDoc.CreateElement("ot:Neq");
						xmlElement12 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement12);
					}
					ctx.ParentStack.Pop();
					XmlElement xmlElement13 = ctx.ParentDoc.CreateElement("ot:Right");
					xmlElement13 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement13);
					ctx.ParentStack.Push(xmlElement13);
					SQLPParser.parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWBETWEEN)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWBETWEEN)
					{
						ctx.logErrTokenExpected(TokenType.KWBETWEEN);
						return;
					}
					XmlElement xmlElement14 = ctx.ParentDoc.CreateElement("ot:Between");
					xmlElement14 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement14);
					ctx.ParentStack.Push(xmlElement14);
					XmlElement xmlElement15 = ctx.ParentDoc.CreateElement("ot:Lo");
					xmlElement15 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement15);
					ctx.ParentStack.Push(xmlElement15);
					SQLPParser.parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWAND)
					{
						ctx.logErrTokenExpected(TokenType.KWAND);
						return;
					}
					XmlElement xmlElement16 = ctx.ParentDoc.CreateElement("ot:Hi");
					xmlElement16 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement16);
					ctx.ParentStack.Push(xmlElement16);
					SQLPParser.parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
					ctx.ParentStack.Pop();
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWNOT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWBETWEEN)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNOT)
					{
						ctx.logErrTokenExpected(TokenType.KWNOT);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWBETWEEN)
					{
						ctx.logErrTokenExpected(TokenType.KWBETWEEN);
						return;
					}
					XmlElement xmlElement17 = ctx.ParentDoc.CreateElement("ot:NotBetween");
					xmlElement17 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement17);
					ctx.ParentStack.Push(xmlElement17);
					XmlElement xmlElement18 = ctx.ParentDoc.CreateElement("ot:Lo");
					xmlElement18 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement18);
					ctx.ParentStack.Push(xmlElement18);
					SQLPParser.parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWAND)
					{
						ctx.logErrTokenExpected(TokenType.KWAND);
						return;
					}
					XmlElement xmlElement19 = ctx.ParentDoc.CreateElement("ot:Hi");
					xmlElement19 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement19);
					ctx.ParentStack.Push(xmlElement19);
					SQLPParser.parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
					ctx.ParentStack.Pop();
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLIKE)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWLIKE)
					{
						ctx.logErrTokenExpected(TokenType.KWLIKE);
						return;
					}
					XmlElement xmlElement20 = ctx.ParentDoc.CreateElement("ot:Like");
					xmlElement20 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement20);
					XmlElement xmlElement21 = ctx.ParentDoc.CreateElement("ot:Right");
					xmlElement21 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement21);
					ctx.ParentStack.Push(xmlElement21);
					SQLPParser.parseAtomExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
					ctx.TokStr.peekNext1((Token)arrayList[0]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.KWESCAPE)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWESCAPE)
						{
							ctx.logErrTokenExpected(TokenType.KWESCAPE);
							return;
						}
						XmlElement xmlElement22 = ctx.ParentDoc.CreateElement("ot:Escape");
						xmlElement22 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement22);
						ctx.ParentStack.Push(xmlElement22);
						SQLPParser.parseAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						ctx.ParentStack.Pop();
					}
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWNOT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWLIKE)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNOT)
					{
						ctx.logErrTokenExpected(TokenType.KWNOT);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWLIKE)
					{
						ctx.logErrTokenExpected(TokenType.KWLIKE);
						return;
					}
					XmlElement xmlElement23 = ctx.ParentDoc.CreateElement("ot:NotLike");
					xmlElement23 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement23);
					XmlElement xmlElement24 = ctx.ParentDoc.CreateElement("ot:Right");
					xmlElement24 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement24);
					ctx.ParentStack.Push(xmlElement24);
					SQLPParser.parseAtomExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.ParentStack.Pop();
					ctx.TokStr.peekNext1((Token)arrayList[0]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.KWESCAPE)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWESCAPE)
						{
							ctx.logErrTokenExpected(TokenType.KWESCAPE);
							return;
						}
						XmlElement xmlElement25 = ctx.ParentDoc.CreateElement("ot:Escape");
						xmlElement25 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement25);
						ctx.ParentStack.Push(xmlElement25);
						SQLPParser.parseAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						ctx.ParentStack.Pop();
					}
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWIS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWNULL)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIS)
					{
						ctx.logErrTokenExpected(TokenType.KWIS);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNULL)
					{
						ctx.logErrTokenExpected(TokenType.KWNULL);
						return;
					}
					XmlElement xmlElement26 = ctx.ParentDoc.CreateElement("ot:IsNull");
					xmlElement26 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement26);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWIS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWNOT)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIS)
					{
						ctx.logErrTokenExpected(TokenType.KWIS);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNOT)
					{
						ctx.logErrTokenExpected(TokenType.KWNOT);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNULL)
					{
						ctx.logErrTokenExpected(TokenType.KWNULL);
						return;
					}
					XmlElement xmlElement27 = ctx.ParentDoc.CreateElement("ot:IsNotNull");
					xmlElement27 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement27);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWIN)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIN)
					{
						ctx.logErrTokenExpected(TokenType.KWIN);
						return;
					}
					XmlElement xmlElement28 = ctx.ParentDoc.CreateElement("ot:In");
					xmlElement28 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement28);
					XmlElement xmlElement29 = ctx.ParentDoc.CreateElement("ot:Right");
					xmlElement29 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement29);
					ctx.ParentStack.Push(xmlElement29);
					ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen && ((Token)arrayList[1]).SqlTokenType == TokenType.KWSELECT)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
						{
							ctx.logErrTokenExpected(TokenType.LeftParen);
							return;
						}
						XmlElement xmlElement30 = ctx.ParentDoc.CreateElement("ot:Subquery");
						xmlElement30 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement30);
						ctx.ParentStack.Push(xmlElement30);
						SQLPParser.parseSelectStmt(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						ctx.ParentStack.Pop();
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
						{
							ctx.logErrTokenExpected(TokenType.RightParen);
							return;
						}
					}
					else
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
						{
							ctx.logErrTokenExpected(TokenType.LeftParen);
							return;
						}
						XmlElement xmlElement31 = ctx.ParentDoc.CreateElement("ot:ValueList");
						xmlElement31 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement31);
						ctx.ParentStack.Push(xmlElement31);
						bool flag = true;
						for (;;)
						{
							if (flag)
							{
								flag = false;
							}
							else
							{
								ctx.TokStr.getNext((Token)arrayList[0]);
							}
							SQLPParser.parseAtomExpression(ctx);
							if (ctx.errorLogged())
							{
								break;
							}
							if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
							{
								goto Block_77;
							}
						}
						return;
						Block_77:
						ctx.ParentStack.Pop();
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
						{
							ctx.logErrTokenExpected(TokenType.RightParen);
							return;
						}
					}
					ctx.ParentStack.Pop();
				}
				else
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNOT)
					{
						ctx.logErrTokenExpected(TokenType.KWNOT);
						return;
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIN)
					{
						ctx.logErrTokenExpected(TokenType.KWIN);
						return;
					}
					XmlElement xmlElement32 = ctx.ParentDoc.CreateElement("ot:NotIn");
					xmlElement32 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement32);
					XmlElement xmlElement33 = ctx.ParentDoc.CreateElement("ot:Right");
					xmlElement33 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement33);
					ctx.ParentStack.Push(xmlElement33);
					ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen && ((Token)arrayList[1]).SqlTokenType == TokenType.KWSELECT)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
						{
							ctx.logErrTokenExpected(TokenType.LeftParen);
							return;
						}
						XmlElement xmlElement34 = ctx.ParentDoc.CreateElement("ot:Subquery");
						xmlElement34 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement34);
						ctx.ParentStack.Push(xmlElement34);
						SQLPParser.parseSelectStmt(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						ctx.ParentStack.Pop();
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
						{
							ctx.logErrTokenExpected(TokenType.RightParen);
							return;
						}
					}
					else
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
						{
							ctx.logErrTokenExpected(TokenType.LeftParen);
							return;
						}
						XmlElement xmlElement35 = ctx.ParentDoc.CreateElement("ot:ValueList");
						xmlElement35 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement35);
						ctx.ParentStack.Push(xmlElement35);
						bool flag2 = true;
						for (;;)
						{
							if (flag2)
							{
								flag2 = false;
							}
							else
							{
								ctx.TokStr.getNext((Token)arrayList[0]);
							}
							SQLPParser.parseAtomExpression(ctx);
							if (ctx.errorLogged())
							{
								break;
							}
							if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
							{
								goto Block_89;
							}
						}
						return;
						Block_89:
						ctx.ParentStack.Pop();
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
						{
							ctx.logErrTokenExpected(TokenType.RightParen);
							return;
						}
					}
					ctx.ParentStack.Pop();
				}
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F8 RID: 120312 RVA: 0x00A15AEC File Offset: 0x00A13CEC
		internal static void parseTopness(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Top");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWTOP)
			{
				ctx.logErrTokenExpected(TokenType.KWTOP);
				return;
			}
			XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:N");
			xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			ctx.ParentStack.Push(xmlElement2);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Number)
			{
				ctx.logErrTokenExpected(TokenType.Number);
				return;
			}
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWPERCENT)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWPERCENT)
				{
					ctx.logErrTokenExpected(TokenType.KWPERCENT);
					return;
				}
				XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Pct");
				xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWWITH && ((Token)arrayList[1]).SqlTokenType == TokenType.KWTIES)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWITH)
				{
					ctx.logErrTokenExpected(TokenType.KWWITH);
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWTIES)
				{
					ctx.logErrTokenExpected(TokenType.KWTIES);
					return;
				}
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:WithTies");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5F9 RID: 120313 RVA: 0x00A15D7C File Offset: 0x00A13F7C
		internal static void parseSelectionField(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Field");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Star)
				{
					ctx.logErrTokenExpected(TokenType.Star);
					return;
				}
				XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Star");
				xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Dot && ((Token)arrayList[2]).SqlTokenType == TokenType.Star)
			{
				XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:TableStar");
				xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
				ctx.ParentStack.Push(xmlElement3);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:TableName");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Dot)
				{
					ctx.logErrTokenExpected(TokenType.Dot);
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Star)
				{
					ctx.logErrTokenExpected(TokenType.Star);
					return;
				}
				ctx.ParentStack.Pop();
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Equals)
			{
				XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Alias");
				xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
				ctx.ParentStack.Push(xmlElement5);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				XmlElement xmlElement6 = ctx.ParentDoc.CreateElement("ot:Name");
				xmlElement6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement6);
				ctx.ParentStack.Push(xmlElement6);
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Equals)
				{
					ctx.logErrTokenExpected(TokenType.Equals);
					return;
				}
				ctx.ParentStack.Pop();
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.String && ((Token)arrayList[1]).SqlTokenType == TokenType.Equals)
			{
				XmlElement xmlElement7 = ctx.ParentDoc.CreateElement("ot:Alias2");
				xmlElement7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement7);
				ctx.ParentStack.Push(xmlElement7);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.String)
				{
					ctx.logErrTokenExpected(TokenType.String);
					return;
				}
				XmlElement xmlElement8 = ctx.ParentDoc.CreateElement("ot:Name");
				xmlElement8 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement8);
				ctx.ParentStack.Push(xmlElement8);
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Equals)
				{
					ctx.logErrTokenExpected(TokenType.Equals);
					return;
				}
				ctx.ParentStack.Pop();
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWIDENTITYCOL)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIDENTITYCOL)
					{
						ctx.logErrTokenExpected(TokenType.KWIDENTITYCOL);
						return;
					}
					XmlElement xmlElement9 = ctx.ParentDoc.CreateElement("ot:IdentityCol");
					xmlElement9 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement9);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWROWGUIDCOL)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWROWGUIDCOL)
					{
						ctx.logErrTokenExpected(TokenType.KWROWGUIDCOL);
						return;
					}
					XmlElement xmlElement10 = ctx.ParentDoc.CreateElement("ot:RowGuidCol");
					xmlElement10 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement10);
				}
				else
				{
					SQLPParser.parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAS || ((Token)arrayList[0]).SqlTokenType == TokenType.Name)
				{
					ctx.TokStr.peekNext1((Token)arrayList[0]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAS)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWAS)
						{
							ctx.logErrTokenExpected(TokenType.KWAS);
							return;
						}
						XmlElement xmlElement11 = ctx.ParentDoc.CreateElement("ot:As");
						xmlElement11 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement11);
					}
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
					{
						ctx.logErrTokenExpected(TokenType.Name);
						return;
					}
					XmlElement xmlElement12 = ctx.ParentDoc.CreateElement("ot:Alias");
					xmlElement12 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement12);
					ctx.ParentStack.Push(xmlElement12);
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
				}
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5FA RID: 120314 RVA: 0x00A164FC File Offset: 0x00A146FC
		internal static void parseScalarExpression(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			SQLPParser.parseAdditiveExpression(ctx);
			ctx.errorLogged();
		}

		// Token: 0x0601D5FB RID: 120315 RVA: 0x00A16538 File Offset: 0x00A14738
		internal static void parseAdditiveExpression(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("Tmp");
			ctx.ParentStack.Push(xmlElement);
			SQLPParser.parseMultiplicativeExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.Plus && ((Token)arrayList[0]).SqlTokenType != TokenType.Minus)
			{
				ctx.ParentStack.Pop();
				XmlNodeList childNodes = xmlElement.ChildNodes;
				foreach (object obj in childNodes)
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(true));
				}
				return;
			}
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			XmlElement xmlElement3 = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Plus");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Minus");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			foreach (object obj2 in childNodes2)
			{
				XmlElement xmlElement4 = (XmlElement)obj2;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4.CloneNode(true));
			}
			SQLPParser.parseMultiplicativeExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			while (((Token)arrayList[0]).SqlTokenType == TokenType.Plus || ((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
			{
				if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				XmlElement xmlElement5 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Plus");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Minus");
				}
				XmlElement xmlElement6 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement5.AppendChild(xmlElement6.ParentNode.RemoveChild(xmlElement6));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5));
				SQLPParser.parseMultiplicativeExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5FC RID: 120316 RVA: 0x00A168E4 File Offset: 0x00A14AE4
		internal static void parseMultiplicativeExpression(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("Tmp");
			ctx.ParentStack.Push(xmlElement);
			SQLPParser.parseBasicExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.Star && ((Token)arrayList[0]).SqlTokenType != TokenType.Slash && ((Token)arrayList[0]).SqlTokenType != TokenType.Modulo && ((Token)arrayList[0]).SqlTokenType != TokenType.And && ((Token)arrayList[0]).SqlTokenType != TokenType.Or && ((Token)arrayList[0]).SqlTokenType != TokenType.Exclude)
			{
				ctx.ParentStack.Pop();
				XmlNodeList childNodes = xmlElement.ChildNodes;
				foreach (object obj in childNodes)
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(true));
				}
				return;
			}
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Slash)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Modulo)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.And)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Or)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			XmlElement xmlElement3 = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Mult");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Slash)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Div");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Modulo)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:Modulo");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.And)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:OpAnd");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Or)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:OpOr");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
			{
				xmlElement3 = ctx.ParentDoc.CreateElement("ot:OpExclude");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			foreach (object obj2 in childNodes2)
			{
				XmlElement xmlElement4 = (XmlElement)obj2;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4.CloneNode(true));
			}
			SQLPParser.parseBasicExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			while (((Token)arrayList[0]).SqlTokenType == TokenType.Star || ((Token)arrayList[0]).SqlTokenType == TokenType.Slash || ((Token)arrayList[0]).SqlTokenType == TokenType.Modulo || ((Token)arrayList[0]).SqlTokenType == TokenType.And || ((Token)arrayList[0]).SqlTokenType == TokenType.Or || ((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
			{
				if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Slash)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Modulo)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.And)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Or)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				XmlElement xmlElement5 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Mult");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Slash)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Div");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Modulo)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:Modulo");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.And)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:OpAnd");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Or)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:OpOr");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
				{
					xmlElement5 = ctx.ParentDoc.CreateElement("ot:OpExclude");
				}
				XmlElement xmlElement6 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement5.AppendChild(xmlElement6.ParentNode.RemoveChild(xmlElement6));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5));
				SQLPParser.parseBasicExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D5FD RID: 120317 RVA: 0x00A17024 File Offset: 0x00A15224
		internal static void parseBasicExpression(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Plus)
				{
					ctx.logErrTokenExpected(TokenType.Plus);
					return;
				}
				XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:UnaryPlus");
				xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
				ctx.ParentStack.Push(xmlElement);
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.ParentStack.Pop();
				return;
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Minus)
				{
					ctx.logErrTokenExpected(TokenType.Minus);
					return;
				}
				XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:UnaryMinus");
				xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
				ctx.ParentStack.Push(xmlElement2);
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.ParentStack.Pop();
				return;
			}
			else
			{
				if (((Token)arrayList[0]).SqlTokenType != TokenType.UnaryNot)
				{
					if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
						{
							ctx.logErrTokenExpected(TokenType.LeftParen);
							return;
						}
						XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Paren");
						xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
						ctx.ParentStack.Push(xmlElement3);
						SQLPParser.parseScalarExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						ctx.ParentStack.Pop();
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
						{
							ctx.logErrTokenExpected(TokenType.RightParen);
							return;
						}
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.AtSign || ((Token)arrayList[0]).SqlTokenType == TokenType.String || ((Token)arrayList[0]).SqlTokenType == TokenType.Number || ((Token)arrayList[0]).SqlTokenType == TokenType.KWUSER)
					{
						SQLPParser.parseAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.LeftParen)
					{
						SQLPParser.parseFunctionRef(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else
					{
						SQLPParser.parseColumnRef(ctx);
						ctx.errorLogged();
					}
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.UnaryNot)
				{
					ctx.logErrTokenExpected(TokenType.UnaryNot);
					return;
				}
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:UnaryNot");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				SQLPParser.parseScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.ParentStack.Pop();
				return;
			}
		}

		// Token: 0x0601D5FE RID: 120318 RVA: 0x00A17384 File Offset: 0x00A15584
		internal static void parseAtomExpression(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			bool flag = true;
			for (;;)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				SQLPParser.parseAtom(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Plus)
				{
					return;
				}
			}
		}

		// Token: 0x0601D5FF RID: 120319 RVA: 0x00A173FC File Offset: 0x00A155FC
		internal static void parseAtom(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.AtSign)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.AtSign)
				{
					ctx.logErrTokenExpected(TokenType.AtSign);
					return;
				}
				XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:Param");
				xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
				ctx.ParentStack.Push(xmlElement);
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.Name)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
					{
						ctx.logErrTokenExpected(TokenType.Name);
						return;
					}
					XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Name");
					xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
					ctx.ParentStack.Push(xmlElement2);
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
				}
				else
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Question)
					{
						ctx.logErrTokenExpected(TokenType.Question);
						return;
					}
					XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Unnamed");
					xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
				}
				ctx.ParentStack.Pop();
				return;
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.String)
			{
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Literal");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.String)
				{
					ctx.logErrTokenExpected(TokenType.String);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				return;
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Number)
			{
				XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Number");
				xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
				ctx.ParentStack.Push(xmlElement5);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Number)
				{
					ctx.logErrTokenExpected(TokenType.Number);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				return;
			}
			else
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWUSER)
				{
					ctx.logErrTokenExpected(TokenType.KWUSER);
					return;
				}
				XmlElement xmlElement6 = ctx.ParentDoc.CreateElement("ot:User");
				xmlElement6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement6);
				return;
			}
		}

		// Token: 0x0601D600 RID: 120320 RVA: 0x00A17794 File Offset: 0x00A15994
		internal static void parseFunctionRef(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:FunctionRef");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Name");
			xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
			ctx.ParentStack.Push(xmlElement2);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.RightParen)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
				XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:NoArgs");
				xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
			}
			else
			{
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Args");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				bool flag = true;
				for (;;)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						ctx.TokStr.getNext((Token)arrayList[0]);
					}
					ctx.TokStr.peekNext1((Token)arrayList[0]);
					if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Star)
						{
							break;
						}
						XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Star");
						xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWDISTINCT)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDISTINCT)
						{
							goto Block_10;
						}
						XmlElement xmlElement6 = ctx.ParentDoc.CreateElement("ot:Distinct");
						xmlElement6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement6);
						SQLPParser.parseColumnRef(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWALL)
					{
						if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWALL)
						{
							goto Block_13;
						}
						XmlElement xmlElement7 = ctx.ParentDoc.CreateElement("ot:All");
						xmlElement7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement7);
						SQLPParser.parseScalarExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else
					{
						SQLPParser.parseScalarExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					if (ctx.TokStr.peekNext1((Token)arrayList[0]) != TokenType.Comma)
					{
						goto Block_16;
					}
				}
				ctx.logErrTokenExpected(TokenType.Star);
				return;
				Block_10:
				ctx.logErrTokenExpected(TokenType.KWDISTINCT);
				return;
				Block_13:
				ctx.logErrTokenExpected(TokenType.KWALL);
				return;
				Block_16:
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
			}
			ctx.ParentStack.Pop();
		}

		// Token: 0x0601D601 RID: 120321 RVA: 0x00A17B78 File Offset: 0x00A15D78
		internal static void parseColumnRef(ParseContext ctx)
		{
			ArrayList arrayList = new ArrayList();
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(new Token());
			}
			XmlElement xmlElement = ctx.ParentDoc.CreateElement("ot:ColumnRef");
			xmlElement = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement);
			ctx.ParentStack.Push(xmlElement);
			ctx.TokStr.peekNext5((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2], (Token)arrayList[3], (Token)arrayList[4]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Dot && ((Token)arrayList[2]).SqlTokenType == TokenType.Name && ((Token)arrayList[3]).SqlTokenType == TokenType.Dot && ((Token)arrayList[4]).SqlTokenType == TokenType.Name)
			{
				XmlElement xmlElement2 = ctx.ParentDoc.CreateElement("ot:Db");
				xmlElement2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2);
				ctx.ParentStack.Push(xmlElement2);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Dot)
				{
					ctx.logErrTokenExpected(TokenType.Dot);
					return;
				}
				XmlElement xmlElement3 = ctx.ParentDoc.CreateElement("ot:Table");
				xmlElement3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3);
				ctx.ParentStack.Push(xmlElement3);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Dot)
				{
					ctx.logErrTokenExpected(TokenType.Dot);
					return;
				}
				XmlElement xmlElement4 = ctx.ParentDoc.CreateElement("ot:Column");
				xmlElement4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement4);
				ctx.ParentStack.Push(xmlElement4);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Dot && ((Token)arrayList[2]).SqlTokenType == TokenType.Name)
			{
				XmlElement xmlElement5 = ctx.ParentDoc.CreateElement("ot:Table");
				xmlElement5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5);
				ctx.ParentStack.Push(xmlElement5);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Dot)
				{
					ctx.logErrTokenExpected(TokenType.Dot);
					return;
				}
				XmlElement xmlElement6 = ctx.ParentDoc.CreateElement("ot:Column");
				xmlElement6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement6);
				ctx.ParentStack.Push(xmlElement6);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Dot && ((Token)arrayList[2]).SqlTokenType == TokenType.KWIDENTITYCOL)
			{
				XmlElement xmlElement7 = ctx.ParentDoc.CreateElement("ot:Table");
				xmlElement7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement7);
				ctx.ParentStack.Push(xmlElement7);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Dot)
				{
					ctx.logErrTokenExpected(TokenType.Dot);
					return;
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIDENTITYCOL)
				{
					ctx.logErrTokenExpected(TokenType.KWIDENTITYCOL);
					return;
				}
				XmlElement xmlElement8 = ctx.ParentDoc.CreateElement("ot:IdentityCol");
				xmlElement8 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement8);
			}
			else
			{
				XmlElement xmlElement9 = ctx.ParentDoc.CreateElement("ot:Column");
				xmlElement9 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement9);
				ctx.ParentStack.Push(xmlElement9);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
			ctx.ParentStack.Pop();
		}
	}
}
