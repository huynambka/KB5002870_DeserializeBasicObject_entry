namespace Microsoft.OData.Edm;

internal static class CacheHelper
{
	internal static readonly object Unknown = new object();

	internal static readonly object CycleSentinel = new object();

	internal static readonly object SecondPassCycleSentinel = new object();

	private static readonly object BoxedTrue = true;

	private static readonly object BoxedFalse = false;

	internal static object BoxedBool(bool value)
	{
		if (!value)
		{
			return BoxedFalse;
		}
		return BoxedTrue;
	}
}
