using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Query.Optimizer;

internal sealed class AstTranslation
{
	private static BaseAstTranslator s_camlTranslator = new CamlAstTranslator();

	internal static string TranslateToCaml(AbstractSyntaxTreeNode astNode, IDictionary<string, TranslationContext.IFieldInfo> fieldInfoMap)
	{
		CamlBuilder camlBuilder = new CamlBuilder();
		TranslationContext context = new TranslationContext(camlBuilder, fieldInfoMap);
		Translate(astNode, s_camlTranslator, context);
		return camlBuilder.ToString();
	}

	private static void Translate(AbstractSyntaxTreeNode astNode, BaseAstTranslator translator, TranslationContext context)
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		bool flag3 = false;
		if (astNode == null)
		{
			return;
		}
		bool flag4 = translator.IsPreOrder(astNode);
		if (flag4)
		{
			translator.BeginElement(astNode, context);
		}
		if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
		{
			AbstractSyntaxTreeNode.AstCamlFunction camlFunction = astNode.GetCamlFunction();
			flag3 = camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.And || camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.Or;
		}
		if (flag3 || astNode.Operation == AbstractSyntaxTreeNode.AstOperation.EQ || astNode.Operation == AbstractSyntaxTreeNode.AstOperation.GE || astNode.Operation == AbstractSyntaxTreeNode.AstOperation.GT || astNode.Operation == AbstractSyntaxTreeNode.AstOperation.LE || astNode.Operation == AbstractSyntaxTreeNode.AstOperation.LT || astNode.Operation == AbstractSyntaxTreeNode.AstOperation.NE)
		{
			translator.BeginScope(astNode, context);
			flag2 = true;
		}
		if (astNode.Children.Length > 0 && translator.ShouldRecurseChildren(astNode, context))
		{
			bool flag5 = false;
			AbstractSyntaxTreeNode[] children = astNode.Children;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in children)
			{
				flag = true;
				if (flag4 && flag5 && astNode.Children.Length > 2 && abstractSyntaxTreeNode.ChildIndex != astNode.Children.Length - 1)
				{
					translator.BeginElement(astNode, context);
					num++;
				}
				if (!flag4 && 1 == astNode.Children.Length)
				{
					translator.BeginElement(astNode, context);
				}
				Translate(abstractSyntaxTreeNode, translator, context);
				if (!flag4 && 1 == astNode.Children.Length)
				{
					translator.EndElement(astNode, context);
				}
				if (!flag4 && abstractSyntaxTreeNode.ChildIndex < astNode.Children.Length - 1)
				{
					translator.BeginElement(astNode, context);
					translator.EndElement(astNode, context);
				}
				if (flag4)
				{
					translator.InsertSeparator(context, abstractSyntaxTreeNode);
				}
				flag5 = translator.NestedPreOrderElements;
			}
			if (flag4 && num > 0)
			{
				for (int j = 0; j < num; j++)
				{
					translator.EndElement(astNode, context);
				}
			}
		}
		if (flag4)
		{
			translator.EndElement(astNode, context);
		}
		else if (!flag)
		{
			translator.BeginElement(astNode, context);
			translator.EndElement(astNode, context);
		}
		if (flag2)
		{
			translator.EndScope(astNode, context);
		}
	}
}
