using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Administration.Query;

internal static class LocationXmlConstants
{
	public static readonly XNamespace Namespace = "http://schemas.microsoft.com/Search/2007/location";

	public static readonly XName InternalName = Namespace + "InternalName";

	public static readonly XName LocationType = Namespace + "LocationType";

	public static readonly XName ConnectionUrlTemplate = Namespace + "ConnectionUrlTemplate";

	public static readonly XName QueryRestriction = Namespace + "QueryRestriction";
}
