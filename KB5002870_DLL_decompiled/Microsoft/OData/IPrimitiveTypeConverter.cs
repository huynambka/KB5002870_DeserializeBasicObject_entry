using System.IO;
using System.Xml;
using Microsoft.OData.Json;

namespace Microsoft.OData;

internal interface IPrimitiveTypeConverter
{
	object TokenizeFromXml(XmlReader reader);

	void WriteAtom(object instance, XmlWriter writer);

	void WriteAtom(object instance, TextWriter writer);

	void WriteJsonLight(object instance, IJsonWriter jsonWriter);
}
