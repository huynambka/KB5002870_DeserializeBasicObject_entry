namespace Microsoft.Office.Visio.Server.Model;

internal struct Result<T>
{
	private readonly ErrorCode errorCode;

	private readonly T value;

	public ErrorCode ErrorCode => errorCode;

	public T Value => value;

	public Result(T value)
	{
		errorCode = ErrorCode.NoError;
		this.value = value;
	}

	public Result(ErrorCode errorCode)
	{
		this.errorCode = errorCode;
		value = default(T);
	}
}
