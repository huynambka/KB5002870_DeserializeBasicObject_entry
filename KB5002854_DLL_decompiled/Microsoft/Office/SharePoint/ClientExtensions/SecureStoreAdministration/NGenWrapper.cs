namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

internal struct NGenWrapper<T> where T : struct
{
	public T Value;

	public NGenWrapper(T value)
	{
		Value = value;
	}

	public static implicit operator T(NGenWrapper<T> value)
	{
		return value.Value;
	}

	public static implicit operator NGenWrapper<T>(T value)
	{
		return new NGenWrapper<T>(value);
	}
}
