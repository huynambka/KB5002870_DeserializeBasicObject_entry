using Microsoft.Office.Access.Server.Macro;

namespace Microsoft.Office.Access.Server.Quickflow.Runtime;

internal class ValidationException : MacroExecutionException
{
	private string m_errorDescription;

	public string ErrorDescription
	{
		get
		{
			return m_errorDescription;
		}
		set
		{
			m_errorDescription = value;
		}
	}

	public ValidationException(int errorNumber, string errorDescription)
		: base(errorNumber, AccessServerMessageId.DataException_DataOperationFailed, errorDescription)
	{
		m_errorDescription = errorDescription;
	}
}
