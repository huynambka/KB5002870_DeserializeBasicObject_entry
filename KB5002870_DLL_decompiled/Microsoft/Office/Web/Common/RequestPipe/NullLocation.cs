using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public sealed class NullLocation : CacheItemLocation
{
	public override bool IsEqual(CacheItemLocation location)
	{
		return location is NullLocation;
	}
}
