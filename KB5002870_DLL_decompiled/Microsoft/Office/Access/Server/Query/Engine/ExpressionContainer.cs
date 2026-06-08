using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Compiler;
using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class ExpressionContainer : ICustomSerializable
{
	internal class DeferredLoggingWrapper
	{
		private ExpressionContainer m_container;

		public DeferredLoggingWrapper(ExpressionContainer expressionContainer)
		{
			m_container = expressionContainer;
		}

		public override string ToString()
		{
			if (m_container == null)
			{
				return string.Empty;
			}
			return m_container.GetExpressionWithoutStateChange();
		}
	}

	private string m_expression;

	private bool m_hasNoDynamicDependencies;

	private object m_staticValue;

	private AbstractSyntaxTreeNode m_astExpression;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public string Expression
	{
		get
		{
			if (m_expression == null)
			{
				DoAstExpressionParsing();
				UpdateStaticValue();
			}
			return m_expression;
		}
		set
		{
			m_expression = value;
			m_astExpression = null;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public AbstractSyntaxTreeNode AstExpression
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

	public bool HasDynamicDependencies
	{
		get
		{
			return !m_hasNoDynamicDependencies;
		}
		set
		{
			m_hasNoDynamicDependencies = !value;
		}
	}

	public bool HasStaticValue => StaticValue != null;

	public object StaticValue => m_staticValue;

	public bool IsEmpty
	{
		get
		{
			if (m_expression == null)
			{
				return m_astExpression == null;
			}
			return false;
		}
	}

	public ExpressionContainer()
	{
	}

	public ExpressionContainer(string expression)
	{
		m_expression = expression;
		DoExpressionParsing(null);
		UpdateStaticValue();
	}

	public ExpressionContainer(AbstractSyntaxTreeNode astExpression)
	{
		m_astExpression = astExpression;
		DoAstExpressionParsing();
		UpdateStaticValue();
	}

	public static bool IsNullOrEmpty(ExpressionContainer expressionContainer)
	{
		return expressionContainer?.IsEmpty ?? true;
	}

	public IEnumerable<AbstractSyntaxTreeNode> GetAndSeparatedExpressions()
	{
		return GetAndSeparatedExpressionsCore(AstExpression);
	}

	public void AppendAndSeparatedExpression(AbstractSyntaxTreeNode newSubTree)
	{
		if (m_astExpression == null && m_expression != null)
		{
			DoExpressionParsing(null);
		}
		if (m_astExpression == null)
		{
			AstExpression = newSubTree;
		}
		else
		{
			AbstractSyntaxTreeNode astExpression = m_astExpression;
			AbstractSyntaxTreeNode abstractSyntaxTreeNode;
			if (astExpression.Operation == AbstractSyntaxTreeNode.AstOperation.Function && astExpression.GetCamlFunction() == AbstractSyntaxTreeNode.AstCamlFunction.And)
			{
				abstractSyntaxTreeNode = astExpression;
			}
			else
			{
				abstractSyntaxTreeNode = new AbstractSyntaxTreeNode(QueryProcessor.AstIndexer, "AND", AstFunctionTypeInformation.StaticFunction);
				abstractSyntaxTreeNode.InsertChild(-1, astExpression, QueryProcessor.AstIndexer);
				m_astExpression = abstractSyntaxTreeNode;
			}
			abstractSyntaxTreeNode.InsertChild(-1, newSubTree, QueryProcessor.AstIndexer);
		}
		m_expression = null;
		m_hasNoDynamicDependencies = false;
		UpdateStaticValue();
	}

	public string GetExpressionWithoutStateChange()
	{
		if (m_expression != null)
		{
			return m_expression;
		}
		if (m_astExpression != null)
		{
			return new AbstractSyntaxTreeToExpression().GetExpression(m_astExpression);
		}
		return string.Empty;
	}

	public void Serialize(CustomBinaryWriter writer)
	{
		bool isEmpty = IsEmpty;
		writer.Write(isEmpty);
		if (!isEmpty)
		{
			writer.Write(Expression);
		}
		writer.Write(m_hasNoDynamicDependencies);
	}

	public void Deserialize(CustomBinaryReader reader)
	{
		if (!reader.ReadBoolean())
		{
			Expression = reader.ReadString();
		}
		m_hasNoDynamicDependencies = reader.ReadBoolean();
	}

	internal void EvaluateExpressionIfAstIsNull()
	{
		if (m_astExpression == null && m_expression != null)
		{
			DoExpressionParsing(null);
		}
	}

	private IEnumerable<AbstractSyntaxTreeNode> GetAndSeparatedExpressionsCore(AbstractSyntaxTreeNode astNode)
	{
		if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function && astNode.GetCamlFunction() == AbstractSyntaxTreeNode.AstCamlFunction.And)
		{
			try
			{
				AbstractSyntaxTreeNode[] children = astNode.Children;
				foreach (AbstractSyntaxTreeNode childNode in children)
				{
					foreach (AbstractSyntaxTreeNode subChildNode in GetAndSeparatedExpressionsCore(childNode))
					{
						subChildNode.RemoveFromParent();
						yield return subChildNode;
					}
				}
				yield break;
			}
			finally
			{
			}
		}
		yield return astNode;
	}

	private void DoExpressionParsing(AccessServerMessageId? expressionFailureExceptionId)
	{
		if (m_expression == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		if (!AbstractSyntaxTreeNode.CreateTree(CompilerContext.AstFunctions, 0, m_expression, QueryProcessor.AstIndexer, out var result))
		{
			throw new QueryException(expressionFailureExceptionId ?? AccessServerMessageId.QueryException_InvalidExpression);
		}
		m_astExpression = (AbstractSyntaxTreeNode)result;
		UpdateStaticValue();
	}

	private void DoAstExpressionParsing()
	{
		if (m_astExpression == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		m_expression = new AbstractSyntaxTreeToExpression().GetExpression(m_astExpression);
	}

	private void UpdateStaticValue()
	{
		if (m_astExpression == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		if (m_astExpression.Operation == AbstractSyntaxTreeNode.AstOperation.Value)
		{
			m_staticValue = m_astExpression.Value;
		}
		else
		{
			m_staticValue = null;
		}
	}
}
