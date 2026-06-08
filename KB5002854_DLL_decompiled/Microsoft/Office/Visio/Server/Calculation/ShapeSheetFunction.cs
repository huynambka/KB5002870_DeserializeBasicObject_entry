using System.Globalization;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal class ShapeSheetFunction
{
	private readonly ushort functionID;

	private string functionName;

	private int minimumNumArgs;

	private string argFormat;

	private bool isFixedNumArg;

	private bool isErrOk;

	private bool isFunctionRefAllowed;

	private EvaluateFunctionWithContextMethod evaluateFunctionWithContext;

	internal int FunctionID => functionID;

	internal string FunctionName => functionName;

	internal int MinimumNumArgs => minimumNumArgs;

	internal string ArgFormat => argFormat;

	internal bool IsFixedNumArg => isFixedNumArg;

	internal bool IsErrOK => isErrOk;

	internal bool IsFunctionRefAllowed => isFunctionRefAllowed;

	internal ShapeSheetFunction(int ID, string name, EvaluateFunctionWithContextMethod evalFunction, int minArgs, string initArgFormat, bool isFixed)
	{
		functionID = checked((ushort)ID);
		functionName = ((name != null) ? name : functionID.ToString(CultureInfo.InvariantCulture));
		evaluateFunctionWithContext = evalFunction;
		minimumNumArgs = minArgs;
		argFormat = initArgFormat;
		isFixedNumArg = isFixed;
		isErrOk = false;
	}

	internal ShapeSheetFunction(int ID, string name, EvaluateFunctionWithContextMethod evalFunction, int minArgs, string initArgFormat, bool isFixed, bool isErrOK, bool isFunctionRefOK)
	{
		functionID = checked((ushort)ID);
		functionName = ((name != null) ? name : functionID.ToString(CultureInfo.InvariantCulture));
		evaluateFunctionWithContext = evalFunction;
		minimumNumArgs = minArgs;
		argFormat = initArgFormat;
		isFixedNumArg = isFixed;
		isErrOk = isErrOK;
		isFunctionRefAllowed = isFunctionRefOK;
	}

	internal FormulaToken Evaluate(EntryContext context, params FormulaToken[] args)
	{
		if (evaluateFunctionWithContext == null)
		{
			return null;
		}
		return evaluateFunctionWithContext(context, args);
	}
}
