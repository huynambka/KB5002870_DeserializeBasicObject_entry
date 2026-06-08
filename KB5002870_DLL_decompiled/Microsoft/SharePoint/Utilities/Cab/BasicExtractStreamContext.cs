using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab;

internal class BasicExtractStreamContext : ICabinetExtractStreamContext
{
	private Stream cabStream;

	private MemoryStream fileStream;

	internal Stream FileStream => fileStream;

	internal BasicExtractStreamContext(Stream cabStream)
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
		fileStream = new MemoryStream(new byte[fileSize], 0, (int)fileSize, writable: true, publiclyVisible: true);
		return fileStream;
	}

	public void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime)
	{
	}
}
