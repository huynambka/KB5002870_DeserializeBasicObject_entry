using System;
using System.IO;

namespace Microsoft.Office.Server.Cabinet;

internal interface ICabinetCreateStreamContext
{
	string GetCabinetName(int cabinetNumber);

	Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName);

	void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream);

	Stream OpenFileReadStream(string path, out FileAttributes attributes, out DateTime lastWriteTime);

	void CloseFileReadStream(string path, Stream stream);
}
