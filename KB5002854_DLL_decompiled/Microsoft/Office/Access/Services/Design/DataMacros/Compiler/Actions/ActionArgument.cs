namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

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
