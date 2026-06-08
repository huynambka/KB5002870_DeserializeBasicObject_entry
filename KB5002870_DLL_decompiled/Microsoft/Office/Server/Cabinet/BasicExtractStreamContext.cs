using System;
using System.IO;

namespace Microsoft.Office.Server.Cabinet;

internal class BasicExtractStreamContext : ICabinetExtractStreamContext
{
	private Stream cabStream;

	private MemoryStream fileStream;

	internal Stream FileStream => fileStream;

	public BasicExtractStreamContext(Stream cabStream)
	{
		this.cabStream = cabStream;
	}

	public Stream OpenCabinetReadStream(int cabinetNumber, string cabinetName)
	{
		return new DuplicateStream(cabStream);
	}

	public void CloseCabinetReadStream(int cabinetNumber, string cabinetName, Stream stream)
	{
	}

	public Stream OpenFileWriteStream(string path, long fileSize, DateTime lastWriteTime)
	{
		fileStream = new MemoryStream(new byte[fileSize], 0, checked((int)fileSize), writable: true, publiclyVisible: true);
		return fileStream;
	}

	public void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime)
	{
	}
}
