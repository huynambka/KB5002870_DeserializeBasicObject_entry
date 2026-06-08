using System.IO;
using System.Xml;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;
using Microsoft.Spatial;

namespace Microsoft.OData;

internal sealed class GeographyTypeConverter : IPrimitiveTypeConverter
{
	public object TokenizeFromXml(XmlReader reader)
	{
		reader.ReadStartElement();
		Geography result = ((SpatialFormatter<XmlReader, XmlWriter>)(object)GmlFormatter.Create()).Read<Geography>(reader);
		reader.SkipInsignificantNodes();
		return result;
	}

	public void WriteAtom(object instance, XmlWriter writer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((Geography)instance).SendTo(SpatialPipeline.op_Implicit(((SpatialFormatter<XmlReader, XmlWriter>)(object)GmlFormatter.Create()).CreateWriter(writer)));
	}

	public void WriteAtom(object instance, TextWriter writer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((Geography)instance).SendTo(SpatialPipeline.op_Implicit(((SpatialFormatter<TextReader, TextWriter>)(object)WellKnownTextSqlFormatter.Create()).CreateWriter(writer)));
	}

	public void WriteJsonLight(object instance, IJsonWriter jsonWriter)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		IGeoJsonWriter val = (IGeoJsonWriter)(object)new GeoJsonWriterAdapter(jsonWriter);
		((Geography)instance).SendTo(SpatialPipeline.op_Implicit(GeoJsonObjectFormatter.Create().CreateWriter(val)));
	}
}
