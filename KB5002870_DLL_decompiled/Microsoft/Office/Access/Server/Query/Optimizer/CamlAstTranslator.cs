using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Optimizer;

internal sealed class CamlAstTranslator : BaseAstTranslator
{
	internal override ExpressionBuilder CreateExpressionBuilder()
	{
		return new CamlBuilder();
	}

	internal override void BeginElement(AbstractSyntaxTreeNode astNode, TranslationContext context)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Invalid comparison between Unknown and I4
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		switch (astNode.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Value:
		{
			AbstractSyntaxTreeNode parent = astNode.Parent;
			string key2 = parent.VariableNames.Keys.Cast<string>().Single();
			TranslationContext.IFieldInfo fieldInfo2 = context.FieldInfoMap[key2];
			SPFieldType sPFieldType = fieldInfo2.SPFieldType;
			object obj = ConvertValue(astNode, sPFieldType);
			if (obj is DateTime)
			{
				obj = QueryUtilities.DateTimeToISO8601DateTime((DateTime)obj);
			}
			context.Caml.WriteValue(sPFieldType, obj);
			return;
		}
		case AbstractSyntaxTreeNode.AstOperation.Variable:
		case AbstractSyntaxTreeNode.AstOperation.Property:
		{
			string key = (string)astNode.Value;
			TranslationContext.IFieldInfo fieldInfo = context.FieldInfoMap[key];
			if ((int)fieldInfo.SPFieldType == 8)
			{
				if (astNode.Parent == null)
				{
					context.Caml.WriteStandAloneBoolRef(fieldInfo.SPInternalName, value: true);
					return;
				}
				switch (astNode.Parent.GetCamlFunction())
				{
				case AbstractSyntaxTreeNode.AstCamlFunction.And:
				case AbstractSyntaxTreeNode.AstCamlFunction.Or:
					context.Caml.WriteStandAloneBoolRef(fieldInfo.SPInternalName, value: true);
					return;
				case AbstractSyntaxTreeNode.AstCamlFunction.Not:
					context.Caml.WriteStandAloneBoolRef(fieldInfo.SPInternalName, value: false);
					return;
				}
			}
			context.Caml.WriteFieldRef(fieldInfo.SPInternalName, fieldInfo.SPFieldType);
			return;
		}
		}
		AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction = HandlePossibleNotOrInequality(astNode, astNode.GetCamlFunction());
		switch (astCamlFunction)
		{
		case AbstractSyntaxTreeNode.AstCamlFunction.Like:
		{
			string value = null;
			string text2 = (string)astNode.Children[0].Value;
			string text3 = (string)astNode.Children[1].Value;
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidLikeArgumentsExpression);
			}
			QueryUtilities.ParseLikePattern(text3, out value, out var begins, out var wildcards);
			TranslationContext.IFieldInfo fieldInfo4 = context.FieldInfoMap[text2];
			SPFieldType sPFieldType2 = fieldInfo4.SPFieldType;
			string sPInternalName = fieldInfo4.SPInternalName;
			if ((int)fieldInfo4.SPFieldType != 2)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidLikeFieldTypeInExpression);
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidLikeArgumentsExpression);
			}
			if (!wildcards)
			{
				context.Caml.WriteEq(sPInternalName, sPFieldType2, value);
			}
			else if (begins)
			{
				context.Caml.WriteBeginsWith(sPInternalName, sPFieldType2, value);
			}
			else
			{
				context.Caml.WriteContains(sPInternalName, sPFieldType2, value);
			}
			break;
		}
		case AbstractSyntaxTreeNode.AstCamlFunction.IsNull:
			if (astNode.Parent != null && AbstractSyntaxTreeNode.AstCamlFunction.Not == astNode.Parent.GetCamlFunction())
			{
				context.Caml.WriteBeginAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.IsNotNull);
			}
			else
			{
				context.Caml.WriteBeginAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.IsNull);
			}
			break;
		case AbstractSyntaxTreeNode.AstCamlFunction.In:
		{
			if (astNode.Children == null || astNode.Children.Length < 2 || astNode.Children.Length > 65)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidInArgumentsExpression);
			}
			string text4 = (string)astNode.Children[0].Value;
			if (string.IsNullOrEmpty(text4))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
			}
			TranslationContext.IFieldInfo fieldInfo5 = context.FieldInfoMap[text4];
			List<object> list = new List<object>(astNode.Children.Length - 1);
			for (int i = 1; i < astNode.Children.Length; i++)
			{
				list.Add(ConvertValue(astNode[i], fieldInfo5.SPFieldType));
			}
			context.Caml.WriteIn(fieldInfo5.SPInternalName, fieldInfo5.SPFieldType, list);
			break;
		}
		case AbstractSyntaxTreeNode.AstCamlFunction.NE:
		{
			if (astNode.Children == null || astNode.Children.Length < 1)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidInArgumentsExpression);
			}
			AbstractSyntaxTreeNode[] children = astNode.Children;
			int num = ((children[0].Operation == AbstractSyntaxTreeNode.AstOperation.Value) ? 1 : 0);
			string text = children[num].Value as string;
			if (string.IsNullOrEmpty(text))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
			}
			TranslationContext.IFieldInfo fieldInfo3 = context.FieldInfoMap[text];
			context.Caml.WriteBeginAnd();
			context.Caml.WriteBeginAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.IsNotNull);
			context.Caml.WriteFieldRef(fieldInfo3.SPInternalName, fieldInfo3.SPFieldType);
			context.Caml.WriteEndAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.IsNotNull);
			context.Caml.WriteBeginAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.NE);
			break;
		}
		default:
			context.Caml.WriteBeginAstOperation(astCamlFunction);
			break;
		case AbstractSyntaxTreeNode.AstCamlFunction.Not:
			break;
		}
	}

	internal override void EndElement(AbstractSyntaxTreeNode astNode, TranslationContext context)
	{
		AbstractSyntaxTreeNode.AstOperation operation = astNode.Operation;
		if (operation == AbstractSyntaxTreeNode.AstOperation.Variable || operation == AbstractSyntaxTreeNode.AstOperation.Property || operation == AbstractSyntaxTreeNode.AstOperation.Value)
		{
			return;
		}
		AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction = HandlePossibleNotOrInequality(astNode, astNode.GetCamlFunction());
		switch (astCamlFunction)
		{
		case AbstractSyntaxTreeNode.AstCamlFunction.IsNull:
			if (astNode.Parent != null && AbstractSyntaxTreeNode.AstCamlFunction.Not == astNode.Parent.GetCamlFunction())
			{
				context.Caml.WriteEndAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.IsNotNull);
			}
			else
			{
				context.Caml.WriteEndAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.IsNull);
			}
			break;
		case AbstractSyntaxTreeNode.AstCamlFunction.NE:
			context.Caml.WriteEndAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.NE);
			context.Caml.WriteEndAstOperation(AbstractSyntaxTreeNode.AstCamlFunction.And);
			break;
		default:
			context.Caml.WriteEndAstOperation(astCamlFunction);
			break;
		case AbstractSyntaxTreeNode.AstCamlFunction.Like:
		case AbstractSyntaxTreeNode.AstCamlFunction.In:
		case AbstractSyntaxTreeNode.AstCamlFunction.Not:
			break;
		}
	}

	internal override void BeginScope(AbstractSyntaxTreeNode astNode, TranslationContext context)
	{
	}

	internal override void EndScope(AbstractSyntaxTreeNode astNode, TranslationContext context)
	{
	}

	internal override bool ShouldRecurseChildren(AbstractSyntaxTreeNode astNode, TranslationContext context)
	{
		AbstractSyntaxTreeNode.AstCamlFunction camlFunction = astNode.GetCamlFunction();
		if (camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.In || camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.Like)
		{
			return false;
		}
		return base.ShouldRecurseChildren(astNode, context);
	}

	private static AbstractSyntaxTreeNode.AstCamlFunction HandlePossibleNotOrInequality(AbstractSyntaxTreeNode astNode, AbstractSyntaxTreeNode.AstCamlFunction camlFunction)
	{
		AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction = camlFunction;
		switch (camlFunction)
		{
		case AbstractSyntaxTreeNode.AstCamlFunction.LT:
		case AbstractSyntaxTreeNode.AstCamlFunction.LE:
		case AbstractSyntaxTreeNode.AstCamlFunction.EQ:
		case AbstractSyntaxTreeNode.AstCamlFunction.NE:
		case AbstractSyntaxTreeNode.AstCamlFunction.GE:
		case AbstractSyntaxTreeNode.AstCamlFunction.GT:
		{
			if (astNode.Parent != null && AbstractSyntaxTreeNode.AstCamlFunction.Not == astNode.Parent.GetCamlFunction())
			{
				switch (camlFunction)
				{
				case AbstractSyntaxTreeNode.AstCamlFunction.EQ:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.NE;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.GE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.LT;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.GT:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.LE;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.LE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.GT;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.LT:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.GE;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.NE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.EQ;
					break;
				}
			}
			AbstractSyntaxTreeNode[] children = astNode.Children;
			if (children[0].Operation == AbstractSyntaxTreeNode.AstOperation.Value)
			{
				ULS.ShipAssertTag(1731672441u, ULSCat.msoulscat_ACCSRV14_Query, children[1].Operation == AbstractSyntaxTreeNode.AstOperation.Property || children[1].Operation == AbstractSyntaxTreeNode.AstOperation.Variable, "CamlAstTranslator.HandleLogicalFunction: Unexpected operation type on right side of binary operator: {0}", children[1].Operation);
				switch (astCamlFunction)
				{
				case AbstractSyntaxTreeNode.AstCamlFunction.LT:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.GT;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.LE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.GE;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.GT:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.LT;
					break;
				case AbstractSyntaxTreeNode.AstCamlFunction.GE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.LE;
					break;
				}
			}
			break;
		}
		}
		return astCamlFunction;
	}

	private static object ConvertValue(AbstractSyntaxTreeNode astNode, SPFieldType sourceFieldType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Caml.ConvertValue(astNode.Value, sourceFieldType);
	}
}
