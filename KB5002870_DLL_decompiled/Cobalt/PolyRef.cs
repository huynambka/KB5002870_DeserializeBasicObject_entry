namespace Cobalt;

public struct PolyRef<T1, T2> where T1 : class where T2 : class
{
	private readonly object _reference;

	public object TheReference => _reference;

	public PolyRef(T1 t1)
	{
		_reference = t1;
	}

	public PolyRef(T2 t2)
	{
		_reference = t2;
	}

	public static implicit operator PolyRef<T1, T2>(T1 value)
	{
		return new PolyRef<T1, T2>(value);
	}

	public static implicit operator PolyRef<T1, T2>(T2 value)
	{
		return new PolyRef<T1, T2>(value);
	}
}
