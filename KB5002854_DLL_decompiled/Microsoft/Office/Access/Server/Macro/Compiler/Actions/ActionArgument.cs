namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

public class ActionArgument
{
	private string m_argumentName;

	private bool m_isRequired;

	public string ArgumentName => m_argumentName;

	public bool IsRequired => m_isRequired;

	internal ActionArgument(string argumentName, bool isRequired)
	{
		m_argumentName = argumentName;
		m_isRequired = isRequired;
	}
}
