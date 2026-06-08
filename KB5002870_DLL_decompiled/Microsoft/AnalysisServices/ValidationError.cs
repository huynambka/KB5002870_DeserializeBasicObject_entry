using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("6A4FEEEC-977B-4f3a-9694-E65969EAD568")]
public sealed class ValidationError
{
	private IModelComponent source;

	private string errorText;

	private ErrorPriority priority;

	private int errorCode;

	public IModelComponent Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
		}
	}

	public string ErrorText
	{
		get
		{
			return errorText;
		}
		set
		{
			errorText = value;
		}
	}

	public ErrorPriority Priority
	{
		get
		{
			return priority;
		}
		set
		{
			priority = value;
		}
	}

	public int ErrorCode
	{
		get
		{
			return errorCode;
		}
		set
		{
			errorCode = value;
		}
	}

	public string FullErrorText
	{
		get
		{
			if (Source != null)
			{
				return ValidationSR.FullErrorText(Source.FriendlyPath, ErrorText);
			}
			return ErrorText;
		}
	}

	public ValidationError(IModelComponent source, string error)
	{
		Source = source;
		ErrorText = error;
	}

	public ValidationError(IModelComponent source, string error, ErrorPriority priority)
	{
		Source = source;
		ErrorText = error;
		Priority = priority;
	}

	public ValidationError(IModelComponent source, string error, int errorCode)
	{
		Source = source;
		ErrorText = error;
		ErrorCode = errorCode;
	}

	public ValidationError(IModelComponent source, string error, ErrorPriority priority, int errorCode)
	{
		Source = source;
		ErrorText = error;
		Priority = priority;
		ErrorCode = errorCode;
	}
}
