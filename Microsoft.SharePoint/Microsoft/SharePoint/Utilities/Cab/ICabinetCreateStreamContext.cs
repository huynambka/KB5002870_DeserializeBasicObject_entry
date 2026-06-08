using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02000A43 RID: 2627
	internal interface ICabinetCreateStreamContext
	{
		// Token: 0x06006DC6 RID: 28102
		string GetCabinetName(int cabinetNumber);

		// Token: 0x06006DC7 RID: 28103
		Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName);

		// Token: 0x06006DC8 RID: 28104
		void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream);

		// Token: 0x06006DC9 RID: 28105
		Stream OpenFileReadStream(string path, out FileAttributes attributes, out DateTime lastWriteTime);

		// Token: 0x06006DCA RID: 28106
		void CloseFileReadStream(string path, Stream stream);
	}
}
