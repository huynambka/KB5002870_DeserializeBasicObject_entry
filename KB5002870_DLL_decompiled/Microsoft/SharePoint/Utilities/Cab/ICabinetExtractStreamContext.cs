using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab;

internal interface ICabinetExtractStreamContext
{
	Stream OpenCabinetReadStream(int cabinetNumber, string cabinetName);

	void CloseCabinetReadStream(int cabinetNumber, string cabinetName, Stream stream);

	Stream OpenFileWriteStream(string path, long fileSize, DateTime lastWriteTime);

	void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime);
}
