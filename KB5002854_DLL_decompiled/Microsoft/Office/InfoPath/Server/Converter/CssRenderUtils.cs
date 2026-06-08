using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal static class CssRenderUtils
{
	internal static void WriteCssEntry(TextWriter writer, string style, string value)
	{
		writer.Write(style);
		writer.Write(":");
		writer.Write(value);
		writer.Write(";");
	}

	internal static void WriteCssEntry(TextWriter writer, string style, ICssComponent component, bool important)
	{
		if (component != null)
		{
			writer.Write(style);
			writer.Write(":");
			component.Render(writer);
			if (important)
			{
				writer.Write(" !important");
			}
			writer.Write(";");
		}
	}
}
