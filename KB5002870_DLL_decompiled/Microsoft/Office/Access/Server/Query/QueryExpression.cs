using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Compiler;
using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query;

internal class QueryExpression : ICustomSerializable
{
	private string m_expression;

	private AbstractSyntaxTreeNode m_astExpression;

	internal string Expression
	{
		get
		{
			if (m_expression == null)
			{
				DoAstExpressionParsing();
			}
			return m_expression;
		}
		set
		{
			m_expression = value;
			m_astExpression = null;
		}
	}

	internal AbstractSyntaxTreeNode AstExpression
	{
		get
		{
			if (m_astExpression == null)
			{
				DoExpressionParsing(null);
			}
			return m_astExpression;
		}
		set
		{
			m_astExpression = value;
			m_expression = null;
		}
	}

	internal QueryExpression(string expression)
	{
		m_expression = expression;
		DoExpressionParsing(null);
	}

	internal QueryExpression(AbstractSyntaxTreeNode astExpression)
	{
		m_astExpression = astExpression;
		DoAstExpressionParsing();
	}

	public void Deserialize(CustomBinaryReader reader)
	{
		m_expression = reader.ReadString();
		m_astExpression = null;
	}

	public void Serialize(CustomBinaryWriter writer)
	{
		writer.Write(Expression);
	}

	internal void DoExpressionParsing(AccessServerMessageId? expressionFailureExceptionId)
	{
		if (m_expression == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		if (!AbstractSyntaxTreeNode.CreateTree(CompilerContext.AstFunctions, 0, m_expression, QueryProcessor.AstIndexer, out var result))
		{
			throw new QueryException(expressionFailureExceptionId ?? AccessServerMessageId.QueryException_InvalidExpression, m_expression);
		}
		m_astExpression = (AbstractSyntaxTreeNode)result;
	}

	internal void DoAstExpressionParsing()
	{
		if (m_astExpression == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		m_expression = new AbstractSyntaxTreeToExpression().GetExpression(m_astExpression);
	}
}
