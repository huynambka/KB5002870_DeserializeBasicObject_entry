using System;
using Microsoft.Office.Access.Server.Calculation.Interface;
using Microsoft.Office.Access.Server.Calculation.Interop;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Calculation;

internal sealed class CalculationEngine : IDisposable
{
	private static CalculationEngine s_defaultInstance;

	private EngineInterop m_engineInterop;

	internal static CalculationEngine Default => s_defaultInstance;

	private EngineInterop Interop => m_engineInterop;

	static CalculationEngine()
	{
		s_defaultInstance = new CalculationEngine();
	}

	internal CalculationEngine()
	{
		Initialize();
	}

	public void Dispose()
	{
		ReleaseCalculationEngine();
	}

	internal bool LocalizeExpression(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
	{
		return Interop.LocalizeExpression(expression, lcidDataLocale, (IASDataCallbackCalc)(object)callBack);
	}

	internal bool GetAbstractSyntaxTree(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
	{
		return Interop.GetAbstractSyntaxTree(expression, lcidDataLocale, (IASDataCallbackCalc)(object)callBack);
	}

	internal bool EvaluateExpression(string expression, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
	{
		return Interop.EvaluateExpression(expression, lcidDataLocale, lcidCollationLocale, (IASDataCallbackCalc)(object)callBack);
	}

	internal bool TranslateExpressionToScript(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack, out string script)
	{
		return Interop.TranslateExpressionToScript(expression, lcidDataLocale, (IASDataCallbackCalc)(object)callBack, out script);
	}

	internal bool EvaluateExpressions(ExpressionEvaluator evaluator, int cachedExpressionsCount, string[] names, string[] displayNames, string[] expressions, string[] valueNames, string[] valueDisplayNames, object[] values, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
	{
		return Interop.EvaluateExpressions(evaluator?.CalcInstance, cachedExpressionsCount, names, displayNames, expressions, valueNames, valueDisplayNames, values, lcidDataLocale, lcidCollationLocale, (IASDataCallbackCalc)(object)callBack);
	}

	internal CalcEngine CreateCalcEngine(int lcidDataLocale, int lcidCollationLocale)
	{
		return new CalcEngine(Interop, lcidDataLocale, lcidCollationLocale);
	}

	private void Initialize()
	{
		EngineInterop newEngine = null;
		TryBlock tryBlock = delegate
		{
			newEngine = new EngineInterop();
		};
		CatchBlock catchBlock = delegate
		{
			if (newEngine != null)
			{
				newEngine.Dispose();
				newEngine = null;
			}
		};
		ULS.SendWatsonOnExceptionTag(842493239u, ULSCat.msoulscat_ACCSRV14_Expression, "CalculationEngine..ctor: An unhandled exception occurred during Calculation engine boot.", fRethrowException: true, tryBlock, catchBlock, null);
		m_engineInterop = newEngine;
	}

	private void ReleaseCalculationEngine()
	{
		if (m_engineInterop != null)
		{
			m_engineInterop.Dispose();
			m_engineInterop = null;
		}
	}
}
