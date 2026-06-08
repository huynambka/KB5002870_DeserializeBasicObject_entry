using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Query.Optimizer;

internal abstract class BaseAstTranslator
{
	internal virtual bool NestedPreOrderElements => true;

	internal abstract ExpressionBuilder CreateExpressionBuilder();

	internal abstract void BeginElement(AbstractSyntaxTreeNode astNode, TranslationContext context);

	internal abstract void EndElement(AbstractSyntaxTreeNode astNode, TranslationContext context);

	internal abstract void BeginScope(AbstractSyntaxTreeNode astNode, TranslationContext context);

	internal abstract void EndScope(AbstractSyntaxTreeNode astNode, TranslationContext context);

	internal virtual bool ShouldRecurseChildren(AbstractSyntaxTreeNode astNode, TranslationContext context)
	{
		return astNode.GetCamlFunction() != AbstractSyntaxTreeNode.AstCamlFunction.Like;
	}

	internal virtual bool IsPreOrder(AbstractSyntaxTreeNode astNode)
	{
		return true;
	}

	internal virtual void InsertSeparator(TranslationContext context, AbstractSyntaxTreeNode astNode)
	{
	}
}
