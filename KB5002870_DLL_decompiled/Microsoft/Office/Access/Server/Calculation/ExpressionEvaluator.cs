using System;
using Microsoft.Office.Access.Server.Calculation.Interop;

namespace Microsoft.Office.Access.Server.Calculation;

internal sealed class ExpressionEvaluator : IDisposable
{
	private CalcEngine m_calcInstance;

	private AbstractSyntaxTreeCallback m_callBack;

	private int m_expressionsCount;

	private int m_lcidData;

	private bool m_disposed;

	internal CalcEngine CalcInstance => m_calcInstance;

	internal ExpressionEvaluator(int lcidData, int lcidCollation)
	{
		m_lcidData = lcidData;
		m_calcInstance = CalculationEngine.Default.CreateCalcEngine(lcidData, lcidCollation);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal void Initialize(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, string[] expressionNames, string[] expressions, string[] valueNames)
	{
		m_expressionsCount = expressionNames.Length;
		m_callBack = new AbstractSyntaxTreeCallback(null, rootContext, functions, m_lcidData);
		AbstractSyntaxTreeNode.EvaluateExpressions(this, m_callBack, 0, 0, 0, expressionNames, expressions, valueNames, null, out var _, out var _);
	}

	internal bool Evaluate(object[] values, out CalcAstEvaluateType[] types, out object[] results)
	{
		m_callBack.ClearedCachedValues();
		return AbstractSyntaxTreeNode.EvaluateExpressions(this, m_callBack, 0, 0, m_expressionsCount, null, null, null, values, out types, out results);
	}

	internal void Release()
	{
		ReleaseCalcEngine();
		m_callBack.Dispose();
		m_disposed = true;
	}

	private void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			Release();
		}
	}

	private void ReleaseCalcEngine()
	{
		if (m_calcInstance != null)
		{
			m_calcInstance.Dispose();
			m_calcInstance = null;
		}
	}
}
