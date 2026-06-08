namespace Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

internal class ShapeSheetFunction
{
	private string functionName;

	private int minimumNumArgs;

	private string argFormat;

	private bool evalFunctionNeedsPage;

	private bool evalFunctionNeedsPageAndUpdater;

	private bool isErrOK;

	private EvaluateFunctionMethod evaluateFunction;

	private EvaluateFunctionWithPageMethod evaluateFunctionWithPage;

	private EvaluateFunctionWithPageAndUpdaterMethod evaluateFunctionWithPageAndUpdater;

	internal string FunctionName
	{
		get
		{
			return functionName;
		}
		set
		{
			functionName = value;
		}
	}

	internal int MinimumNumArgs
	{
		get
		{
			return minimumNumArgs;
		}
		set
		{
			minimumNumArgs = value;
		}
	}

	internal string ArgFormat
	{
		get
		{
			return argFormat;
		}
		set
		{
			argFormat = value;
		}
	}

	internal bool IsErrOK
	{
		get
		{
			return isErrOK;
		}
		set
		{
			isErrOK = value;
		}
	}

	internal ShapeSheetFunction(string name, EvaluateFunctionMethod evalFunction, int minArgs, string initArgFormat, bool isErrorOK)
	{
		functionName = name;
		evaluateFunction = evalFunction;
		minimumNumArgs = minArgs;
		argFormat = initArgFormat;
		isErrOK = isErrorOK;
	}

	internal ShapeSheetFunction(string name, EvaluateFunctionWithPageMethod evalFunction, int minArgs, string initArgFormat, bool isErrorOK)
	{
		functionName = name;
		evaluateFunctionWithPage = evalFunction;
		minimumNumArgs = minArgs;
		argFormat = initArgFormat;
		isErrOK = isErrorOK;
		evalFunctionNeedsPage = true;
	}

	internal ShapeSheetFunction(string name, EvaluateFunctionWithPageAndUpdaterMethod evalFunction, int minArgs, string initArgFormat, bool isErrorOK)
	{
		functionName = name;
		evaluateFunctionWithPageAndUpdater = evalFunction;
		minimumNumArgs = minArgs;
		argFormat = initArgFormat;
		isErrOK = isErrorOK;
		evalFunctionNeedsPageAndUpdater = true;
	}

	internal FormulaToken Evaluate(VGSPage vgsPage, XAMLUpdater xamlUpdater, params FormulaToken[] args)
	{
		FormulaToken formulaToken = null;
		if (evalFunctionNeedsPageAndUpdater)
		{
			if (evaluateFunctionWithPageAndUpdater == null)
			{
				return null;
			}
			return evaluateFunctionWithPageAndUpdater(vgsPage, xamlUpdater, args);
		}
		if (evalFunctionNeedsPage)
		{
			if (evaluateFunctionWithPage == null)
			{
				return null;
			}
			return evaluateFunctionWithPage(vgsPage, args);
		}
		if (evaluateFunction == null)
		{
			return null;
		}
		return evaluateFunction(args);
	}
}
