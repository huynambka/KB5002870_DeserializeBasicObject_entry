namespace Cobalt;

public struct ValueOrError<T>
{
	private readonly Error _error;

	private readonly T _value;

	public T Value
	{
		get
		{
			ThrowIfError();
			return _value;
		}
	}

	public bool Success => _error == null;

	public bool IsError => _error != null;

	public Error Error => _error;

	public ValueOrError(T value)
	{
		_value = value;
		_error = null;
	}

	public ValueOrError(Error error)
	{
		_value = default(T);
		_error = error;
	}

	public void ThrowIfError()
	{
		if (_error != null)
		{
			throw new ErrorExceptionTag(18940246u, _error);
		}
	}
}
