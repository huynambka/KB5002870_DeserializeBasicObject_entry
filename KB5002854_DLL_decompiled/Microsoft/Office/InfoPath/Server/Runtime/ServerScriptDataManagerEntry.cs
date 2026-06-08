using System.IO;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal class ServerScriptDataManagerEntry
{
	protected byte[] _scriptFileBuffer;

	protected Encoding _encoding = Encoding.Unicode;

	internal Encoding StreamEncoding => _encoding;

	internal ServerScriptDataManagerEntry()
	{
	}

	internal void CopyScriptFile(Stream destination)
	{
		destination.Write(_scriptFileBuffer, 0, _scriptFileBuffer.Length);
	}

	internal void CopyScriptFile(TextWriter writer)
	{
		writer.Write(Encoding.UTF8.GetString(_scriptFileBuffer, 0, _scriptFileBuffer.Length));
	}
}
