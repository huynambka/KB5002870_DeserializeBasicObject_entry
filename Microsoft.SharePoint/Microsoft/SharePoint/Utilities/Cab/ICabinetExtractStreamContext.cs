using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003514 RID: 13588
	internal interface ICabinetExtractStreamContext
	{
		// Token: 0x0601FA7B RID: 129659
		Stream OpenCabinetReadStream(int cabinetNumber, string cabinetName);

		// Token: 0x0601FA7C RID: 129660
		void CloseCabinetReadStream(int cabinetNumber, string cabinetName, Stream stream);

		// Token: 0x0601FA7D RID: 129661
		Stream OpenFileWriteStream(string path, long fileSize, DateTime lastWriteTime);

		// Token: 0x0601FA7E RID: 129662
		void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime);
	}
}
