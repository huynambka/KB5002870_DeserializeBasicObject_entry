using System;

namespace Microsoft.FileServices;

internal static class DefaultLazyHelper<T>
{
	public static Lazy<T> Instance { get; private set; }

	static DefaultLazyHelper()
	{
		Instance = new Lazy<T>(() => default(T));
		_ = Instance.Value;
	}
}
