using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public abstract class CacheItemLocation
{
	public abstract bool IsEqual(CacheItemLocation location);

	public static bool IsValidLocation(CacheItemLocation location)
	{
		if (location == null || location is NullLocation)
		{
			return false;
		}
		return true;
	}
}
