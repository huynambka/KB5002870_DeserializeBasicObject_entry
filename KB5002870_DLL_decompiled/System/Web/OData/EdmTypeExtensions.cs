using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData;

public static class EdmTypeExtensions
{
	public static bool IsDeltaFeed(this IEdmType type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		return ((object)type).GetType() == typeof(EdmDeltaCollectionType);
	}
}
