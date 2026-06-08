using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F54 RID: 12116
	internal class SQLPWriter
	{
		// Token: 0x0601D602 RID: 120322 RVA: 0x00A18254 File Offset: 0x00A16454
		internal static void writeSqlList(WriteContext ctx)
		{
			if (ctx.getCurNode().Name != "ot:SqlList")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:SqlList");
				return;
			}
			ctx.pushCurNode();
			for (;;)
			{
				SQLPWriter.writeSqlStmt(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Semicolon);
				}
				if (ctx.incrdToEnd())
				{
					goto Block_4;
				}
			}
			return;
			Block_4:
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D603 RID: 120323 RVA: 0x00A182CC File Offset: 0x00A164CC
		internal static void writeSqlStmt(WriteContext ctx)
		{
			if (ctx.getCurNode().Name == "ot:CloseStmt")
			{
				SQLPWriter.writeCloseStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (ctx.getCurNode().Name == "ot:CommitStmt")
			{
				SQLPWriter.writeCommitStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (ctx.getCurNode().Name == "ot:DeleteStmt")
			{
				SQLPWriter.writeDeleteStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (ctx.getCurNode().Name == "ot:InsertStmt")
			{
				SQLPWriter.writeInsertStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (ctx.getCurNode().Name == "ot:OpenStmt")
			{
				SQLPWriter.writeOpenStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else if (ctx.getCurNode().Name == "ot:RollbackStmt")
			{
				SQLPWriter.writeRollbackStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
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
				return;
			}
			else if (ctx.getCurNode().Name == "ot:Union" || ctx.getCurNode().Name == "ot:UnionAll" || ctx.getCurNode().Name == "ot:SelectStmt")
			{
				SQLPWriter.writeSelectStmt(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				SQLPWriter.writeUpdateStmt(ctx);
				ctx.errorLogged();
			}
		}

		// Token: 0x0601D604 RID: 120324 RVA: 0x00A184B4 File Offset: 0x00A166B4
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

		// Token: 0x0601D605 RID: 120325 RVA: 0x00A18524 File Offset: 0x00A16724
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

		// Token: 0x0601D606 RID: 120326 RVA: 0x00A18588 File Offset: 0x00A16788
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

		// Token: 0x0601D607 RID: 120327 RVA: 0x00A185E0 File Offset: 0x00A167E0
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

		// Token: 0x0601D608 RID: 120328 RVA: 0x00A18638 File Offset: 0x00A16838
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

		// Token: 0x0601D609 RID: 120329 RVA: 0x00A186A8 File Offset: 0x00A168A8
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

		// Token: 0x0601D60A RID: 120330 RVA: 0x00A1870C File Offset: 0x00A1690C
		internal static void writeSelectStmt(WriteContext ctx)
		{
			if (ctx.getCurNode().Name != "ot:SelectStmt")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:SelectStmt");
				return;
			}
			ctx.pushCurNode();
			SQLPWriter.writeSelectStmtHelper(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			if (ctx.getCurNode().Name == "ot:OrderBy")
			{
				SQLPWriter.writeOrderByClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D60B RID: 120331 RVA: 0x00A18790 File Offset: 0x00A16990
		internal static void writeSelectStmtHelper(WriteContext ctx)
		{
			if (!(ctx.getCurNode().Name == "ot:Union") && !(ctx.getCurNode().Name == "ot:UnionAll"))
			{
				SQLPWriter.writeQuery(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
				SQLPWriter.writeSelectStmtHelper(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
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
				SQLPWriter.writeSelectStmtHelper(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
			}
		}

		// Token: 0x0601D60C RID: 120332 RVA: 0x00A18890 File Offset: 0x00A16A90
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
				SQLPWriter.writeTopness(ctx);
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
			for (;;)
			{
				SQLPWriter.writeSelectionField(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
				if (ctx.incrdToEnd())
				{
					goto Block_11;
				}
			}
			return;
			Block_11:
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
				SQLPWriter.writeFromClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			if (ctx.getCurNode().Name == "ot:Where")
			{
				SQLPWriter.writeWhereClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			if (ctx.getCurNode().Name == "ot:GroupBy")
			{
				SQLPWriter.writeGroupByClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			if (ctx.getCurNode().Name == "ot:Having")
			{
				SQLPWriter.writeHavingClause(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D60D RID: 120333 RVA: 0x00A18B4C File Offset: 0x00A16D4C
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

		// Token: 0x0601D60E RID: 120334 RVA: 0x00A18BA4 File Offset: 0x00A16DA4
		internal static void writeFromClause(WriteContext ctx)
		{
			if (ctx.getCurNode().Name != "ot:From")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:From");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWFROM);
			for (;;)
			{
				SQLPWriter.writeJoinness(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
				if (ctx.incrdToEnd())
				{
					goto Block_4;
				}
			}
			return;
			Block_4:
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D60F RID: 120335 RVA: 0x00A18C20 File Offset: 0x00A16E20
		internal static void writeJoinness(WriteContext ctx)
		{
			if (!(ctx.getCurNode().Name == "ot:Join") && !(ctx.getCurNode().Name == "ot:InnerJoin") && !(ctx.getCurNode().Name == "ot:LeftJoin") && !(ctx.getCurNode().Name == "ot:LeftOuterJoin") && !(ctx.getCurNode().Name == "ot:RightJoin") && !(ctx.getCurNode().Name == "ot:RightOuterJoin") && !(ctx.getCurNode().Name == "ot:CrossJoin") && !(ctx.getCurNode().Name == "ot:FullJoin") && !(ctx.getCurNode().Name == "ot:FullOuterJoin"))
			{
				SQLPWriter.writeTableSpecifier(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
				SQLPWriter.writeJoinness(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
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
				SQLPWriter.writeJoinness(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
			}
		}

		// Token: 0x0601D610 RID: 120336 RVA: 0x00A18F14 File Offset: 0x00A17114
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
				SQLPWriter.writeSelectStmt(ctx);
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
			else
			{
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
					SQLPWriter.writeOnClause(ctx);
					if (ctx.errorLogged())
					{
						return;
					}
				}
				if (ctx.getCurNode().Name == "ot:With")
				{
					SQLPWriter.writeWithClause(ctx);
					ctx.errorLogged();
				}
				return;
			}
		}

		// Token: 0x0601D611 RID: 120337 RVA: 0x00A19164 File Offset: 0x00A17364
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
			for (;;)
			{
				SQLPWriter.writeWithExpression(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
				if (ctx.incrdToEnd())
				{
					goto Block_4;
				}
			}
			return;
			Block_4:
			ctx.writeToken(TokenType.RightParen);
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D612 RID: 120338 RVA: 0x00A191F0 File Offset: 0x00A173F0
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
				while (!(ctx.getCurNode().Name != "ot:Number"))
				{
					ctx.pushCurNode();
					ctx.writeValuedToken(TokenType.Number, ctx.getCurNode().InnerText);
					ctx.incrCurNode();
					ctx.pop();
					ctx.incrCurNode();
					if (!ctx.incrdToEnd())
					{
						ctx.writeToken(TokenType.Comma);
					}
					if (ctx.incrdToEnd())
					{
						ctx.writeToken(TokenType.RightParen);
						ctx.pop();
						ctx.incrCurNode();
						return;
					}
				}
				ctx.logError(ctx.getCurNode().Name, "ot:Number");
				return;
			}
			else
			{
				if (ctx.getCurNode().Name != "ot:WithValue")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:WithValue");
					return;
				}
				ctx.pushCurNode();
				ctx.writeValuedToken(TokenType.Name, ctx.getCurNode().InnerText);
				ctx.incrCurNode();
				ctx.pop();
				ctx.incrCurNode();
				return;
			}
		}

		// Token: 0x0601D613 RID: 120339 RVA: 0x00A19340 File Offset: 0x00A17540
		internal static void writeOnClause(WriteContext ctx)
		{
			if (ctx.getCurNode().Name != "ot:On")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:On");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWON);
			SQLPWriter.writeCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D614 RID: 120340 RVA: 0x00A193A8 File Offset: 0x00A175A8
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
			for (;;)
			{
				SQLPWriter.writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
				if (ctx.incrdToEnd())
				{
					goto Block_7;
				}
			}
			return;
			Block_7:
			ctx.pop();
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D615 RID: 120341 RVA: 0x00A194C4 File Offset: 0x00A176C4
		internal static void writeHavingClause(WriteContext ctx)
		{
			if (ctx.getCurNode().Name != "ot:Having")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Having");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWHAVING);
			SQLPWriter.writeCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D616 RID: 120342 RVA: 0x00A1952C File Offset: 0x00A1772C
		internal static void writeWhereClause(WriteContext ctx)
		{
			if (ctx.getCurNode().Name != "ot:Where")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Where");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWWHERE);
			SQLPWriter.writeCondition(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D617 RID: 120343 RVA: 0x00A19594 File Offset: 0x00A17794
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
			for (;;)
			{
				SQLPWriter.writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (ctx.getCurNode().Name == "ot:Asc" || ctx.getCurNode().Name == "ot:Desc")
				{
					if (ctx.getCurNode().Name == "ot:Asc")
					{
						ctx.writeToken(TokenType.KWASC);
						if (ctx.getCurNode().Name != "ot:Asc")
						{
							goto Block_6;
						}
						ctx.incrCurNode();
					}
					else
					{
						ctx.writeToken(TokenType.KWDESC);
						if (ctx.getCurNode().Name != "ot:Desc")
						{
							goto Block_7;
						}
						ctx.incrCurNode();
					}
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Comma);
				}
				if (ctx.incrdToEnd())
				{
					goto Block_9;
				}
			}
			return;
			Block_6:
			ctx.logError(ctx.getCurNode().Name, "ot:Asc");
			return;
			Block_7:
			ctx.logError(ctx.getCurNode().Name, "ot:Desc");
			return;
			Block_9:
			ctx.pop();
			ctx.incrCurNode();
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D618 RID: 120344 RVA: 0x00A19720 File Offset: 0x00A17920
		internal static void writeCondition(WriteContext ctx)
		{
			SQLPWriter.writeBinBoolCondition(ctx);
			ctx.errorLogged();
		}

		// Token: 0x0601D619 RID: 120345 RVA: 0x00A19730 File Offset: 0x00A17930
		internal static void writeBinBoolCondition(WriteContext ctx)
		{
			if (!(ctx.getCurNode().Name == "ot:And") && !(ctx.getCurNode().Name == "ot:Or"))
			{
				SQLPWriter.writeUnaryBoolCondition(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
				SQLPWriter.writeBinBoolCondition(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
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
				SQLPWriter.writeBinBoolCondition(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
			}
		}

		// Token: 0x0601D61A RID: 120346 RVA: 0x00A19828 File Offset: 0x00A17A28
		internal static void writeUnaryBoolCondition(WriteContext ctx)
		{
			if (!(ctx.getCurNode().Name == "ot:Not"))
			{
				SQLPWriter.writePredicate(ctx);
				ctx.errorLogged();
				return;
			}
			if (ctx.getCurNode().Name != "ot:Not")
			{
				ctx.logError(ctx.getCurNode().Name, "ot:Not");
				return;
			}
			ctx.pushCurNode();
			ctx.writeToken(TokenType.KWNOT);
			SQLPWriter.writePredicate(ctx);
			if (ctx.errorLogged())
			{
				return;
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D61B RID: 120347 RVA: 0x00A198B4 File Offset: 0x00A17AB4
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
				SQLPWriter.writeCondition(ctx);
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
				SQLPWriter.writeSelectStmt(ctx);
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
				SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeAtomExpression(ctx);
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
						SQLPWriter.writeAtomExpression(ctx);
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
					SQLPWriter.writeAtomExpression(ctx);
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
						SQLPWriter.writeAtomExpression(ctx);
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
						SQLPWriter.writeSelectStmt(ctx);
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
						for (;;)
						{
							SQLPWriter.writeAtomExpression(ctx);
							if (ctx.errorLogged())
							{
								break;
							}
							if (!ctx.incrdToEnd())
							{
								ctx.writeToken(TokenType.Comma);
							}
							if (ctx.incrdToEnd())
							{
								goto Block_66;
							}
						}
						return;
						Block_66:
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
						SQLPWriter.writeSelectStmt(ctx);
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
						for (;;)
						{
							SQLPWriter.writeAtomExpression(ctx);
							if (ctx.errorLogged())
							{
								break;
							}
							if (!ctx.incrdToEnd())
							{
								ctx.writeToken(TokenType.Comma);
							}
							if (ctx.incrdToEnd())
							{
								goto Block_75;
							}
						}
						return;
						Block_75:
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

		// Token: 0x0601D61C RID: 120348 RVA: 0x00A1A580 File Offset: 0x00A18780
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

		// Token: 0x0601D61D RID: 120349 RVA: 0x00A1A6EC File Offset: 0x00A188EC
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
				SQLPWriter.writeScalarExpression(ctx);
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
				SQLPWriter.writeScalarExpression(ctx);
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
					SQLPWriter.writeScalarExpression(ctx);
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

		// Token: 0x0601D61E RID: 120350 RVA: 0x00A1AA8E File Offset: 0x00A18C8E
		internal static void writeScalarExpression(WriteContext ctx)
		{
			SQLPWriter.writeAdditiveExpression(ctx);
			ctx.errorLogged();
		}

		// Token: 0x0601D61F RID: 120351 RVA: 0x00A1AAA0 File Offset: 0x00A18CA0
		internal static void writeAdditiveExpression(WriteContext ctx)
		{
			if (!(ctx.getCurNode().Name == "ot:Plus") && !(ctx.getCurNode().Name == "ot:Minus"))
			{
				SQLPWriter.writeMultiplicativeExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
				SQLPWriter.writeAdditiveExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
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
				SQLPWriter.writeAdditiveExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
			}
		}

		// Token: 0x0601D620 RID: 120352 RVA: 0x00A1AB98 File Offset: 0x00A18D98
		internal static void writeMultiplicativeExpression(WriteContext ctx)
		{
			if (!(ctx.getCurNode().Name == "ot:Mult") && !(ctx.getCurNode().Name == "ot:Div") && !(ctx.getCurNode().Name == "ot:Modulo") && !(ctx.getCurNode().Name == "ot:OpAnd") && !(ctx.getCurNode().Name == "ot:OpOr") && !(ctx.getCurNode().Name == "ot:OpExclude"))
			{
				SQLPWriter.writeBasicExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
			}
			else
			{
				ctx.push((XmlElement)ctx.getCurNode().ChildNodes[0]);
				SQLPWriter.writeMultiplicativeExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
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
				SQLPWriter.writeMultiplicativeExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
			}
		}

		// Token: 0x0601D621 RID: 120353 RVA: 0x00A1AD78 File Offset: 0x00A18F78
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
				SQLPWriter.writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				return;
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
				SQLPWriter.writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				return;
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
				SQLPWriter.writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				return;
			}
			else
			{
				if (!(ctx.getCurNode().Name == "ot:Paren"))
				{
					if (ctx.getCurNode().Name == "ot:Param" || ctx.getCurNode().Name == "ot:Literal" || ctx.getCurNode().Name == "ot:Number" || ctx.getCurNode().Name == "ot:User")
					{
						SQLPWriter.writeAtomExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else if (ctx.getCurNode().Name == "ot:FunctionRef")
					{
						SQLPWriter.writeFunctionRef(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else
					{
						SQLPWriter.writeColumnRef(ctx);
						ctx.errorLogged();
					}
					return;
				}
				ctx.writeToken(TokenType.LeftParen);
				if (ctx.getCurNode().Name != "ot:Paren")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:Paren");
					return;
				}
				ctx.pushCurNode();
				SQLPWriter.writeScalarExpression(ctx);
				if (ctx.errorLogged())
				{
					return;
				}
				ctx.pop();
				ctx.incrCurNode();
				ctx.writeToken(TokenType.RightParen);
				return;
			}
		}

		// Token: 0x0601D622 RID: 120354 RVA: 0x00A1AFE9 File Offset: 0x00A191E9
		internal static void writeAtomExpression(WriteContext ctx)
		{
			for (;;)
			{
				SQLPWriter.writeAtom(ctx);
				if (ctx.errorLogged())
				{
					break;
				}
				if (!ctx.incrdToEnd())
				{
					ctx.writeToken(TokenType.Plus);
				}
				if (ctx.incrdToEnd())
				{
					return;
				}
			}
		}

		// Token: 0x0601D623 RID: 120355 RVA: 0x00A1B014 File Offset: 0x00A19214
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
				return;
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
				return;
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
				return;
			}
			else
			{
				ctx.writeToken(TokenType.KWUSER);
				if (ctx.getCurNode().Name != "ot:User")
				{
					ctx.logError(ctx.getCurNode().Name, "ot:User");
					return;
				}
				ctx.incrCurNode();
				return;
			}
		}

		// Token: 0x0601D624 RID: 120356 RVA: 0x00A1B218 File Offset: 0x00A19418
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
				for (;;)
				{
					if (ctx.getCurNode().Name == "ot:Star")
					{
						ctx.writeToken(TokenType.Star);
						if (ctx.getCurNode().Name != "ot:Star")
						{
							break;
						}
						ctx.incrCurNode();
					}
					else if (ctx.getCurNode().Name == "ot:Distinct")
					{
						ctx.writeToken(TokenType.KWDISTINCT);
						if (ctx.getCurNode().Name != "ot:Distinct")
						{
							goto Block_8;
						}
						ctx.incrCurNode();
						SQLPWriter.writeColumnRef(ctx);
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
							goto Block_11;
						}
						ctx.incrCurNode();
						SQLPWriter.writeScalarExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					else
					{
						SQLPWriter.writeScalarExpression(ctx);
						if (ctx.errorLogged())
						{
							return;
						}
					}
					if (!ctx.incrdToEnd())
					{
						ctx.writeToken(TokenType.Comma);
					}
					if (ctx.incrdToEnd())
					{
						goto Block_15;
					}
				}
				ctx.logError(ctx.getCurNode().Name, "ot:Star");
				return;
				Block_8:
				ctx.logError(ctx.getCurNode().Name, "ot:Distinct");
				return;
				Block_11:
				ctx.logError(ctx.getCurNode().Name, "ot:All");
				return;
				Block_15:
				ctx.pop();
				ctx.incrCurNode();
				ctx.writeToken(TokenType.RightParen);
			}
			ctx.pop();
			ctx.incrCurNode();
		}

		// Token: 0x0601D625 RID: 120357 RVA: 0x00A1B470 File Offset: 0x00A19670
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
}
