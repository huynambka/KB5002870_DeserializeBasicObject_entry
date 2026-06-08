using System;
using System.Web;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Calculation;

internal sealed class CalculationEngine
{
	private static CalculationEngine s_defaultInstance = new CalculationEngine();

	internal static CalculationEngine Default => s_defaultInstance;

	private CalculationEngine()
	{
	}

	internal bool GetAbstractSyntaxTree(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
	{
		SPRequest request = GetRequest();
		bool flag = false;
		try
		{
			request.GetAbstractSyntaxTree(expression, (uint)lcidDataLocale, (IAbstractSyntaxTreeDataCallback)(object)callBack);
			flag = true;
		}
		catch (SPException ex)
		{
			flag = false;
			uint errorCode = (uint)ex.ErrorCode;
			if (errorCode != 3758358573u)
			{
				throw;
			}
		}
		return flag;
	}

	internal bool EvaluateExpression(string expression, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
	{
		SPRequest request = GetRequest();
		bool flag = false;
		try
		{
			request.EvaluateExpression(expression, (uint)lcidDataLocale, (uint)lcidCollationLocale, (IAbstractSyntaxTreeDataCallback)(object)callBack);
			flag = true;
		}
		catch (SPException ex)
		{
			flag = false;
			switch (ex.ErrorCode)
			{
			default:
				throw;
			case -520077311:
			case -520077296:
			case -520077280:
			case -520077264:
			case -520077248:
				break;
			}
		}
		return flag;
	}

	internal bool TranslateExpressionToScript(string expression, int lcidLocale, AbstractSyntaxTreeCallback callBack, out string script)
	{
		throw new NotImplementedException();
	}

	private static SPRequest GetRequest()
	{
		if (HttpContext.Current == null)
		{
			throw new NullReferenceException();
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		return contextWeb.Request;
	}
}
