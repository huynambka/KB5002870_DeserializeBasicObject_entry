namespace Microsoft.Office.Web.Common.RequestPipe;

public class ValidationResult
{
	public enum ValidationResultCode
	{
		Failure,
		Success,
		FileGotFixed
	}

	public static ValidationResult Failure = new ValidationResult(ValidationResultCode.Failure);

	public static ValidationResult Success = new ValidationResult(ValidationResultCode.Success);

	public static ValidationResult FileGotFixed = new ValidationResult(ValidationResultCode.FileGotFixed);

	private readonly ValidationResultCode _resultCode;

	public ValidationResult(ValidationResultCode resultCode)
	{
		_resultCode = resultCode;
	}

	public ValidationResult()
		: this(ValidationResultCode.Failure)
	{
	}

	public bool IsError()
	{
		return _resultCode == ValidationResultCode.Failure;
	}
}
