using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal interface ICssComponent
{
	bool Initialized { get; }

	void Render(TextWriter writer);

	void Parse(CssScanner scanner);
}
