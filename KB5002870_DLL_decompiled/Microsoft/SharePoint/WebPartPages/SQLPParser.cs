using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal static class SQLPParser
{
	internal static void parseSqlList(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:SqlList");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		bool flag = true;
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseSqlStmt(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Semicolon);
		ctx.ParentStack.Pop();
	}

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
			parseCloseStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCOMMIT)
		{
			parseCommitStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWDELETE)
		{
			parseDeleteStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINSERT)
		{
			parseInsertStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOPEN)
		{
			parseOpenStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWROLLBACK)
		{
			parseRollbackStmt(ctx);
			if (!ctx.errorLogged())
			{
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
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:SQLAt");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
			ctx.ParentStack.Push(newChild);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWSELECT)
		{
			parseSelectStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else
		{
			parseUpdateStmt(ctx);
			ctx.errorLogged();
		}
	}

	internal static void parseCloseStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:CloseStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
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
		XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Cursor");
		newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		ctx.ParentStack.Push(newChild2);
		((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
		ctx.ParentStack.Pop();
		ctx.ParentStack.Pop();
	}

	internal static void parseCommitStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:CommitStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWCOMMIT)
		{
			ctx.logErrTokenExpected(TokenType.KWCOMMIT);
		}
		else if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWORK)
		{
			ctx.logErrTokenExpected(TokenType.KWWORK);
		}
		else
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseDeleteStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:DeleteStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDELETE)
		{
			ctx.logErrTokenExpected(TokenType.KWDELETE);
		}
		else
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseInsertStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:InsertStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWINSERT)
		{
			ctx.logErrTokenExpected(TokenType.KWINSERT);
		}
		else
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseOpenStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:OpenStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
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
		XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Cursor");
		newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		ctx.ParentStack.Push(newChild2);
		((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
		ctx.ParentStack.Pop();
		ctx.ParentStack.Pop();
	}

	internal static void parseRollbackStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:RollbackStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWROLLBACK)
		{
			ctx.logErrTokenExpected(TokenType.KWROLLBACK);
		}
		else if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWORK)
		{
			ctx.logErrTokenExpected(TokenType.KWWORK);
		}
		else
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseSelectStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:SelectStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		parseSelectStmtHelper(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWORDER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWBY)
		{
			parseOrderByClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.ParentStack.Pop();
	}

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
		parseQuery(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION || (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL))
		{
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
			XmlElement newChild = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Union");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:UnionAll");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild));
			XmlNodeList childNodes = xmlElement.ChildNodes;
			IEnumerator enumerator = childNodes.GetEnumerator();
			while (enumerator.MoveNext())
			{
				XmlElement xmlElement2 = (XmlElement)enumerator.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(deep: true));
			}
			parseQuery(ctx);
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
				XmlElement xmlElement3 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION)
				{
					xmlElement3 = ctx.ParentDoc.CreateElement("ot:Union");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWUNION && ((Token)arrayList[1]).SqlTokenType == TokenType.KWALL)
				{
					xmlElement3 = ctx.ParentDoc.CreateElement("ot:UnionAll");
				}
				XmlElement xmlElement4 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement3.AppendChild(xmlElement4.ParentNode.RemoveChild(xmlElement4));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
				parseQuery(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			}
			ctx.ParentStack.Pop();
		}
		else
		{
			ctx.ParentStack.Pop();
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			IEnumerator enumerator2 = childNodes2.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				XmlElement xmlElement5 = (XmlElement)enumerator2.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5.CloneNode(deep: true));
			}
		}
	}

	internal static void parseQuery(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Query");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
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
				XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:All");
				newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
			}
			else
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDISTINCT)
				{
					ctx.logErrTokenExpected(TokenType.KWDISTINCT);
					return;
				}
				XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:Distinct");
				newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			}
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWTOP)
		{
			parseTopness(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Selection");
		newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
		ctx.ParentStack.Push(newChild4);
		bool flag = true;
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseSelectionField(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
		ctx.ParentStack.Pop();
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINTO)
		{
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWINTO)
			{
				ctx.logErrTokenExpected(TokenType.KWINTO);
				return;
			}
			XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:Into");
			newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
			ctx.ParentStack.Push(newChild5);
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
			parseFromClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWWHERE)
		{
			parseWhereClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWGROUP && ((Token)arrayList[1]).SqlTokenType == TokenType.KWBY)
		{
			parseGroupByClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWHAVING)
		{
			parseHavingClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.ParentStack.Pop();
	}

	internal static void parseUpdateStmt(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:UpdateStmt");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWUPDATE)
		{
			ctx.logErrTokenExpected(TokenType.KWUPDATE);
		}
		else
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseFromClause(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:From");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWFROM)
		{
			ctx.logErrTokenExpected(TokenType.KWFROM);
			return;
		}
		bool flag = true;
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseJoinness(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
		ctx.ParentStack.Pop();
	}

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
		parseTableSpecifier(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN || (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN) || (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN))
		{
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
			XmlElement newChild = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Join");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWINNER && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:InnerJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:LeftJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWLEFT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:LeftOuterJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:RightJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWRIGHT && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:RightOuterJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWCROSS && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:CrossJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:FullJoin");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWFULL && ((Token)arrayList[1]).SqlTokenType == TokenType.KWOUTER && ((Token)arrayList[2]).SqlTokenType == TokenType.KWJOIN)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:FullOuterJoin");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild));
			XmlNodeList childNodes = xmlElement.ChildNodes;
			IEnumerator enumerator = childNodes.GetEnumerator();
			while (enumerator.MoveNext())
			{
				XmlElement xmlElement2 = (XmlElement)enumerator.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(deep: true));
			}
			parseTableSpecifier(ctx);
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
				XmlElement xmlElement4 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement3.AppendChild(xmlElement4.ParentNode.RemoveChild(xmlElement4));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
				parseTableSpecifier(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
			}
			ctx.ParentStack.Pop();
		}
		else
		{
			ctx.ParentStack.Pop();
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			IEnumerator enumerator2 = childNodes2.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				XmlElement xmlElement5 = (XmlElement)enumerator2.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5.CloneNode(deep: true));
			}
		}
	}

	internal static void parseTableSpecifier(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen)
		{
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:DerivedTable");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
			ctx.ParentStack.Push(newChild);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			parseSelectStmt(ctx);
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
				XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Alias");
				newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
				ctx.ParentStack.Push(newChild2);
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
				XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:ColumnAliases");
				newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
				ctx.ParentStack.Push(newChild3);
				bool flag = true;
				do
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
						ctx.logErrTokenExpected(TokenType.Name);
						return;
					}
					XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:ColumnAlias");
					newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
					ctx.ParentStack.Push(newChild4);
					((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
					ctx.ParentStack.Pop();
				}
				while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
					return;
				}
			}
			ctx.ParentStack.Pop();
			return;
		}
		XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:TableOrView");
		newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
		ctx.ParentStack.Push(newChild5);
		bool flag2 = true;
		do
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
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement newChild6 = ctx.ParentDoc.CreateElement("ot:Name");
			newChild6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild6);
			ctx.ParentStack.Push(newChild6);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Dot);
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
			XmlElement newChild7 = ctx.ParentDoc.CreateElement("ot:Alias");
			newChild7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild7);
			ctx.ParentStack.Push(newChild7);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
		}
		ctx.ParentStack.Pop();
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWON)
		{
			parseOnClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWWITH)
		{
			parseWithClause(ctx);
			ctx.errorLogged();
		}
	}

	internal static void parseWithClause(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:With");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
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
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseWithExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
		{
			ctx.logErrTokenExpected(TokenType.RightParen);
		}
		else
		{
			ctx.ParentStack.Pop();
		}
	}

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
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Index");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
			ctx.ParentStack.Push(newChild);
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
			do
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					ctx.TokStr.getNext((Token)arrayList[0]);
				}
				XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Number");
				newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
				ctx.ParentStack.Push(newChild2);
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Number)
				{
					ctx.logErrTokenExpected(TokenType.Number);
					return;
				}
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
			while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
			{
				ctx.logErrTokenExpected(TokenType.RightParen);
			}
			else
			{
				ctx.ParentStack.Pop();
			}
		}
		else
		{
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:WithValue");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			ctx.ParentStack.Push(newChild3);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Name");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseOnClause(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:On");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWON)
		{
			ctx.logErrTokenExpected(TokenType.KWON);
			return;
		}
		parseCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.ParentStack.Pop();
		}
	}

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
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:All");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		}
		XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:GroupBy");
		newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		ctx.ParentStack.Push(newChild2);
		XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:List");
		newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
		ctx.ParentStack.Push(newChild3);
		bool flag = true;
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
		ctx.ParentStack.Pop();
		ctx.ParentStack.Pop();
	}

	internal static void parseHavingClause(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Having");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWHAVING)
		{
			ctx.logErrTokenExpected(TokenType.KWHAVING);
			return;
		}
		parseCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseWhereClause(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Where");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWWHERE)
		{
			ctx.logErrTokenExpected(TokenType.KWWHERE);
			return;
		}
		parseCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.ParentStack.Pop();
		}
	}

	internal static void parseOrderByClause(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:OrderBy");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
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
		XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:List");
		newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		ctx.ParentStack.Push(newChild2);
		bool flag = true;
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType != TokenType.KWASC && ((Token)arrayList[0]).SqlTokenType != TokenType.KWDESC)
			{
				continue;
			}
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWASC)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWASC)
				{
					ctx.logErrTokenExpected(TokenType.KWASC);
					return;
				}
				XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:Asc");
				newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			}
			else
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDESC)
				{
					ctx.logErrTokenExpected(TokenType.KWDESC);
					return;
				}
				XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Desc");
				newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			}
		}
		while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
		ctx.ParentStack.Pop();
		ctx.ParentStack.Pop();
	}

	internal static void parseCondition(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		parseBinBoolCondition(ctx);
		ctx.errorLogged();
	}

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
		parseUnaryBoolCondition(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND || ((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
		{
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			XmlElement newChild = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:And");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Or");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild));
			XmlNodeList childNodes = xmlElement.ChildNodes;
			IEnumerator enumerator = childNodes.GetEnumerator();
			while (enumerator.MoveNext())
			{
				XmlElement xmlElement2 = (XmlElement)enumerator.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(deep: true));
			}
			parseUnaryBoolCondition(ctx);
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
				XmlElement xmlElement3 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.KWAND)
				{
					xmlElement3 = ctx.ParentDoc.CreateElement("ot:And");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWOR)
				{
					xmlElement3 = ctx.ParentDoc.CreateElement("ot:Or");
				}
				XmlElement xmlElement4 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement3.AppendChild(xmlElement4.ParentNode.RemoveChild(xmlElement4));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
				parseUnaryBoolCondition(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
			}
			ctx.ParentStack.Pop();
		}
		else
		{
			ctx.ParentStack.Pop();
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			IEnumerator enumerator2 = childNodes2.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				XmlElement xmlElement5 = (XmlElement)enumerator2.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5.CloneNode(deep: true));
			}
		}
	}

	internal static void parseUnaryBoolCondition(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.KWNOT)
		{
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Not");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
			ctx.ParentStack.Push(newChild);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWNOT)
			{
				ctx.logErrTokenExpected(TokenType.KWNOT);
				return;
			}
			parsePredicate(ctx);
			if (!ctx.errorLogged())
			{
				ctx.ParentStack.Pop();
			}
		}
		else
		{
			parsePredicate(ctx);
			ctx.errorLogged();
		}
	}

	internal static void parsePredicate(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Predicate");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen)
		{
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Paren");
			newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
			ctx.ParentStack.Push(newChild2);
			parseCondition(ctx);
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
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:Exists");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			ctx.ParentStack.Push(newChild3);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			parseSelectStmt(ctx);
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
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Left");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
			parseScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.ParentStack.Pop();
			ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.LessThan || ((Token)arrayList[0]).SqlTokenType == TokenType.GreaterThan || ((Token)arrayList[0]).SqlTokenType == TokenType.LessOrEquals || ((Token)arrayList[0]).SqlTokenType == TokenType.GreaterOrEquals || ((Token)arrayList[0]).SqlTokenType == TokenType.Equals || ((Token)arrayList[0]).SqlTokenType == TokenType.NotEquals || ((Token)arrayList[0]).SqlTokenType == TokenType.NotEquals2)
			{
				XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:Relop");
				newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
				ctx.ParentStack.Push(newChild5);
				ctx.TokStr.peekNext1((Token)arrayList[0]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.LessThan)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LessThan)
					{
						ctx.logErrTokenExpected(TokenType.LessThan);
						return;
					}
					XmlElement newChild6 = ctx.ParentDoc.CreateElement("ot:Lt");
					newChild6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild6);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.GreaterThan)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.GreaterThan)
					{
						ctx.logErrTokenExpected(TokenType.GreaterThan);
						return;
					}
					XmlElement newChild7 = ctx.ParentDoc.CreateElement("ot:Gt");
					newChild7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild7);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.LessOrEquals)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LessOrEquals)
					{
						ctx.logErrTokenExpected(TokenType.LessOrEquals);
						return;
					}
					XmlElement newChild8 = ctx.ParentDoc.CreateElement("ot:LtEq");
					newChild8 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild8);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.GreaterOrEquals)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.GreaterOrEquals)
					{
						ctx.logErrTokenExpected(TokenType.GreaterOrEquals);
						return;
					}
					XmlElement newChild9 = ctx.ParentDoc.CreateElement("ot:GtEq");
					newChild9 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild9);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Equals)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Equals)
					{
						ctx.logErrTokenExpected(TokenType.Equals);
						return;
					}
					XmlElement newChild10 = ctx.ParentDoc.CreateElement("ot:Eq");
					newChild10 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild10);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.NotEquals)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.NotEquals)
					{
						ctx.logErrTokenExpected(TokenType.NotEquals);
						return;
					}
					XmlElement newChild11 = ctx.ParentDoc.CreateElement("ot:Neq");
					newChild11 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild11);
				}
				else
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.NotEquals2)
					{
						ctx.logErrTokenExpected(TokenType.NotEquals2);
						return;
					}
					XmlElement newChild12 = ctx.ParentDoc.CreateElement("ot:Neq");
					newChild12 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild12);
				}
				ctx.ParentStack.Pop();
				XmlElement newChild13 = ctx.ParentDoc.CreateElement("ot:Right");
				newChild13 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild13);
				ctx.ParentStack.Push(newChild13);
				parseScalarExpression(ctx);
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
				XmlElement newChild14 = ctx.ParentDoc.CreateElement("ot:Between");
				newChild14 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild14);
				ctx.ParentStack.Push(newChild14);
				XmlElement newChild15 = ctx.ParentDoc.CreateElement("ot:Lo");
				newChild15 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild15);
				ctx.ParentStack.Push(newChild15);
				parseScalarExpression(ctx);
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
				XmlElement newChild16 = ctx.ParentDoc.CreateElement("ot:Hi");
				newChild16 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild16);
				ctx.ParentStack.Push(newChild16);
				parseScalarExpression(ctx);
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
				XmlElement newChild17 = ctx.ParentDoc.CreateElement("ot:NotBetween");
				newChild17 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild17);
				ctx.ParentStack.Push(newChild17);
				XmlElement newChild18 = ctx.ParentDoc.CreateElement("ot:Lo");
				newChild18 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild18);
				ctx.ParentStack.Push(newChild18);
				parseScalarExpression(ctx);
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
				XmlElement newChild19 = ctx.ParentDoc.CreateElement("ot:Hi");
				newChild19 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild19);
				ctx.ParentStack.Push(newChild19);
				parseScalarExpression(ctx);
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
				XmlElement newChild20 = ctx.ParentDoc.CreateElement("ot:Like");
				newChild20 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild20);
				XmlElement newChild21 = ctx.ParentDoc.CreateElement("ot:Right");
				newChild21 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild21);
				ctx.ParentStack.Push(newChild21);
				parseAtomExpression(ctx);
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
					XmlElement newChild22 = ctx.ParentDoc.CreateElement("ot:Escape");
					newChild22 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild22);
					ctx.ParentStack.Push(newChild22);
					parseAtomExpression(ctx);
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
				XmlElement newChild23 = ctx.ParentDoc.CreateElement("ot:NotLike");
				newChild23 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild23);
				XmlElement newChild24 = ctx.ParentDoc.CreateElement("ot:Right");
				newChild24 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild24);
				ctx.ParentStack.Push(newChild24);
				parseAtomExpression(ctx);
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
					XmlElement newChild25 = ctx.ParentDoc.CreateElement("ot:Escape");
					newChild25 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild25);
					ctx.ParentStack.Push(newChild25);
					parseAtomExpression(ctx);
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
				XmlElement newChild26 = ctx.ParentDoc.CreateElement("ot:IsNull");
				newChild26 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild26);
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
				XmlElement newChild27 = ctx.ParentDoc.CreateElement("ot:IsNotNull");
				newChild27 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild27);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWIN)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWIN)
				{
					ctx.logErrTokenExpected(TokenType.KWIN);
					return;
				}
				XmlElement newChild28 = ctx.ParentDoc.CreateElement("ot:In");
				newChild28 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild28);
				XmlElement newChild29 = ctx.ParentDoc.CreateElement("ot:Right");
				newChild29 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild29);
				ctx.ParentStack.Push(newChild29);
				ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen && ((Token)arrayList[1]).SqlTokenType == TokenType.KWSELECT)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
					{
						ctx.logErrTokenExpected(TokenType.LeftParen);
						return;
					}
					XmlElement newChild30 = ctx.ParentDoc.CreateElement("ot:Subquery");
					newChild30 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild30);
					ctx.ParentStack.Push(newChild30);
					parseSelectStmt(ctx);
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
					XmlElement newChild31 = ctx.ParentDoc.CreateElement("ot:ValueList");
					newChild31 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild31);
					ctx.ParentStack.Push(newChild31);
					bool flag = true;
					do
					{
						if (flag)
						{
							flag = false;
						}
						else
						{
							ctx.TokStr.getNext((Token)arrayList[0]);
						}
						parseAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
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
				XmlElement newChild32 = ctx.ParentDoc.CreateElement("ot:NotIn");
				newChild32 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild32);
				XmlElement newChild33 = ctx.ParentDoc.CreateElement("ot:Right");
				newChild33 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild33);
				ctx.ParentStack.Push(newChild33);
				ctx.TokStr.peekNext2((Token)arrayList[0], (Token)arrayList[1]);
				if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen && ((Token)arrayList[1]).SqlTokenType == TokenType.KWSELECT)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
					{
						ctx.logErrTokenExpected(TokenType.LeftParen);
						return;
					}
					XmlElement newChild34 = ctx.ParentDoc.CreateElement("ot:Subquery");
					newChild34 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild34);
					ctx.ParentStack.Push(newChild34);
					parseSelectStmt(ctx);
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
					XmlElement newChild35 = ctx.ParentDoc.CreateElement("ot:ValueList");
					newChild35 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild35);
					ctx.ParentStack.Push(newChild35);
					bool flag2 = true;
					do
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							ctx.TokStr.getNext((Token)arrayList[0]);
						}
						parseAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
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

	internal static void parseTopness(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Top");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWTOP)
		{
			ctx.logErrTokenExpected(TokenType.KWTOP);
			return;
		}
		XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:N");
		newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		ctx.ParentStack.Push(newChild2);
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
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:Pct");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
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
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:WithTies");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
		}
		ctx.ParentStack.Pop();
	}

	internal static void parseSelectionField(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Field");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		ctx.TokStr.peekNext3((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
		{
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Star)
			{
				ctx.logErrTokenExpected(TokenType.Star);
				return;
			}
			XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Star");
			newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Dot && ((Token)arrayList[2]).SqlTokenType == TokenType.Star)
		{
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:TableStar");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			ctx.ParentStack.Push(newChild3);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:TableName");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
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
			XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:Alias");
			newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
			ctx.ParentStack.Push(newChild5);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
			{
				ctx.logErrTokenExpected(TokenType.Name);
				return;
			}
			XmlElement newChild6 = ctx.ParentDoc.CreateElement("ot:Name");
			newChild6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild6);
			ctx.ParentStack.Push(newChild6);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Equals)
			{
				ctx.logErrTokenExpected(TokenType.Equals);
				return;
			}
			ctx.ParentStack.Pop();
			parseScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.String && ((Token)arrayList[1]).SqlTokenType == TokenType.Equals)
		{
			XmlElement newChild7 = ctx.ParentDoc.CreateElement("ot:Alias2");
			newChild7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild7);
			ctx.ParentStack.Push(newChild7);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.String)
			{
				ctx.logErrTokenExpected(TokenType.String);
				return;
			}
			XmlElement newChild8 = ctx.ParentDoc.CreateElement("ot:Name");
			newChild8 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild8);
			ctx.ParentStack.Push(newChild8);
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Equals)
			{
				ctx.logErrTokenExpected(TokenType.Equals);
				return;
			}
			ctx.ParentStack.Pop();
			parseScalarExpression(ctx);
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
				XmlElement newChild9 = ctx.ParentDoc.CreateElement("ot:IdentityCol");
				newChild9 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild9);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWROWGUIDCOL)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWROWGUIDCOL)
				{
					ctx.logErrTokenExpected(TokenType.KWROWGUIDCOL);
					return;
				}
				XmlElement newChild10 = ctx.ParentDoc.CreateElement("ot:RowGuidCol");
				newChild10 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild10);
			}
			else
			{
				parseScalarExpression(ctx);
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
					XmlElement newChild11 = ctx.ParentDoc.CreateElement("ot:As");
					newChild11 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild11);
				}
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				XmlElement newChild12 = ctx.ParentDoc.CreateElement("ot:Alias");
				newChild12 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild12);
				ctx.ParentStack.Push(newChild12);
				((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
				ctx.ParentStack.Pop();
			}
		}
		ctx.ParentStack.Pop();
	}

	internal static void parseScalarExpression(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		parseAdditiveExpression(ctx);
		ctx.errorLogged();
	}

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
		parseMultiplicativeExpression(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus || ((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
		{
			ctx.ParentStack.Pop();
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			XmlElement newChild = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Plus");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Minus");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild));
			XmlNodeList childNodes = xmlElement.ChildNodes;
			IEnumerator enumerator = childNodes.GetEnumerator();
			while (enumerator.MoveNext())
			{
				XmlElement xmlElement2 = (XmlElement)enumerator.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(deep: true));
			}
			parseMultiplicativeExpression(ctx);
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
				XmlElement xmlElement3 = null;
				if (((Token)arrayList[0]).SqlTokenType == TokenType.Plus)
				{
					xmlElement3 = ctx.ParentDoc.CreateElement("ot:Plus");
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
				{
					xmlElement3 = ctx.ParentDoc.CreateElement("ot:Minus");
				}
				XmlElement xmlElement4 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement3.AppendChild(xmlElement4.ParentNode.RemoveChild(xmlElement4));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
				parseMultiplicativeExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
			}
			ctx.ParentStack.Pop();
		}
		else
		{
			ctx.ParentStack.Pop();
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			IEnumerator enumerator2 = childNodes2.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				XmlElement xmlElement5 = (XmlElement)enumerator2.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5.CloneNode(deep: true));
			}
		}
	}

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
		parseBasicExpression(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		ctx.TokStr.peekNext1((Token)arrayList[0]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.Star || ((Token)arrayList[0]).SqlTokenType == TokenType.Slash || ((Token)arrayList[0]).SqlTokenType == TokenType.Modulo || ((Token)arrayList[0]).SqlTokenType == TokenType.And || ((Token)arrayList[0]).SqlTokenType == TokenType.Or || ((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
		{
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
			XmlElement newChild = null;
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Star)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Mult");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Slash)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Div");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Modulo)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:Modulo");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.And)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:OpAnd");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Or)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:OpOr");
			}
			else if (((Token)arrayList[0]).SqlTokenType == TokenType.Exclude)
			{
				newChild = ctx.ParentDoc.CreateElement("ot:OpExclude");
			}
			ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild));
			XmlNodeList childNodes = xmlElement.ChildNodes;
			IEnumerator enumerator = childNodes.GetEnumerator();
			while (enumerator.MoveNext())
			{
				XmlElement xmlElement2 = (XmlElement)enumerator.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement2.CloneNode(deep: true));
			}
			parseBasicExpression(ctx);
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
				XmlElement xmlElement4 = (XmlElement)ctx.ParentStack.Peek();
				ctx.ParentStack.Pop();
				xmlElement3.AppendChild(xmlElement4.ParentNode.RemoveChild(xmlElement4));
				ctx.ParentStack.Push(((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement3));
				parseBasicExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.TokStr.peekNext1((Token)arrayList[0]);
			}
			ctx.ParentStack.Pop();
		}
		else
		{
			ctx.ParentStack.Pop();
			XmlNodeList childNodes2 = xmlElement.ChildNodes;
			IEnumerator enumerator2 = childNodes2.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				XmlElement xmlElement5 = (XmlElement)enumerator2.Current;
				((XmlElement)ctx.ParentStack.Peek()).AppendChild(xmlElement5.CloneNode(deep: true));
			}
		}
	}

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
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:UnaryPlus");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
			ctx.ParentStack.Push(newChild);
			parseScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.ParentStack.Pop();
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.Minus)
		{
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Minus)
			{
				ctx.logErrTokenExpected(TokenType.Minus);
				return;
			}
			XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:UnaryMinus");
			newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
			ctx.ParentStack.Push(newChild2);
			parseScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.ParentStack.Pop();
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.UnaryNot)
		{
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.UnaryNot)
			{
				ctx.logErrTokenExpected(TokenType.UnaryNot);
				return;
			}
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:UnaryNot");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			ctx.ParentStack.Push(newChild3);
			parseScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.ParentStack.Pop();
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.LeftParen)
		{
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.LeftParen)
			{
				ctx.logErrTokenExpected(TokenType.LeftParen);
				return;
			}
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Paren");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
			parseScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.ParentStack.Pop();
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
				{
					ctx.logErrTokenExpected(TokenType.RightParen);
				}
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.AtSign || ((Token)arrayList[0]).SqlTokenType == TokenType.String || ((Token)arrayList[0]).SqlTokenType == TokenType.Number || ((Token)arrayList[0]).SqlTokenType == TokenType.KWUSER)
		{
			parseAtomExpression(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.LeftParen)
		{
			parseFunctionRef(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else
		{
			parseColumnRef(ctx);
			ctx.errorLogged();
		}
	}

	internal static void parseAtomExpression(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		bool flag = true;
		do
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ctx.TokStr.getNext((Token)arrayList[0]);
			}
			parseAtom(ctx);
		}
		while (!ctx.errorLogged() && ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Plus);
	}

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
			XmlElement newChild = ctx.ParentDoc.CreateElement("ot:Param");
			newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
			ctx.ParentStack.Push(newChild);
			ctx.TokStr.peekNext1((Token)arrayList[0]);
			if (((Token)arrayList[0]).SqlTokenType == TokenType.Name)
			{
				if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
				{
					ctx.logErrTokenExpected(TokenType.Name);
					return;
				}
				XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Name");
				newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
				ctx.ParentStack.Push(newChild2);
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
				XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:Unnamed");
				newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			}
			ctx.ParentStack.Pop();
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.String)
		{
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Literal");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.String)
			{
				ctx.logErrTokenExpected(TokenType.String);
				return;
			}
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
		}
		else if (((Token)arrayList[0]).SqlTokenType == TokenType.Number)
		{
			XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:Number");
			newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
			ctx.ParentStack.Push(newChild5);
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Number)
			{
				ctx.logErrTokenExpected(TokenType.Number);
				return;
			}
			((XmlElement)ctx.ParentStack.Peek()).InnerText = ((Token)arrayList[0]).Text.ProperSubstring();
			ctx.ParentStack.Pop();
		}
		else if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWUSER)
		{
			ctx.logErrTokenExpected(TokenType.KWUSER);
		}
		else
		{
			XmlElement newChild6 = ctx.ParentDoc.CreateElement("ot:User");
			newChild6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild6);
		}
	}

	internal static void parseFunctionRef(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:FunctionRef");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.Name)
		{
			ctx.logErrTokenExpected(TokenType.Name);
			return;
		}
		XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Name");
		newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
		ctx.ParentStack.Push(newChild2);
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
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:NoArgs");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
		}
		else
		{
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Args");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
			bool flag = true;
			do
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
						ctx.logErrTokenExpected(TokenType.Star);
						return;
					}
					XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:Star");
					newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWDISTINCT)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWDISTINCT)
					{
						ctx.logErrTokenExpected(TokenType.KWDISTINCT);
						return;
					}
					XmlElement newChild6 = ctx.ParentDoc.CreateElement("ot:Distinct");
					newChild6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild6);
					parseColumnRef(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				else if (((Token)arrayList[0]).SqlTokenType == TokenType.KWALL)
				{
					if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.KWALL)
					{
						ctx.logErrTokenExpected(TokenType.KWALL);
						return;
					}
					XmlElement newChild7 = ctx.ParentDoc.CreateElement("ot:All");
					newChild7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild7);
					parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				else
				{
					parseScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
			}
			while (ctx.TokStr.peekNext1((Token)arrayList[0]) == TokenType.Comma);
			ctx.ParentStack.Pop();
			if (ctx.TokStr.getNext((Token)arrayList[0]) != TokenType.RightParen)
			{
				ctx.logErrTokenExpected(TokenType.RightParen);
				return;
			}
		}
		ctx.ParentStack.Pop();
	}

	internal static void parseColumnRef(ParseContext ctx)
	{
		ArrayList arrayList = new ArrayList();
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new Token());
		}
		XmlElement newChild = ctx.ParentDoc.CreateElement("ot:ColumnRef");
		newChild = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild);
		ctx.ParentStack.Push(newChild);
		ctx.TokStr.peekNext5((Token)arrayList[0], (Token)arrayList[1], (Token)arrayList[2], (Token)arrayList[3], (Token)arrayList[4]);
		if (((Token)arrayList[0]).SqlTokenType == TokenType.Name && ((Token)arrayList[1]).SqlTokenType == TokenType.Dot && ((Token)arrayList[2]).SqlTokenType == TokenType.Name && ((Token)arrayList[3]).SqlTokenType == TokenType.Dot && ((Token)arrayList[4]).SqlTokenType == TokenType.Name)
		{
			XmlElement newChild2 = ctx.ParentDoc.CreateElement("ot:Db");
			newChild2 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild2);
			ctx.ParentStack.Push(newChild2);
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
			XmlElement newChild3 = ctx.ParentDoc.CreateElement("ot:Table");
			newChild3 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild3);
			ctx.ParentStack.Push(newChild3);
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
			XmlElement newChild4 = ctx.ParentDoc.CreateElement("ot:Column");
			newChild4 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild4);
			ctx.ParentStack.Push(newChild4);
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
			XmlElement newChild5 = ctx.ParentDoc.CreateElement("ot:Table");
			newChild5 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild5);
			ctx.ParentStack.Push(newChild5);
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
			XmlElement newChild6 = ctx.ParentDoc.CreateElement("ot:Column");
			newChild6 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild6);
			ctx.ParentStack.Push(newChild6);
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
			XmlElement newChild7 = ctx.ParentDoc.CreateElement("ot:Table");
			newChild7 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild7);
			ctx.ParentStack.Push(newChild7);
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
			XmlElement newChild8 = ctx.ParentDoc.CreateElement("ot:IdentityCol");
			newChild8 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild8);
		}
		else
		{
			XmlElement newChild9 = ctx.ParentDoc.CreateElement("ot:Column");
			newChild9 = (XmlElement)((XmlElement)ctx.ParentStack.Peek()).AppendChild(newChild9);
			ctx.ParentStack.Push(newChild9);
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
