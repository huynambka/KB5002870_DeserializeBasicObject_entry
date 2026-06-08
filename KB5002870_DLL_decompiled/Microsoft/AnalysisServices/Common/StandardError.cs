namespace Microsoft.AnalysisServices.Common;

public class StandardError
{
	public enum ErrorType
	{
		Warning,
		Error
	}

	public string ErrorMessage { get; private set; }

	public ErrorType Type { get; private set; }

	public string Key { get; private set; }

	public StandardError(string key, string errorMessage, ErrorType type)
	{
		ErrorMessage = errorMessage;
		Type = type;
		Key = key;
	}
}
