using System;

namespace Microsoft.OData;

internal sealed class ODataVersionCache<T>
{
	private readonly SimpleLazy<T> v3;

	internal T this[ODataVersion version]
	{
		get
		{
			if (version == ODataVersion.V4)
			{
				return v3.Value;
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataVersionCache_UnknownVersion));
		}
	}

	internal ODataVersionCache(Func<ODataVersion, T> factory)
	{
		Func<T> factory2 = () => factory(ODataVersion.V4);
		v3 = new SimpleLazy<T>(factory2, isThreadSafe: true);
	}
}
