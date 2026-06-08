using System.IO;

namespace AngleSharp;

public interface IMarkupFormattable
{
	void ToHtml(TextWriter writer, IMarkupFormatter formatter);
}
