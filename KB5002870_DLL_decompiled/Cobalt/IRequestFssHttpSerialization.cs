using System.Xml;

namespace Cobalt;

public interface IRequestFssHttpSerialization
{
	void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache);

	void SerializeRequestInputToFssHttp(XmlWriter xmlWriter);

	void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache);

	void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter);

	void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache);

	void DeserializeRequestInputFromFssHttp(XmlReader xmlReader);

	void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache);

	void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader);
}
