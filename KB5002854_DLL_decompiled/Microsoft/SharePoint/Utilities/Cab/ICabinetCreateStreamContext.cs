using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab;

internal interface ICabinetCreateStreamContext
{
	string GetCabinetName(int cabinetNumber);

	Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName);

	void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream);

	Stream OpenFileReadStream(string path, out FileAttributes attributes, out DateTime lastWriteTime);

	void CloseFileReadStream(string path, Stream stream);
}
