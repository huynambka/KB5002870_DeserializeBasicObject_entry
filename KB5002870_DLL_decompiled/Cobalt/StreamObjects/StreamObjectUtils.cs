using System;
using System.Xml;

namespace Cobalt.StreamObjects;

public static class StreamObjectUtils
{
	public static void DumpStreamObjectsToXml(StreamObjectParser parser, XmlWriter xmlWriter)
	{
		StreamObjectToXmlWriter streamObjectToXmlWriter = new StreamObjectToXmlWriter();
		streamObjectToXmlWriter.Write(parser, xmlWriter);
	}

	public static bool StreamObjectTypeIdToType(uint typeId, out Type type)
	{
		type = StreamObjectLookup.LookupStreamObjectType(typeId);
		return type != null;
	}
}
