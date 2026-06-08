using System.IO;
using Microsoft.Spatial;

namespace Microsoft.OData.UriParser;

internal static class LiteralUtils
{
	private static WellKnownTextSqlFormatter Formatter => SpatialImplementation.CurrentImplementation.CreateWellKnownTextSqlFormatter(false);

	internal static Geography ParseGeography(string text)
	{
		using StringReader stringReader = new StringReader(text);
		return ((SpatialFormatter<TextReader, TextWriter>)(object)Formatter).Read<Geography>((TextReader)stringReader);
	}

	internal static Geometry ParseGeometry(string text)
	{
		using StringReader stringReader = new StringReader(text);
		return ((SpatialFormatter<TextReader, TextWriter>)(object)Formatter).Read<Geometry>((TextReader)stringReader);
	}

	internal static string ToWellKnownText(Geography instance)
	{
		return FormatterExtensions.Write((SpatialFormatter<TextReader, TextWriter>)(object)Formatter, (ISpatial)(object)instance);
	}

	internal static string ToWellKnownText(Geometry instance)
	{
		return FormatterExtensions.Write((SpatialFormatter<TextReader, TextWriter>)(object)Formatter, (ISpatial)(object)instance);
	}
}
