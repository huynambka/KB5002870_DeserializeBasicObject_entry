using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.Office.Project.Server.Utility;

internal static class XmlLinqExtensions
{
	public static IEnumerable<XElement> WhereLocalName(this IEnumerable<XElement> collection, string localName)
	{
		return collection.Where((XElement e) => e.Name.LocalName == localName);
	}

	public static IEnumerable<XAttribute> WhereLocalName(this IEnumerable<XAttribute> collection, string localName)
	{
		return collection.Where((XAttribute a) => a.Name.LocalName == localName);
	}
}
