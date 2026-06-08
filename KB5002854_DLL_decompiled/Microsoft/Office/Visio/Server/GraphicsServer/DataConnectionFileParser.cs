using System.IO;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal abstract class DataConnectionFileParser
{
	internal abstract DataConnectionSettings Parse(Stream stream);
}
