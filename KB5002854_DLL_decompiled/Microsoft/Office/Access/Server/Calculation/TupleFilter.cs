using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Access.Server.Query.Compiler;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Calculation;

internal class TupleFilter : IDisposable
{
	private IAbstractSyntaxTreeCalculationContext m_calcContext;

	private ExpressionContainer m_expression;

	private ICollection m_variables;

	private string[] m_valueNames;

	private string[] m_valueNamesIntoAst;

	private object[] m_values;

	private string[] m_expressionNames = new string[1];

	private string[] m_expressions = new string[1];

	private ExpressionEvaluator m_expressionEvaluator;

	public TupleFilter(IAbstractSyntaxTreeCalculationContext calcContext, ExpressionContainer expression, int lcidData, int lcidCollation)
	{
		m_calcContext = calcContext;
		m_expression = expression;
		if (m_expression == null)
		{
			return;
		}
		m_variables = m_expression.AstExpression.VariableNames.Keys;
		m_expressionEvaluator = new ExpressionEvaluator(lcidData, lcidCollation);
		if (m_variables.Count != 0)
		{
			int num = 0;
			m_valueNames = new string[m_variables.Count];
			m_valueNamesIntoAst = new string[m_variables.Count];
			m_values = new object[m_variables.Count];
			foreach (string variable in m_variables)
			{
				m_valueNames[num] = variable;
				num++;
			}
		}
		m_valueNamesIntoAst = m_valueNames;
		m_expressionNames[0] = "__QPExpression";
		m_expressions[0] = m_expression.Expression;
		m_expressionEvaluator.Initialize(m_calcContext, CompilerContext.AstFunctions, m_expressionNames, m_expressions, m_valueNamesIntoAst);
	}

	public bool IsTupleFiltered()
	{
		if (m_expression == null)
		{
			return false;
		}
		if (m_values != null)
		{
			for (int i = 0; i < m_valueNames.Length; i++)
			{
				m_values[i] = m_calcContext.GetPropertyValue(m_valueNames[i]);
			}
		}
		m_expressionEvaluator.Evaluate(m_values, out var _, out var results);
		try
		{
			return !QueryUtilities.CoerceValueToBool(results[0], treatNullAsFalse: true, throwQueryExceptionOnCalcError: true);
		}
		catch
		{
			TraceFilterError(results);
			throw;
		}
	}

	public void Dispose()
	{
		if (m_expressionEvaluator != null)
		{
			m_expressionEvaluator.Dispose();
			m_expressionEvaluator = null;
		}
	}

	private void TraceFilterError(object[] results)
	{
		try
		{
			ULSTraceLevel level = ULSTraceLevel.Medium;
			if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV14_Query, level))
			{
				ULS.SendTraceTag(1731295850u, ULSCat.msoulscat_ACCSRV14_Query, level, "Filter expression failed to evaluate to bool. Expression: {0}. Result: {1}. Values:{2}", m_expression.Expression, ValueToString(results[0]), ValuesToString(m_valueNames, m_values));
			}
		}
		catch
		{
		}
	}

	private static string ValuesToString(string[] valueNames, object[] values)
	{
		StringBuilder stringBuilder = new StringBuilder(200);
		for (int i = 0; i < values.Length; i++)
		{
			stringBuilder.AppendFormat(" {0}=", valueNames[i]);
			stringBuilder.Append(ValueToString(values[i]));
		}
		return stringBuilder.ToString();
	}

	private static string ValueToString(object value)
	{
		if (value == null)
		{
			return "(null)";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2]
		{
			value,
			value.GetType().Name
		});
	}
}
