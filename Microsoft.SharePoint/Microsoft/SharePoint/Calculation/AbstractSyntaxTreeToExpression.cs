using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026ED RID: 9965
	internal class AbstractSyntaxTreeToExpression
	{
		// Token: 0x06018000 RID: 98304 RVA: 0x00913CAC File Offset: 0x00911EAC
		internal string GetExpression(AbstractSyntaxTreeNode node)
		{
			StringBuilder stringBuilder = new StringBuilder("", 64);
			this.PreBuildExpression(stringBuilder);
			this.GetExpression(node, stringBuilder);
			this.PostBuildExpression(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06018001 RID: 98305 RVA: 0x00913CE2 File Offset: 0x00911EE2
		protected virtual void PreBuildExpression(StringBuilder expressionSB)
		{
			expressionSB.Append("=");
		}

		// Token: 0x06018002 RID: 98306 RVA: 0x00913CF0 File Offset: 0x00911EF0
		protected virtual void PostBuildExpression(StringBuilder expressionSB)
		{
		}

		// Token: 0x06018003 RID: 98307 RVA: 0x00913CF4 File Offset: 0x00911EF4
		protected virtual void GetExpression(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			AbstractSyntaxTreeNode.AstOperation operation = node.Operation;
			if (operation <= AbstractSyntaxTreeNode.AstOperation.Variable)
			{
				switch (operation)
				{
				case AbstractSyntaxTreeNode.AstOperation.Nil:
					return;
				case AbstractSyntaxTreeNode.AstOperation.UnaryMinus:
					this.GetExpressionUnaryOperand(node, expressionSB);
					return;
				case AbstractSyntaxTreeNode.AstOperation.Add:
				case AbstractSyntaxTreeNode.AstOperation.Sub:
				case AbstractSyntaxTreeNode.AstOperation.Mul:
				case AbstractSyntaxTreeNode.AstOperation.Div:
				case AbstractSyntaxTreeNode.AstOperation.Power:
				case AbstractSyntaxTreeNode.AstOperation.LT:
				case AbstractSyntaxTreeNode.AstOperation.LE:
				case AbstractSyntaxTreeNode.AstOperation.EQ:
				case AbstractSyntaxTreeNode.AstOperation.GE:
				case AbstractSyntaxTreeNode.AstOperation.GT:
				case AbstractSyntaxTreeNode.AstOperation.NE:
				case AbstractSyntaxTreeNode.AstOperation.Concat:
					this.GetExpressionBinaryOperand(node, expressionSB);
					return;
				case (AbstractSyntaxTreeNode.AstOperation)6:
				case (AbstractSyntaxTreeNode.AstOperation)10:
				case (AbstractSyntaxTreeNode.AstOperation)11:
				case (AbstractSyntaxTreeNode.AstOperation)12:
				case (AbstractSyntaxTreeNode.AstOperation)13:
				case (AbstractSyntaxTreeNode.AstOperation)14:
				case (AbstractSyntaxTreeNode.AstOperation)15:
					break;
				case AbstractSyntaxTreeNode.AstOperation.Percent:
					this.GetExpressionUnaryOperand(node, expressionSB);
					return;
				default:
					if (operation == AbstractSyntaxTreeNode.AstOperation.Variable)
					{
						this.GetExpressionVariable(node, expressionSB);
						return;
					}
					break;
				}
			}
			else
			{
				switch (operation)
				{
				case AbstractSyntaxTreeNode.AstOperation.Function:
					this.GetExpressionFunction(node, expressionSB);
					return;
				case AbstractSyntaxTreeNode.AstOperation.Property:
					this.GetExpressionProperty(node, expressionSB);
					return;
				default:
					switch (operation)
					{
					case AbstractSyntaxTreeNode.AstOperation.Value:
					{
						string text = node.Value as string;
						if (text != null)
						{
							expressionSB.Append('"');
							foreach (char c in text)
							{
								if (c == '"')
								{
									expressionSB.Append('"');
								}
								expressionSB.Append(c);
							}
							expressionSB.Append('"');
							return;
						}
						if (node.Value == null)
						{
							expressionSB.Append("#NULL!");
							return;
						}
						if (node.Value.GetType() == typeof(DateTime))
						{
							DateTime dateTime = (DateTime)node.Value;
							expressionSB.Append("DATETIME(");
							expressionSB.Append(dateTime.Year.ToString(CultureInfo.InvariantCulture));
							expressionSB.Append(", ");
							expressionSB.Append(dateTime.Month.ToString(CultureInfo.InvariantCulture));
							expressionSB.Append(", ");
							expressionSB.Append(dateTime.Day.ToString(CultureInfo.InvariantCulture));
							expressionSB.Append(", ");
							expressionSB.Append(dateTime.Hour.ToString(CultureInfo.InvariantCulture));
							expressionSB.Append(", ");
							expressionSB.Append(dateTime.Minute.ToString(CultureInfo.InvariantCulture));
							expressionSB.Append(", ");
							expressionSB.Append(dateTime.Second.ToString(CultureInfo.InvariantCulture));
							expressionSB.Append(")");
							return;
						}
						expressionSB.Append(Convert.ToString(node.Value, CultureInfo.InvariantCulture));
						return;
					}
					case AbstractSyntaxTreeNode.AstOperation.Error:
						AbstractSyntaxTreeToExpression.GetExpressionError(node, expressionSB);
						return;
					}
					break;
				}
			}
			ULS.SendTraceTag(129107U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpression: An unsupported operation occurred in: {0} during epxression creation.", new object[] { node.Operation });
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameEmpty, node.Operation.ToString());
		}

		// Token: 0x06018004 RID: 98308 RVA: 0x00913FCF File Offset: 0x009121CF
		protected virtual void GetExpressionVariable(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			this.GetExpressionProperty(node, expressionSB);
		}

		// Token: 0x06018005 RID: 98309 RVA: 0x00913FDC File Offset: 0x009121DC
		protected virtual void GetExpressionProperty(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			int i = 0;
			int num = 0;
			string text = (string)node.Value;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4;
			while (i < text.Length)
			{
				if (text[i] == '.' || text[i] == '!')
				{
					flag4 = false;
					if (flag3)
					{
						flag4 = true;
					}
					else if (flag2 && !flag)
					{
						flag4 = true;
					}
					if (flag4)
					{
						expressionSB.Append('[');
						expressionSB.Append(text, num, i - num);
						expressionSB.Append(']');
						expressionSB.Append(text[i]);
					}
					else
					{
						expressionSB.Append(text, num, i - num + 1);
					}
					flag = false;
					flag2 = false;
					flag3 = false;
					num = i + 1;
				}
				else if (char.IsLetter(text[i]))
				{
					flag = true;
				}
				else if (char.IsDigit(text[i]))
				{
					flag2 = true;
				}
				else
				{
					flag3 = true;
				}
				i++;
			}
			flag4 = false;
			if (flag3)
			{
				flag4 = true;
			}
			else if (flag2 && !flag)
			{
				flag4 = true;
			}
			if (flag4)
			{
				expressionSB.Append('[');
			}
			expressionSB.Append(text, num, i - num);
			if (flag4)
			{
				expressionSB.Append(']');
			}
		}

		// Token: 0x06018006 RID: 98310 RVA: 0x009140F8 File Offset: 0x009122F8
		private static void GetExpressionError(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			string text = string.Empty;
			switch ((CalcAstErrorCodes)node.Value)
			{
			case CalcAstErrorCodes.EvaluateDiv0:
				text = "#DIV/0!";
				break;
			case CalcAstErrorCodes.EvaluateValue:
				text = "#VALUE!";
				break;
			case CalcAstErrorCodes.EvaluateRef:
				text = "#REF!";
				break;
			case CalcAstErrorCodes.EvaluateName:
				text = "#NAME?";
				break;
			case CalcAstErrorCodes.EvaluateNum:
				text = "#NUM!";
				break;
			case CalcAstErrorCodes.EvaluateNA:
				text = "#N/A";
				break;
			case CalcAstErrorCodes.EvaluateNull:
				text = "#NULL!";
				break;
			case CalcAstErrorCodes.EvaluateCircular:
				ULS.SendTraceTag(129108U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionError: Circular is not allowed value in expression ({0}).", new object[] { node });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnknownErrorValue, node.ToString());
			default:
				ULS.SendTraceTag(129109U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionError: Circular is not allowed value in expression ({0}).", new object[] { node });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnknownErrorValue, node.ToString());
			}
			expressionSB.Append(text);
		}

		// Token: 0x06018007 RID: 98311 RVA: 0x009141F0 File Offset: 0x009123F0
		private static bool NodeNeedsParantheses(AbstractSyntaxTreeNode node)
		{
			return node.Operation != AbstractSyntaxTreeNode.AstOperation.Function && node.Children != null && node.Children.Length != 0;
		}

		// Token: 0x06018008 RID: 98312 RVA: 0x00914214 File Offset: 0x00912414
		private void GetExpressionFunction(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			if (node.Children == null)
			{
				return;
			}
			expressionSB.Append(node.Value);
			expressionSB.Append("(");
			bool flag = true;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in node.Children)
			{
				if (!flag)
				{
					expressionSB.Append(", ");
				}
				else
				{
					flag = false;
				}
				this.GetExpression(abstractSyntaxTreeNode, expressionSB);
			}
			expressionSB.Append(")");
		}

		// Token: 0x06018009 RID: 98313 RVA: 0x00914288 File Offset: 0x00912488
		private void GetExpressionUnaryOperand(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			if (node.Children.Length != 1)
			{
				ULS.SendTraceTag(129110U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionUnaryOperand: Unary operation with not one argument in node ({0}).", new object[] { node });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnaryOperationWrongArgumentsCount, node.ToString());
			}
			AbstractSyntaxTreeNode.AstOperation operation = node.Operation;
			if (operation == AbstractSyntaxTreeNode.AstOperation.UnaryMinus)
			{
				expressionSB.Append("-");
				this.GetExpression(node[0], expressionSB);
				return;
			}
			if (operation != AbstractSyntaxTreeNode.AstOperation.Percent)
			{
				ULS.SendTraceTag(129111U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionUnaryOperand: Unsupported unary operation in node ({0}).", new object[] { node });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnsupportedUnaryOperation, node.ToString());
			}
			this.GetExpression(node[0], expressionSB);
			expressionSB.Append("%");
		}

		// Token: 0x0601800A RID: 98314 RVA: 0x00914348 File Offset: 0x00912548
		private void GetExpressionBinaryOperand(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
		{
			if (node.Children.Length != 2)
			{
				ULS.SendTraceTag(129112U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionBinaryOperand: Binary operation with not two argument in node ({0}).", new object[] { node });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorBinaryOperationWrongArgumentsCount, node.ToString());
			}
			string text;
			switch (node.Operation)
			{
			case AbstractSyntaxTreeNode.AstOperation.Add:
				text = "+";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.Sub:
				text = "-";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.Mul:
				text = "*";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.Div:
				text = "/";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.Power:
				text = "^";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.LT:
				text = "<";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.LE:
				text = "<=";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.EQ:
				text = "=";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.GE:
				text = ">=";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.GT:
				text = ">";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.NE:
				text = "<>";
				goto IL_012E;
			case AbstractSyntaxTreeNode.AstOperation.Concat:
				text = "&";
				goto IL_012E;
			}
			ULS.SendTraceTag(129113U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionBinaryOperand: Unsupported binary operation in node ({0}).", new object[] { node });
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnsupportedBinaryOperation, node.ToString());
			IL_012E:
			if (AbstractSyntaxTreeToExpression.NodeNeedsParantheses(node[0]))
			{
				expressionSB.Append("(");
				this.GetExpression(node[0], expressionSB);
				expressionSB.Append(")");
			}
			else
			{
				this.GetExpression(node[0], expressionSB);
			}
			expressionSB.Append(text);
			if (AbstractSyntaxTreeToExpression.NodeNeedsParantheses(node[1]))
			{
				expressionSB.Append("(");
				this.GetExpression(node[1], expressionSB);
				expressionSB.Append(")");
				return;
			}
			this.GetExpression(node[1], expressionSB);
		}
	}
}
