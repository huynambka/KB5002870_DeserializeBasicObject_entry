using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class SQLPWriter
{
	internal static void writeSqlList(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:SqlList")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:SqlList");
			return;
		}
		ctx.pushCurNode();
		do
		{
			writeSqlStmt(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Semicolon);
			}
		}
		while (!ctx.incrdToEnd());
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeSqlStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name == "ot:CloseStmt")
		{
			writeCloseStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:CommitStmt")
		{
			writeCommitStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:DeleteStmt")
		{
			writeDeleteStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:InsertStmt")
		{
			writeInsertStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:OpenStmt")
		{
			writeOpenStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:RollbackStmt")
		{
			writeRollbackStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:SQLAt")
		{
			ctx.writeToken(TokenType.KWSELECT);
			ctx.writeToken(TokenType.SQLAt);
			if (ctx.getCurNode().Name != "ot:SQLAt")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:SQLAt");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:Union" || ctx.getCurNode().Name == "ot:UnionAll" || ctx.getCurNode().Name == "ot:SelectStmt")
		{
			writeSelectStmt(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else
		{
			writeUpdateStmt(ctx);
			ctx.errorLogged();
		}
	}

	internal static void writeCloseStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:CloseStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:CloseStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWCLOSE);
		ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
		ctx.incrCurNode();
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeCommitStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:CommitStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:CommitStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWCOMMIT);
		ctx.writeToken(TokenType.KWWORK);
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeDeleteStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:DeleteStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:DeleteStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWDELETE);
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeInsertStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:InsertStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:InsertStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWINSERT);
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeOpenStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:OpenStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:OpenStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWOPEN);
		ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
		ctx.incrCurNode();
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeRollbackStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:RollbackStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:RollbackStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWROLLBACK);
		ctx.writeToken(TokenType.KWWORK);
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeSelectStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:SelectStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:SelectStmt");
			return;
		}
		ctx.pushCurNode();
		writeSelectStmtHelper(ctx);
		if (ctx.errorLogged())
		{
			return;
		}
		if (ctx.getCurNode().Name == "ot:OrderBy")
		{
			writeOrderByClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeSelectStmtHelper(WriteContext ctx)
	{
		if (!(ctx.getCurNode().Name == "ot:Union") && !(ctx.getCurNode().Name == "ot:UnionAll"))
		{
			writeQuery(ctx);
			if (!ctx.errorLogged())
			{
			}
			return;
		}
		ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
		writeSelectStmtHelper(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			if (ctx.getCurNode().Name == "ot:Union")
			{
				ctx.writeToken(TokenType.KWUNION);
			}
			else if (ctx.getCurNode().Name == "ot:UnionAll")
			{
				ctx.writeToken(TokenType.KWUNION);
				ctx.writeToken(TokenType.KWALL);
			}
			ctx.push((XmlElement)ctx.getCurNode().ChildNodes[1]);
			writeSelectStmtHelper(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
	}

	internal static void writeQuery(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:Query")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Query");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWSELECT);
		if (ctx.getCurNode().Name == "ot:All" || ctx.getCurNode().Name == "ot:Distinct")
		{
			if (ctx.getCurNode().Name == "ot:All")
			{
				ctx.writeToken(TokenType.KWALL);
				if (ctx.getCurNode().Name != "ot:All")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:All");
					return;
				}
				ctx.incrCurNode();
			}
			else
			{
				ctx.writeToken(TokenType.KWDISTINCT);
				if (ctx.getCurNode().Name != "ot:Distinct")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Distinct");
					return;
				}
				ctx.incrCurNode();
			}
		}
		if (ctx.getCurNode().Name == "ot:Top")
		{
			writeTopness(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		if (ctx.getCurNode().Name != "ot:Selection")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Selection");
			return;
		}
		ctx.pushCurNode();
		do
		{
			writeSelectionField(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Comma);
			}
		}
		while (!ctx.incrdToEnd());
		ctx.pop();
		ctx.incrCurNode();
		if (ctx.getCurNode().Name == "ot:Into")
		{
			ctx.writeToken(TokenType.KWINTO);
			if (ctx.getCurNode().Name != "ot:Into")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Into");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		if (ctx.getCurNode().Name == "ot:From")
		{
			writeFromClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		if (ctx.getCurNode().Name == "ot:Where")
		{
			writeWhereClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		if (ctx.getCurNode().Name == "ot:GroupBy")
		{
			writeGroupByClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		if (ctx.getCurNode().Name == "ot:Having")
		{
			writeHavingClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeUpdateStmt(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:UpdateStmt")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:UpdateStmt");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWUPDATE);
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeFromClause(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:From")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:From");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWFROM);
		do
		{
			writeJoinness(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Comma);
			}
		}
		while (!ctx.incrdToEnd());
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeJoinness(WriteContext ctx)
	{
		if (!(ctx.getCurNode().Name == "ot:Join") && !(ctx.getCurNode().Name == "ot:InnerJoin") && !(ctx.getCurNode().Name == "ot:LeftJoin") && !(ctx.getCurNode().Name == "ot:LeftOuterJoin") && !(ctx.getCurNode().Name == "ot:RightJoin") && !(ctx.getCurNode().Name == "ot:RightOuterJoin") && !(ctx.getCurNode().Name == "ot:CrossJoin") && !(ctx.getCurNode().Name == "ot:FullJoin") && !(ctx.getCurNode().Name == "ot:FullOuterJoin"))
		{
			writeTableSpecifier(ctx);
			if (!ctx.errorLogged())
			{
			}
			return;
		}
		ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
		writeJoinness(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			if (ctx.getCurNode().Name == "ot:Join")
			{
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:InnerJoin")
			{
				ctx.writeToken(TokenType.KWINNER);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:LeftJoin")
			{
				ctx.writeToken(TokenType.KWLEFT);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:LeftOuterJoin")
			{
				ctx.writeToken(TokenType.KWLEFT);
				ctx.writeToken(TokenType.KWOUTER);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:RightJoin")
			{
				ctx.writeToken(TokenType.KWRIGHT);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:RightOuterJoin")
			{
				ctx.writeToken(TokenType.KWRIGHT);
				ctx.writeToken(TokenType.KWOUTER);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:CrossJoin")
			{
				ctx.writeToken(TokenType.KWCROSS);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:FullJoin")
			{
				ctx.writeToken(TokenType.KWFULL);
				ctx.writeToken(TokenType.KWJOIN);
			}
			else if (ctx.getCurNode().Name == "ot:FullOuterJoin")
			{
				ctx.writeToken(TokenType.KWFULL);
				ctx.writeToken(TokenType.KWOUTER);
				ctx.writeToken(TokenType.KWJOIN);
			}
			ctx.push((XmlElement)ctx.getCurNode().ChildNodes[1]);
			writeJoinness(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
	}

	internal static void writeTableSpecifier(WriteContext ctx)
	{
		if (ctx.getCurNode().Name == "ot:DerivedTable")
		{
			if (ctx.getCurNode().Name != "ot:DerivedTable")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:DerivedTable");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.LeftParen);
			writeSelectStmt(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.writeToken(TokenType.RightParen);
			if (ctx.getCurNode().Name == "ot:Alias")
			{
				ctx.writeToken(TokenType.KWAS);
				ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
				ctx.incrCurNode();
			}
			if (ctx.getCurNode().Name == "ot:ColumnAliases")
			{
				ctx.writeToken(TokenType.LeftParen);
				if (ctx.getCurNode().Name != "ot:ColumnAliases")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:ColumnAliases");
					return;
				}
				ctx.pushCurNode();
				do
				{
					ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
					ctx.incrCurNode();
					if (!ctx.incrdToEnd())
					{
						ctx.writeToken(TokenType.Comma);
					}
				}
				while (!ctx.incrdToEnd());
				ctx.pop();
				ctx.incrCurNode();
				ctx.writeToken(TokenType.RightParen);
			}
			ctx.pop();
			ctx.incrCurNode();
			return;
		}
		if (ctx.getCurNode().Name != "ot:TableOrView")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:TableOrView");
			return;
		}
		ctx.pushCurNode();
		do
		{
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Dot);
			}
		}
		while (!ctx.incrdToEnd());
		if (ctx.getCurNode().Name == "ot:Alias")
		{
			ctx.writeToken(TokenType.KWAS);
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
		}
		ctx.pop();
		ctx.incrCurNode();
		if (ctx.getCurNode().Name == "ot:On")
		{
			writeOnClause(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		if (ctx.getCurNode().Name == "ot:With")
		{
			writeWithClause(ctx);
			ctx.errorLogged();
		}
	}

	internal static void writeWithClause(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:With")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:With");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWWITH);
		ctx.writeToken(TokenType.LeftParen);
		do
		{
			writeWithExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Comma);
			}
		}
		while (!ctx.incrdToEnd());
		ctx.writeToken(TokenType.RightParen);
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeWithExpression(WriteContext ctx)
	{
		if (ctx.getCurNode().Name == "ot:Index")
		{
			if (ctx.getCurNode().Name != "ot:Index")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Index");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWINDEX);
			ctx.writeToken(TokenType.LeftParen);
			do
			{
				if (ctx.getCurNode().Name != "ot:Number")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Number");
					return;
				}
				ctx.pushCurNode();
				ctx.writeValuedToken(TokenType.Number, ctx.getCurNode().InnerText);
				ctx.incrCurNode();
				ctx.pop();
				ctx.incrCurNode();
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
			}
			while (!ctx.incrdToEnd());
			ctx.writeToken(TokenType.RightParen);
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name != "ot:WithValue")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:WithValue");
		}
		else
		{
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
	}

	internal static void writeOnClause(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:On")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:On");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWON);
		writeCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			ctx.incrCurNode();
		}
	}

	internal static void writeGroupByClause(WriteContext ctx)
	{
		ctx.writeToken(TokenType.KWGROUP);
		ctx.writeToken(TokenType.KWBY);
		if (ctx.getCurNode().Name == "ot:All")
		{
			ctx.writeToken(TokenType.KWALL);
			if (ctx.getCurNode().Name != "ot:All")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:All");
				return;
			}
			ctx.incrCurNode();
		}
		if (ctx.getCurNode().Name != "ot:GroupBy")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:GroupBy");
			return;
		}
		ctx.pushCurNode();
		if (ctx.getCurNode().Name != "ot:List")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:List");
			return;
		}
		ctx.pushCurNode();
		do
		{
			writeScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Comma);
			}
		}
		while (!ctx.incrdToEnd());
		ctx.pop();
		ctx.incrCurNode();
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeHavingClause(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:Having")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Having");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWHAVING);
		writeCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			ctx.incrCurNode();
		}
	}

	internal static void writeWhereClause(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:Where")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Where");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWWHERE);
		writeCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			ctx.incrCurNode();
		}
	}

	internal static void writeOrderByClause(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:OrderBy")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:OrderBy");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWORDER);
		ctx.writeToken(TokenType.KWBY);
		if (ctx.getCurNode().Name != "ot:List")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:List");
			return;
		}
		ctx.pushCurNode();
		do
		{
			writeScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (ctx.getCurNode().Name == "ot:Asc" || ctx.getCurNode().Name == "ot:Desc")
			{
				if (ctx.getCurNode().Name == "ot:Asc")
				{
					ctx.writeToken(TokenType.KWASC);
					if (ctx.getCurNode().Name != "ot:Asc")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Asc");
						return;
					}
					ctx.incrCurNode();
				}
				else
				{
					ctx.writeToken(TokenType.KWDESC);
					if (ctx.getCurNode().Name != "ot:Desc")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Desc");
						return;
					}
					ctx.incrCurNode();
				}
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Comma);
			}
		}
		while (!ctx.incrdToEnd());
		ctx.pop();
		ctx.incrCurNode();
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeCondition(WriteContext ctx)
	{
		writeBinBoolCondition(ctx);
		ctx.errorLogged();
	}

	internal static void writeBinBoolCondition(WriteContext ctx)
	{
		if (!(ctx.getCurNode().Name == "ot:And") && !(ctx.getCurNode().Name == "ot:Or"))
		{
			writeUnaryBoolCondition(ctx);
			if (!ctx.errorLogged())
			{
			}
			return;
		}
		ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
		writeBinBoolCondition(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			if (ctx.getCurNode().Name == "ot:And")
			{
				ctx.writeToken(TokenType.KWAND);
			}
			else if (ctx.getCurNode().Name == "ot:Or")
			{
				ctx.writeToken(TokenType.KWOR);
			}
			ctx.push((XmlElement)ctx.getCurNode().ChildNodes[1]);
			writeBinBoolCondition(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
	}

	internal static void writeUnaryBoolCondition(WriteContext ctx)
	{
		if (ctx.getCurNode().Name == "ot:Not")
		{
			if (ctx.getCurNode().Name != "ot:Not")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Not");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWNOT);
			writePredicate(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
		else
		{
			writePredicate(ctx);
			ctx.errorLogged();
		}
	}

	internal static void writePredicate(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:Predicate")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Predicate");
			return;
		}
		ctx.pushCurNode();
		if (ctx.getCurNode().Name == "ot:Paren")
		{
			ctx.writeToken(TokenType.LeftParen);
			if (ctx.getCurNode().Name != "ot:Paren")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Paren");
				return;
			}
			ctx.pushCurNode();
			writeCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.pop();
			ctx.incrCurNode();
			ctx.writeToken(TokenType.RightParen);
		}
		else if (ctx.getCurNode().Name == "ot:Exists")
		{
			ctx.writeToken(TokenType.KWEXISTS);
			if (ctx.getCurNode().Name != "ot:Exists")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Exists");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.LeftParen);
			writeSelectStmt(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.writeToken(TokenType.RightParen);
			ctx.pop();
			ctx.incrCurNode();
		}
		else
		{
			if (ctx.getCurNode().Name != "ot:Left")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Left");
				return;
			}
			ctx.pushCurNode();
			writeScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.pop();
			ctx.incrCurNode();
			if (ctx.getCurNode().Name == "ot:Relop")
			{
				if (ctx.getCurNode().Name != "ot:Relop")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Relop");
					return;
				}
				ctx.pushCurNode();
				if (ctx.getCurNode().Name == "ot:Lt")
				{
					ctx.writeToken(TokenType.LessThan);
					if (ctx.getCurNode().Name != "ot:Lt")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Lt");
						return;
					}
					ctx.incrCurNode();
				}
				else if (ctx.getCurNode().Name == "ot:Gt")
				{
					ctx.writeToken(TokenType.GreaterThan);
					if (ctx.getCurNode().Name != "ot:Gt")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Gt");
						return;
					}
					ctx.incrCurNode();
				}
				else if (ctx.getCurNode().Name == "ot:LtEq")
				{
					ctx.writeToken(TokenType.LessOrEquals);
					if (ctx.getCurNode().Name != "ot:LtEq")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:LtEq");
						return;
					}
					ctx.incrCurNode();
				}
				else if (ctx.getCurNode().Name == "ot:GtEq")
				{
					ctx.writeToken(TokenType.GreaterOrEquals);
					if (ctx.getCurNode().Name != "ot:GtEq")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:GtEq");
						return;
					}
					ctx.incrCurNode();
				}
				else if (ctx.getCurNode().Name == "ot:Eq")
				{
					ctx.writeToken(TokenType.Equals);
					if (ctx.getCurNode().Name != "ot:Eq")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Eq");
						return;
					}
					ctx.incrCurNode();
				}
				else if (ctx.getCurNode().Name == "ot:Neq")
				{
					ctx.writeToken(TokenType.NotEquals);
					if (ctx.getCurNode().Name != "ot:Neq")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Neq");
						return;
					}
					ctx.incrCurNode();
				}
				else
				{
					ctx.writeToken(TokenType.NotEquals2);
					if (ctx.getCurNode().Name != "ot:Neq")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Neq");
						return;
					}
					ctx.incrCurNode();
				}
				ctx.pop();
				ctx.incrCurNode();
				if (ctx.getCurNode().Name != "ot:Right")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Right");
					return;
				}
				ctx.pushCurNode();
				writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
			}
			else if (ctx.getCurNode().Name == "ot:Between")
			{
				ctx.writeToken(TokenType.KWBETWEEN);
				if (ctx.getCurNode().Name != "ot:Between")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Between");
					return;
				}
				ctx.pushCurNode();
				if (ctx.getCurNode().Name != "ot:Lo")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Lo");
					return;
				}
				ctx.pushCurNode();
				writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				ctx.writeToken(TokenType.KWAND);
				if (ctx.getCurNode().Name != "ot:Hi")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Hi");
					return;
				}
				ctx.pushCurNode();
				writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				ctx.pop();
				ctx.incrCurNode();
			}
			else if (ctx.getCurNode().Name == "ot:NotBetween")
			{
				ctx.writeToken(TokenType.KWNOT);
				ctx.writeToken(TokenType.KWBETWEEN);
				if (ctx.getCurNode().Name != "ot:NotBetween")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:NotBetween");
					return;
				}
				ctx.pushCurNode();
				if (ctx.getCurNode().Name != "ot:Lo")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Lo");
					return;
				}
				ctx.pushCurNode();
				writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				ctx.writeToken(TokenType.KWAND);
				if (ctx.getCurNode().Name != "ot:Hi")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Hi");
					return;
				}
				ctx.pushCurNode();
				writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				ctx.pop();
				ctx.incrCurNode();
			}
			else if (ctx.getCurNode().Name == "ot:Like")
			{
				ctx.writeToken(TokenType.KWLIKE);
				if (ctx.getCurNode().Name != "ot:Like")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Like");
					return;
				}
				ctx.incrCurNode();
				if (ctx.getCurNode().Name != "ot:Right")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Right");
					return;
				}
				ctx.pushCurNode();
				writeAtomExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				if (ctx.getCurNode().Name == "ot:Escape")
				{
					ctx.writeToken(TokenType.KWESCAPE);
					if (ctx.getCurNode().Name != "ot:Escape")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Escape");
						return;
					}
					ctx.pushCurNode();
					writeAtomExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.pop();
					ctx.incrCurNode();
				}
			}
			else if (ctx.getCurNode().Name == "ot:NotLike")
			{
				ctx.writeToken(TokenType.KWNOT);
				ctx.writeToken(TokenType.KWLIKE);
				if (ctx.getCurNode().Name != "ot:NotLike")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:NotLike");
					return;
				}
				ctx.incrCurNode();
				if (ctx.getCurNode().Name != "ot:Right")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Right");
					return;
				}
				ctx.pushCurNode();
				writeAtomExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				if (ctx.getCurNode().Name == "ot:Escape")
				{
					ctx.writeToken(TokenType.KWESCAPE);
					if (ctx.getCurNode().Name != "ot:Escape")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Escape");
						return;
					}
					ctx.pushCurNode();
					writeAtomExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.pop();
					ctx.incrCurNode();
				}
			}
			else if (ctx.getCurNode().Name == "ot:IsNull")
			{
				ctx.writeToken(TokenType.KWIS);
				ctx.writeToken(TokenType.KWNULL);
				if (ctx.getCurNode().Name != "ot:IsNull")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:IsNull");
					return;
				}
				ctx.incrCurNode();
			}
			else if (ctx.getCurNode().Name == "ot:IsNotNull")
			{
				ctx.writeToken(TokenType.KWIS);
				ctx.writeToken(TokenType.KWNOT);
				ctx.writeToken(TokenType.KWNULL);
				if (ctx.getCurNode().Name != "ot:IsNotNull")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:IsNotNull");
					return;
				}
				ctx.incrCurNode();
			}
			else if (ctx.getCurNode().Name == "ot:In")
			{
				ctx.writeToken(TokenType.KWIN);
				if (ctx.getCurNode().Name != "ot:In")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:In");
					return;
				}
				ctx.incrCurNode();
				if (ctx.getCurNode().Name != "ot:Right")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Right");
					return;
				}
				ctx.pushCurNode();
				if (ctx.getCurNode().Name == "ot:Subquery")
				{
					ctx.writeToken(TokenType.LeftParen);
					if (ctx.getCurNode().Name != "ot:Subquery")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Subquery");
						return;
					}
					ctx.pushCurNode();
					writeSelectStmt(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.pop();
					ctx.incrCurNode();
					ctx.writeToken(TokenType.RightParen);
				}
				else
				{
					ctx.writeToken(TokenType.LeftParen);
					if (ctx.getCurNode().Name != "ot:ValueList")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:ValueList");
						return;
					}
					ctx.pushCurNode();
					do
					{
						writeAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						if (!ctx.incrdToEnd())
						{
							ctx.writeToken(TokenType.Comma);
						}
					}
					while (!ctx.incrdToEnd());
					ctx.pop();
					ctx.incrCurNode();
					ctx.writeToken(TokenType.RightParen);
				}
				ctx.pop();
				ctx.incrCurNode();
			}
			else
			{
				ctx.writeToken(TokenType.KWNOT);
				ctx.writeToken(TokenType.KWIN);
				if (ctx.getCurNode().Name != "ot:NotIn")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:NotIn");
					return;
				}
				ctx.incrCurNode();
				if (ctx.getCurNode().Name != "ot:Right")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Right");
					return;
				}
				ctx.pushCurNode();
				if (ctx.getCurNode().Name == "ot:Subquery")
				{
					ctx.writeToken(TokenType.LeftParen);
					if (ctx.getCurNode().Name != "ot:Subquery")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Subquery");
						return;
					}
					ctx.pushCurNode();
					writeSelectStmt(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
					ctx.pop();
					ctx.incrCurNode();
					ctx.writeToken(TokenType.RightParen);
				}
				else
				{
					ctx.writeToken(TokenType.LeftParen);
					if (ctx.getCurNode().Name != "ot:ValueList")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:ValueList");
						return;
					}
					ctx.pushCurNode();
					do
					{
						writeAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
						if (!ctx.incrdToEnd())
						{
							ctx.writeToken(TokenType.Comma);
						}
					}
					while (!ctx.incrdToEnd());
					ctx.pop();
					ctx.incrCurNode();
					ctx.writeToken(TokenType.RightParen);
				}
				ctx.pop();
				ctx.incrCurNode();
			}
		}
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeTopness(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:Top")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Top");
			return;
		}
		ctx.pushCurNode();
		ctx.writeToken(TokenType.KWTOP);
		if (ctx.getCurNode().Name != "ot:N")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:N");
			return;
		}
		ctx.pushCurNode();
		ctx.writeValuedToken(TokenType.Number, ctx.getCurNode().InnerText);
		ctx.incrCurNode();
		ctx.pop();
		ctx.incrCurNode();
		if (ctx.getCurNode().Name == "ot:Pct")
		{
			ctx.writeToken(TokenType.KWPERCENT);
			if (ctx.getCurNode().Name != "ot:Pct")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Pct");
				return;
			}
			ctx.incrCurNode();
		}
		if (ctx.getCurNode().Name == "ot:WithTies")
		{
			ctx.writeToken(TokenType.KWWITH);
			ctx.writeToken(TokenType.KWTIES);
			if (ctx.getCurNode().Name != "ot:WithTies")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:WithTies");
				return;
			}
			ctx.incrCurNode();
		}
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeSelectionField(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:Field")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:Field");
			return;
		}
		ctx.pushCurNode();
		if (ctx.getCurNode().Name == "ot:Star")
		{
			ctx.writeToken(TokenType.Star);
			if (ctx.getCurNode().Name != "ot:Star")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Star");
				return;
			}
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:TableStar")
		{
			if (ctx.getCurNode().Name != "ot:TableStar")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:TableStar");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Dot);
			ctx.writeToken(TokenType.Star);
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:Alias")
		{
			if (ctx.getCurNode().Name != "ot:Alias")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Alias");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Equals);
			ctx.pop();
			ctx.incrCurNode();
			writeScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		else if (ctx.getCurNode().Name == "ot:Alias2")
		{
			if (ctx.getCurNode().Name != "ot:Alias2")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Alias2");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.String, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Equals);
			ctx.pop();
			ctx.incrCurNode();
			writeScalarExpression(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
		}
		else
		{
			if (ctx.getCurNode().Name == "ot:IdentityCol")
			{
				ctx.writeToken(TokenType.KWIDENTITYCOL);
				if (ctx.getCurNode().Name != "ot:IdentityCol")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:IdentityCol");
					return;
				}
				ctx.incrCurNode();
			}
			else if (ctx.getCurNode().Name == "ot:RowGuidCol")
			{
				ctx.writeToken(TokenType.KWROWGUIDCOL);
				if (ctx.getCurNode().Name != "ot:RowGuidCol")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:RowGuidCol");
					return;
				}
				ctx.incrCurNode();
			}
			else
			{
				writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			if (ctx.getCurNode().Name == "ot:As" || ctx.getCurNode().Name == "ot:Alias")
			{
				if (ctx.getCurNode().Name == "ot:As")
				{
					ctx.writeToken(TokenType.KWAS);
					if (ctx.getCurNode().Name != "ot:As")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:As");
						return;
					}
					ctx.incrCurNode();
				}
				ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
				ctx.incrCurNode();
			}
		}
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeScalarExpression(WriteContext ctx)
	{
		writeAdditiveExpression(ctx);
		ctx.errorLogged();
	}

	internal static void writeAdditiveExpression(WriteContext ctx)
	{
		if (!(ctx.getCurNode().Name == "ot:Plus") && !(ctx.getCurNode().Name == "ot:Minus"))
		{
			writeMultiplicativeExpression(ctx);
			if (!ctx.errorLogged())
			{
			}
			return;
		}
		ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
		writeAdditiveExpression(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			if (ctx.getCurNode().Name == "ot:Plus")
			{
				ctx.writeToken(TokenType.Plus);
			}
			else if (ctx.getCurNode().Name == "ot:Minus")
			{
				ctx.writeToken(TokenType.Minus);
			}
			ctx.push((XmlElement)ctx.getCurNode().ChildNodes[1]);
			writeAdditiveExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
	}

	internal static void writeMultiplicativeExpression(WriteContext ctx)
	{
		if (!(ctx.getCurNode().Name == "ot:Mult") && !(ctx.getCurNode().Name == "ot:Div") && !(ctx.getCurNode().Name == "ot:Modulo") && !(ctx.getCurNode().Name == "ot:OpAnd") && !(ctx.getCurNode().Name == "ot:OpOr") && !(ctx.getCurNode().Name == "ot:OpExclude"))
		{
			writeBasicExpression(ctx);
			if (!ctx.errorLogged())
			{
			}
			return;
		}
		ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
		writeMultiplicativeExpression(ctx);
		if (!ctx.errorLogged())
		{
			ctx.pop();
			if (ctx.getCurNode().Name == "ot:Mult")
			{
				ctx.writeToken(TokenType.Star);
			}
			else if (ctx.getCurNode().Name == "ot:Div")
			{
				ctx.writeToken(TokenType.Slash);
			}
			else if (ctx.getCurNode().Name == "ot:Modulo")
			{
				ctx.writeToken(TokenType.Modulo);
			}
			else if (ctx.getCurNode().Name == "ot:OpAnd")
			{
				ctx.writeToken(TokenType.And);
			}
			else if (ctx.getCurNode().Name == "ot:OpOr")
			{
				ctx.writeToken(TokenType.Or);
			}
			else if (ctx.getCurNode().Name == "ot:OpExclude")
			{
				ctx.writeToken(TokenType.Exclude);
			}
			ctx.push((XmlElement)ctx.getCurNode().ChildNodes[1]);
			writeMultiplicativeExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
	}

	internal static void writeBasicExpression(WriteContext ctx)
	{
		if (ctx.getCurNode().Name == "ot:UnaryPlus")
		{
			ctx.writeToken(TokenType.Plus);
			if (ctx.getCurNode().Name != "ot:UnaryPlus")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:UnaryPlus");
				return;
			}
			ctx.pushCurNode();
			writeScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
		else if (ctx.getCurNode().Name == "ot:UnaryMinus")
		{
			ctx.writeToken(TokenType.Minus);
			if (ctx.getCurNode().Name != "ot:UnaryMinus")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:UnaryMinus");
				return;
			}
			ctx.pushCurNode();
			writeScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
		else if (ctx.getCurNode().Name == "ot:UnaryNot")
		{
			ctx.writeToken(TokenType.UnaryNot);
			if (ctx.getCurNode().Name != "ot:UnaryNot")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:UnaryNot");
				return;
			}
			ctx.pushCurNode();
			writeScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
			}
		}
		else if (ctx.getCurNode().Name == "ot:Paren")
		{
			ctx.writeToken(TokenType.LeftParen);
			if (ctx.getCurNode().Name != "ot:Paren")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Paren");
				return;
			}
			ctx.pushCurNode();
			writeScalarExpression(ctx);
			if (!ctx.errorLogged())
			{
				ctx.pop();
				ctx.incrCurNode();
				ctx.writeToken(TokenType.RightParen);
			}
		}
		else if (ctx.getCurNode().Name == "ot:Param" || ctx.getCurNode().Name == "ot:Literal" || ctx.getCurNode().Name == "ot:Number" || ctx.getCurNode().Name == "ot:User")
		{
			writeAtomExpression(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else if (ctx.getCurNode().Name == "ot:FunctionRef")
		{
			writeFunctionRef(ctx);
			if (!ctx.errorLogged())
			{
			}
		}
		else
		{
			writeColumnRef(ctx);
			ctx.errorLogged();
		}
	}

	internal static void writeAtomExpression(WriteContext ctx)
	{
		do
		{
			writeAtom(ctx);
			if (ctx.errorLogged())
			{
				break;
			}
			if (!ctx.incrdToEnd())
			{
				ctx.writeToken(TokenType.Plus);
			}
		}
		while (!ctx.incrdToEnd());
	}

	internal static void writeAtom(WriteContext ctx)
	{
		if (ctx.getCurNode().Name == "ot:Param")
		{
			ctx.writeToken(TokenType.AtSign);
			if (ctx.getCurNode().Name != "ot:Param")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Param");
				return;
			}
			ctx.pushCurNode();
			if (ctx.getCurNode().Name == "ot:Name")
			{
				ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
				ctx.incrCurNode();
			}
			else
			{
				ctx.writeToken(TokenType.Question);
				if (ctx.getCurNode().Name != "ot:Unnamed")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Unnamed");
					return;
				}
				ctx.incrCurNode();
			}
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:Literal")
		{
			if (ctx.getCurNode().Name != "ot:Literal")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Literal");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.String, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:Number")
		{
			if (ctx.getCurNode().Name != "ot:Number")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Number");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Number, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		else
		{
			ctx.writeToken(TokenType.KWUSER);
			if (ctx.getCurNode().Name != "ot:User")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:User");
			}
			else
			{
				ctx.incrCurNode();
			}
		}
	}

	internal static void writeFunctionRef(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:FunctionRef")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:FunctionRef");
			return;
		}
		ctx.pushCurNode();
		ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
		ctx.incrCurNode();
		ctx.writeToken(TokenType.LeftParen);
		if (ctx.getCurNode().Name == "ot:NoArgs")
		{
			ctx.writeToken(TokenType.RightParen);
			if (ctx.getCurNode().Name != "ot:NoArgs")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:NoArgs");
				return;
			}
			ctx.incrCurNode();
		}
		else
		{
			if (ctx.getCurNode().Name != "ot:Args")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Args");
				return;
			}
			ctx.pushCurNode();
			do
			{
				if (ctx.getCurNode().Name == "ot:Star")
				{
					ctx.writeToken(TokenType.Star);
					if (ctx.getCurNode().Name != "ot:Star")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Star");
						return;
					}
					ctx.incrCurNode();
				}
				else if (ctx.getCurNode().Name == "ot:Distinct")
				{
					ctx.writeToken(TokenType.KWDISTINCT);
					if (ctx.getCurNode().Name != "ot:Distinct")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:Distinct");
						return;
					}
					ctx.incrCurNode();
					writeColumnRef(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				else if (ctx.getCurNode().Name == "ot:All")
				{
					ctx.writeToken(TokenType.KWALL);
					if (ctx.getCurNode().Name != "ot:All")
					{
						ctx.logError(ctx.getCurNode().Name, "ot:All");
						return;
					}
					ctx.incrCurNode();
					writeScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				else
				{
					writeScalarExpression(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
			}
			while (!ctx.incrdToEnd());
			ctx.pop();
			ctx.incrCurNode();
			ctx.writeToken(TokenType.RightParen);
		}
		ctx.pop();
		ctx.incrCurNode();
	}

	internal static void writeColumnRef(WriteContext ctx)
	{
		if (ctx.getCurNode().Name != "ot:ColumnRef")
		{
			ctx.logError(ctx.getCurNode().Name, "ot:ColumnRef");
			return;
		}
		ctx.pushCurNode();
		if (ctx.getCurNode().Name == "ot:Db")
		{
			if (ctx.getCurNode().Name != "ot:Db")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Db");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Dot);
			if (ctx.getCurNode().Name != "ot:Table")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Table");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Dot);
			if (ctx.getCurNode().Name != "ot:Column")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Column");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:Table" && ctx.getCurNode().NextSibling.Name == "ot:Column")
		{
			if (ctx.getCurNode().Name != "ot:Table")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Table");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Dot);
			if (ctx.getCurNode().Name != "ot:Column")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Column");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		else if (ctx.getCurNode().Name == "ot:Table" && ctx.getCurNode().NextSibling.Name == "ot:IdentityCol")
		{
			if (ctx.getCurNode().Name != "ot:Table")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Table");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
			ctx.writeToken(TokenType.Dot);
			ctx.writeToken(TokenType.KWIDENTITYCOL);
			if (ctx.getCurNode().Name != "ot:IdentityCol")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:IdentityCol");
				return;
			}
			ctx.incrCurNode();
		}
		else
		{
			if (ctx.getCurNode().Name != "ot:Column")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Column");
				return;
			}
			ctx.pushCurNode();
			ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}
		ctx.pop();
		ctx.incrCurNode();
	}
}
