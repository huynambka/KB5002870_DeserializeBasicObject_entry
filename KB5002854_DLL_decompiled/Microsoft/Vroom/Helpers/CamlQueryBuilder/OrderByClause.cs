using System.Xml;

namespace Microsoft.Vroom.Helpers.CamlQueryBuilder;

internal class OrderByClause : ICamlQueryMember
{
	public void AddToXmlWriter(XmlWriter writer)
	{
		writer.WriteStartElement("OrderBy");
		writer.WriteStartElement("FieldRef");
		writer.WriteAttributeString("Name", "FileRef");
		writer.WriteAttributeString("Ascending", "TRUE");
		writer.WriteEndElement();
		writer.WriteEndElement();
	}
}
