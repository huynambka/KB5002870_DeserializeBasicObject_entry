namespace Microsoft.Office.Access.Server.Calculation;

internal class AbstractSyntaxTreeExternalFunction
{
	internal delegate bool FunctionCallback(object[] arguments, out CalcAstEvaluateType type, out object result);

	internal const int UnlimitedOptionalArgumentsCount = -1;

	private string m_functionName;

	private int m_requiredArgumentsCount;

	private int m_optionalArgumentsCount;

	private AstNodeTypeInformation m_returnTypeInformation;

	private FunctionCallback m_functionCallback;

	internal string Name
	{
		get
		{
			return m_functionName;
		}
		set
		{
			m_functionName = value;
		}
	}

	internal int RequiredArgumentCount
	{
		get
		{
			return m_requiredArgumentsCount;
		}
		set
		{
			m_requiredArgumentsCount = value;
		}
	}

	internal int OptionalArgumentCount
	{
		get
		{
			return m_optionalArgumentsCount;
		}
		set
		{
			m_optionalArgumentsCount = value;
		}
	}

	internal AstNodeTypeInformation ReturnTypeInformation
	{
		get
		{
			return m_returnTypeInformation;
		}
		set
		{
			m_returnTypeInformation = value;
		}
	}

	internal FunctionCallback Callback
	{
		get
		{
			return m_functionCallback;
		}
		set
		{
			m_functionCallback = value;
		}
	}

	internal bool GetValue(object[] arguments, out CalcAstEvaluateType type, out object result)
	{
		return Callback(arguments, out type, out result);
	}
}
