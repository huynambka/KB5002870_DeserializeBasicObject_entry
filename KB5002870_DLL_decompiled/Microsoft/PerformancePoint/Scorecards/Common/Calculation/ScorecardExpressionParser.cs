using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

public class ScorecardExpressionParser : ExpressionParser
{
	public SimpleVariableResolverNV Resolver => ((ExpressionParser)this).parserEnvironment.VariableResolver as SimpleVariableResolverNV;

	public ScorecardExpressionParser()
	{
		Regex regex = new Regex(string.Format(CultureInfo.CurrentCulture, "^(?!{0}$)[\\p{{Ll}}\\p{{Lu}}\\p{{Lt}}\\p{{Lo}}_][\\p{{Ll}}\\p{{Lu}}\\p{{Lt}}\\p{{Lo}}\\d_\\.]{{0,31}}$", new object[1] { Helper.GetString("CalculationNull", ((ExpressionParser)this).CurrentCulture) }), RegexOptions.IgnoreCase);
		((ExpressionParser)this).ResolveVariables((IVariableResolver)(object)new SimpleVariableResolverNV(), regex);
		((ExpressionParser)this).ConfigureParser();
	}

	protected override void DefineComplexExpressions(ComplexExpressionCollection complexExpressions)
	{
	}

	protected override void DefineOperators(OperatorCollection operators)
	{
		((ExpressionParser)this).DefineOperators(operators);
	}

	protected override Regex DefineCultureAwareNumberRegularExpression()
	{
		string text = "";
		string numberDecimalSeparator = ((ExpressionParser)this).CurrentCulture.NumberFormat.NumberDecimalSeparator;
		string numberGroupSeparator = ((ExpressionParser)this).CurrentCulture.NumberFormat.NumberGroupSeparator;
		text = string.Format(CultureInfo.CurrentCulture, "^((\\d+[\\d{1}]*({0}\\d*)?)|({0}\\d+)|({2}$))$", new object[3]
		{
			Regex.Escape(numberDecimalSeparator),
			Regex.Escape(numberGroupSeparator),
			Helper.GetString("CalculationNull", ((ExpressionParser)this).CurrentCulture)
		});
		return new Regex(text, RegexOptions.IgnoreCase);
	}

	protected override Regex DefineNumberRegularExpression()
	{
		string pattern = string.Format(CultureInfo.CurrentCulture, "^(([\\d]+(\\.[\\d]*)?)|(\\.[\\d]+)|({0}$))$", new object[1] { Helper.GetString("CalculationNull", ((ExpressionParser)this).CurrentCulture) });
		return new Regex(pattern, RegexOptions.IgnoreCase);
	}

	protected override void DefineFunctions(FunctionFormat format, FunctionCollection functions)
	{
		ScorecardFunctionNodeFactory nodeFactory = new ScorecardFunctionNodeFactory();
		functions.Add((Function)(object)new ScorecardFunction("CalculationIfThenElse", Helper.GetString("CalculationIfThenElse", Helper.GetCurrentUICulture()), 3, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase));
		functions.Add((Function)(object)new ScorecardFunction("CalculationSummation", Helper.GetString("CalculationSummation", Helper.GetCurrentUICulture()), 2, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase, allowVariableParameters: true));
		functions.Add((Function)(object)new ScorecardFunction("CalculationAverage", Helper.GetString("CalculationAverage", Helper.GetCurrentUICulture()), 2, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase, allowVariableParameters: true));
		functions.Add((Function)(object)new ScorecardFunction("CalculationMinimum", Helper.GetString("CalculationMinimum", Helper.GetCurrentUICulture()), 2, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase, allowVariableParameters: true));
		functions.Add((Function)(object)new ScorecardFunction("CalculationMaximum", Helper.GetString("CalculationMaximum", Helper.GetCurrentUICulture()), 2, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase, allowVariableParameters: true));
		functions.Add((Function)(object)new ScorecardFunction("CalculationRound", Helper.GetString("CalculationRound", Helper.GetCurrentUICulture()), 2, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase));
		functions.Add((Function)(object)new ScorecardFunction("CalculationAbsolute", Helper.GetString("CalculationAbsolute", Helper.GetCurrentUICulture()), 1, (IFunctionNodeFactory)(object)nodeFactory, ((ExpressionParser)this).IgnoreCase));
		format.Delimiter = ((ExpressionParser)this).CurrentCulture.TextInfo.ListSeparator;
		((ExpressionParser)this).UseCultureAwareNumberFormat = format.Delimiter != ",";
	}

	protected override ParseTreeNodeVisitor DefineValidationVisitor()
	{
		return (ParseTreeNodeVisitor)(object)new ScorecardParseTreeValidationVisitor();
	}

	protected override ParseTreeEvaluationVisitor DefineEvaluationVisitor()
	{
		return (ParseTreeEvaluationVisitor)(object)new ScorecardParseTreeEvaluationVisitor();
	}
}
