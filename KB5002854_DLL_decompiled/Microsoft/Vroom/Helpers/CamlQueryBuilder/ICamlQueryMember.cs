using System.Xml;

namespace Microsoft.Vroom.Helpers.CamlQueryBuilder;

internal interface ICamlQueryMember
{
	void AddToXmlWriter(XmlWriter writer);
}
