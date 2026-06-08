using System.IO;

namespace AngleSharp;

public interface IStyleFormattable
{
	void ToCss(TextWriter writer, IStyleFormatter formatter);
}
